using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Registro historico de visitas y entrenamientos ejecutados por el usuario en el gimnasio.
/// </summary>
public class Asistencia
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Fecha { get; set; } = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public string HoraIngreso { get; set; } = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
    public string OrigenRegistro { get; set; } = "Sistema";
    public string RutinaNombre { get; set; } = string.Empty;
    public string DetalleActividades { get; set; } = string.Empty;
    public int MinutosEntrenamiento { get; set; } = 60;
    public int CaloriasQuemadas { get; set; } = 400;
    public double VolumenLevantadoKg { get; set; }

    public DateTime FechaParsed => DateTime.TryParse(
        Fecha,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var dt)
        ? dt
        : DateTime.MinValue;

    public override string ToString() => $"{Fecha} {HoraIngreso}: {MinutosEntrenamiento} mins ({CaloriasQuemadas} kcal | {VolumenLevantadoKg:N0} kg)";
}
