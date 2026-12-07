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
    /// Valida los ejercicios y agrega o actualiza una rutina asignada a un miembro.
    /// </summary>
    public (bool EsValido, string Mensaje) AgregarOActualizarRutina(UsuarioBasico usuario, Rutina rutina)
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

        var idx = usuario.Rutinas.FindIndex(r => r.Id == rutina.Id);
        if (idx >= 0)
        {
            usuario.Rutinas[idx] = rutina;
        }
        else
        {
            usuario.Rutinas.Insert(0, rutina);
        }

        usuario.Notificaciones.Insert(0, new Notificacion
        {
            Titulo = $"Nueva rutina asignada ({rutina.Objetivo})",
            Mensaje = $"Se asigno '{rutina.Nombre}' para el dia {rutina.DiaSemana} (Vence: {rutina.FechaVencimiento})."
        });

        _repositorio.GuardarUsuario(usuario);
        return (true, "Rutina almacenada correctamente.");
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
