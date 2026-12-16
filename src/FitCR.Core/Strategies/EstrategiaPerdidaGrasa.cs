namespace FitCR.Strategies;

/// <summary>
/// Estrategia enfocada en gasto calorico y definicion corporal (altas repeticiones, poco descanso).
/// </summary>
public class EstrategiaPerdidaGrasa : EstrategiaRutinaBase
{
    /// <inheritdoc />
    public override string NombreObjetivo => "PerdidaGrasa";
    /// <inheritdoc />
    protected override int SeriesBase => 4;
    /// <inheritdoc />
    protected override int RepeticionesBase => 15;
    /// <inheritdoc />
    protected override int DescansoSegundos => 40;
    /// <inheritdoc />
    protected override int DuracionMinutos => 55;
    /// <inheritdoc />
    protected override double FactorCargaSobrePeso => 0.28;

    /// <inheritdoc />
    protected override (string Nombre, double Multiplicador, int Calorias)[] EjerciciosPlantilla =>
    [
        ("Circuito kettlebell swing", 0.85, 130),
        ("Thrusters con mancuernas", 0.75, 125),
        ("Zancadas dinamicas", 0.7, 110),
        ("Remo en maquina de alta cadencia", 0.9, 105)
    ];
}
