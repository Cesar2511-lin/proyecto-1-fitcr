namespace FitCR.Models;

/// <summary>
/// Entrenador de planta asignado a turnos de piso y conduccion de clases grupales del gimnasio.
/// </summary>
public class EntrenadorGimnasio : Entrenador
{
    public string Turno { get; set; } = "Matutino";
    public List<string> ClasesImpartidasIds { get; set; } = new();

    public EntrenadorGimnasio()
    {
        Rol = "EntrenadorGimnasio";
    }

    public override string ObtenerDescripcionRol() =>
        $"Entrenador de Gimnasio (Turno {Turno}, clases grupales y asistencia en sala)";

    public override bool PuedeProgramarClasesGrupales() => true;

    public override bool PuedePersonalizarMetasCliente() => false;

    public override string ObtenerResumenOperativo() =>
        $"Turno {Turno} | Clases: {ClasesImpartidasIds.Count}";
}
