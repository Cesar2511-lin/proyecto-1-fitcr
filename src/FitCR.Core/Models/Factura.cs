using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Comprobante electronico emitido por el cobro de una mensualidad conforme a Hacienda Costa Rica (v4.4).
/// </summary>
public class Factura
{
    public string Id { get; set; } = $"FAC-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}";
    public string NumeroFactura { get; set; } = string.Empty;
    public string ClaveNumericaHacienda { get; set; } = string.Empty;
    public string EmisorNombre { get; set; } = "Fit.CR Centro de Entrenamiento S.A.";
    public string EmisorCedulaJuridica { get; set; } = "3-101-845210";
    public string ActividadEconomicaEmisor { get; set; } = "931101 - Gestion de instalaciones deportivas y gimnasios";
    public string ProveedorSistemasCedula { get; set; } = "3-101-845210 (FitCR Software v2.0)";
    public string CodigoCabys { get; set; } = "9652000000100";
    public string CondicionVenta { get; set; } = "01 - Contado";
    public string CodigoMedioPagoHacienda { get; set; } = "06 - SINPE Movil";
    public string Moneda { get; set; } = "CRC";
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
