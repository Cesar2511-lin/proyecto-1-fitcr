namespace FitCR.Models;

/// <summary>
/// Clase base abstracta para los roles de entrenador del gimnasio con comportamiento polimorfico.
/// </summary>
public abstract class Entrenador : Persona
{
    public string Especialidad { get; set; } = string.Empty;
    public List<string> Certificaciones { get; set; } = new();
    public List<Notificacion> Notificaciones { get; set; } = new();

    public abstract string ObtenerDescripcionRol();
    public abstract bool PuedeProgramarClasesGrupales();
    public abstract bool PuedePersonalizarMetasCliente();
    public abstract string ObtenerResumenOperativo();
}
