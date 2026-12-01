namespace FitCR.Models;

/// <summary>
/// Elemento auxiliar para listas desplegables de entrenadores.
/// </summary>
public sealed class ItemEntrenadorCombo
{
    public string Id { get; }
    public string Nombre { get; }

    public ItemEntrenadorCombo(string id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }

    public override string ToString() => Nombre;
}
