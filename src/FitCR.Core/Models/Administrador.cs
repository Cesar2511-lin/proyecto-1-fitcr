namespace FitCR.Models;

/// <summary>
/// Modela al personal administrativo del centro deportivo con permisos globales.
/// Deriva de Persona en cumplimiento de los principios de herencia y especializacion.
/// </summary>
public class Administrador : Persona
{
    /// <summary>Departamento o area asignada al administrador.</summary>
    public string Departamento { get; set; } = "Administracion General";

    /// <summary>Inicializa una cuenta de administrador activa.</summary>
    public Administrador()
    {
        Rol = "Administrador";
        Estado = "Activo";
    }
}
