using System.Globalization;
using FitCR.Data;
using FitCR.Models;

namespace FitCR.Controllers;

/// <summary>
/// Controlador para la gestion, autenticacion, metas fisicas y notificaciones de usuarios y entrenadores.
/// </summary>
public class UsuarioController
{
    private readonly IFitRepository _repositorio;

    /// <summary>
    /// Inicializa el controlador de usuarios con el repositorio especificado.
    /// </summary>
    public UsuarioController(IFitRepository? repositorio = null)
    {
        _repositorio = repositorio ?? FitDataService.Instancia;
    }

    /// <summary>
    /// Obtiene los miembros registrados aplicando un filtro opcional por nombre, cedula o correo.
    /// </summary>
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

    /// <summary>
    /// Lista los miembros visibles para un entrenador segun su tipo y ambito seleccionado.
    /// </summary>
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

        return baseLista.Where(u =>
            string.IsNullOrWhiteSpace(u.EntrenadorAsignadoId) ||
            u.EntrenadorAsignadoId == entrenador.Id).ToList();
    }

    /// <summary>
    /// Obtiene el listado completo de entrenadores personales y de gimnasio.
    /// </summary>
    public List<Entrenador> ListarEntrenadores()
    {
        return _repositorio.ObtenerEntrenadores();
    }

    /// <summary>
    /// Verifica que la contraseña tenga longitud minima segura y coincida con su confirmacion.
    /// </summary>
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

    /// <summary>
    /// Actualiza la contraseña de una persona validando confirmacion y limpiando la bandera de primer ingreso.
    /// </summary>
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
        else if (persona is Administrador admin)
        {
            _repositorio.GuardarAdministrador(admin);
        }

        return (true, "Contraseña actualizada y confirmada exitosamente.");
    }

    /// <summary>
    /// Autentica cualquier rol (Administrador, Entrenador o UsuarioBasico) validando estado activo.
    /// </summary>
    public (bool Exito, string Mensaje, Persona? Usuario) Autenticar(string credencial, string contrasena)
    {
        if (string.IsNullOrWhiteSpace(credencial) || string.IsNullOrWhiteSpace(contrasena))
        {
            return (false, "Debe ingresar identificacion/correo y contraseña.", null);
        }

        var entrada = credencial.Trim();
        var clave = contrasena.Trim();

        var admin = _repositorio.ObtenerAdministradores().Find(a =>
            string.Equals(a.Correo, entrada, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(a.Cedula, entrada, StringComparison.OrdinalIgnoreCase) ||
            entrada.Equals("admin", StringComparison.OrdinalIgnoreCase));

        if (admin != null)
        {
            return clave == admin.Contrasena
                ? (true, "Acceso concedido.", admin)
                : (false, "Contraseña de administrador incorrecta.", null);
        }

        var entrenador = _repositorio.ObtenerEntrenadores().Find(e =>
            string.Equals(e.Cedula, entrada, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(e.Correo, entrada, StringComparison.OrdinalIgnoreCase));

        if (entrenador != null)
        {
            if (!string.Equals(entrenador.Estado, "Activo", StringComparison.OrdinalIgnoreCase))
            {
                return (false, $"La cuenta del entrenador esta '{entrenador.Estado}'.", null);
            }
            return clave == entrenador.Contrasena
                ? (true, "Acceso concedido.", entrenador)
                : (false, "Contraseña incorrecta para el entrenador.", null);
        }

        var usuario = _repositorio.ObtenerUsuarios().Find(u =>
            string.Equals(u.Cedula, entrada, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(u.Correo, entrada, StringComparison.OrdinalIgnoreCase));

        if (usuario == null)
        {
            return (false, "No se encontro ninguna cuenta con la credencial ingresada.", null);
        }

        if (!string.Equals(usuario.Estado, "Activo", StringComparison.OrdinalIgnoreCase))
        {
            return (false, $"Su cuenta se encuentra en estado '{usuario.Estado}'. Contacte al administrador.", null);
        }

        return clave == usuario.Contrasena
            ? (true, "Acceso concedido.", usuario)
            : (false, "Contraseña incorrecta para el miembro.", null);
    }

    /// <summary>
    /// Permite al Administrador restablecer la contraseña a una clave temporal y exigir cambio al primer inicio.
    /// </summary>
    public (bool Exito, string Mensaje) ResetearContrasenaPorAdmin(string usuarioId, string claveTemporal = "Temporal123!")
    {
        if (string.IsNullOrWhiteSpace(claveTemporal) || claveTemporal.Length < 6)
        {
            return (false, "La clave temporal debe tener al menos 6 caracteres.");
        }

        var usuario = _repositorio.ObtenerUsuarios().Find(u => u.Id == usuarioId);
        if (usuario != null)
        {
            usuario.Contrasena = claveTemporal;
            usuario.RequiereCambioContrasena = true;
            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = "Restablecimiento de Contraseña",
                Mensaje = "El administrador ha restablecido tu clave. Al proximo inicio deberas definir y confirmar una nueva contraseña."
            });
            _repositorio.GuardarUsuario(usuario);
            return (true, $"Contraseña de '{usuario.NombreCompleto}' restablecida. Debera confirmarla en su proximo inicio.");
        }

        var entrenador = _repositorio.ObtenerEntrenadores().Find(e => e.Id == usuarioId);
        if (entrenador != null)
        {
            entrenador.Contrasena = claveTemporal;
            entrenador.RequiereCambioContrasena = true;
            _repositorio.GuardarEntrenador(entrenador);
            return (true, $"Contraseña de entrenador '{entrenador.NombreCompleto}' restablecida.");
        }

        return (false, "Usuario no encontrado.");
    }

    /// <summary>
    /// Desactiva la cuenta de un miembro impidiendo su ingreso al sistema.
    /// </summary>
    public (bool Exito, string Mensaje) DesactivarUsuario(string usuarioId) => CambiarEstadoUsuario(usuarioId, "Inactivo");

    /// <summary>
    /// Reactiva la cuenta de un miembro para permitir su acceso normal.
    /// </summary>
    public (bool Exito, string Mensaje) ActivarUsuario(string usuarioId) => CambiarEstadoUsuario(usuarioId, "Activo");

    /// <summary>
    /// Valida y guarda un entrenador personal o de gimnasio en la base de datos.
    /// </summary>
    public (bool EsValido, string Mensaje) GuardarEntrenador(Entrenador entrenador)
    {
        if (string.IsNullOrWhiteSpace(entrenador.Nombre) || string.IsNullOrWhiteSpace(entrenador.Apellidos))
            return (false, "El nombre y los apellidos del entrenador son obligatorios.");

        if (string.IsNullOrWhiteSpace(entrenador.Cedula) || string.IsNullOrWhiteSpace(entrenador.Correo))
            return (false, "La cedula y el correo del entrenador son obligatorios.");

        if (string.IsNullOrWhiteSpace(entrenador.Id))
        {
            entrenador.Id = $"ENT-{DateTime.Now.Ticks % 10000}";
        }

        _repositorio.GuardarEntrenador(entrenador);
        return (true, $"Entrenador '{entrenador.NombreCompleto}' guardado correctamente.");
    }

    /// <summary>
    /// Cambia el estado operativo (Activo/Inactivo) de un entrenador.
    /// </summary>
    public (bool Exito, string Mensaje) CambiarEstadoEntrenador(string entrenadorId, string nuevoEstado)
    {
        var ent = _repositorio.ObtenerEntrenadores().Find(e => e.Id == entrenadorId);
        if (ent == null)
        {
            return (false, "El entrenador seleccionado no existe.");
        }

        ent.Estado = nuevoEstado;
        _repositorio.GuardarEntrenador(ent);
        return (true, $"El estado del entrenador '{ent.NombreCompleto}' ahora es '{nuevoEstado}'.");
    }

    /// <summary>
    /// Asigna un entrenador personal a un miembro y sincroniza su cartera de clientes.
    /// </summary>
    public (bool Exito, string Mensaje) AsignarEntrenadorAUsuario(string usuarioId, string? entrenadorId)
    {
        var usuario = _repositorio.ObtenerUsuarios().Find(u => u.Id == usuarioId);
        if (usuario == null)
        {
            return (false, "Usuario no encontrado.");
        }

        var anteriorId = usuario.EntrenadorAsignadoId;
        var nuevoId = string.IsNullOrWhiteSpace(entrenadorId) ? null : entrenadorId.Trim();
        usuario.EntrenadorAsignadoId = nuevoId;

        var entrenadores = _repositorio.ObtenerEntrenadores();
        if (!string.IsNullOrWhiteSpace(anteriorId) && !string.Equals(anteriorId, nuevoId, StringComparison.OrdinalIgnoreCase))
        {
            var entAnterior = entrenadores.Find(e => e.Id == anteriorId);
            if (entAnterior != null)
            {
                if (entAnterior is EntrenadorPersonal epAnt)
                {
                    epAnt.ClientesAsignadosIds.Remove(usuario.Id);
                }
                entAnterior.Notificaciones.Insert(0, new Notificacion
                {
                    Titulo = $"Cambio de entrenador asignado: {usuario.NombreCompleto}",
                    Mensaje = "El miembro actualizo su asignacion de entrenador en el gimnasio."
                });
                _repositorio.GuardarEntrenador(entAnterior);
            }
        }

        string nombreNuevo = "Sin entrenador asignado (Sala)";
        if (!string.IsNullOrWhiteSpace(nuevoId))
        {
            var ent = entrenadores.Find(e => e.Id == nuevoId);
            if (ent == null)
            {
                return (false, "El entrenador seleccionado no existe.");
            }

            if (!string.Equals(anteriorId, nuevoId, StringComparison.OrdinalIgnoreCase) && !ent.AceptaNuevosMiembros)
            {
                return (false, $"El entrenador {ent.NombreCompleto} no esta aceptando nuevos usuarios en este momento.");
            }

            if (ent is EntrenadorPersonal epLimit &&
                !epLimit.ClientesAsignadosIds.Contains(usuario.Id) &&
                epLimit.LimiteClientesParticulares > 0 &&
                epLimit.ClientesAsignadosIds.Count >= epLimit.LimiteClientesParticulares)
            {
                return (false, $"El entrenador {ent.NombreCompleto} alcanzo su limite maximo de clientes particulares ({epLimit.ClientesAsignadosIds.Count}/{epLimit.LimiteClientesParticulares}).");
            }

            nombreNuevo = ent.NombreCompleto;
            if (ent is EntrenadorPersonal ep && !ep.ClientesAsignadosIds.Contains(usuario.Id))
            {
                ep.ClientesAsignadosIds.Add(usuario.Id);
            }

            if (!string.Equals(anteriorId, nuevoId, StringComparison.OrdinalIgnoreCase))
            {
                ent.Notificaciones.Insert(0, new Notificacion
                {
                    Titulo = $"Nuevo miembro asignado: {usuario.NombreCompleto}",
                    Mensaje = $"{usuario.NombreCompleto} te selecciono como su entrenador asignado ({usuario.ObjetivoFitness})."
                });
                _repositorio.GuardarEntrenador(ent);
            }
        }

        usuario.Notificaciones.Insert(0, new Notificacion
        {
            Titulo = "Actualizacion de Entrenador Asignado",
            Mensaje = $"Tu estado actual de asignacion es: {nombreNuevo}."
        });
        _repositorio.GuardarUsuario(usuario);

        return (true, $"Asignacion actualizada: {nombreNuevo}.");
    }

    /// <summary>
    /// Valida los datos obligatorios y biometria de un miembro antes de persistirlo.
    /// </summary>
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

    /// <summary>
    /// Actualiza mediciones antropometricas y adapta metas objetivo segun permisos del entrenador.
    /// </summary>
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

    /// <summary>
    /// Marca una notificacion como leida y persiste el cambio en el repositorio.
    /// </summary>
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

    /// <summary>
    /// Elimina una notificacion especifica de la bandeja de un usuario o entrenador.
    /// </summary>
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

    /// <summary>
    /// Elimina en bloque todas las notificaciones previamente marcadas como leidas.
    /// </summary>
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

    /// <summary>
    /// Elimina fisicamente un miembro por su identificador.
    /// </summary>
    public bool EliminarUsuario(string usuarioId)
    {
        if (string.IsNullOrWhiteSpace(usuarioId)) return false;
        _repositorio.EliminarUsuario(usuarioId);
        return true;
    }

    /// <summary>
    /// Cambia el estado de la membresia de un usuario (Activo, Inactivo o Bloqueado).
    /// </summary>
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

    /// <summary>
    /// Permite al entrenador definir su disponibilidad, limite de clientes particulares y horario laboral.
    /// </summary>
    public (bool Exito, string Mensaje) ActualizarDisponibilidadEntrenador(
        Entrenador entrenador,
        bool aceptaNuevosMiembros,
        bool aceptaRutinasPersonalizadas,
        string? horaEntrada = null,
        string? horaSalida = null,
        string? diasLaborales = null,
        int? limiteClientesParticulares = null)
    {
        if (!string.Equals(entrenador.Estado, "Activo", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Solo un entrenador activo puede modificar su disponibilidad.");
        }

        if (limiteClientesParticulares.HasValue && (limiteClientesParticulares.Value < 0 || limiteClientesParticulares.Value > 100))
        {
            return (false, "El limite de clientes particulares debe estar entre 0 y 100.");
        }

        var entrada = string.IsNullOrWhiteSpace(horaEntrada) ? entrenador.HoraEntradaTrabajo : horaEntrada.Trim();
        var salida = string.IsNullOrWhiteSpace(horaSalida) ? entrenador.HoraSalidaTrabajo : horaSalida.Trim();
        if (!TimeSpan.TryParseExact(entrada, @"hh\:mm", CultureInfo.InvariantCulture, out var tsEnt) ||
            !TimeSpan.TryParseExact(salida, @"hh\:mm", CultureInfo.InvariantCulture, out var tsSal) ||
            tsSal <= tsEnt)
        {
            return (false, "Indique horas de trabajo validas en formato HH:mm donde la salida sea posterior a la entrada.");
        }

        entrenador.AceptaNuevosMiembros = aceptaNuevosMiembros;
        entrenador.AceptaRutinasPersonalizadas = aceptaRutinasPersonalizadas;
        entrenador.HoraEntradaTrabajo = entrada;
        entrenador.HoraSalidaTrabajo = salida;
        if (limiteClientesParticulares.HasValue)
        {
            entrenador.LimiteClientesParticulares = limiteClientesParticulares.Value;
        }
        if (!string.IsNullOrWhiteSpace(diasLaborales))
        {
            entrenador.DiasLaborales = diasLaborales.Trim();
        }

        _repositorio.GuardarEntrenador(entrenador);
        return (true, $"Disponibilidad y horario actualizados: {entrenador.ObtenerDisponibilidadTexto()}.");
    }

    /// <summary>
    /// Permite al entrenador aceptar o rechazar la solicitud de clase/rutina particular de un miembro respetando su limite configurado.
    /// </summary>
    public (bool Exito, string Mensaje) ResponderSolicitudParticular(
        string usuarioId,
        Entrenador entrenador,
        bool aceptar,
        string? motivoRechazo = null)
    {
        var usuario = _repositorio.ObtenerUsuarios().Find(u => u.Id == usuarioId);
        if (usuario == null)
        {
            return (false, "Usuario no encontrado.");
        }

        if (aceptar)
        {
            if (!entrenador.AceptaRutinasPersonalizadas)
            {
                return (false, "Actualmente tienes desactivada la recepcion de rutinas personalizadas.");
            }

            if (entrenador is EntrenadorPersonal ep &&
                !ep.ClientesAsignadosIds.Contains(usuario.Id) &&
                ep.LimiteClientesParticulares > 0 &&
                ep.ClientesAsignadosIds.Count >= ep.LimiteClientesParticulares)
            {
                return (false, $"Has alcanzado tu limite maximo de clientes particulares ({ep.ClientesAsignadosIds.Count}/{ep.LimiteClientesParticulares}). Aumenta tu limite o rechaza la solicitud.");
            }

            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = $"Solicitud Aceptada por {entrenador.NombreCompleto}",
                Mensaje = $"{entrenador.NombreCompleto} acepto tu solicitud de rutina/clase particular ({usuario.ObjetivoFitness}, horario {usuario.HorarioPreferidoEntreno})."
            });
            _repositorio.GuardarUsuario(usuario);
            return (true, $"Solicitud de {usuario.NombreCompleto} aceptada. Ahora puedes crear o asignar su rutina.");
        }

        usuario.SolicitudRutinaPendiente = false;
        usuario.EntrenadorSolicitudId = null;
        var motivo = string.IsNullOrWhiteSpace(motivoRechazo)
            ? "Sin cupo o disponibilidad horaria."
            : motivoRechazo.Trim();

        usuario.Notificaciones.Insert(0, new Notificacion
        {
            Titulo = $"Solicitud Rechazada por {entrenador.NombreCompleto}",
            Mensaje = $"{entrenador.NombreCompleto} no pudo tomar tu solicitud particular. Motivo: {motivo}"
        });
        _repositorio.GuardarUsuario(usuario);

        return (true, $"Solicitud de {usuario.NombreCompleto} rechazada y notificada al usuario.");
    }

    /// <summary>
    /// Registra el objetivo fitness y comentarios del miembro, y envia la solicitud de rutina a un entrenador especifico o de forma global.
    /// </summary>
    public (bool Exito, string Mensaje) SolicitarRutinaPersonalizada(
        UsuarioBasico usuario,
        string objetivo,
        int frecuenciaSemanal,
        double pesoObjetivoKg,
        string notaCliente = "",
        string? entrenadorDestinoId = null,
        string? horarioPreferido = null)
    {
        if (!string.Equals(usuario.Estado, "Activo", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Su cuenta debe estar activa para enviar solicitudes de rutina.");
        }

        if (string.IsNullOrWhiteSpace(objetivo))
        {
            return (false, "Debe seleccionar su objetivo principal en el gimnasio.");
        }

        if (frecuenciaSemanal < 1 || frecuenciaSemanal > 7)
        {
            return (false, "La frecuencia semanal debe ubicarse entre 1 y 7 dias.");
        }

        if (pesoObjetivoKg <= 20 || pesoObjetivoKg >= 350)
        {
            return (false, "Indique un peso meta valido en kilogramos.");
        }

        var esDirecta = !string.IsNullOrWhiteSpace(entrenadorDestinoId);
        Entrenador? entrenadorDestino = null;
        if (esDirecta)
        {
            entrenadorDestino = _repositorio.ObtenerEntrenadores().Find(e =>
                e.Id == entrenadorDestinoId!.Trim() &&
                string.Equals(e.Estado, "Activo", StringComparison.OrdinalIgnoreCase));
            if (entrenadorDestino == null)
            {
                return (false, "El entrenador seleccionado no existe o no se encuentra activo.");
            }

            if (!entrenadorDestino.AceptaRutinasPersonalizadas)
            {
                return (false, $"El entrenador {entrenadorDestino.NombreCompleto} no esta recibiendo solicitudes de rutinas personalizadas en este momento.");
            }
        }

        usuario.ObjetivoFitness = objetivo.Trim();
        usuario.FrecuenciaSemanalObjetivo = frecuenciaSemanal;
        usuario.PesoObjetivoKg = Math.Round(pesoObjetivoKg, 1);
        usuario.NotaObjetivoCliente = (notaCliente ?? string.Empty).Trim();
        if (!string.IsNullOrWhiteSpace(horarioPreferido))
        {
            usuario.HorarioPreferidoEntreno = horarioPreferido.Trim();
        }
        usuario.SolicitudRutinaPendiente = true;
        usuario.EntrenadorSolicitudId = entrenadorDestino?.Id;

        var detalleNota = string.IsNullOrWhiteSpace(usuario.NotaObjetivoCliente)
            ? $"Horario preferido: {usuario.HorarioPreferidoEntreno}."
            : $"Horario preferido: {usuario.HorarioPreferidoEntreno}. Comentarios: {usuario.NotaObjetivoCliente}";

        if (entrenadorDestino != null)
        {
            usuario.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = $"Solicitud Directa de Rutina ({usuario.ObjetivoFitness})",
                Mensaje = $"Enviada directamente a {entrenadorDestino.NombreCompleto} ({usuario.FrecuenciaSemanalObjetivo} dias/sem, peso meta {usuario.PesoObjetivoKg:F1} kg). {detalleNota}"
            });
            _repositorio.GuardarUsuario(usuario);

            entrenadorDestino.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = $"Solicitud Directa de Rutina para Ti: {usuario.NombreCompleto}",
                Mensaje = $"Objetivo: {usuario.ObjetivoFitness} | {usuario.FrecuenciaSemanalObjetivo} dias/sem | Peso meta: {usuario.PesoObjetivoKg:F1} kg. {detalleNota}"
            });
            _repositorio.GuardarEntrenador(entrenadorDestino);

            return (true, $"Solicitud enviada directamente a {entrenadorDestino.NombreCompleto}.");
        }

        var entrenadoresActivos = _repositorio.ObtenerEntrenadores()
            .Where(e => string.Equals(e.Estado, "Activo", StringComparison.OrdinalIgnoreCase) && e.AceptaRutinasPersonalizadas)
            .ToList();

        if (entrenadoresActivos.Count == 0)
        {
            return (false, "Actualmente no hay entrenadores disponibles aceptando solicitudes de rutinas personalizadas.");
        }

        usuario.Notificaciones.Insert(0, new Notificacion
        {
            Titulo = $"Objetivo Global enviado: {usuario.ObjetivoFitness}",
            Mensaje = $"Se notifico a los entrenadores disponibles ({usuario.FrecuenciaSemanalObjetivo} dias/semana, peso meta {usuario.PesoObjetivoKg:F1} kg). {detalleNota}"
        });
        _repositorio.GuardarUsuario(usuario);

        foreach (var ent in entrenadoresActivos)
        {
            var esAsignado = !string.IsNullOrWhiteSpace(usuario.EntrenadorAsignadoId) &&
                             usuario.EntrenadorAsignadoId == ent.Id;
            ent.Notificaciones.Insert(0, new Notificacion
            {
                Titulo = esAsignado
                    ? $"Solicitud Prioritaria de Rutina (Cliente Asignado): {usuario.NombreCompleto}"
                    : $"Nueva Solicitud Global de Rutina: {usuario.NombreCompleto}",
                Mensaje = $"Objetivo: {usuario.ObjetivoFitness} | {usuario.FrecuenciaSemanalObjetivo} dias/sem | Peso meta: {usuario.PesoObjetivoKg:F1} kg. {detalleNota}"
            });
            _repositorio.GuardarEntrenador(ent);
        }

        return (true, $"Objetivo '{usuario.ObjetivoFitness}' enviado de forma global a {entrenadoresActivos.Count} entrenador(es).");
    }

    /// <summary>
    /// Reasigna el rol de acceso de un miembro registrado.
    /// </summary>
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
