using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Representa una insignia asignada al usuario (logro o alerta por inactividad).
/// </summary>
public class Insignia
{
    public string RegistroId { get; set; } = Guid.NewGuid().ToString();
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Tipo { get; set; } = "Logro";
    public string FechaObtencion { get; set; } = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public bool EsVerguenza => string.Equals(Tipo, "Verguenza", StringComparison.OrdinalIgnoreCase);

    public override string ToString() => $"[{(EsVerguenza ? "ALERTA" : "LOGRO")}] {Nombre}";
}
