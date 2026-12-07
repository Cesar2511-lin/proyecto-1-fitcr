using System.Globalization;
using FitCR.Data;
using FitCR.Models;
using FitCR.Strategies;

namespace FitCR.Controllers;

/// <summary>
/// Controlador para la asignacion, variacion por objetivo y progresion de rutinas.
/// </summary>
public class RutinaController
{
    private readonly IFitRepository _repositorio;

    /// <summary>
    /// Inicializa el controlador de rutinas.
    /// </summary>
    public RutinaController(IFitRepository? repositorio = null)
    {
        _repositorio = repositorio ?? FitDataService.Instancia;
    }

    /// <summary>
    /// Verifica si el horario de una rutina personalizada choca con clases grupales del usuario o del entrenador.
    /// No restringe choques entre rutinas personalizadas de distintos usuarios.
    /// </summary>
    public List<string> VerificarChoqueConClasesGrupales(UsuarioBasico usuario, Rutina rutina, string? entrenadorId = null)
    {
        var advertencias = new List<string>();
        var dia = string.IsNullOrWhiteSpace(rutina.DiaSemana) ? "Lunes" : rutina.DiaSemana.Trim();
        foreach (var c in _repositorio.ObtenerClasesGrupales().Where(cl =>
            string.Equals(cl.Dia, dia, StringComparison.OrdinalIgnoreCase) &&
            (cl.Inscritos.Contains(usuario.Id) || (!string.IsNullOrWhiteSpace(entrenadorId) && cl.EntrenadorId == entrenadorId)) &&
            Entrenador.HorariosSeSolapan(rutina.HoraInicio, rutina.HoraFin, cl.Hora, cl.HoraFin)))
        {
            advertencias.Add($"Choque con clase grupal: '{c.Nombre}' el {c.Dia} ({c.RangoHorario}).");
        }

        return advertencias;
    }

    /// <summary>
    /// Valida los ejercicios, registra quien creo y modifico la rutina y notifica a todos los involucrados.
    /// </summary>
    public (bool EsValido, string Mensaje) AgregarOActualizarRutina(
        UsuarioBasico usuario,
        Rutina rutina,
        Persona? autor = null)
    {
        if (string.IsNullOrWhiteSpace(rutina.Nombre))
            return (false, "El nombre descriptivo de la rutina es obligatorio.");

        if (rutina.Ejercicios.Count == 0)
            return (false, "La rutina debe contener al menos un ejercicio estructurado.");

        foreach (var ej in rutina.Ejercicios)
        {
            if (string.IsNullOrWhiteSpace(ej.Nombre))
                return (false, "Todos los ejercicios deben tener un nombre asignado.");
            if (ej.Series <= 0 || ej.Repeticiones <= 0)
                return (false, "Las series y repeticiones de cada ejercicio deben ser mayores a cero.");
        }

        var autorId = autor?.Id ?? "SISTEMA";
        var autorNombre = autor?.NombreCompleto ?? "Equipo Fit.CR";
        var fechaHoy = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var idx = usuario.Rutinas.FindIndex(r => r.Id == rutina.Id);
        var esEdicion = idx >= 0;
        var atendiaSolicitud = usuario.SolicitudRutinaPendiente;

        if (esEdicion)
        {
            var previa = usuario.Rutinas[idx];
            rutina.CreadaPorId = string.IsNullOrWhiteSpace(previa.CreadaPorId) ? autorId : previa.CreadaPorId;
            rutina.CreadaPorNombre = string.IsNullOrWhiteSpace(previa.CreadaPorNombre) ? autorNombre : previa.CreadaPorNombre;
            rutina.FechaAsignacion = previa.FechaAsignacion;
            rutina.UltimaModificacionPorId = autorId;
            rutina.UltimaModificacionPorNombre = autorNombre;
            rutina.UltimoSeguimiento = $"Modificada el {fechaHoy} por {autorNombre}";
            usuario.Rutinas[idx] = rutina;
        }
        else
        {
            rutina.CreadaPorId = string.IsNullOrWhiteSpace(rutina.CreadaPorId) ? autorId : rutina.CreadaPorId;
            rutina.CreadaPorNombre = string.IsNullOrWhiteSpace(rutina.CreadaPorNombre) ? autorNombre : rutina.CreadaPorNombre;
            rutina.UltimaModificacionPorId = autorId;
            rutina.UltimaModificacionPorNombre = autorNombre;
            rutina.FechaAsignacion = fechaHoy;
            rutina.UltimoSeguimiento = $"Creada y asignada el {fechaHoy} por {autorNombre}";
            usuario.Rutinas.Insert(0, rutina);
        }

        usuario.SolicitudRutinaPendiente = false;
        usuario.EntrenadorSolicitudId = null;

        var accionTexto = esEdicion ? "actualizo" : "creo y asigno";
        usuario.Notificaciones.Insert(0, new Notificacion
        {
            Titulo = $"{(esEdicion ? "Rutina modificada" : "Nueva rutina asignada")} ({rutina.Objetivo})",
            Mensaje = $"{autorNombre} {accionTexto} '{rutina.Nombre}' para el dia {rutina.DiaSemana} (Vence: {rutina.FechaVencimiento})."
        });

        _repositorio.GuardarUsuario(usuario);
        NotificarEntrenadoresInvolucrados(usuario, rutina, autor, autorNombre, accionTexto, atendiaSolicitud);

        return (true, $"Rutina almacenada correctamente por {autorNombre}.");
    }

