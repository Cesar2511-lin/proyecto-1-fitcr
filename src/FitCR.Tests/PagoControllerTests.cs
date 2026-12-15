using FitCR.Controllers;
using FitCR.Models;
using Xunit;

namespace FitCR.Tests;

public class PagoControllerTests
{
    private static (RepositorioMemoriaFake Repo, PagoController Ctrl) CrearEscenario()
    {
        var repo = new RepositorioMemoriaFake();
        repo.Usuarios.Add(new UsuarioBasico
        {
            Id = "USR-1",
            Nombre = "Carlos",
            Apellidos = "Mora",
            Cedula = "1-1111-0001",
            EntrenadorAsignadoId = "ENT-P1"
        });
        repo.Usuarios.Add(new UsuarioBasico
        {
            Id = "USR-2",
            Nombre = "Maria",
            Apellidos = "Castro",
            Cedula = "1-1111-0002",
            EntrenadorAsignadoId = null
        });
        return (repo, new PagoController(repo));
    }

    [Fact]
    public void CrearCobroMensualidad_EnviaAlertaCon5DiasOmenosYCalculaTarifa()
    {
        var (repo, ctrl) = CrearEscenario();

        var conEntrenador = ctrl.CrearCobroMensualidad("USR-1", "2026-12", fechaVencimiento: DateTime.Today.AddDays(4));
        Assert.True(conEntrenador.Exito);
        Assert.Equal(38000m, conEntrenador.Pago!.Monto);
        Assert.Contains(repo.Usuarios[0].Notificaciones, n => n.Titulo.Contains("Aviso de cobro"));

        var sinEntrenador = ctrl.CrearCobroMensualidad("USR-2", "2026-12", fechaVencimiento: DateTime.Today.AddDays(15));
        Assert.True(sinEntrenador.Exito);
        Assert.Equal(28000m, sinEntrenador.Pago!.Monto);
        Assert.Empty(repo.Usuarios[1].Notificaciones);

        Assert.False(ctrl.CrearCobroMensualidad("NO-EXISTE", "2026-12").Exito);
        Assert.False(ctrl.CrearCobroMensualidad("USR-1", "2026-12", -100m).Exito);
    }

    [Fact]
    public void RegistrarPagoYGenerarFactura_CalculaIvaYMarcaPagado()
    {
        var (_, ctrl) = CrearEscenario();
        var (_, _, pago) = ctrl.CrearCobroMensualidad("USR-2", "2026-12", 28000m, DateTime.Today.AddDays(3));

        var resultado = ctrl.RegistrarPagoYGenerarFactura(pago!.Id, "Sinpe Movil");
        Assert.True(resultado.Exito);
        Assert.NotNull(resultado.Factura);
        Assert.Equal(28000m, resultado.Factura!.Total);
        Assert.Equal(pago.Monto, resultado.Factura.Subtotal + resultado.Factura.ImpuestoIva);
        Assert.Equal(50, resultado.Factura.ClaveNumericaHacienda.Length);
        Assert.Equal("06 - SINPE Movil", resultado.Factura.CodigoMedioPagoHacienda);
        Assert.Equal("9652000000100", resultado.Factura.CodigoCabys);
        Assert.Equal("Pagado", pago.Estado);
        Assert.Single(ctrl.ListarFacturas("USR-2"));

        var duplicado = ctrl.RegistrarPagoYGenerarFactura(pago.Id, "Efectivo");
        Assert.False(duplicado.Exito);
        Assert.NotNull(duplicado.Factura);
    }

    [Fact]
    public void GenerarAlertasCobroAnticipado_MarcaVencidosCorrectamente()
    {
        var (repo, ctrl) = CrearEscenario();
        ctrl.CrearCobroMensualidad("USR-1", "2026-11", 30000m, DateTime.Today.AddDays(-2));

        ctrl.GenerarAlertasCobroAnticipado(5);
        Assert.Equal("Vencido", repo.Pagos[0].Estado);
    }

