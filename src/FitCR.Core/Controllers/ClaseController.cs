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
    /// Valida permisos, rango horario y rutina asignada antes de guardar o actualizar una clase grupal.
    /// </summary>
    public (bool Exito, string Mensaje) GuardarClase(ClaseGrupal clase, Persona? solicitante = null)
    {
        if (solicitante is Entrenador ent && !ent.PuedeProgramarClasesGrupales())
        {
            return (false, "Solo un Entrenador de Gimnasio o Administrador puede programar clases grupales.");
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

        if (string.IsNullOrWhiteSpace(clase.RutinaDescripcion))
            return (false, "Debe indicar la rutina asignada por el instructor para que los usuarios la revisen antes de inscribirse.");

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

        return (true, $"Clase '{clase.Nombre}' programada correctamente para el {clase.Dia} ({clase.RangoHorario}).");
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
