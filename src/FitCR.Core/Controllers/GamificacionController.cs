using System.Globalization;
using FitCR.Data;
using FitCR.Models;

namespace FitCR.Controllers;

/// <summary>
/// Gestiona la asignacion de insignias, alertas semanales y notificaciones de entrenadores.
/// </summary>
public class GamificacionController
{
    private readonly IFitRepository _repositorio;

    /// <summary>
    /// Inicializa el controlador de gamificacion con el repositorio indicado.
    /// </summary>
    public GamificacionController(IFitRepository? repositorio = null)
    {
        _repositorio = repositorio ?? FitDataService.Instancia;
    }

    /// <summary>
    /// Evalua la situacion de un usuario y actualiza sus insignias y alertas en tiempo real.
    /// </summary>
    public List<Insignia> EvaluarInsignias(UsuarioBasico usuario)
    {
        var cambio = false;
        var hoyTexto = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        // Bienvenida
        if (!usuario.Insignias.Exists(i => i.Id == "INS-01"))
        {
            usuario.Insignias.Add(new Insignia
            {
                Id = "INS-01",
                Nombre = "Bienvenida a Fit.CR",
                Descripcion = "Registro formal completado en el gimnasio.",
                Tipo = "Logro",
                FechaObtencion = hoyTexto
            });
            cambio = true;
        }

        // Racha de Hierro (>= 5 asistencias)
        if (usuario.HistorialAsistencias.Count >= 5 && !usuario.Insignias.Exists(i => i.Id == "INS-02"))
        {
            usuario.Insignias.Add(new Insignia
            {
                Id = "INS-02",
                Nombre = "Racha de Hierro",
                Descripcion = "Ha completado 5 o mas sesiones de entrenamiento registradas.",
                Tipo = "Logro",
                FechaObtencion = hoyTexto
            });

            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = "Has ganado la insignia Racha de Hierro",
                Mensaje = "Se ha registrado el cumplimiento de 5 o mas entrenamientos."
            });
            cambio = true;
        }

        // Meta de Grasa Corporal (PBI 1.3.1)
        if (usuario.HistorialMediciones.Count > 0 &&
            usuario.PorcentajeGrasaActual > 0 &&
            usuario.PorcentajeGrasaActual <= usuario.GrasaObjetivoPct &&
            !usuario.Insignias.Exists(i => i.Id == "INS-03"))
        {
            usuario.Insignias.Add(new Insignia
            {
                Id = "INS-03",
                Nombre = "Meta de Grasa Alcanzada",
                Descripcion = $"Alcanzo {usuario.PorcentajeGrasaActual:F1}% de grasa corporal (meta <= {usuario.GrasaObjetivoPct:F1}%).",
                Tipo = "Logro",
                FechaObtencion = hoyTexto
            });
            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = "Has ganado la insignia Meta de Grasa Alcanzada",
                Mensaje = "Felicidades por alcanzar tu objetivo de reduccion de grasa corporal."
            });
            cambio = true;
        }

        // Meta de Masa Muscular (PBI 1.3.1)
        if (usuario.HistorialMediciones.Count > 0 &&
            usuario.PorcentajeMusculoActual >= usuario.MusculoObjetivoPct &&
            !usuario.Insignias.Exists(i => i.Id == "INS-04"))
        {
            usuario.Insignias.Add(new Insignia
            {
                Id = "INS-04",
                Nombre = "Meta Muscular Alcanzada",
                Descripcion = $"Alcanzo {usuario.PorcentajeMusculoActual:F1}% de masa muscular (meta >= {usuario.MusculoObjetivoPct:F1}%).",
                Tipo = "Logro",
                FechaObtencion = hoyTexto
            });
            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = "Has ganado la insignia Meta Muscular Alcanzada",
                Mensaje = "Felicidades por superar tu meta de desarrollo muscular."
            });
            cambio = true;
        }

        // Regla de descanso al acumular 5 visitas durante una misma semana (PBI 1.4.1)
        if (usuario.VisitasSemanaActual() >= 5 &&
            !usuario.Notificaciones.Exists(n => n.Titulo.Contains("Descansa esta semana", StringComparison.OrdinalIgnoreCase)))
        {
            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = "Descansa esta semana",
                Mensaje = "Has acumulado 5 visitas en la semana actual. Se recomienda descanso activo para evitar sobreentrenamiento."
            });
            cambio = true;
        }

        // Insignia de Inactividad: mas de 7 dias reales sin entrenar
        var diasInactivo = usuario.DiasDesdeUltimoEntrenamiento();
        var tieneFantasma = usuario.Insignias.Exists(i => i.Id == "INS-SHAME-01");

        if (diasInactivo > 7 && !tieneFantasma)
        {
            usuario.Insignias.Add(new Insignia
            {
                Id = "INS-SHAME-01",
                Nombre = "El Fantasma del Gym",
                Descripcion = $"Mas de {diasInactivo} dias consecutivos sin registrar asistencia al gimnasio.",
                Tipo = "Verguenza",
                FechaObtencion = hoyTexto
            });

            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = "Alerta de Inactividad Fisica",
                Mensaje = $"El miembro acumula {diasInactivo} dias consecutivos sin registrar visitas al gimnasio. Se asigna insignia de inactividad."
            });
            cambio = true;
        }
        else if (diasInactivo <= 7 && tieneFantasma)
        {
            usuario.Insignias.RemoveAll(i => i.Id == "INS-SHAME-01");
            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = "Reanudacion de Entrenamientos",
                Mensaje = "El miembro ha vuelto a registrar asistencia. Se retira la insignia de inactividad."
            });
            cambio = true;
        }

        if (cambio)
        {
            _repositorio.GuardarUsuario(usuario);
        }

        return usuario.Insignias;
    }

    /// <summary>
    /// Identifica los miembros en el Top 10 de menor asistencia con mas de 7 dias de antiguedad y asigna insignia de verguenza (PBI 1.3.2).
    /// </summary>
    public void EvaluarInsigniasMenorAsistenciaGlobal(List<UsuarioBasico> usuarios)
    {
        var hoyTexto = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var candidatos = usuarios
            .Where(u => (DateTime.Today - u.FechaRegistroParsed.Date).Days > 7)
            .OrderBy(u => u.HistorialAsistencias.Count)
            .ThenByDescending(u => u.DiasDesdeUltimoEntrenamiento())
            .Take(10)
            .ToList();

        foreach (var u in candidatos)
        {
            if (!u.Insignias.Exists(i => i.Id == "INS-SHAME-02"))
            {
                u.Insignias.Add(new Insignia
                {
                    Id = "INS-SHAME-02",
                    Nombre = "Top 10 Menos Visitas",
                    Descripcion = "Miembro ubicado en el grupo de menor frecuencia de visitas o sin registro de progreso.",
                    Tipo = "Verguenza",
                    FechaObtencion = hoyTexto
                });
                _repositorio.GuardarUsuario(u);
            }
        }
    }

    /// <summary>
    /// Genera alertas operativas en el timeline del entrenador cuando van a expirar rutinas o se acercan mediciones (PBI 1.4.2).
    /// </summary>
    public List<Notificacion> EvaluarAlertasEntrenador(Entrenador entrenador, List<UsuarioBasico> usuarios)
    {
        var asignados = entrenador is EntrenadorPersonal
            ? usuarios.Where(u => u.EntrenadorAsignadoId == entrenador.Id).ToList()
            : usuarios.Where(u => string.IsNullOrWhiteSpace(u.EntrenadorAsignadoId)).ToList();

        var huboCambios = false;
        foreach (var miembro in asignados)
        {
            var porVencer = miembro.Rutinas.Exists(r => r.EstaProximaAVencer(5));
            if (porVencer)
            {
                var tituloRutina = $"Rutina por expirar: {miembro.NombreCompleto}";
                if (!entrenador.Notificaciones.Exists(n => n.Titulo == tituloRutina))
                {
                    entrenador.Notificaciones.Insert(0, new Notificacion
                    {
                        Titulo = tituloRutina,
                        Mensaje = $"La rutina de {miembro.NombreCompleto} vence en 5 dias o menos. Cargue una nueva planificacion segun su objetivo ({miembro.ObjetivoFitness})."
                    });
                    huboCambios = true;
                }
            }

            var ultimaMedicion = miembro.HistorialMediciones.Select(m => m.FechaParsed).DefaultIfEmpty(miembro.FechaRegistroParsed).Max();
            var diasDesdeMedicion = (DateTime.Today - ultimaMedicion.Date).Days;
            if (diasDesdeMedicion >= 25)
            {
                var tituloMed = $"Medicion cercana: {miembro.NombreCompleto}";
                if (!entrenador.Notificaciones.Exists(n => n.Titulo == tituloMed))
                {
                    entrenador.Notificaciones.Insert(0, new Notificacion
                    {
                        Titulo = tituloMed,
                        Mensaje = $"Han pasado {diasDesdeMedicion} dias desde la ultima evaluacion antropometrica de {miembro.NombreCompleto}."
                    });
                    huboCambios = true;
                }
            }
        }

        if (huboCambios)
        {
            _repositorio.GuardarEntrenador(entrenador);
        }

        return entrenador.Notificaciones;
    }
}
