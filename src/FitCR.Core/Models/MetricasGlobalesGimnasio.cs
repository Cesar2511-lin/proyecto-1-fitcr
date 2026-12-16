namespace FitCR.Models;

/// <summary>
/// Metricas ejecutivas consolidadas para el panel del administrador del gimnasio.
/// </summary>
public class MetricasGlobalesGimnasio
{
    /// <summary>Total de miembros registrados.</summary>
    public int TotalMiembros { get; set; }
    /// <summary>Cantidad de miembros en estado Activo.</summary>
    public int MiembrosActivos { get; set; }
    /// <summary>Cantidad de miembros en estado Inactivo.</summary>
    public int MiembrosInactivos { get; set; }
    /// <summary>Cantidad de miembros en estado Bloqueado.</summary>
    public int MiembrosBloqueados { get; set; }
    /// <summary>Total de entrenadores registrados.</summary>
    public int TotalEntrenadores { get; set; }
    /// <summary>Cantidad de entrenadores personales.</summary>
    public int EntrenadoresPersonales { get; set; }
    /// <summary>Cantidad de entrenadores de gimnasio.</summary>
    public int EntrenadoresGimnasio { get; set; }
    /// <summary>Total de clases grupales programadas.</summary>
    public int ClasesProgramadas { get; set; }
    /// <summary>Suma de cupos maximos de todas las clases.</summary>
    public int CuposTotales { get; set; }
    /// <summary>Total de reservas activas en clases grupales.</summary>
    public int CuposOcupados { get; set; }
    /// <summary>Porcentaje global de ocupacion de cupos en clases.</summary>
    public double OcupacionAforoPct { get; set; }
    /// <summary>Miembros con mas de 7 dias sin registrar asistencia.</summary>
    public int MiembrosEnRiesgoDesercion { get; set; }
    /// <summary>Total de insignias acumuladas entre todos los miembros.</summary>
    public int TotalInsigniasOtorgadas { get; set; }
    /// <summary>Total de insignias de alerta por inactividad activas.</summary>
    public int InsigniasInactividad { get; set; }
}
