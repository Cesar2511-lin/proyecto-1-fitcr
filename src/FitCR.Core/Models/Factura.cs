using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Comprobante o factura generada por el cobro de una mensualidad.
/// </summary>
public class Factura
{
    public string Id { get; set; } = $"FAC-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}";
    public string NumeroFactura { get; set; } = string.Empty;
    public string PagoId { get; set; } = string.Empty;
    public string UsuarioId { get; set; } = string.Empty;
    public string NombreCliente { get; set; } = string.Empty;
    public string CedulaCliente { get; set; } = string.Empty;
    public string Concepto { get; set; } = "Mensualidad Gimnasio Fit.CR";
    public string MetodoPago { get; set; } = "Sinpe Movil";
    public string ReferenciaTransaccion { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal ImpuestoIva { get; set; }
    public decimal Total { get; set; }
    public string FechaEmision { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
}
