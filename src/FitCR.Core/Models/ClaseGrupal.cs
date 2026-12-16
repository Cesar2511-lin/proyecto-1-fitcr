namespace FitCR.Models;

/// <summary>
/// Modela una clase grupal con control estricto de cupo, rango horario y rutina asignada por el instructor.
/// </summary>
public class ClaseGrupal
{
    /// <summary>Identificador unico de la clase grupal.</summary>
    public string Id { get; set; } = string.Empty;
    /// <summary>Nombre de la disciplina o sesion grupal.</summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>Identificador del instructor asignado.</summary>
    public string EntrenadorId { get; set; } = string.Empty;
    /// <summary>Dia de la semana en que se imparte la clase.</summary>
    public string Dia { get; set; } = "Lunes";
    /// <summary>Hora de inicio en formato HH:mm.</summary>
    public string Hora { get; set; } = "07:00";
    /// <summary>Hora de finalizacion en formato HH:mm.</summary>
    public string HoraFin { get; set; } = "08:00";
    /// <summary>Descripcion de la rutina que se ejecutara en la clase.</summary>
    public string RutinaDescripcion { get; set; } = string.Empty;
    /// <summary>Cantidad maxima de participantes permitidos.</summary>
    public int CupoMaximo { get; set; } = 20;
    /// <summary>Identificadores de los miembros actualmente inscritos.</summary>
    public List<string> Inscritos { get; set; } = new();

    /// <summary>Horario completo formateado de inicio a fin.</summary>
    public string RangoHorario => $"{Hora} - {HoraFin}";
    /// <summary>Cantidad de espacios libres restantes.</summary>
    public int CuposDisponibles => Math.Max(0, CupoMaximo - Inscritos.Count);
    /// <summary>Indica si aun quedan cupos disponibles para reservar.</summary>
    public bool HayCupo => CuposDisponibles > 0;

    /// <summary>Registra a un usuario en la clase si existe cupo disponible.</summary>
    public bool InscribirUsuario(string usuarioId)
    {
        if (!HayCupo || Inscritos.Contains(usuarioId))
        {
            return false;
        }

        Inscritos.Add(usuarioId);
        return true;
    }

    /// <summary>Remueve a un usuario de la lista de inscritos de la clase.</summary>
    public bool CancelarInscripcion(string usuarioId)
    {
        return Inscritos.Remove(usuarioId);
    }

    /// <inheritdoc />
    public override string ToString() => $"{Nombre} ({Dia} {RangoHorario}) - Cupos: {CuposDisponibles}/{CupoMaximo}";
}
