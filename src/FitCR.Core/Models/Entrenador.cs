using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Clase base abstracta para los roles de entrenador del gimnasio con comportamiento polimorfico.
/// </summary>
public abstract class Entrenador : Persona
{
    /// <summary>Especialidad tecnica principal del entrenador.</summary>
    public string Especialidad { get; set; } = string.Empty;
    /// <summary>Indica si recibe nuevos miembros particulares asignados.</summary>
    public bool AceptaNuevosMiembros { get; set; } = true;
    /// <summary>Indica si recibe solicitudes de rutinas personalizadas.</summary>
    public bool AceptaRutinasPersonalizadas { get; set; } = true;
    /// <summary>Limite maximo de clientes particulares que desea atender.</summary>
    public int LimiteClientesParticulares { get; set; } = 10;
    /// <summary>Hora de inicio de su jornada laboral (HH:mm).</summary>
    public string HoraEntradaTrabajo { get; set; } = "06:00";
    /// <summary>Hora de salida de su jornada laboral (HH:mm).</summary>
    public string HoraSalidaTrabajo { get; set; } = "21:00";
    /// <summary>Dias de la semana que labora separados por coma.</summary>
    public string DiasLaborales { get; set; } = "Lunes,Martes,Miercoles,Jueves,Viernes,Sabado";
    /// <summary>Lista de certificaciones del entrenador.</summary>
    public List<string> Certificaciones { get; set; } = new();
    /// <summary>Bandeja de notificaciones tecnicas y operativas del entrenador.</summary>
    public List<Notificacion> Notificaciones { get; set; } = new();

    /// <summary>Describe si el entrenador acepta actualmente nuevos clientes asignados, su limite y horario.</summary>
    public string ObtenerDisponibilidadTexto()
    {
        var estadoClientes = AceptaNuevosMiembros ? $"Acepta nuevos (Lim: {LimiteClientesParticulares})" : "Sin cupo para nuevos usuarios";
        var estadoRutinas = AceptaRutinasPersonalizadas ? "Acepta rutinas personalizadas" : "No recibe rutinas personalizadas";
        return $"{estadoClientes} | {estadoRutinas} | Turno: {HoraEntradaTrabajo}-{HoraSalidaTrabajo}";
    }

    /// <summary>
    /// Verifica si el dia y rango horario solicitado se ubica dentro de la jornada laboral configurada del entrenador.
    /// </summary>
    public bool TrabajaEnHorario(string dia, string horaInicio, string horaFin)
    {
        var dias = DiasLaborales.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (!Array.Exists(dias, d => string.Equals(d, dia.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        if (!TimeSpan.TryParseExact(HoraEntradaTrabajo, @"hh\:mm", CultureInfo.InvariantCulture, out var ent) ||
            !TimeSpan.TryParseExact(HoraSalidaTrabajo, @"hh\:mm", CultureInfo.InvariantCulture, out var sal) ||
            !TimeSpan.TryParseExact(horaInicio, @"hh\:mm", CultureInfo.InvariantCulture, out var ini) ||
            !TimeSpan.TryParseExact(horaFin, @"hh\:mm", CultureInfo.InvariantCulture, out var fin))
        {
            return false;
        }

        return ini >= ent && fin <= sal && fin > ini;
    }

    /// <summary>
    /// Determina si dos rangos horarios (HH:mm) se traslapan entre si.
    /// </summary>
    public static bool HorariosSeSolapan(string ini1Str, string fin1Str, string ini2Str, string fin2Str)
    {
        if (!TimeSpan.TryParseExact(ini1Str, @"hh\:mm", CultureInfo.InvariantCulture, out var ini1) ||
            !TimeSpan.TryParseExact(fin1Str, @"hh\:mm", CultureInfo.InvariantCulture, out var fin1) ||
            !TimeSpan.TryParseExact(ini2Str, @"hh\:mm", CultureInfo.InvariantCulture, out var ini2) ||
            !TimeSpan.TryParseExact(fin2Str, @"hh\:mm", CultureInfo.InvariantCulture, out var fin2))
        {
            return false;
        }

        return ini1 < fin2 && ini2 < fin1;
    }

    /// <summary>Describe el rol y alcance operativo del tipo de entrenador.</summary>
    public abstract string ObtenerDescripcionRol();

    /// <summary>Indica si el entrenador tiene autorizacion para programar clases grupales.</summary>
    public abstract bool PuedeProgramarClasesGrupales();

    /// <summary>Indica si el entrenador puede modificar metas privadas individuales de clientes.</summary>
    public abstract bool PuedePersonalizarMetasCliente();

    /// <summary>Retorna un resumen breve de tarifa/clientes o turno/clases del entrenador.</summary>
    public abstract string ObtenerResumenOperativo();
}
