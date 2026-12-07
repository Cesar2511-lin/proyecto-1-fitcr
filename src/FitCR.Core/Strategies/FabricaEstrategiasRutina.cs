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

    /// <summary>
    /// Retorna la lista de objetivos fitness soportados para adaptar rutinas.
    /// </summary>
    public static IReadOnlyCollection<string> ObtenerObjetivosDisponibles() => Estrategias.Keys.ToList();

    /// <summary>
    /// Obtiene la estrategia concreta correspondiente al objetivo indicado (por defecto Adaptacion).
    /// </summary>
    public static IEstrategiaRutina ObtenerEstrategia(string? objetivo)
    {
        if (!string.IsNullOrWhiteSpace(objetivo) && Estrategias.TryGetValue(objetivo.Trim(), out var estrategia))
        {
            return estrategia;
        }

        return Estrategias["Adaptacion"];
    }
}
