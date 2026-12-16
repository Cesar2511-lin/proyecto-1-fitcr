namespace FitCR.Models;

/// <summary>
/// Mensaje cronológico de la línea de tiempo del usuario (alertas, clases, felicitaciones).
/// </summary>
public class Notificacion
{
    /// <summary>Identificador unico de la notificacion.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();
    /// <summary>Encabezado o asunto breve del aviso.</summary>
    public string Titulo { get; set; } = string.Empty;
    /// <summary>Contenido detallado de la notificacion.</summary>
    public string Mensaje { get; set; } = string.Empty;
    /// <summary>Fecha y hora de generacion del aviso.</summary>
    public string Fecha { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
    /// <summary>Indica si el destinatario ya marco la notificacion como leida.</summary>
    public bool Leida { get; set; }

    /// <inheritdoc />
    public override string ToString() => $"{(Leida ? "[Leída]" : "[Nueva]")} {Titulo} ({Fecha})";
}
