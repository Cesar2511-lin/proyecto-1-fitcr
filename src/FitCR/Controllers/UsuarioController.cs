using System.Globalization;
using FitCR.Data;
using FitCR.Models;

namespace FitCR.Controllers;

/// <summary>
/// Controlador para la gestion, autenticacion, metas fisicas y notificaciones de usuarios.
/// </summary>
public class UsuarioController
{
    private readonly IFitRepository _repositorio;

    public UsuarioController(IFitRepository? repositorio = null)
    {
        _repositorio = repositorio ?? FitDataService.Instancia;
    }

    public List<UsuarioBasico> ListarUsuarios(string filtro = "")
    {
        var todos = _repositorio.ObtenerUsuarios();
        if (string.IsNullOrWhiteSpace(filtro))
        {
            return todos;
        }

        var f = filtro.Trim().ToLower(CultureInfo.InvariantCulture);
        return todos.Where(u =>
            u.NombreCompleto.ToLower(CultureInfo.InvariantCulture).Contains(f) ||
            u.Cedula.Contains(f, StringComparison.OrdinalIgnoreCase) ||
            u.Correo.ToLower(CultureInfo.InvariantCulture).Contains(f)).ToList();
    }

    public List<UsuarioBasico> ListarMiembrosParaEntrenador(Entrenador entrenador, bool soloAsignados, string filtro = "")
    {
        var baseLista = ListarUsuarios(filtro);
        if (!soloAsignados)
        {
            return baseLista;
        }

        if (entrenador is EntrenadorPersonal)
        {
            return baseLista.Where(u => u.EntrenadorAsignadoId == entrenador.Id).ToList();
        }

        // Entrenador de gimnasio atiende en sala principalmente a usuarios sin entrenador personal asignado o asignados a el
        return baseLista.Where(u =>
            string.IsNullOrWhiteSpace(u.EntrenadorAsignadoId) ||
            u.EntrenadorAsignadoId == entrenador.Id).ToList();
    }

    public List<Entrenador> ListarEntrenadores()
    {
        return _repositorio.ObtenerEntrenadores();
    }

    public static (bool EsValida, string Mensaje) ValidarContrasenaYConfirmacion(string contrasena, string confirmacion)
    {
        if (string.IsNullOrWhiteSpace(contrasena) || contrasena.Length < 6)
        {
            return (false, "La contraseña debe tener al menos 6 caracteres.");
        }

        if (!string.Equals(contrasena, confirmacion, StringComparison.Ordinal))
        {
            return (false, "La contraseña y su confirmacion no coinciden.");
        }

        return (true, string.Empty);
    }

    public (bool Exito, string Mensaje) CambiarContrasenaConConfirmacion(
        Persona persona,
        string nuevaContrasena,
        string confirmacion)
    {
        var validacion = ValidarContrasenaYConfirmacion(nuevaContrasena, confirmacion);
        if (!validacion.EsValida)
        {
            return validacion;
        }

        persona.Contrasena = nuevaContrasena;
        persona.RequiereCambioContrasena = false;

        if (persona is UsuarioBasico ub)
        {
            _repositorio.GuardarUsuario(ub);
        }
        else if (persona is Entrenador ent)
        {
            _repositorio.GuardarEntrenador(ent);
        }
        else if (persona is Administrador && _repositorio is FitDataService fds)
        {
            fds.ContrasenaAdmin = nuevaContrasena;
            fds.GuardarCambios();
        }

        return (true, "Contraseña actualizada y confirmada exitosamente.");
    }

