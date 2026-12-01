namespace FitCR.Models;

/// <summary>
/// Metricas ejecutivas consolidadas para el panel del administrador del gimnasio.
/// </summary>
public class MetricasGlobalesGimnasio
{
    public int TotalMiembros { get; set; }
    public int MiembrosActivos { get; set; }
    public int MiembrosInactivos { get; set; }
    public int MiembrosBloqueados { get; set; }
    public int TotalEntrenadores { get; set; }
    public int EntrenadoresPersonales { get; set; }
    public int EntrenadoresGimnasio { get; set; }
    public int ClasesProgramadas { get; set; }
    public int CuposTotales { get; set; }
    public int CuposOcupados { get; set; }
    public double OcupacionAforoPct { get; set; }
    public int MiembrosEnRiesgoDesercion { get; set; }
    public int TotalInsigniasOtorgadas { get; set; }
    public int InsigniasInactividad { get; set; }
}
