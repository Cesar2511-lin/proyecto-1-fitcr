namespace FitCR.Models;

/// <summary>
/// Elemento auxiliar de seleccion rapida de perfil en la pantalla de inicio de sesion.
/// </summary>
public sealed class ItemPerfilDemo
{
    public string Etiqueta { get; }
    public string Identificacion { get; }
    public string Rol { get; }

    public ItemPerfilDemo(string etiqueta, string identificacion, string rol)
    {
        Etiqueta = etiqueta;
        Identificacion = identificacion;
        Rol = rol;
    }

    public override string ToString() => Etiqueta;
}
