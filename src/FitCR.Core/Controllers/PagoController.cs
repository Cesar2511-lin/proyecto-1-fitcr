using System.Globalization;
using FitCR.Data;
using FitCR.Models;
using FitCR.Services;

namespace FitCR.Controllers;

/// <summary>
/// Controlador administrativo para cobro de mensualidades, alertas de vencimiento (5 dias antes), pasarela y facturacion.
/// </summary>
public class PagoController
{
    private const decimal TarifaBasePorDefecto = 28000m;
    private const decimal TarifaEntrenadorPersonal = 38000m;
    private const decimal TasaIva = 0.13m;

    private readonly IFitRepository _repositorio;
    private readonly IPasarelaPagos _pasarela;

    /// <summary>
    /// Inicializa el controlador de pagos, pasarela y facturacion.
    /// </summary>
    public PagoController(IFitRepository? repositorio = null, IPasarelaPagos? pasarela = null)
    {
        _repositorio = repositorio ?? FitDataService.Instancia;
        _pasarela = pasarela ?? new PasarelaPagosLista();
    }

    /// <summary>
    /// Convierte el metodo de pago del sistema al codigo oficial de Hacienda Costa Rica v4.4.
    /// </summary>
    public static string ObtenerCodigoMedioPagoHacienda(string metodoPago)
    {
        return (metodoPago ?? string.Empty).Trim().ToLower(CultureInfo.InvariantCulture) switch
        {
            "efectivo" => "01 - Efectivo",
            "tarjeta" => "02 - Tarjeta",
            "transferencia" => "04 - Transferencia / Deposito",
            "sinpe movil" => "06 - SINPE Movil",
            _ => "07 - Plataforma Digital"
        };
    }

    /// <summary>
    /// Genera una clave numerica de 50 digitos con formato de comprobante electronico de Costa Rica.
    /// </summary>
    public static string GenerarClaveNumericaHacienda(DateTime fecha, int consecutivo)
    {
        var secuencia = consecutivo.ToString("D10", CultureInfo.InvariantCulture);
        var hash = unchecked((uint)HashCode.Combine(fecha.Ticks, consecutivo));
        var seguridad = (hash % 100000000u).ToString("D8", CultureInfo.InvariantCulture);
        return $"506{fecha:ddMMyy}0031018452100010000101{secuencia}1{seguridad}";
    }

    /// <summary>
    /// Calcula el desglose fiscal oficial (Subtotal e IVA 13%) a partir del monto total de la mensualidad.
    /// </summary>
    public static (decimal Subtotal, decimal Iva, decimal Total) CalcularDesgloseIva(decimal montoTotal)
    {
        var subtotal = Math.Round(montoTotal / (1m + TasaIva), 2);
        var iva = montoTotal - subtotal;
        return (subtotal, iva, montoTotal);
    }

    /// <summary>
    /// Lista las mensualidades registradas, opcionalmente filtradas por miembro.
    /// </summary>
    public List<PagoMensualidad> ListarPagos(string? usuarioId = null)
    {
        var pagos = _repositorio.ObtenerPagos();
        return string.IsNullOrWhiteSpace(usuarioId)
            ? pagos
            : pagos.Where(p => p.UsuarioId == usuarioId).ToList();
    }

    /// <summary>
    /// Lista las facturas emitidas, opcionalmente filtradas por miembro.
    /// </summary>
    public List<Factura> ListarFacturas(string? usuarioId = null)
    {
        var facturas = _repositorio.ObtenerFacturas();
        return string.IsNullOrWhiteSpace(usuarioId)
            ? facturas
            : facturas.Where(f => f.UsuarioId == usuarioId).ToList();
    }

    /// <summary>
    /// Busca una factura por su identificador unico.
    /// </summary>
    public Factura? ObtenerFacturaPorId(string facturaId)
    {
        return _repositorio.ObtenerFacturas().Find(f => f.Id == facturaId);
    }

