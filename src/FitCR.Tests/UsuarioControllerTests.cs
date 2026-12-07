using System.Globalization;
using FitCR.Controllers;
using FitCR.Models;
using Xunit;

namespace FitCR.Tests;

public class UsuarioControllerTests
{
    private static (RepositorioMemoriaFake Repo, UsuarioController Ctrl) CrearEscenario()
    {
        var repo = new RepositorioMemoriaFake();
        repo.Administradores.Add(new Administrador
        {
            Id = "ADM-01",
            Cedula = "1-0000-0000",
            Correo = "admin@fitcr.com",
            Nombre = "Admin",
            Apellidos = "General",
            Contrasena = "FitCR2026!"
        });
        repo.Entrenadores.Add(new EntrenadorPersonal
        {
            Id = "ENT-P1",
            Nombre = "Marcos",
            Apellidos = "Valverde",
            Correo = "marcos@fitcr.com",
            Cedula = "3-0321-0789",
            Contrasena = "FitCR2026!"
        });
        repo.Entrenadores.Add(new EntrenadorGimnasio
        {
            Id = "ENT-G1",
            Nombre = "Roberto",
            Apellidos = "Castillo",
            Correo = "roberto@fitcr.com",
            Cedula = "2-0450-0123",
            Turno = "Matutino",
            Contrasena = "FitCR2026!"
        });
        repo.Usuarios.Add(new UsuarioBasico
        {
            Id = "USR-1",
            Nombre = "Carlos",
            Apellidos = "Mora",
            Cedula = "1-1111-0001",
            Correo = "carlos@fitcr.com",
            Edad = 25,
            PesoKg = 75,
            AlturaM = 1.75,
            EntrenadorAsignadoId = "ENT-P1",
            Estado = "Activo",
            Contrasena = "FitCR2026!"
        });
        repo.Usuarios.Add(new UsuarioBasico
        {
            Id = "USR-2",
            Nombre = "Laura",
            Apellidos = "Solis",
            Cedula = "1-1111-0002",
            Correo = "laura@fitcr.com",
            Edad = 28,
            PesoKg = 60,
            AlturaM = 1.65,
            Estado = "Inactivo",
            Contrasena = "FitCR2026!"
        });

        return (repo, new UsuarioController(repo));
    }

    [Fact]
    public void Autenticar_ValidaTodosLosRolesYEstados()
    {
        var (_, ctrl) = CrearEscenario();

        Assert.True(ctrl.Autenticar("admin@fitcr.com", "FitCR2026!").Exito);
        Assert.False(ctrl.Autenticar("admin@fitcr.com", "Wrong").Exito);
        Assert.True(ctrl.Autenticar("marcos@fitcr.com", "FitCR2026!").Exito);
        Assert.True(ctrl.Autenticar("1-1111-0001", "FitCR2026!").Exito);
        Assert.False(ctrl.Autenticar("1-1111-0002", "FitCR2026!").Exito);
        Assert.False(ctrl.Autenticar("noexiste@fitcr.com", "FitCR2026!").Exito);
        Assert.False(ctrl.Autenticar("", "").Exito);
    }

    [Fact]
    public void ValidarContrasenaYConfirmacion_ExigeCoincidenciaYLongitud()
    {
        Assert.False(UsuarioController.ValidarContrasenaYConfirmacion("123", "123").EsValida);
        Assert.False(UsuarioController.ValidarContrasenaYConfirmacion("Abc123!", "Abc999!").EsValida);
        Assert.True(UsuarioController.ValidarContrasenaYConfirmacion("Segura2026!", "Segura2026!").EsValida);
    }

    [Fact]
    public void ResetearYPrimerInicio_RequiereCambioYLoLimpiaAlConfirmar()
    {
        var (repo, ctrl) = CrearEscenario();

        var resReset = ctrl.ResetearContrasenaPorAdmin("USR-1", "Temp2026!");
        Assert.True(resReset.Exito);

        var usuario = repo.Usuarios[0];
        Assert.True(usuario.RequiereCambioContrasena);

        var cambioFallido = ctrl.CambiarContrasenaConConfirmacion(usuario, "ClaveNueva1", "Distinta2");
        Assert.False(cambioFallido.Exito);
        Assert.True(usuario.RequiereCambioContrasena);

        var cambioOk = ctrl.CambiarContrasenaConConfirmacion(usuario, "MiClaveNueva1!", "MiClaveNueva1!");
        Assert.True(cambioOk.Exito);
        Assert.False(usuario.RequiereCambioContrasena);
        Assert.Equal("MiClaveNueva1!", usuario.Contrasena);
    }

