namespace FitCR.Models;

/// <summary>
/// Representa una fila de reporte para Top 10 visitantes o ausentes en un rango de fechas.
/// </summary>
public class TopUsuarioReporte
{
    /// <summary>Identificador del miembro evaluado.</summary>
    public string UsuarioId { get; set; } = string.Empty;
    /// <summary>Nombre completo del miembro.</summary>
    public string NombreCompleto { get; set; } = string.Empty;
    /// <summary>Cantidad de visitas acumuladas en el rango consultado.</summary>
    public int CantidadVisitas { get; set; }
    /// <summary>Dias de inactividad actuales del miembro.</summary>
    public int DiasInactivo { get; set; }
    /// <summary>Calorias totales quemadas durante el periodo.</summary>
    public int CaloriasPeriodo { get; set; }
}
