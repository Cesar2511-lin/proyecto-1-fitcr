using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Registro historico de medicion antropometrica y composicion corporal de un miembro.
/// </summary>
public class Medicion
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Fecha { get; set; } = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public double PesoKg { get; set; }
    public double AlturaM { get; set; }
    public double PorcentajeGrasa { get; set; }
    public double PorcentajeMusculo { get; set; }
    public double IMC { get; set; }
    public string Observaciones { get; set; } = string.Empty;

    public DateTime FechaParsed => DateTime.TryParse(
        Fecha,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var dt)
        ? dt
        : DateTime.MinValue;

    public override string ToString() =>
        $"{Fecha}: Peso {PesoKg:F1} kg | IMC {IMC:F1} | Grasa {PorcentajeGrasa:F1}% | Musculo {PorcentajeMusculo:F1}%";
}