    [Fact]
    public void DesactivarYActivarUsuario_ActualizaEstado()
    {
        var (repo, ctrl) = CrearEscenario();

        Assert.True(ctrl.DesactivarUsuario("USR-1").Exito);
        Assert.Equal("Inactivo", repo.Usuarios[0].Estado);
        Assert.False(ctrl.Autenticar("1-1111-0001", "FitCR2026!").Exito);

        Assert.True(ctrl.ActivarUsuario("USR-1").Exito);
        Assert.Equal("Activo", repo.Usuarios[0].Estado);
        Assert.True(ctrl.Autenticar("1-1111-0001", "FitCR2026!").Exito);
    }

    [Fact]
    public void ActualizarMetasYMedicion_RespetaPermisosDeEntrenadorYRegistraHistorial()
    {
        var (repo, ctrl) = CrearEscenario();
        var personal = (EntrenadorPersonal)repo.Entrenadores[0];
        var gimnasio = (EntrenadorGimnasio)repo.Entrenadores[1];
        var clientePrivado = repo.Usuarios[0];
        var clienteSala = repo.Usuarios[1];

        var denegado = ctrl.ActualizarMetasYMedicion(clientePrivado, gimnasio, 74, 1.75, 19, 36, "Fuerza", 72, 15, 40, 5);
        Assert.False(denegado.Exito);

        var okPersonal = ctrl.ActualizarMetasYMedicion(clientePrivado, personal, 74, 1.75, 19, 36, "Hipertrofia", 78, 15, 41, 5, "Progreso optimo");
        Assert.True(okPersonal.Exito);
        Assert.Equal("Hipertrofia", clientePrivado.ObjetivoFitness);
        Assert.Single(clientePrivado.HistorialMediciones);

        var okSala = ctrl.ActualizarMetasYMedicion(clienteSala, gimnasio, 59, 1.65, 22, 33, "Resistencia", 58, 19, 36, 4);
        Assert.True(okSala.Exito);
    }

    [Fact]
    public void Notificaciones_PermiteMarcarLeidaYEliminar()
    {
        var (repo, ctrl) = CrearEscenario();
        var u = repo.Usuarios[0];
        u.Notificaciones.Add(new Notificacion { Id = "N-1", Titulo = "Aviso 1", Mensaje = "Texto 1" });
        u.Notificaciones.Add(new Notificacion { Id = "N-2", Titulo = "Aviso 2", Mensaje = "Texto 2" });

        Assert.True(ctrl.MarcarNotificacionLeida(u, "N-1").Exito);
        Assert.True(u.Notificaciones[0].Leida);

        Assert.Equal(1, ctrl.EliminarNotificacionesLeidas(u));
        Assert.Single(u.Notificaciones);
        Assert.True(ctrl.EliminarNotificacion(u, "N-2").Exito);
        Assert.Empty(u.Notificaciones);
    }

