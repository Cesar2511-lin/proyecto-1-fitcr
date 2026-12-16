using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Miembro estandar del gimnasio con seguimiento fisico, metas personalizadas, rutinas, mediciones, insignias y asistencia.
/// </summary>
public class UsuarioBasico : Persona
{
    /// <summary>Peso corporal actual en kilogramos.</summary>
    public double PesoKg { get; set; }
    /// <summary>Estatura actual en metros.</summary>
    public double AlturaM { get; set; }
    /// <summary>Indice de Masa Corporal calculado.</summary>
    public double IMC { get; set; }
    /// <summary>Identificador del entrenador personal asignado, si tiene uno.</summary>
    public string? EntrenadorAsignadoId { get; set; }

    /// <summary>Objetivo fisico vigente del miembro.</summary>
    public string ObjetivoFitness { get; set; } = "Adaptacion";
    /// <summary>Peso meta en kilogramos.</summary>
    public double PesoObjetivoKg { get; set; } = 70.0;
    /// <summary>Porcentaje de grasa corporal actual.</summary>
    public double PorcentajeGrasaActual { get; set; } = 22.0;
    /// <summary>Meta de porcentaje de grasa corporal.</summary>
    public double GrasaObjetivoPct { get; set; } = 18.0;
    /// <summary>Porcentaje de masa muscular actual.</summary>
    public double PorcentajeMusculoActual { get; set; } = 34.0;
    /// <summary>Meta de porcentaje de masa muscular.</summary>
    public double MusculoObjetivoPct { get; set; } = 38.0;
    /// <summary>Meta semanal de dias de entrenamiento.</summary>
    public int FrecuenciaSemanalObjetivo { get; set; } = 4;
    /// <summary>Comentarios, lesiones o enfoque muscular indicado por el cliente.</summary>
    public string NotaObjetivoCliente { get; set; } = string.Empty;
    /// <summary>Rango horario preferido para entrenar.</summary>
    public string HorarioPreferidoEntreno { get; set; } = "07:00 - 08:00";
    /// <summary>Indica si existe una solicitud de rutina personalizada abierta.</summary>
    public bool SolicitudRutinaPendiente { get; set; }
    /// <summary>Identificador del entrenador especifico al que se envio la solicitud, o null si fue global.</summary>
    public string? EntrenadorSolicitudId { get; set; }

    /// <summary>Rutinas asignadas al miembro.</summary>
    public List<Rutina> Rutinas { get; set; } = new();
    /// <summary>Historial completo de asistencias registradas.</summary>
    public List<Asistencia> HistorialAsistencias { get; set; } = new();
    /// <summary>Historial de evaluaciones antropometricas.</summary>
    public List<Medicion> HistorialMediciones { get; set; } = new();
    /// <summary>Insignias de logro y alertas de inactividad del miembro.</summary>
    public List<Insignia> Insignias { get; set; } = new();
    /// <summary>Bandeja de notificaciones personales del miembro.</summary>
    public List<Notificacion> Notificaciones { get; set; } = new();

    /// <summary>Inicializa un miembro regular con rol UsuarioBasico.</summary>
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
