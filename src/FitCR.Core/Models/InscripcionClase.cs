using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Tabla intermedia relacional para vincular miembros inscritos en clases grupales.
/// </summary>
public class InscripcionClase
{
    /// <summary>Identificador unico del registro de inscripcion.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();
    /// <summary>Identificador de la clase grupal.</summary>
    public string ClaseGrupalId { get; set; } = string.Empty;
    /// <summary>Identificador del miembro inscrito.</summary>
    public string UsuarioBasicoId { get; set; } = string.Empty;
    /// <summary>Fecha de reserva en formato yyyy-MM-dd.</summary>
    public string FechaInscripcion { get; set; } = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