    [Fact]
    public void ValidarYGuardarUsuario_ValidaCamposYFiltraEntrenadores()
    {
        var (repo, ctrl) = CrearEscenario();
        var invalido = new UsuarioBasico { Nombre = "" };
        Assert.False(ctrl.ValidarYGuardarUsuario(invalido).EsValido);

        var nuevo = new UsuarioBasico
        {
            Nombre = "Sofia",
            Apellidos = "Chacon",
            Cedula = "1-9999-0001",
            Correo = "sofia@fitcr.com",
            Edad = 24,
            PesoKg = 56,
            AlturaM = 1.62,
            EntrenadorAsignadoId = "ENT-P1",
            FechaRegistro = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        };
        Assert.True(ctrl.ValidarYGuardarUsuario(nuevo).EsValido);
        Assert.Single(ctrl.ListarUsuarios("Sofia"));

        var entPersonal = (EntrenadorPersonal)repo.Entrenadores[0];
        var entGimnasio = (EntrenadorGimnasio)repo.Entrenadores[1];
        var misClientes = ctrl.ListarMiembrosParaEntrenador(entPersonal, true);
        Assert.Equal(2, misClientes.Count);
        Assert.True(ctrl.ListarMiembrosParaEntrenador(entPersonal, false).Count >= 2);
        Assert.Single(ctrl.ListarMiembrosParaEntrenador(entGimnasio, true));

        Assert.True(ctrl.AsignarEntrenadorAUsuario("USR-2", "ENT-P1").Exito);
        Assert.False(ctrl.AsignarEntrenadorAUsuario("NO-EXISTE", "ENT-P1").Exito);
        Assert.True(ctrl.CambiarRolUsuario("USR-2", "EntrenadorGimnasio").Exito);
        Assert.False(ctrl.CambiarRolUsuario("NO-EXISTE", "Admin").Exito);
        Assert.False(ctrl.CambiarEstadoUsuario("NO-EXISTE", "Activo").Exito);
        Assert.False(ctrl.EliminarUsuario(""));
        Assert.True(ctrl.EliminarUsuario("USR-2"));
    }

