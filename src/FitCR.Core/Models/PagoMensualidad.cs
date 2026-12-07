using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Control de pago de mensualidad de un miembro en el gimnasio Fit.CR.
/// </summary>
public class PagoMensualidad
{
    public string Id { get; set; } = $"PAG-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}";
    public string UsuarioId { get; set; } = string.Empty;
    public string PeriodoMes { get; set; } = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
    public decimal Monto { get; set; } = 28000m;
    public string FechaVencimiento { get; set; } = DateTime.Today.AddDays(5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public string? FechaPago { get; set; }
    public string Estado { get; set; } = "Pendiente"; // Pendiente, Pagado, Vencido
    public string MetodoPago { get; set; } = "Sinpe Movil";
    public string ReferenciaTransaccion { get; set; } = string.Empty;
    public string? FacturaId { get; set; }

    public DateTime FechaVencimientoParsed => DateTime.TryParse(
        FechaVencimiento,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var dt)
        ? dt
        : DateTime.Today;

    public int DiasParaVencimiento => (FechaVencimientoParsed.Date - DateTime.Today).Days;

    /// <summary>Determina si la mensualidad esta pendiente o vencida dentro de la ventana de alerta.</summary>
    public bool RequiereAvisoCobro(int diasAnticipacion = 5)
    {
        return !string.Equals(Estado, "Pagado", StringComparison.OrdinalIgnoreCase) &&
               DiasParaVencimiento <= diasAnticipacion;
    }
}
