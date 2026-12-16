using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Control de pago de mensualidad de un miembro en el gimnasio Fit.CR.
/// </summary>
public class PagoMensualidad
{
    /// <summary>Identificador unico del cobro mensual.</summary>
    public string Id { get; set; } = $"PAG-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}";
    /// <summary>Identificador del miembro titular del cobro.</summary>
    public string UsuarioId { get; set; } = string.Empty;
    /// <summary>Periodo facturado en formato yyyy-MM.</summary>
    public string PeriodoMes { get; set; } = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
    /// <summary>Monto total de la mensualidad en colones.</summary>
    public decimal Monto { get; set; } = 28000m;
    /// <summary>Fecha limite de pago en formato yyyy-MM-dd.</summary>
    public string FechaVencimiento { get; set; } = DateTime.Today.AddDays(5).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    /// <summary>Fecha en que se registro el pago, o null si sigue pendiente.</summary>
    public string? FechaPago { get; set; }
    /// <summary>Estado actual del cobro (Pendiente, Pagado o Vencido).</summary>
    public string Estado { get; set; } = "Pendiente";
    /// <summary>Metodo de pago utilizado o pendiente.</summary>
    public string MetodoPago { get; set; } = "Sinpe Movil";
    /// <summary>Numero de recibo, autorizacion de pasarela o comprobante.</summary>
    public string ReferenciaTransaccion { get; set; } = string.Empty;
    /// <summary>Identificador de la factura emitida al cancelar el cobro.</summary>
    public string? FacturaId { get; set; }

    /// <summary>Fecha de vencimiento parseada para calculo de mora y alertas.</summary>
    public DateTime FechaVencimientoParsed => DateTime.TryParse(
        FechaVencimiento,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var dt)
        ? dt
        : DateTime.Today;

    /// <summary>Cantidad de dias restantes hasta el vencimiento (negativo si esta vencido).</summary>
    public int DiasParaVencimiento => (FechaVencimientoParsed.Date - DateTime.Today).Days;

    /// <summary>Determina si la mensualidad esta pendiente o vencida dentro de la ventana de alerta.</summary>
    public bool RequiereAvisoCobro(int diasAnticipacion = 5)
    {
        return !string.Equals(Estado, "Pagado", StringComparison.OrdinalIgnoreCase) &&
               DiasParaVencimiento <= diasAnticipacion;
    }
}