    public (bool EsValido, string Mensaje) ValidarYGuardarUsuario(UsuarioBasico usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Nombre))
            return (false, "El nombre del usuario es obligatorio.");

        if (string.IsNullOrWhiteSpace(usuario.Apellidos))
            return (false, "Los apellidos son obligatorios.");

        if (string.IsNullOrWhiteSpace(usuario.Cedula))
            return (false, "La cedula de identidad es requerida.");

        if (usuario.Edad < 12 || usuario.Edad > 100)
            return (false, "La edad debe encontrarse en un rango valido (12 a 100 años).");

        if (usuario.PesoKg <= 20 || usuario.PesoKg > 350)
            return (false, "El peso ingresado debe ser un valor numerico coherente en kilogramos.");

        if (usuario.AlturaM <= 0.8 || usuario.AlturaM > 2.5)
            return (false, "La altura debe ser ingresada en metros (ejemplo: 1.75).");

        usuario.ActualizarIMC();

        if (string.IsNullOrWhiteSpace(usuario.Id))
        {
            usuario.Id = $"USR-{DateTime.Now.Ticks % 100000}";
        }

        if (string.IsNullOrWhiteSpace(usuario.FechaRegistro))
        {
            usuario.FechaRegistro = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        // Sincronizar lista de clientes asignados en EntrenadorPersonal si aplica
        if (!string.IsNullOrWhiteSpace(usuario.EntrenadorAsignadoId))
        {
            var ent = _repositorio.ObtenerEntrenadores().Find(e => e.Id == usuario.EntrenadorAsignadoId);
            if (ent is EntrenadorPersonal ep && !ep.ClientesAsignadosIds.Contains(usuario.Id))
            {
                ep.ClientesAsignadosIds.Add(usuario.Id);
                _repositorio.GuardarEntrenador(ep);
            }
        }

        _repositorio.GuardarUsuario(usuario);
        return (true, "Usuario guardado exitosamente.");
    }

    public (bool Exito, string Mensaje) ActualizarMetasYMedicion(
        UsuarioBasico usuario,
        Entrenador entrenador,
        double pesoKg,
        double alturaM,
        double grasaActual,
        double musculoActual,
        string objetivoFitness,
        double pesoObjetivo,
        double grasaObjetivo,
        double musculoObjetivo,
        int frecuenciaSemanal,
        string observaciones = "")
    {
        if (pesoKg <= 20 || pesoKg > 350 || alturaM <= 0.8 || alturaM > 2.5)
        {
            return (false, "Peso o estatura fuera de rango valido.");
        }

        if (!entrenador.PuedePersonalizarMetasCliente() &&
            !string.IsNullOrWhiteSpace(usuario.EntrenadorAsignadoId) &&
            usuario.EntrenadorAsignadoId != entrenador.Id)
        {
            return (false, "Un Entrenador de Gimnasio no puede modificar metas privadas de un cliente asignado a un Entrenador Personal.");
        }

        usuario.PesoKg = pesoKg;
        usuario.AlturaM = alturaM;
        usuario.PorcentajeGrasaActual = grasaActual;
        usuario.PorcentajeMusculoActual = musculoActual;
        usuario.ActualizarIMC();

        if (entrenador.PuedePersonalizarMetasCliente() || string.IsNullOrWhiteSpace(usuario.EntrenadorAsignadoId))
        {
            usuario.ObjetivoFitness = string.IsNullOrWhiteSpace(objetivoFitness) ? usuario.ObjetivoFitness : objetivoFitness;
            usuario.PesoObjetivoKg = pesoObjetivo > 20 ? pesoObjetivo : usuario.PesoObjetivoKg;
            usuario.GrasaObjetivoPct = grasaObjetivo > 3 ? grasaObjetivo : usuario.GrasaObjetivoPct;
            usuario.MusculoObjetivoPct = musculoObjetivo > 10 ? musculoObjetivo : usuario.MusculoObjetivoPct;
            usuario.FrecuenciaSemanalObjetivo = Math.Clamp(frecuenciaSemanal, 1, 7);
        }

        usuario.HistorialMediciones.Insert(0, new Medicion
        {
            Fecha = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            PesoKg = pesoKg,
            AlturaM = alturaM,
            PorcentajeGrasa = grasaActual,
            PorcentajeMusculo = musculoActual,
            IMC = usuario.IMC,
            Observaciones = string.IsNullOrWhiteSpace(observaciones)
                ? $"Evaluacion registrada por {entrenador.NombreCompleto} ({objetivoFitness})"
                : observaciones
        });

        _repositorio.GuardarUsuario(usuario);
        return (true, "Metricas, objetivos y medicion historica actualizados correctamente.");
    }

    public (bool Exito, string Mensaje) MarcarNotificacionLeida(Persona persona, string notificacionId)
    {
        var lista = ObtenerListaNotificaciones(persona);
        var notif = lista.Find(n => n.Id == notificacionId);
        if (notif == null)
        {
            return (false, "Notificacion no encontrada.");
        }

        notif.Leida = true;
        PersistirPersona(persona);
        return (true, "Notificacion marcada como leida.");
    }

    public (bool Exito, string Mensaje) EliminarNotificacion(Persona persona, string notificacionId)
    {
        var lista = ObtenerListaNotificaciones(persona);
        var notif = lista.Find(n => n.Id == notificacionId);
        if (notif == null)
        {
            return (false, "Notificacion no encontrada.");
        }

        lista.Remove(notif);
        PersistirPersona(persona);
        return (true, "Notificacion eliminada correctamente.");
    }

    public int EliminarNotificacionesLeidas(Persona persona)
    {
        var lista = ObtenerListaNotificaciones(persona);
        var eliminadas = lista.RemoveAll(n => n.Leida);
        if (eliminadas > 0)
        {
            PersistirPersona(persona);
        }
        return eliminadas;
    }

    public bool EliminarUsuario(string usuarioId)
    {
        if (string.IsNullOrWhiteSpace(usuarioId)) return false;
        _repositorio.EliminarUsuario(usuarioId);
        return true;
    }

    public (bool Exito, string Mensaje) CambiarEstadoUsuario(string usuarioId, string nuevoEstado)
    {
        var usuario = _repositorio.ObtenerUsuarios().Find(u => u.Id == usuarioId);
        if (usuario == null)
        {
            return (false, "El usuario seleccionado no existe.");
        }

        usuario.Estado = nuevoEstado;
        _repositorio.GuardarUsuario(usuario);
        return (true, $"El estado del miembro '{usuario.NombreCompleto}' ahora es '{nuevoEstado}'.");
    }

    public (bool Exito, string Mensaje) CambiarRolUsuario(string usuarioId, string nuevoRol)
    {
        var usuario = _repositorio.ObtenerUsuarios().Find(u => u.Id == usuarioId);
        if (usuario == null)
        {
            return (false, "El usuario especificado no fue localizado.");
        }

        usuario.Rol = nuevoRol;
        _repositorio.GuardarUsuario(usuario);
        return (true, $"El rol de '{usuario.NombreCompleto}' fue asignado como '{nuevoRol}'.");
    }

    private static List<Notificacion> ObtenerListaNotificaciones(Persona persona)
    {
        return persona switch
        {
            UsuarioBasico ub => ub.Notificaciones,
            Entrenador ent => ent.Notificaciones,
            _ => new List<Notificacion>()
        };
    }

    private void PersistirPersona(Persona persona)
    {
        if (persona is UsuarioBasico ub)
        {
            _repositorio.GuardarUsuario(ub);
        }
        else if (persona is Entrenador ent)
        {
            _repositorio.GuardarEntrenador(ent);
        }
    }
}
