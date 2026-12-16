namespace FitCR.Models;

/// <summary>
/// Entrenador personal enfocado en atencion 1 a 1, metas personalizadas y opcionalmente clases grupales.
/// </summary>
public class EntrenadorPersonal : Entrenador
{
    /// <summary>Tarifa por hora de sesion particular en colones.</summary>
    public decimal TarifaHora { get; set; } = 15000;
    /// <summary>Indica si el entrenador personal tambien imparte clases grupales.</summary>
    public bool ImparteClasesGrupales { get; set; } = true;
    /// <summary>Lista de identificadores de miembros asignados.</summary>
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