    [Fact]
    public void RegistrarPago_BlindajePorRolEfectivoYConfirmacion()
    {
        var (repo, ctrl) = CrearEscenario();
        var miembro1 = repo.Usuarios[0];
        var miembro2 = repo.Usuarios[1];
        var entrenador = new EntrenadorPersonal { Id = "ENT-1", Nombre = "Marcos" };
        var admin = new Administrador { Id = "ADM-1", Nombre = "Admin" };

        var (_, _, pago) = ctrl.CrearCobroMensualidad(miembro1.Id, "2026-12", 38000m, DateTime.Today.AddDays(3));

        // Entrenador no puede cobrar ni procesar pagos
        Assert.False(ctrl.RegistrarPagoYGenerarFactura(pago!.Id, "Tarjeta", entrenador, true).Exito);

        // Miembro no puede usar pago de contado (Efectivo), ni pagar cobros de terceros, ni omitir advertencias ni enviar transferencia sin comprobante
        Assert.False(ctrl.RegistrarPagoYGenerarFactura(pago.Id, "Efectivo", miembro1, true).Exito);
        Assert.False(ctrl.RegistrarPagoYGenerarFactura(pago.Id, "Tarjeta", miembro1, false).Exito);
        Assert.False(ctrl.RegistrarPagoYGenerarFactura(pago.Id, "Tarjeta", miembro2, true).Exito);
        Assert.False(ctrl.RegistrarPagoYGenerarFactura(pago.Id, "Transferencia", miembro1, true, "").Exito);
        Assert.Equal(11, FitCR.Services.PoliticasPago.Clausulas.Count);

        // Miembro paga su propia mensualidad por pasarela aceptando advertencias
        var pagoPasarela = ctrl.RegistrarPagoYGenerarFactura(pago.Id, "Tarjeta", miembro1, true);
        Assert.True(pagoPasarela.Exito);
        Assert.StartsWith("PAS-", pagoPasarela.Factura!.ReferenciaTransaccion);

        // Administrador si puede registrar pago en Efectivo (de contado) sobre otro cobro
        var (_, _, pago2) = ctrl.CrearCobroMensualidad(miembro2.Id, "2026-12", 28000m, DateTime.Today.AddDays(4));
        var pagoEfectivo = ctrl.RegistrarPagoYGenerarFactura(pago2!.Id, "Efectivo", admin, true, "RECIBO-01");
        Assert.True(pagoEfectivo.Exito);
        Assert.Contains("RECIBO-01", pagoEfectivo.Factura!.ReferenciaTransaccion);
    }

    [Fact]
    public void EnviarNotificacionCobroPersonalizada_SoloAdminYAdaptaMensaje()
    {
        var (repo, ctrl) = CrearEscenario();
        var miembro1 = repo.Usuarios[0];
        var miembro2 = repo.Usuarios[1];
        var admin = new Administrador { Id = "ADM-1", Nombre = "Admin" };
        var entrenador = new EntrenadorPersonal { Id = "ENT-1", Nombre = "Marcos" };

        var (_, _, p1) = ctrl.CrearCobroMensualidad(miembro1.Id, "2026-12", 38000m, DateTime.Today.AddDays(-1));
        var (_, _, p2) = ctrl.CrearCobroMensualidad(miembro2.Id, "2026-12", 28000m, DateTime.Today.AddDays(3));

        // No administradores ni mensajes vacios son permitidos
        Assert.False(ctrl.EnviarNotificacionCobroPersonalizada(entrenador, new List<string> { p1!.Id }, "Titulo", "Mensaje").Exito);
        Assert.False(ctrl.EnviarNotificacionCobroPersonalizada(miembro1, new List<string> { p1.Id }, "Titulo", "Mensaje").Exito);
        Assert.False(ctrl.EnviarNotificacionCobroPersonalizada(admin, new List<string> { p1.Id }, "   ", "Mensaje").Exito);
        Assert.False(ctrl.EnviarNotificacionCobroPersonalizada(admin, new List<string> { p1.Id }, "Titulo", "").Exito);

        var env = ctrl.EnviarNotificacionCobroPersonalizada(
            admin,
            new List<string> { p1.Id, p2!.Id },
            "Recordatorio de mensualidad Fit.CR",
            "Puedes cancelar por SINPE Movil o en recepcion antes de las 6:00 pm.");

        Assert.True(env.Exito);
        Assert.Equal(2, env.Enviadas);
        Assert.Contains(miembro1.Notificaciones, n =>
            n.Titulo == "Recordatorio de mensualidad Fit.CR" &&
            n.Mensaje.Contains($"Hola Carlos Mora, te recordamos que tu mensualidad del periodo 2026-12 por {p1.Monto:N0} CRC") &&
            n.Mensaje.Contains($"fecha limite: {p1.FechaVencimiento}") &&
            n.Mensaje.Contains("Puedes cancelar por SINPE Movil o en recepcion antes de las 6:00 pm."));
        Assert.Contains(miembro2.Notificaciones, n =>
            n.Mensaje.Contains($"Hola Maria Castro, te recordamos que tu mensualidad del periodo 2026-12 por {p2.Monto:N0} CRC") &&
            n.Mensaje.Contains("Puedes cancelar por SINPE Movil o en recepcion antes de las 6:00 pm."));
    }
}
