namespace FitCR.Models;

/// <summary>
/// Clase base abstracta para los roles de entrenador del gimnasio con comportamiento polimorfico.
/// </summary>
public abstract class Entrenador : Persona
{
    public string Especialidad { get; set; } = string.Empty;
    public List<string> Certificaciones { get; set; } = new();
    public List<Notificacion> Notificaciones { get; set; } = new();

    /// <summary>Describe el rol y alcance operativo del tipo de entrenador.</summary>
    public abstract string ObtenerDescripcionRol();

    /// <summary>Indica si el entrenador tiene autorizacion para programar clases grupales.</summary>
    public abstract bool PuedeProgramarClasesGrupales();

    /// <summary>Indica si el entrenador puede modificar metas privadas individuales de clientes.</summary>
    public abstract bool PuedePersonalizarMetasCliente();

    /// <summary>Retorna un resumen breve de tarifa/clientes o turno/clases del entrenador.</summary>
    public abstract string ObtenerResumenOperativo();
}
