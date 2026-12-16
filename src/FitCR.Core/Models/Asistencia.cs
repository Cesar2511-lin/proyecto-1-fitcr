using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Registro historico de visitas y entrenamientos ejecutados por el usuario en el gimnasio.
/// </summary>
public class Asistencia
{
    /// <summary>Identificador unico del registro de asistencia.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();
    /// <summary>Fecha de la visita en formato yyyy-MM-dd.</summary>
    public string Fecha { get; set; } = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    /// <summary>Hora exacta de ingreso en formato HH:mm:ss.</summary>
    public string HoraIngreso { get; set; } = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
    /// <summary>Origen de la hora registrada (API publica o reloj local).</summary>
    public string OrigenRegistro { get; set; } = "Sistema";
    /// <summary>Nombre de la rutina ejecutada durante la visita.</summary>
    public string RutinaNombre { get; set; } = string.Empty;
    /// <summary>Detalle textual de ejercicios realizados en la sesion.</summary>
    public string DetalleActividades { get; set; } = string.Empty;
    /// <summary>Duracion total de la sesion en minutos.</summary>
    public int MinutosEntrenamiento { get; set; } = 60;
    /// <summary>Calorias estimadas consumidas en la sesion.</summary>
    public int CaloriasQuemadas { get; set; } = 400;
    /// <summary>Volumen total de carga levantado en kilogramos.</summary>
    public double VolumenLevantadoKg { get; set; }

    /// <summary>Fecha parseada de la asistencia para ordenamiento y filtros.</summary>
    public DateTime FechaParsed => DateTime.TryParse(
        Fecha,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var dt)
        ? dt
        : DateTime.MinValue;

    /// <inheritdoc />
    public override string ToString() => $"{Fecha} {HoraIngreso}: {MinutosEntrenamiento} mins ({CaloriasQuemadas} kcal | {VolumenLevantadoKg:N0} kg)";
}
