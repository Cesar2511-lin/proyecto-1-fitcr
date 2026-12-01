namespace FitCR.Strategies;

/// <summary>
/// Estrategia enfocada en gasto calorico y definicion corporal (altas repeticiones, poco descanso).
/// </summary>
public class EstrategiaPerdidaGrasa : EstrategiaRutinaBase
{
    public override string NombreObjetivo => "PerdidaGrasa";
    protected override int SeriesBase => 4;
    protected override int RepeticionesBase => 15;
    protected override int DescansoSegundos => 40;
    protected override int DuracionMinutos => 55;
    protected override double FactorCargaSobrePeso => 0.28;

    protected override (string Nombre, double Multiplicador, int Calorias)[] EjerciciosPlantilla =>
    [
        ("Circuito kettlebell swing", 0.85, 130),
        ("Thrusters con mancuernas", 0.75, 125),
        ("Zancadas dinamicas", 0.7, 110),
        ("Remo en maquina de alta cadencia", 0.9, 105)
    ];
}
