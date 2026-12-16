namespace FitCR.Models;

/// <summary>
/// Entrenador de planta asignado a turnos de piso y conduccion de clases grupales del gimnasio.
/// </summary>
public class EntrenadorGimnasio : Entrenador
{
    /// <summary>Turno asignado en planta (Matutino, Vespertino o Nocturno).</summary>
    public string Turno { get; set; } = "Matutino";
    /// <summary>Identificadores de clases grupales impartidas.</summary>
    public List<string> ClasesImpartidasIds { get; set; } = new();

    /// <summary>Inicializa una instancia de EntrenadorGimnasio.</summary>
    public EntrenadorGimnasio()
    {
        Rol = "EntrenadorGimnasio";
    }

    /// <inheritdoc/>
    public override string ObtenerDescripcionRol() =>
        $"Entrenador de Gimnasio (Turno {Turno}, clases grupales y asistencia en sala)";

    /// <inheritdoc/>
    public override bool PuedeProgramarClasesGrupales() => true;

    /// <inheritdoc/>
    public override bool PuedePersonalizarMetasCliente() => false;

    /// <inheritdoc/>
    public override string ObtenerResumenOperativo() =>
        $"Turno {Turno} | Clases: {ClasesImpartidasIds.Count}";
}
