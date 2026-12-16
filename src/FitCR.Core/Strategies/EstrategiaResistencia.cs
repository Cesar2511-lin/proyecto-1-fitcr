namespace FitCR.Strategies;

/// <summary>
/// Estrategia enfocada en resistencia muscular y capacidad aerobica.
/// </summary>
public class EstrategiaResistencia : EstrategiaRutinaBase
{
    /// <inheritdoc />
    public override string NombreObjetivo => "Resistencia";
    /// <inheritdoc />
    protected override int SeriesBase => 3;
    /// <inheritdoc />
    protected override int RepeticionesBase => 20;
    /// <inheritdoc />
    protected override int DescansoSegundos => 35;
    /// <inheritdoc />
    protected override int DuracionMinutos => 60;
    /// <inheritdoc />
    protected override double FactorCargaSobrePeso => 0.22;

    /// <inheritdoc />
    protected override (string Nombre, double Multiplicador, int Calorias)[] EjerciciosPlantilla =>
    [
        ("Remo ergonomico continuo", 0.8, 120),
        ("Sentadilla goblet de alto volumen", 0.9, 100),
        ("Flexiones y core en circuito", 0.5, 95)
    ];
}
