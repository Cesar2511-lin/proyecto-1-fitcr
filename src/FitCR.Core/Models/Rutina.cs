using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Modela una sesion o rutina estructurada de entrenamiento asignada segun el objetivo del miembro.
/// </summary>
public class Rutina
{
    /// <summary>Identificador unico de la rutina.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();
    /// <summary>Nombre descriptivo de la rutina.</summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>Dia de la semana en que corresponde realizar la rutina.</summary>
    public string DiaSemana { get; set; } = "Lunes";
    /// <summary>Hora de inicio sugerida o programada (HH:mm).</summary>
    public string HoraInicio { get; set; } = "07:00";
    /// <summary>Hora de finalizacion sugerida o programada (HH:mm).</summary>
    public string HoraFin { get; set; } = "08:00";
    /// <summary>Objetivo fisico al que responde la rutina.</summary>
    public string Objetivo { get; set; } = "Adaptacion";
    /// <summary>Duracion estimada en minutos.</summary>
    public int DuracionMinutos { get; set; } = 60;
    /// <summary>Fecha de asignacion inicial (yyyy-MM-dd).</summary>
    public string FechaAsignacion { get; set; } = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    /// <summary>Fecha prevista de renovacion o vencimiento (yyyy-MM-dd).</summary>
    public string FechaVencimiento { get; set; } = DateTime.Today.AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    /// <summary>Identificador de quien creo la rutina.</summary>
    public string CreadaPorId { get; set; } = string.Empty;
    /// <summary>Nombre visible de quien creo la rutina.</summary>
    public string CreadaPorNombre { get; set; } = string.Empty;
    /// <summary>Identificador de quien realizo la ultima modificacion.</summary>
    public string UltimaModificacionPorId { get; set; } = string.Empty;
    /// <summary>Nombre de quien realizo la ultima modificacion.</summary>
    public string UltimaModificacionPorNombre { get; set; } = string.Empty;
    /// <summary>Resumen del ultimo seguimiento tecnico registrado.</summary>
    public string UltimoSeguimiento { get; set; } = string.Empty;
    /// <summary>Lista de ejercicios incluidos en la rutina.</summary>
    public List<Ejercicio> Ejercicios { get; set; } = new();

    /// <summary>Suma del volumen total planificado entre todos sus ejercicios.</summary>
    public double VolumenTotalKg => Ejercicios.Sum(e => e.VolumenLevantadoKg);
    /// <summary>Suma de calorias estimadas entre todos sus ejercicios.</summary>
    public int CaloriasTotales => Ejercicios.Sum(e => e.CaloriasEstimadas);

    /// <summary>Fecha de vencimiento parseada.</summary>
    public DateTime FechaVencimientoParsed => DateTime.TryParse(
        FechaVencimiento,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var dt)
        ? dt
        : DateTime.Today.AddDays(30);

    /// <summary>
    /// Determina si la rutina vencera dentro de la ventana de dias indicada.
    /// </summary>
    public bool EstaProximaAVencer(int diasAnticipacion = 5)
    {
        var diasRestantes = (FechaVencimientoParsed.Date - DateTime.Today).Days;
        return diasRestantes <= diasAnticipacion;
    }

    /// <inheritdoc />
    public override string ToString() => $"{Nombre} ({DiaSemana} - {Objetivo} - {Ejercicios.Count} ejercicios)";
}