    [Fact]
    public void ValidacionesBordeYCambioClaveRoles_CubrenTodasLasRamas()
    {
        var (repo, ctrl) = CrearEscenario();

        Assert.False(ctrl.ValidarYGuardarUsuario(new UsuarioBasico { Nombre = "A", Apellidos = "" }).EsValido);
        Assert.False(ctrl.ValidarYGuardarUsuario(new UsuarioBasico { Nombre = "A", Apellidos = "B", Cedula = "" }).EsValido);
        Assert.False(ctrl.ValidarYGuardarUsuario(new UsuarioBasico { Nombre = "A", Apellidos = "B", Cedula = "1", Edad = 5 }).EsValido);
        Assert.False(ctrl.ValidarYGuardarUsuario(new UsuarioBasico { Nombre = "A", Apellidos = "B", Cedula = "1", Edad = 20, PesoKg = 10 }).EsValido);
        Assert.False(ctrl.ValidarYGuardarUsuario(new UsuarioBasico { Nombre = "A", Apellidos = "B", Cedula = "1", Edad = 20, PesoKg = 70, AlturaM = 0.2 }).EsValido);

        var admin = repo.Administradores[0];
        var trainer = repo.Entrenadores[0];
        Assert.True(ctrl.CambiarContrasenaConConfirmacion(admin, "Admin2026!", "Admin2026!").Exito);
        Assert.True(ctrl.CambiarContrasenaConConfirmacion(trainer, "Train2026!", "Train2026!").Exito);
        Assert.True(ctrl.ResetearContrasenaPorAdmin("ENT-P1", "TempEnt2026!").Exito);
        Assert.False(ctrl.ResetearContrasenaPorAdmin("NO-EXISTE", "TempEnt2026!").Exito);
        Assert.False(ctrl.ResetearContrasenaPorAdmin("USR-1", "123").Exito);
        Assert.False(ctrl.MarcarNotificacionLeida(repo.Usuarios[0], "INEXISTENTE").Exito);
        Assert.False(ctrl.EliminarNotificacion(repo.Usuarios[0], "INEXISTENTE").Exito);

        var nuevoEnt = new EntrenadorGimnasio
        {
            Nombre = "Laura",
            Apellidos = "Salas",
            Cedula = "1-2222-3333",
            Correo = "laura.salas@fitcr.com",
            Turno = "Vespertino"
        };
        Assert.True(ctrl.GuardarEntrenador(nuevoEnt).EsValido);
        Assert.False(ctrl.GuardarEntrenador(new EntrenadorPersonal()).EsValido);
        Assert.True(ctrl.CambiarEstadoEntrenador(nuevoEnt.Id, "Inactivo").Exito);
        Assert.False(ctrl.CambiarEstadoEntrenador("NO-EXISTE", "Activo").Exito);

        var miembro = repo.Usuarios[0];
        var ent1 = repo.Entrenadores[0];
        var ent2 = repo.Entrenadores[1];

        // Cambio de entrenador asignado notificando al anterior, al nuevo y al miembro
        Assert.True(ctrl.AsignarEntrenadorAUsuario(miembro.Id, ent2.Id).Exito);
        Assert.Equal(ent2.Id, miembro.EntrenadorAsignadoId);
        Assert.Contains("Cambio de entrenador", ent1.Notificaciones[0].Titulo);
        Assert.Contains("Nuevo miembro asignado", ent2.Notificaciones[0].Titulo);

        // Solicitud directa a un entrenador especifico
        var solDirecta = ctrl.SolicitarRutinaPersonalizada(miembro, "Resistencia", 4, 72.0, "Sin impacto en rodilla", ent1.Id);
        Assert.True(solDirecta.Exito);
        Assert.Equal(ent1.Id, miembro.EntrenadorSolicitudId);
        Assert.Contains("Solicitud Directa", ent1.Notificaciones[0].Titulo);
        Assert.False(ctrl.SolicitarRutinaPersonalizada(miembro, "Fuerza", 4, 75, "", "ENT-NO-EXISTE").Exito);

        // Solicitud global a todos los entrenadores
        Assert.True(ctrl.AsignarEntrenadorAUsuario(miembro.Id, ent1.Id).Exito);
        var sol = ctrl.SolicitarRutinaPersonalizada(miembro, "Fuerza", 5, 76.5, "Enfoque en pierna y espalda");
        Assert.True(sol.Exito);
        Assert.Null(miembro.EntrenadorSolicitudId);
        Assert.True(miembro.SolicitudRutinaPendiente);
        Assert.Equal("Fuerza", miembro.ObjetivoFitness);
        Assert.Contains("Solicitud Prioritaria", ent1.Notificaciones[0].Titulo);
        Assert.Contains("Nueva Solicitud Global", ent2.Notificaciones[0].Titulo);
        Assert.False(ctrl.SolicitarRutinaPersonalizada(miembro, "Fuerza", 0, 76.5).Exito);

        // Disponibilidad del entrenador, limite particular y horario laboral
        Assert.False(ctrl.ActualizarDisponibilidadEntrenador(ent2, true, true, "18:00", "08:00").Exito);
        Assert.True(ctrl.ActualizarDisponibilidadEntrenador(ent2, false, false, "07:00", "15:00", "Lunes,Martes,Miercoles", 3).Exito);
        Assert.True(ent2.TrabajaEnHorario("Martes", "08:00", "09:00"));
        Assert.False(ent2.TrabajaEnHorario("Domingo", "08:00", "09:00"));
        Assert.False(ctrl.AsignarEntrenadorAUsuario(miembro.Id, ent2.Id).Exito);
        Assert.False(ctrl.SolicitarRutinaPersonalizada(miembro, "Fuerza", 4, 75.0, "Prueba", ent2.Id).Exito);
        Assert.Contains("Sin cupo", ent2.ObtenerDisponibilidadTexto());

        // Limite de clientes particulares y aceptar/rechazar solicitud particular
        var entLimitado = (EntrenadorPersonal)ent1;
        entLimitado.ClientesAsignadosIds.AddRange(new[] { "U-A", "U-B" });
        entLimitado.LimiteClientesParticulares = 2;
        var otroCliente = repo.Usuarios[1];
        Assert.False(ctrl.ResponderSolicitudParticular(otroCliente.Id, entLimitado, true).Exito);

        entLimitado.LimiteClientesParticulares = 5;
        Assert.True(ctrl.ResponderSolicitudParticular(otroCliente.Id, entLimitado, true).Exito);
        Assert.Contains("Solicitud Aceptada", otroCliente.Notificaciones[0].Titulo);
        Assert.True(ctrl.ResponderSolicitudParticular(otroCliente.Id, entLimitado, false, "Agenda llena en ese horario").Exito);
        Assert.Contains("Solicitud Rechazada", otroCliente.Notificaciones[0].Titulo);
    }
}