    /// <summary>
    /// Registra una nota de seguimiento sobre una rutina existente identificando al entrenador y notificando a los involucrados.
    /// </summary>
    public (bool Exito, string Mensaje) RegistrarSeguimientoRutina(
        UsuarioBasico usuario,
        string rutinaId,
        string notaSeguimiento,
        Persona? autor = null)
    {
        var rutina = usuario.Rutinas.Find(r => r.Id == rutinaId);
        if (rutina == null)
        {
            return (false, "No se encontro la rutina para registrar seguimiento.");
        }

        if (string.IsNullOrWhiteSpace(notaSeguimiento))
        {
            return (false, "Ingrese una observacion breve para registrar el seguimiento.");
        }

        var autorId = autor?.Id ?? "SISTEMA";
        var autorNombre = autor?.NombreCompleto ?? "Equipo Fit.CR";
        var fechaHoy = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        rutina.UltimaModificacionPorId = autorId;
        rutina.UltimaModificacionPorNombre = autorNombre;
        rutina.UltimoSeguimiento = $"Seguimiento ({fechaHoy}) por {autorNombre}: {notaSeguimiento.Trim()}";

        usuario.Notificaciones.Insert(0, new Notificacion
        {
            Titulo = $"Seguimiento en rutina: {rutina.Nombre}",
            Mensaje = $"{autorNombre} registro seguimiento ({rutina.DiaSemana}): {notaSeguimiento.Trim()}"
        });

        _repositorio.GuardarUsuario(usuario);
        NotificarEntrenadoresInvolucrados(usuario, rutina, autor, autorNombre, "dio seguimiento a", false, notaSeguimiento.Trim());

        return (true, $"Seguimiento registrado y notificado por {autorNombre}.");
    }

