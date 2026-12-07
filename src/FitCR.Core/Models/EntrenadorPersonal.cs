namespace FitCR.Models;

/// <summary>
/// Entrenador personal enfocado en atencion 1 a 1, metas personalizadas y opcionalmente clases grupales.
/// </summary>
public class EntrenadorPersonal : Entrenador
{
    public decimal TarifaHora { get; set; } = 15000;
    public bool ImparteClasesGrupales { get; set; } = true;
    public List<string> ClientesAsignadosIds { get; set; } = new();

    /// <summary>Inicializa una instancia de EntrenadorPersonal.</summary>
    public EntrenadorPersonal()
    {
        Rol = "EntrenadorPersonal";
    }

    /// <inheritdoc/>
    public override string ObtenerDescripcionRol() =>
        ImparteClasesGrupales
            ? "Entrenador Personal y Grupal (Atencion 1 a 1, rutinas por objetivo y clases grupales)"
            : "Entrenador Personal (Atencion 1 a 1, metas individuales y rutinas por objetivo)";

    /// <inheritdoc/>
    public override bool PuedeProgramarClasesGrupales() => ImparteClasesGrupales;

    /// <inheritdoc/>
    public override bool PuedePersonalizarMetasCliente() => true;

    /// <inheritdoc/>
    public override string ObtenerResumenOperativo() =>
        $"Tarifa: {TarifaHora:N0} CRC/h | Clientes: {ClientesAsignadosIds.Count}" +
        (ImparteClasesGrupales ? " | Grupal habilitado" : string.Empty);
}
