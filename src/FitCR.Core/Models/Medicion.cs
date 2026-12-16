using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Registro historico de medicion antropometrica y composicion corporal de un miembro.
/// </summary>
public class Medicion
{
    /// <summary>Identificador unico de la medicion.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();
    /// <summary>Fecha de toma de la medicion en formato yyyy-MM-dd.</summary>
    public string Fecha { get; set; } = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    /// <summary>Peso corporal en kilogramos.</summary>
    public double PesoKg { get; set; }
    /// <summary>Estatura en metros.</summary>
    public double AlturaM { get; set; }
    /// <summary>Porcentaje estimado de grasa corporal.</summary>
    public double PorcentajeGrasa { get; set; }
    /// <summary>Porcentaje estimado de masa muscular.</summary>
    public double PorcentajeMusculo { get; set; }
    /// <summary>Indice de Masa Corporal calculado en la evaluacion.</summary>
    public double IMC { get; set; }
    /// <summary>Notas tecnicas de la evaluacion fisica.</summary>
    public string Observaciones { get; set; } = string.Empty;

    /// <summary>Fecha parseada de la medicion.</summary>
    public DateTime FechaParsed => DateTime.TryParse(
        Fecha,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var dt)
        ? dt
        : DateTime.MinValue;

    /// <inheritdoc />
    public override string ToString() =>
        $"{Fecha}: Peso {PesoKg:F1} kg | IMC {IMC:F1} | Grasa {PorcentajeGrasa:F1}% | Musculo {PorcentajeMusculo:F1}%";
}
