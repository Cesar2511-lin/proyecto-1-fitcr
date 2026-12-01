namespace FitCR.Strategies;

/// <summary>
/// Fabrica que selecciona la estrategia de rutina adecuada segun el objetivo del miembro.
/// </summary>
public static class FabricaEstrategiasRutina
{
    private static readonly Dictionary<string, IEstrategiaRutina> Estrategias = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Hipertrofia"] = new EstrategiaHipertrofia(),
        ["PerdidaGrasa"] = new EstrategiaPerdidaGrasa(),
        ["Fuerza"] = new EstrategiaFuerza(),
        ["Resistencia"] = new EstrategiaResistencia(),
        ["Adaptacion"] = new EstrategiaAdaptacion()
    };

    public static IReadOnlyCollection<string> ObtenerObjetivosDisponibles() => Estrategias.Keys.ToList();

    public static IEstrategiaRutina ObtenerEstrategia(string? objetivo)
    {
        if (!string.IsNullOrWhiteSpace(objetivo) && Estrategias.TryGetValue(objetivo.Trim(), out var estrategia))
        {
            return estrategia;
        }

        return Estrategias["Adaptacion"];
    }
}
