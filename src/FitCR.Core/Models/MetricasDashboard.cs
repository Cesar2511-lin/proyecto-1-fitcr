namespace FitCR.Models;

/// <summary>
/// Metricas individuales calculadas para el panel principal de un usuario.
/// </summary>
public class MetricasDashboard
{
    public double AdherenciaSemanalPct { get; set; }
    public double VolumenTotalLevantadoKg { get; set; }
    public double VolumenProgramadoKg { get; set; }
    public int CaloriasTotalesQuemadas { get; set; }
    public double ImcActual { get; set; }
    public string ClasificacionImc { get; set; } = string.Empty;
    public int TotalRutinas { get; set; }
    public int DiasInactividad { get; set; }
    public int TotalInsignias { get; set; }
    public string ObjetivoFitness { get; set; } = "Adaptacion";
    public double PesoObjetivoKg { get; set; }
}
