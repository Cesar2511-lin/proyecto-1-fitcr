namespace FitCR.Models;

/// <summary>
/// Metricas individuales calculadas para el panel principal de un usuario.
/// </summary>
public class MetricasDashboard
{
    /// <summary>Porcentaje de cumplimiento de visitas frente a la meta del periodo.</summary>
    public double AdherenciaSemanalPct { get; set; }
    /// <summary>Total de kilogramos levantados registrados en asistencias.</summary>
    public double VolumenTotalLevantadoKg { get; set; }
    /// <summary>Volumen total planificado en las rutinas activas del miembro.</summary>
    public double VolumenProgramadoKg { get; set; }
    /// <summary>Calorias totales acumuladas durante el rango evaluado.</summary>
    public int CaloriasTotalesQuemadas { get; set; }
    /// <summary>Indice de Masa Corporal actual.</summary>
    public double ImcActual { get; set; }
    /// <summary>Categoria de IMC segun referencia de la OMS.</summary>
    public string ClasificacionImc { get; set; } = string.Empty;
    /// <summary>Cantidad de rutinas asignadas al usuario.</summary>
    public int TotalRutinas { get; set; }
    /// <summary>Dias transcurridos desde la ultima asistencia.</summary>
    public int DiasInactividad { get; set; }
    /// <summary>Cantidad total de insignias registradas.</summary>
    public int TotalInsignias { get; set; }
    /// <summary>Objetivo fisico configurado por el miembro o su entrenador.</summary>
    public string ObjetivoFitness { get; set; } = "Adaptacion";
    /// <summary>Peso meta en kilogramos.</summary>
    public double PesoObjetivoKg { get; set; }
}
