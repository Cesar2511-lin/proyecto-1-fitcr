using System.Globalization;
using FitCR.Data;
using FitCR.Models;

namespace FitCR.Controllers;

/// <summary>
/// Controlador para programar clases grupales, validar horarios y administrar inscripciones de aforo.
/// </summary>
public class ClaseController
{
    private readonly IFitRepository _repositorio;

    /// <summary>
    /// Inicializa el controlador de clases con el repositorio especificado o el servicio compartido.
    /// </summary>
    public ClaseController(IFitRepository? repositorio = null)
    {
        _repositorio = repositorio ?? FitDataService.Instancia;
    }

    /// <summary>
    /// Obtiene el listado completo de clases grupales registradas.
    /// </summary>
    public List<ClaseGrupal> ListarClases()
    {
        return _repositorio.ObtenerClasesGrupales();
    }

    /// <summary>
    /// Revisa choques con el horario laboral del entrenador, otras clases grupales y rutinas personalizadas con horario de los usuarios.
    /// </summary>
    public List<string> VerificarConflictosHorario(ClaseGrupal clase)
    {
        var advertencias = new List<string>();
        if (string.IsNullOrWhiteSpace(clase.EntrenadorId))
        {
            return advertencias;
        }

        var dia = string.IsNullOrWhiteSpace(clase.Dia) ? "Lunes" : clase.Dia.Trim();
        var horaIni = string.IsNullOrWhiteSpace(clase.Hora) ? "08:00" : clase.Hora.Trim();
        var horaFin = string.IsNullOrWhiteSpace(clase.HoraFin) ? "09:00" : clase.HoraFin.Trim();

        var instructor = _repositorio.ObtenerEntrenadores().Find(e => e.Id == clase.EntrenadorId);
        if (instructor != null && !instructor.TrabajaEnHorario(dia, horaIni, horaFin))
        {
            advertencias.Add($"Fuera de turno: la clase ({dia} {horaIni}-{horaFin}) queda fuera del horario laboral de {instructor.NombreCompleto} ({instructor.HoraEntradaTrabajo}-{instructor.HoraSalidaTrabajo}, dias: {instructor.DiasLaborales}).");
        }

        foreach (var otra in _repositorio.ObtenerClasesGrupales().Where(c =>
            c.Id != clase.Id &&
            c.EntrenadorId == clase.EntrenadorId &&
            string.Equals(c.Dia, dia, StringComparison.OrdinalIgnoreCase) &&
            Entrenador.HorariosSeSolapan(horaIni, horaFin, c.Hora, c.HoraFin)))
        {
            advertencias.Add($"Choque entre clases grupales: el instructor ya tiene programada '{otra.Nombre}' el {otra.Dia} de {otra.RangoHorario}.");
        }

        foreach (var u in _repositorio.ObtenerUsuarios())
        {
            foreach (var r in u.Rutinas.Where(r =>
                string.Equals(r.DiaSemana, dia, StringComparison.OrdinalIgnoreCase) &&
                (u.EntrenadorAsignadoId == clase.EntrenadorId || r.CreadaPorId == clase.EntrenadorId) &&
                Entrenador.HorariosSeSolapan(horaIni, horaFin, r.HoraInicio, r.HoraFin)))
            {
                advertencias.Add($"Choque con rutina personalizada: {u.NombreCompleto} tiene '{r.Nombre}' el {r.DiaSemana} ({r.HoraInicio} - {r.HoraFin}).");
            }
        }

        return advertencias;
    }

