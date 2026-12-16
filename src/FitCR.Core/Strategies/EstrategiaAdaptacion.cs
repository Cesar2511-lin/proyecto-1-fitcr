namespace FitCR.Strategies;

/// <summary>
/// Estrategia inicial de acondicionamiento progresivo para miembros nuevos.
/// </summary>
public class EstrategiaAdaptacion : EstrategiaRutinaBase
{
    /// <inheritdoc />
    public override string NombreObjetivo => "Adaptacion";
    /// <inheritdoc />
    protected override int SeriesBase => 3;
    /// <inheritdoc />
    protected override int RepeticionesBase => 12;
    /// <inheritdoc />
    protected override int DescansoSegundos => 60;
    /// <inheritdoc />
    protected override int DuracionMinutos => 50;
    /// <inheritdoc />
    protected override double FactorCargaSobrePeso => 0.25;

    /// <inheritdoc />
    protected override (string Nombre, double Multiplicador, int Calorias)[] EjerciciosPlantilla =>
    [
        ("Prensa inclinada guiada", 1.2, 65),
        ("Jalon al pecho en polea", 0.85, 55),
        ("Press de pecho en maquina", 0.75, 55)
    ];
}