    /// <summary>
    /// Crea un registro de mensualidad pendiente para un usuario y verifica si requiere alerta temprana.
    /// </summary>
    public (bool Exito, string Mensaje, PagoMensualidad? Pago) CrearCobroMensualidad(
        string usuarioId,
        string periodoMes,
        decimal? montoPersonalizado = null,
        DateTime? fechaVencimiento = null)
    {
        var usuario = _repositorio.ObtenerUsuarios().Find(u => u.Id == usuarioId);
        if (usuario == null)
        {
            return (false, "El miembro especificado no existe.", null);
        }

        var monto = montoPersonalizado ?? (string.IsNullOrWhiteSpace(usuario.EntrenadorAsignadoId)
            ? TarifaBasePorDefecto
            : TarifaEntrenadorPersonal);

        if (monto <= 0)
        {
            return (false, "El monto de la mensualidad debe ser mayor a cero.", null);
        }

        var vencimiento = fechaVencimiento ?? DateTime.Today.AddDays(5);
        var pago = new PagoMensualidad
        {
            Id = $"PAG-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}",
            UsuarioId = usuarioId,
            PeriodoMes = string.IsNullOrWhiteSpace(periodoMes)
                ? DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture)
                : periodoMes,
            Monto = monto,
            FechaVencimiento = vencimiento.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Estado = "Pendiente",
            MetodoPago = "Pendiente"
        };

        _repositorio.GuardarPago(pago);
        GenerarAlertasCobroAnticipado(5);