    /// <summary>
    /// Valida permisos, rango horario, conflictos con rutinas/turnos y rutina asignada antes de guardar una clase grupal.
    /// </summary>
    public (bool Exito, string Mensaje) GuardarClase(
        ClaseGrupal clase,
        Persona? solicitante = null,
        bool confirmarConAdvertencias = true)
    {
        if (solicitante is Entrenador ent && !ent.PuedeProgramarClasesGrupales())
        {
            return (false, "Este entrenador no tiene habilitada la programacion de clases grupales.");
        }

        if (string.IsNullOrWhiteSpace(clase.Nombre))
            return (false, "El nombre de la clase grupal es obligatorio.");

        if (clase.CupoMaximo <= 0)
            return (false, "El cupo maximo (aforo) debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(clase.Dia))
            clase.Dia = "Lunes";

        if (string.IsNullOrWhiteSpace(clase.Hora))
            clase.Hora = "08:00";

        if (string.IsNullOrWhiteSpace(clase.HoraFin))
            clase.HoraFin = "09:00";

        if (!TimeSpan.TryParseExact(clase.Hora.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out var ini) ||
            !TimeSpan.TryParseExact(clase.HoraFin.Trim(), @"hh\:mm", CultureInfo.InvariantCulture, out var fin) ||
            fin <= ini)
        {
            return (false, "El rango de horas de la clase debe usar formato HH:mm con hora fin posterior al inicio.");
        }

        if (string.IsNullOrWhiteSpace(clase.RutinaDescripcion))
            return (false, "Debe indicar la rutina asignada por el instructor para que los usuarios la revisen antes de inscribirse.");

        var conflictos = VerificarConflictosHorario(clase);
        if (!confirmarConAdvertencias && conflictos.Count > 0)
        {
            return (false, $"Se detectaron conflictos de horario: {string.Join(" ", conflictos)}");
        }

        if (string.IsNullOrWhiteSpace(clase.Id))
        {
            clase.Id = $"CLS-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}";
        }

        _repositorio.GuardarClase(clase);

        if (!string.IsNullOrWhiteSpace(clase.EntrenadorId))
        {
            var instructor = _repositorio.ObtenerEntrenadores().Find(e => e.Id == clase.EntrenadorId);
            if (instructor is EntrenadorGimnasio eg && !eg.ClasesImpartidasIds.Contains(clase.Id))
            {
                eg.ClasesImpartidasIds.Add(clase.Id);
                _repositorio.GuardarEntrenador(eg);
            }
        }

        var sufijoAviso = conflictos.Count > 0 ? $" (Con {conflictos.Count} advertencia(s) de horario revisadas)" : string.Empty;
        return (true, $"Clase '{clase.Nombre}' programada correctamente para el {clase.Dia} ({clase.RangoHorario}){sufijoAviso}.");
    }

    /// <summary>
    /// Inscribe a un usuario en una clase si hay cupo disponible y notifica al miembro y al instructor.
    /// </summary>
    public (bool Exito, string Mensaje) InscribirUsuario(string claseId, string usuarioId)
    {
        var clase = _repositorio.ObtenerClasesGrupales().Find(c => c.Id == claseId);
        if (clase == null) return (false, "La clase especificada no existe.");

        if (clase.Inscritos.Contains(usuarioId))
            return (false, "El usuario ya se encuentra inscrito en esta sesion.");

        if (!clase.HayCupo)
            return (false, "El aforo maximo para esta clase esta completo. No quedan cupos.");

        clase.InscribirUsuario(usuarioId);
        _repositorio.GuardarClase(clase);

        var usuario = _repositorio.ObtenerUsuarios().Find(u => u.Id == usuarioId);
        if (usuario != null)
        {
            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = $"Reserva Confirmada: {clase.Nombre}",
                Mensaje = $"Has quedado inscrito en la clase del {clase.Dia} ({clase.RangoHorario})."
            });
            _repositorio.GuardarUsuario(usuario);
        }

        var instructor = _repositorio.ObtenerEntrenadores().Find(e => e.Id == clase.EntrenadorId);
        if (instructor != null)
        {
            var detalle = clase.HayCupo
                ? $"Nueva reserva de {usuario?.NombreCompleto ?? usuarioId} en {clase.Nombre}. Cupos restantes: {clase.CuposDisponibles}."
                : $"Aforo completo alcanzado en {clase.Nombre} ({clase.CupoMaximo}/{clase.CupoMaximo}).";
            instructor.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = $"Actualizacion de clase: {clase.Nombre}",
                Mensaje = detalle
            });
            _repositorio.GuardarEntrenador(instructor);
        }

        return (true, "Inscripcion confirmada satisfactoriamente.");
    }

    /// <summary>
    /// Cancela la reserva de un usuario en una clase grupal y libera su cupo.
    /// </summary>
    public (bool Exito, string Mensaje) CancelarInscripcion(string claseId, string usuarioId)
    {
        var clase = _repositorio.ObtenerClasesGrupales().Find(c => c.Id == claseId);
        if (clase == null) return (false, "Clase no encontrada.");

        if (!clase.CancelarInscripcion(usuarioId))
            return (false, "El usuario no estaba registrado en la lista de asistencia.");

        _repositorio.GuardarClase(clase);
        return (true, "Cancelacion de cupo realizada exitosamente.");
    }
}
