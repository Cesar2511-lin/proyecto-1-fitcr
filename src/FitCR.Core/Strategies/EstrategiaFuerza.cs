namespace FitCR.Strategies;

/// <summary>
/// Estrategia orientada a fuerza maxima (cargas altas, bajas repeticiones y descansos largos).
/// </summary>
public class EstrategiaFuerza : EstrategiaRutinaBase
{
    public override string NombreObjetivo => "Fuerza";
    protected override int SeriesBase => 5;
    protected override int RepeticionesBase => 5;
    protected override int DescansoSegundos => 150;
    protected override int DuracionMinutos => 70;
    protected override double FactorCargaSobrePeso => 0.75;

    protected override (string Nombre, double Multiplicador, int Calorias)[] EjerciciosPlantilla =>
    [
        ("Sentadilla trasera pesada", 1.15, 95),
        ("Peso muerto convencional", 1.25, 110),
        ("Press de banca plano", 0.9, 80)
    ];
}
