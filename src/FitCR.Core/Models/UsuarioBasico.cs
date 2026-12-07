using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Miembro estandar del gimnasio con seguimiento fisico, metas personalizadas, rutinas, mediciones, insignias y asistencia.
/// </summary>
public class UsuarioBasico : Persona
{
    public double PesoKg { get; set; }
    public double AlturaM { get; set; }
    public double IMC { get; set; }
    public string? EntrenadorAsignadoId { get; set; }

    // Metricas actuales y metas adaptables por entrenador segun resultados deseados
    public string ObjetivoFitness { get; set; } = "Adaptacion";
    public double PesoObjetivoKg { get; set; } = 70.0;
    public double PorcentajeGrasaActual { get; set; } = 22.0;
    public double GrasaObjetivoPct { get; set; } = 18.0;
    public double PorcentajeMusculoActual { get; set; } = 34.0;
    public double MusculoObjetivoPct { get; set; } = 38.0;
    public int FrecuenciaSemanalObjetivo { get; set; } = 4;
    public string NotaObjetivoCliente { get; set; } = string.Empty;
    public string HorarioPreferidoEntreno { get; set; } = "07:00 - 08:00";
    public bool SolicitudRutinaPendiente { get; set; }
    public string? EntrenadorSolicitudId { get; set; }

    public List<Rutina> Rutinas { get; set; } = new();
    public List<Asistencia> HistorialAsistencias { get; set; } = new();
    public List<Medicion> HistorialMediciones { get; set; } = new();
    public List<Insignia> Insignias { get; set; } = new();
    public List<Notificacion> Notificaciones { get; set; } = new();

    public UsuarioBasico()
    {
        Rol = "UsuarioBasico";
    }

    /// <summary>
    /// Recalcula el Indice de Masa Corporal (IMC) a partir del peso y la altura.
    /// </summary>
    public void ActualizarIMC()
    {
        if (AlturaM > 0)
        {
            IMC = Math.Round(PesoKg / (AlturaM * AlturaM), 2);
        }
    }

    /// <summary>
    /// Calcula los dias transcurridos desde el ultimo entrenamiento registrado o desde su fecha de registro si es nuevo.
    /// </summary>
    public int DiasDesdeUltimoEntrenamiento()
    {
        if (HistorialAsistencias.Count == 0)
        {
            return Math.Max(0, (DateTime.Today - FechaRegistroParsed.Date).Days);
        }

        var ultimaFecha = HistorialAsistencias
            .Select(a => a.FechaParsed)
            .Max();
        return Math.Max(0, (DateTime.Today - ultimaFecha.Date).Days);
    }

    /// <summary>
    /// Calcula las asistencias registradas dentro de la semana calendario actual (lunes a domingo).
    /// </summary>
    public int VisitasSemanaActual()
    {
        var hoy = DateTime.Today;
        var diferenciaLunes = ((int)hoy.DayOfWeek + 6) % 7;
        var inicioSemana = hoy.AddDays(-diferenciaLunes);
        return HistorialAsistencias.Count(a => a.FechaParsed.Date >= inicioSemana && a.FechaParsed.Date <= hoy);
    }

    /// <summary>
    /// Calcula el volumen real levantado exclusivamente a partir de sesiones completadas.
    /// Un usuario nuevo sin asistencias retorna 0 kg.
    /// </summary>
    public double CalcularVolumenRealLevantadoKg()
    {
        if (HistorialAsistencias.Count == 0)
        {
            return 0;
        }

        return HistorialAsistencias.Sum(a => a.VolumenLevantadoKg);
    }
}
