using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Modela una sesion o rutina estructurada de entrenamiento asignada segun el objetivo del miembro.
/// </summary>
public class Rutina
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nombre { get; set; } = string.Empty;
    public string DiaSemana { get; set; } = "Lunes";
    public string HoraInicio { get; set; } = "07:00";
    public string HoraFin { get; set; } = "08:00";
    public string Objetivo { get; set; } = "Adaptacion";
    public int DuracionMinutos { get; set; } = 60;
    public string FechaAsignacion { get; set; } = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public string FechaVencimiento { get; set; } = DateTime.Today.AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public string CreadaPorId { get; set; } = string.Empty;
    public string CreadaPorNombre { get; set; } = string.Empty;
    public string UltimaModificacionPorId { get; set; } = string.Empty;
    public string UltimaModificacionPorNombre { get; set; } = string.Empty;
    public string UltimoSeguimiento { get; set; } = string.Empty;
    public List<Ejercicio> Ejercicios { get; set; } = new();

    public double VolumenTotalKg => Ejercicios.Sum(e => e.VolumenLevantadoKg);
    public int CaloriasTotales => Ejercicios.Sum(e => e.CaloriasEstimadas);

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

    public override string ToString() => $"{Nombre} ({DiaSemana} - {Objetivo} - {Ejercicios.Count} ejercicios)";
}
