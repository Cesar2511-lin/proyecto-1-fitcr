namespace FitCR.Models;

/// <summary>
/// Entrenador personal enfocado en atencion individual 1 a 1, metas personalizadas y variacion de rutinas por objetivo.
/// </summary>
public class EntrenadorPersonal : Entrenador
{
    public decimal TarifaHora { get; set; } = 15000;
    public List<string> ClientesAsignadosIds { get; set; } = new();

    /// <summary>Inicializa una instancia de EntrenadorPersonal.</summary>
    public EntrenadorPersonal()
    {
        Rol = "EntrenadorPersonal";
    }

    /// <inheritdoc/>
    public override string ObtenerDescripcionRol() =>
        "Entrenador Personal (Atencion 1 a 1, metas individuales y rutinas por objetivo)";

    /// <inheritdoc/>
    public override bool PuedeProgramarClasesGrupales() => false;

    /// <inheritdoc/>
    public override bool PuedePersonalizarMetasCliente() => true;

    /// <inheritdoc/>
    public override string ObtenerResumenOperativo() =>
        $"Tarifa: {TarifaHora:N0} CRC/h | Clientes: {ClientesAsignadosIds.Count}";
}
