namespace FitCR.Models;

/// <summary>
/// Representa una fila de reporte para Top 10 visitantes o ausentes en un rango de fechas.
/// </summary>
public class TopUsuarioReporte
{
    public string UsuarioId { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public int CantidadVisitas { get; set; }
    public int DiasInactivo { get; set; }
    public int CaloriasPeriodo { get; set; }
}