    private void NotificarEntrenadoresInvolucrados(
        UsuarioBasico usuario,
        Rutina rutina,
        Persona? autor,
        string autorNombre,
        string accionTexto,
        bool atendiaSolicitud,
        string? detalleExtra = null)
    {
        var entrenadores = _repositorio.ObtenerEntrenadores();
        var involucrados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (atendiaSolicitud)
        {
            foreach (var e in entrenadores)
            {
                involucrados.Add(e.Id);
            }
        }
        else
        {
            if (autor is Entrenador) involucrados.Add(autor.Id);
            if (!string.IsNullOrWhiteSpace(usuario.EntrenadorAsignadoId)) involucrados.Add(usuario.EntrenadorAsignadoId);
            if (!string.IsNullOrWhiteSpace(rutina.CreadaPorId) && rutina.CreadaPorId != "SISTEMA") involucrados.Add(rutina.CreadaPorId);
        }

        var sufijo = string.IsNullOrWhiteSpace(detalleExtra) ? string.Empty : $" Detalle: {detalleExtra}";
        foreach (var ent in entrenadores.Where(e => involucrados.Contains(e.Id)).ToList())
        {
            ent.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = $"Gestion de rutina: {usuario.NombreCompleto} ({rutina.DiaSemana})",
                Mensaje = $"{autorNombre} {accionTexto} '{rutina.Nombre}' ({rutina.Objetivo}).{sufijo}"
            });
            _repositorio.GuardarEntrenador(ent);
        }
    }

    /// <summary>
    /// Utiliza el patron Strategy para variar automaticamente ejercicios, series y cargas segun el resultado buscado.
    /// </summary>
    public static Rutina ConstruirVariantePorObjetivo(UsuarioBasico usuario, string objetivo, string diaSemana, string? nombrePersonalizado = null)
    {
        var estrategia = FabricaEstrategiasRutina.ObtenerEstrategia(objetivo);
        return estrategia.GenerarRutinaAdaptada(usuario, diaSemana, nombrePersonalizado);
    }

    /// <summary>
    /// Devuelve las ultimas N rutinas asignadas al miembro (PBI 1.5.1).
    /// </summary>
    public static List<Rutina> ObtenerUltimasRutinas(UsuarioBasico usuario, int cantidad = 5)
    {
        return usuario.Rutinas.Take(Math.Max(1, cantidad)).ToList();
    }

    /// <summary>
    /// Calcula la progresion y volumen acumulado por rutina para control de aumentos de carga.
    /// </summary>
    public static List<string> ObtenerControlAumentos(UsuarioBasico usuario)
    {
        return usuario.Rutinas
            .Take(5)
            .Select(r => $"{r.DiaSemana} ({r.Objetivo}): {r.Nombre} -> {r.VolumenTotalKg:N0} kg ({r.Ejercicios.Count} ejercicios)")
            .ToList();
    }

    /// <summary>
    /// Elimina una rutina del miembro por su identificador.
    /// </summary>
    public bool EliminarRutina(UsuarioBasico usuario, string rutinaId)
    {
        var eliminado = usuario.Rutinas.RemoveAll(r => r.Id == rutinaId) > 0;
        if (eliminado)
        {
            _repositorio.GuardarUsuario(usuario);
        }
        return eliminado;
    }

    /// <summary>
    /// Convierte el dia de la semana de una fecha al nombre usado en las rutinas del gimnasio.
    /// </summary>
    public static string ObtenerNombreDiaEspanol(DateTime fecha)
    {
        return fecha.DayOfWeek switch
        {
            DayOfWeek.Monday => "Lunes",
            DayOfWeek.Tuesday => "Martes",
            DayOfWeek.Wednesday => "Miercoles",
            DayOfWeek.Thursday => "Jueves",
            DayOfWeek.Friday => "Viernes",
            DayOfWeek.Saturday => "Sabado",
            _ => "Domingo"
        };
    }

    /// <summary>
    /// Retorna la rutina asignada al dia de la semana indicado (o la primera disponible si es dia de descanso).
    /// </summary>
    public static Rutina? ObtenerRutinaDelDia(UsuarioBasico usuario, DateTime fecha)
    {
        var diaBuscado = ObtenerNombreDiaEspanol(fecha);
        return usuario.Rutinas.Find(r => string.Equals(r.DiaSemana, diaBuscado, StringComparison.OrdinalIgnoreCase))
               ?? usuario.Rutinas.FirstOrDefault();
    }

    /// <summary>
    /// Construye un texto descriptivo con los ejercicios, series, repeticiones y cargas realizadas.
    /// </summary>
    public static string FormatearDetalleActividades(IEnumerable<Ejercicio> ejercicios)
    {
        return string.Join(" | ", ejercicios.Select(e =>
            $"{e.Nombre}: {e.Series}x{e.Repeticiones} ({e.PesoKg:N1} kg)"));
    }

    /// <summary>
    /// Registra la ejecucion real de una sesion adaptada por el miembro (series, reps y pesos efectivamente levantados)
    /// actualizando su historial fisico para los calculos del panel principal.
    /// </summary>
    public (bool Exito, string Mensaje, Asistencia? Sesion) RegistrarEntrenamientoReal(
        UsuarioBasico usuario,
        IEnumerable<Ejercicio> ejerciciosEjecutados,
        int minutosEntrenados = 60,
        string? nombreRutina = null,
        DateTime? fechaReal = null,
        string? origenRegistro = null)
    {
        var ejecutados = ejerciciosEjecutados.Where(e => e.Series > 0 && e.Repeticiones > 0 && e.PesoKg >= 0).ToList();
        if (ejecutados.Count == 0)
        {
            return (false, "Debe registrar al menos un ejercicio con series y repeticiones validas.", null);
        }

        if (minutosEntrenados <= 0 || minutosEntrenados > 300)
        {
            return (false, "La duracion de la sesion debe ubicarse entre 1 y 300 minutos.", null);
        }

        var tonelajeReal = Math.Round(ejecutados.Sum(e => e.VolumenLevantadoKg), 1);
        var caloriasReales = Math.Max(80, (int)Math.Round(minutosEntrenados * 6.5 + ejecutados.Sum(e => e.Series) * 5.0));
        var fechaRegistro = fechaReal ?? DateTime.Now;

        var asistencia = new Asistencia
        {
            Fecha = fechaRegistro.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            HoraIngreso = fechaRegistro.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            OrigenRegistro = string.IsNullOrWhiteSpace(origenRegistro) ? "Entrenamiento Real" : origenRegistro,
            RutinaNombre = string.IsNullOrWhiteSpace(nombreRutina) ? "Entrenamiento Real Adaptado" : nombreRutina,
            DetalleActividades = FormatearDetalleActividades(ejecutados),
            MinutosEntrenamiento = minutosEntrenados,
            CaloriasQuemadas = caloriasReales,
            VolumenLevantadoKg = tonelajeReal
        };

        usuario.HistorialAsistencias.Add(asistencia);
        _repositorio.GuardarUsuario(usuario);

        return (true, $"Entrenamiento registrado: {tonelajeReal:N0} kg de tonelaje real y {caloriasReales} kcal en {minutosEntrenados} min.", asistencia);
    }
}
