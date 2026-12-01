using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Tabla intermedia relacional para vincular miembros inscritos en clases grupales.
/// </summary>
public class InscripcionClase
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ClaseGrupalId { get; set; } = string.Empty;
    public string UsuarioBasicoId { get; set; } = string.Empty;
    public string FechaInscripcion { get; set; } = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
