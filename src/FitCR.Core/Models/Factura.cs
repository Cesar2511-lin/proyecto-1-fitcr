using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Comprobante electronico emitido por el cobro de una mensualidad conforme a Hacienda Costa Rica (v4.4).
/// </summary>
public class Factura
{
    /// <summary>Identificador interno de la factura.</summary>
    public string Id { get; set; } = $"FAC-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}";
    /// <summary>Numero consecutivo oficial del comprobante.</summary>
    public string NumeroFactura { get; set; } = string.Empty;
    /// <summary>Clave numerica de 50 digitos para comprobante electronico.</summary>
    public string ClaveNumericaHacienda { get; set; } = string.Empty;
    /// <summary>Razon social del emisor de la factura.</summary>
    public string EmisorNombre { get; set; } = "Fit.CR Centro de Entrenamiento S.A.";
    /// <summary>Cedula juridica del emisor.</summary>
    public string EmisorCedulaJuridica { get; set; } = "3-101-845210";
    /// <summary>Codigo y descripcion de actividad economica CIIU 4.</summary>
    public string ActividadEconomicaEmisor { get; set; } = "931101 - Gestion de instalaciones deportivas y gimnasios";
    /// <summary>Identificacion del proveedor de sistemas.</summary>
    public string ProveedorSistemasCedula { get; set; } = "3-101-845210 (FitCR Software v2.0)";
    /// <summary>Codigo CABYS del servicio facturado.</summary>
    public string CodigoCabys { get; set; } = "9652000000100";
    /// <summary>Condicion de venta segun catalogo de Hacienda.</summary>
    public string CondicionVenta { get; set; } = "01 - Contado";
    /// <summary>Codigo de medio de pago conforme al Anexo Tecnico v4.4.</summary>
    public string CodigoMedioPagoHacienda { get; set; } = "06 - SINPE Movil";
    /// <summary>Codigo de moneda de la transaccion.</summary>
    public string Moneda { get; set; } = "CRC";
    /// <summary>Identificador del cobro de mensualidad asociado.</summary>
    public string PagoId { get; set; } = string.Empty;
    /// <summary>Identificador del miembro receptor.</summary>
    public string UsuarioId { get; set; } = string.Empty;
    /// <summary>Nombre completo del cliente receptor.</summary>
    public string NombreCliente { get; set; } = string.Empty;
    /// <summary>Cedula del cliente receptor.</summary>
    public string CedulaCliente { get; set; } = string.Empty;
    /// <summary>Detalle descriptivo del servicio facturado.</summary>
    public string Concepto { get; set; } = "Mensualidad Gimnasio Fit.CR";
    /// <summary>Metodo de pago utilizado.</summary>
    public string MetodoPago { get; set; } = "Sinpe Movil";
    /// <summary>Numero de comprobante o autorizacion de transaccion.</summary>
    public string ReferenciaTransaccion { get; set; } = string.Empty;
    /// <summary>Monto neto antes de impuestos.</summary>
    public decimal Subtotal { get; set; }
    /// <summary>Monto correspondiente al IVA (13%).</summary>
    public decimal ImpuestoIva { get; set; }
    /// <summary>Monto total cancelado del comprobante.</summary>
    public decimal Total { get; set; }
    /// <summary>Fecha y hora de emision de la factura.</summary>
    public string FechaEmision { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
}
