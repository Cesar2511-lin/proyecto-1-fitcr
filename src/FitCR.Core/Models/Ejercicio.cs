namespace FitCR.Models;

/// <summary>
/// Representa un ejercicio individual dentro de una rutina con sus parametros de carga y esfuerzo.
/// </summary>
public class Ejercicio
{
    /// <summary>Identificador unico del ejercicio.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString();
    /// <summary>Nombre descriptivo del ejercicio.</summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>Cantidad de series programadas o ejecutadas.</summary>
    public int Series { get; set; } = 3;
    /// <summary>Repeticiones por serie.</summary>
    public int Repeticiones { get; set; } = 10;
    /// <summary>Carga utilizada en kilogramos.</summary>
    public double PesoKg { get; set; }
    /// <summary>Segundos de descanso entre series.</summary>
    public int DescansoSeg { get; set; } = 60;
    /// <summary>Calorias estimadas del ejercicio.</summary>
    public int CaloriasEstimadas { get; set; }

    /// <summary>Volumen acumulado del ejercicio (series por repeticiones por peso).</summary>
    public double VolumenLevantadoKg => Series * Repeticiones * PesoKg;

    /// <inheritdoc />
    public override string ToString() => $"{Nombre} ({Series}x{Repeticiones} @ {PesoKg} kg)";
}
