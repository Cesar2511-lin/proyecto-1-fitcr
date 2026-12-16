using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Representa una insignia asignada al usuario (logro o alerta por inactividad).
/// </summary>
public class Insignia
{
    /// <summary>Clave primaria del registro de insignia obtenido.</summary>
    public string RegistroId { get; set; } = Guid.NewGuid().ToString();
    /// <summary>Codigo de catalogo de la insignia.</summary>
    public string Id { get; set; } = string.Empty;
    /// <summary>Nombre visible de la insignia.</summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>Motivo o condicion con la que se obtuvo la insignia.</summary>
    public string Descripcion { get; set; } = string.Empty;
    /// <summary>Clasificacion de la insignia (Logro o Verguenza).</summary>
    public string Tipo { get; set; } = "Logro";
    /// <summary>Fecha de asignacion en formato yyyy-MM-dd.</summary>
    public string FechaObtencion { get; set; } = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Indica si corresponde a una insignia de alerta o inactividad.</summary>
    public bool EsVerguenza => string.Equals(Tipo, "Verguenza", StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    public override string ToString() => $"[{(EsVerguenza ? "ALERTA" : "LOGRO")}] {Nombre}";
}
