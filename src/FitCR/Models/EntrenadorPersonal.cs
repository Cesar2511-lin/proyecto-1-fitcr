namespace FitCR.Models;

/// <summary>
/// Entrenador personal enfocado en atencion individual 1 a 1, metas personalizadas y variacion de rutinas por objetivo.
/// </summary>
public class EntrenadorPersonal : Entrenador
{
    public decimal TarifaHora { get; set; } = 15000;
    public List<string> ClientesAsignadosIds { get; set; } = new();

    public EntrenadorPersonal()
    {
        Rol = "EntrenadorPersonal";
    }

    public override string ObtenerDescripcionRol() =>
        "Entrenador Personal (Atencion 1 a 1, metas individuales y rutinas por objetivo)";

    public override bool PuedeProgramarClasesGrupales() => false;

    public override bool PuedePersonalizarMetasCliente() => true;

    public override string ObtenerResumenOperativo() =>
        $"Tarifa: {TarifaHora:N0} CRC/h | Clientes: {ClientesAsignadosIds.Count}";
}
