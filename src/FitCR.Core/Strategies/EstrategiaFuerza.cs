namespace FitCR.Strategies;

/// <summary>
/// Estrategia orientada a fuerza maxima (cargas altas, bajas repeticiones y descansos largos).
/// </summary>
public class EstrategiaFuerza : EstrategiaRutinaBase
{
    /// <inheritdoc />
    public override string NombreObjetivo => "Fuerza";
    /// <inheritdoc />
    protected override int SeriesBase => 5;
    /// <inheritdoc />
    protected override int RepeticionesBase => 5;
    /// <inheritdoc />
    protected override int DescansoSegundos => 150;
    /// <inheritdoc />
    protected override int DuracionMinutos => 70;
    /// <inheritdoc />
    protected override double FactorCargaSobrePeso => 0.75;

    /// <inheritdoc />
    protected override (string Nombre, double Multiplicador, int Calorias)[] EjerciciosPlantilla =>
    [
        ("Sentadilla trasera pesada", 1.15, 95),
        ("Peso muerto convencional", 1.25, 110),
        ("Press de banca plano", 0.9, 80)
    ];
}
