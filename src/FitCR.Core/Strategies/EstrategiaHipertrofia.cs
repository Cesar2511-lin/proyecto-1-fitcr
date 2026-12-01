namespace FitCR.Strategies;

/// <summary>
/// Estrategia orientada a ganancia de masa muscular (volumen moderado-alto).
/// </summary>
public class EstrategiaHipertrofia : EstrategiaRutinaBase
{
    public override string NombreObjetivo => "Hipertrofia";
    protected override int SeriesBase => 4;
    protected override int RepeticionesBase => 10;
    protected override int DescansoSegundos => 75;
    protected override int DuracionMinutos => 65;
    protected override double FactorCargaSobrePeso => 0.45;

    protected override (string Nombre, double Multiplicador, int Calorias)[] EjerciciosPlantilla =>
    [
        ("Press de banca inclinado con barra", 1.0, 85),
        ("Remo con barra T", 0.9, 80),
        ("Sentadilla bulgara con mancuernas", 0.7, 90),
        ("Press militar con mancuernas", 0.55, 70)
    ];
}