        return (true, $"Mensualidad registrada para {usuario.NombreCompleto} con vencimiento {pago.FechaVencimiento}.", pago);
    }

    /// <summary>
    /// Envia una notificacion a los usuarios cuya mensualidad vence en 5 dias o menos.
    /// </summary>
    public int GenerarAlertasCobroAnticipado(int diasAnticipacion = 5)
    {
        var pagos = _repositorio.ObtenerPagos();
        var usuarios = _repositorio.ObtenerUsuarios();
        var avisosGenerados = 0;

        foreach (var pago in pagos.Where(p => p.RequiereAvisoCobro(diasAnticipacion)).ToList())
        {
            if (pago.DiasParaVencimiento < 0 && !string.Equals(pago.Estado, "Vencido", StringComparison.OrdinalIgnoreCase))
            {
                pago.Estado = "Vencido";
                _repositorio.GuardarPago(pago);
            }

            var usuario = usuarios.Find(u => u.Id == pago.UsuarioId);
            if (usuario == null) continue;

            var titulo = $"Aviso de cobro de mensualidad ({pago.PeriodoMes})";
            if (!usuario.Notificaciones.Exists(n => n.Titulo == titulo))
            {
                var textoDias = pago.DiasParaVencimiento <= 0
                    ? "Tu mensualidad se encuentra vencida o vence hoy."
                    : $"Tu mensualidad vence en {pago.DiasParaVencimiento} dia(s) (fecha limite: {pago.FechaVencimiento}).";

                usuario.Notificaciones.Insert(0, new Notificacion
                {
                    Titulo = titulo,
                    Mensaje = $"{textoDias} Monto: {pago.Monto:N0} CRC. Realiza tu pago en recepcion o con administracion."
                });
                _repositorio.GuardarUsuario(usuario);
                avisosGenerados++;
            }
        }

        return avisosGenerados;
    }

    /// <summary>
    /// Valida reglas de seguridad por rol, advertencias previas, autorizacion de pasarela digital o cobro presencial y emite la factura.
    /// </summary>
    public (bool Exito, string Mensaje, Factura? Factura) RegistrarPagoYGenerarFactura(
        string pagoId,
        string metodoPago = "Sinpe Movil",
        Persona? solicitante = null,
        bool confirmacionAdvertencias = true,
        string? referenciaExterna = null)
    {
        if (solicitante is Entrenador)
        {
            return (false, "Acceso denegado: los entrenadores no pueden cobrar ni procesar pagos.", null);
        }

        if (!confirmacionAdvertencias)
        {
            return (false, "Debe revisar el monto, aceptar las advertencias de seguridad y confirmar antes de pagar.", null);
        }

        var metodoNormalizado = string.IsNullOrWhiteSpace(metodoPago) ? "Efectivo" : metodoPago.Trim();
        var esEfectivo = string.Equals(metodoNormalizado, "Efectivo", StringComparison.OrdinalIgnoreCase);

        if (solicitante is UsuarioBasico miembroActual)
        {
            if (!string.Equals(miembroActual.Estado, "Activo", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "La cuenta del miembro esta inactiva y no puede ejecutar transacciones en la pasarela.", null);
            }

            if (esEfectivo)
            {
                return (false, "El pago en efectivo (de contado) es gestionado exclusivamente por Administracion tras revisar su pago.", null);
            }

            if (!string.Equals(metodoNormalizado, "Tarjeta", StringComparison.OrdinalIgnoreCase) &&
                (string.IsNullOrWhiteSpace(referenciaExterna) || referenciaExterna.Trim().Length < 4))
            {
                return (false, "Para reportar transferencia o SINPE Movil debe ingresar un numero de comprobante valido (minimo 4 caracteres).", null);
            }
        }

        var pago = _repositorio.ObtenerPagos().Find(p => p.Id == pagoId);
        if (pago == null)
        {
            return (false, "El registro de mensualidad no existe.", null);
        }

        if (solicitante is UsuarioBasico solicitanteMiembro && pago.UsuarioId != solicitanteMiembro.Id)
        {
            return (false, "Acceso denegado: no puede procesar pagos correspondientes a otro miembro.", null);
        }

        if (string.Equals(pago.Estado, "Pagado", StringComparison.OrdinalIgnoreCase))
        {
            var facturaExistente = pago.FacturaId != null ? ObtenerFacturaPorId(pago.FacturaId) : null;
            return (false, "Esta mensualidad ya fue cancelada.", facturaExistente);
        }

        if (pago.Monto <= 0)
        {
            return (false, "El monto de la mensualidad es invalido para procesamiento.", null);
        }

        var usuario = _repositorio.ObtenerUsuarios().Find(u => u.Id == pago.UsuarioId);
        if (usuario == null)
        {
            return (false, "No se encontro el usuario asociado al pago.", null);
        }

        string referenciaTransaccion;
        if (esEfectivo)
        {
            referenciaTransaccion = string.IsNullOrWhiteSpace(referenciaExterna)
                ? $"REC-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}"
                : $"REC-{referenciaExterna.Trim().ToUpper(CultureInfo.InvariantCulture)}";
        }
        else
        {
            var aut = _pasarela.SolicitarAutorizacion(pago.Id, usuario.Id, pago.Monto, metodoNormalizado, referenciaExterna);
            if (!aut.Autorizado)
            {
                return (false, aut.Mensaje, null);
            }

            referenciaTransaccion = aut.ReferenciaTransaccion;
        }

        var (subtotal, iva, total) = CalcularDesgloseIva(pago.Monto);
        var consecutivo = _repositorio.ObtenerFacturas().Count + 1;
        var ahora = DateTime.Now;

        var factura = new Factura
        {
            Id = $"FAC-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}",
            NumeroFactura = $"0010000101{consecutivo:0000000000}",
            ClaveNumericaHacienda = GenerarClaveNumericaHacienda(ahora, consecutivo),
            CodigoMedioPagoHacienda = ObtenerCodigoMedioPagoHacienda(metodoNormalizado),
            CondicionVenta = "01 - Contado",
            CodigoCabys = "9652000000100",
            Moneda = "CRC",
            PagoId = pago.Id,
            UsuarioId = usuario.Id,
            NombreCliente = usuario.NombreCompleto,
            CedulaCliente = usuario.Cedula,
            Concepto = $"Mensualidad Fit.CR - Periodo {pago.PeriodoMes}",
            MetodoPago = metodoNormalizado,
            ReferenciaTransaccion = referenciaTransaccion,
            Subtotal = subtotal,
            ImpuestoIva = iva,
            Total = total,
            FechaEmision = ahora.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
        };

        pago.Estado = "Pagado";
        pago.FechaPago = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        pago.MetodoPago = metodoNormalizado;
        pago.ReferenciaTransaccion = referenciaTransaccion;
        pago.FacturaId = factura.Id;

        _repositorio.GuardarFactura(factura);
        _repositorio.GuardarPago(pago);

        usuario.Notificaciones.Insert(0, new Notificacion
        {
            Titulo = $"Factura Generada: {factura.NumeroFactura}",
            Mensaje = $"Pago recibido por {factura.Total:N0} CRC ({pago.MetodoPago}, Ref: {referenciaTransaccion}) correspondiente al periodo {pago.PeriodoMes}."
        });
        _repositorio.GuardarUsuario(usuario);

        return (true, $"Pago registrado y factura {factura.NumeroFactura} generada correctamente (Ref: {referenciaTransaccion}).", factura);
    }

    /// <summary>
    /// Permite al administrador enviar notificaciones con titulo y mensaje adaptado a uno o varios miembros con cobros por vencer o vencidos.
    /// </summary>
    public (bool Exito, string Mensaje, int Enviadas) EnviarNotificacionCobroPersonalizada(
        Persona? solicitante,
        IEnumerable<string> pagoIds,
        string titulo,
        string mensajePersonalizado)
    {
        if (solicitante is not Administrador)
        {
            return (false, "Solo Administracion puede enviar recordatorios de cobro personalizados.", 0);
        }

        if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(mensajePersonalizado))
        {
            return (false, "Debe ingresar un titulo y un mensaje para enviar la notificacion.", 0);
        }

        var ids = (pagoIds ?? []).Where(id => !string.IsNullOrWhiteSpace(id)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (ids.Count == 0)
        {
            return (false, "No hay cobros seleccionados para notificar.", 0);
        }

        var pagos = _repositorio.ObtenerPagos();
        var usuarios = _repositorio.ObtenerUsuarios();
        var enviadas = 0;

        foreach (var pagoId in ids)
        {
            var pago = pagos.Find(p => p.Id == pagoId);
            if (pago == null || string.Equals(pago.Estado, "Pagado", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var usuario = usuarios.Find(u => u.Id == pago.UsuarioId);
            if (usuario == null)
            {
                continue;
            }

            var encabezadoFijo = ConstruirEncabezadoFijoCobro(pago, usuario);
            var textoAdicional = FormatearTextoCobro(mensajePersonalizado.Trim(), pago, usuario);

            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = FormatearTextoCobro(titulo.Trim(), pago, usuario),
                Mensaje = $"{encabezadoFijo} {textoAdicional}".Trim()
            });
            _repositorio.GuardarUsuario(usuario);
            enviadas++;
        }

        return enviadas > 0
            ? (true, $"Se envio correctamente la notificacion personalizada a {enviadas} cobro(s) pendiente(s) o vencido(s).", enviadas)
            : (false, "No se encontraron cobros pendientes o vencidos validos para notificar.", 0);
    }

    /// <summary>
    /// Construye el encabezado fijo e inalterable con los datos reales del miembro y su mensualidad.
    /// </summary>
    public static string ConstruirEncabezadoFijoCobro(PagoMensualidad pago, UsuarioBasico usuario)
    {
        var diasTexto = pago.DiasParaVencimiento switch
        {
            < 0 => $"{Math.Abs(pago.DiasParaVencimiento)} dia(s) vencido",
            0 => "vence hoy",
            _ => $"vence en {pago.DiasParaVencimiento} dia(s)"
        };

        return $"Hola {usuario.NombreCompleto}, te recordamos que tu mensualidad del periodo {pago.PeriodoMes} por {pago.Monto:N0} CRC ({diasTexto}, fecha limite: {pago.FechaVencimiento}) requiere atencion.";
    }

    /// <summary>
    /// Reemplaza variables dinamicas opcionales en el texto editable del administrador.
    /// </summary>
    public static string FormatearTextoCobro(string plantilla, PagoMensualidad pago, UsuarioBasico usuario)
    {
        var diasTexto = pago.DiasParaVencimiento switch
        {
            < 0 => $"{Math.Abs(pago.DiasParaVencimiento)} dia(s) vencido",
            0 => "vence hoy",
            _ => $"vence en {pago.DiasParaVencimiento} dia(s)"
        };

        return (plantilla ?? string.Empty)
            .Replace("{Nombre}", usuario.NombreCompleto, StringComparison.OrdinalIgnoreCase)
            .Replace("{Periodo}", pago.PeriodoMes, StringComparison.OrdinalIgnoreCase)
            .Replace("{Monto}", $"{pago.Monto:N0} CRC", StringComparison.OrdinalIgnoreCase)
            .Replace("{Vencimiento}", pago.FechaVencimiento, StringComparison.OrdinalIgnoreCase)
            .Replace("{Estado}", pago.Estado, StringComparison.OrdinalIgnoreCase)
            .Replace("{Dias}", diasTexto, StringComparison.OrdinalIgnoreCase);
    }
}
