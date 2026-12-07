using System.Globalization;
using FitCR.Controllers;
using FitCR.Models;
using Xunit;

namespace FitCR.Tests;

public class RutinaControllerTests
{
    [Theory]
    [InlineData("Hipertrofia")]
    [InlineData("PerdidaGrasa")]
    [InlineData("Fuerza")]
    [InlineData("Resistencia")]
    [InlineData("Adaptacion")]
    [InlineData("Desconocido")]
    public void ConstruirVariantePorObjetivo_GeneraRutinaAdaptadaAlPesoYObjetivo(string objetivo)
    {
        var usuario = new UsuarioBasico { Id = "U1", PesoKg = 80, AlturaM = 1.75 };
        var rutina = RutinaController.ConstruirVariantePorObjetivo(usuario, objetivo, "Martes");

        Assert.NotEmpty(rutina.Ejercicios);
        Assert.True(rutina.VolumenTotalKg > 0);
        Assert.Equal("Martes", rutina.DiaSemana);
    }

    [Fact]
    public void AgregarActualizarYEliminarRutina_ValidaReglasYRetornaUltimas5()
    {
        var repo = new RepositorioMemoriaFake();
        var ctrl = new RutinaController(repo);
        var u = new UsuarioBasico { Id = "U1", Nombre = "Ana", Apellidos = "Rojas", PesoKg = 60, AlturaM = 1.65 };

        var sinNombre = new Rutina { Nombre = "" };
        Assert.False(ctrl.AgregarOActualizarRutina(u, sinNombre).EsValido);

        var sinEjercicios = new Rutina { Nombre = "Rutina Vacia" };
        Assert.False(ctrl.AgregarOActualizarRutina(u, sinEjercicios).EsValido);

        for (int i = 1; i <= 7; i++)
        {
            var rut = RutinaController.ConstruirVariantePorObjetivo(u, "Hipertrofia", "Lunes", $"Rutina {i}");
            rut.Id = $"R-{i}";
            Assert.True(ctrl.AgregarOActualizarRutina(u, rut).EsValido);
        }

        Assert.Equal(5, RutinaController.ObtenerUltimasRutinas(u, 5).Count);
        Assert.Equal(5, RutinaController.ObtenerControlAumentos(u).Count);

        var proximaVencer = new Rutina
        {
            Id = "R-VENCE",
            Nombre = "Vence Pronto",
            FechaVencimiento = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        };
        Assert.True(proximaVencer.EstaProximaAVencer(5));
        Assert.True(ctrl.EliminarRutina(u, "R-1"));
        Assert.False(ctrl.EliminarRutina(u, "INEXISTENTE"));

        var sesionReal = ctrl.RegistrarEntrenamientoReal(u, new[]
        {
            new Ejercicio { Nombre = "Sentadilla", Series = 3, Repeticiones = 8, PesoKg = 40 }
        }, 45, "Rutina Piernas", new DateTime(2026, 12, 7, 10, 30, 0, DateTimeKind.Local), "Hora Oficial Costa Rica");
        Assert.True(sesionReal.Exito);
        Assert.Equal(960, sesionReal.Sesion!.VolumenLevantadoKg);
        Assert.Equal("Rutina Piernas", sesionReal.Sesion.RutinaNombre);
        Assert.Contains("Sentadilla", sesionReal.Sesion.DetalleActividades);
        Assert.Contains("3x8", sesionReal.Sesion.DetalleActividades);
        Assert.False(ctrl.RegistrarEntrenamientoReal(u, Array.Empty<Ejercicio>(), 45).Exito);
        Assert.False(ctrl.RegistrarEntrenamientoReal(u, new[] { new Ejercicio { Series = 1, Repeticiones = 1 } }, 0).Exito);
    }

    [Fact]
    public void ObtenerRutinaDelDia_SeleccionaLaRutinaDelDiaCorrespondiente()
    {
        var u = new UsuarioBasico { Id = "U1", PesoKg = 70, AlturaM = 1.75 };
        var rLunes = RutinaController.ConstruirVariantePorObjetivo(u, "Adaptacion", "Lunes");
        var rMiercoles = RutinaController.ConstruirVariantePorObjetivo(u, "Hipertrofia", "Miercoles");
        u.Rutinas.AddRange(new[] { rLunes, rMiercoles });

        var miercoles = new DateTime(2026, 12, 9, 10, 0, 0, DateTimeKind.Local);
        var domingo = new DateTime(2026, 12, 13, 10, 0, 0, DateTimeKind.Local);

        Assert.Equal("Miercoles", RutinaController.ObtenerNombreDiaEspanol(miercoles));
        Assert.Equal(rMiercoles.Id, RutinaController.ObtenerRutinaDelDia(u, miercoles)?.Id);
        Assert.Equal(rLunes.Id, RutinaController.ObtenerRutinaDelDia(u, domingo)?.Id);
    }

    [Fact]
    public void TrazabilidadYNotificaciones_RegistraCreadorEditorSeguimientoEInvolucrados()
    {
        var repo = new RepositorioMemoriaFake();
        var entCreador = new EntrenadorPersonal { Id = "ENT-1", Nombre = "Marcos", Apellidos = "Valverde" };
        var entRevisor = new EntrenadorGimnasio { Id = "ENT-2", Nombre = "Roberto", Apellidos = "Castillo" };
        repo.Entrenadores.AddRange(new Entrenador[] { entCreador, entRevisor });

        var usuario = new UsuarioBasico
        {
            Id = "USR-1",
            Nombre = "Ana",
            Apellidos = "Solis",
            EntrenadorAsignadoId = "ENT-1",
            SolicitudRutinaPendiente = true
        };
        repo.Usuarios.Add(usuario);

        var ctrl = new RutinaController(repo);
        var rutina = RutinaController.ConstruirVariantePorObjetivo(usuario, "Fuerza", "Lunes", "Fuerza Base");

        Assert.True(ctrl.AgregarOActualizarRutina(usuario, rutina, entCreador).EsValido);
        Assert.False(usuario.SolicitudRutinaPendiente);
        Assert.Equal("Marcos Valverde", rutina.CreadaPorNombre);
        Assert.Equal("Marcos Valverde", rutina.UltimaModificacionPorNombre);
        Assert.Contains("Marcos Valverde", entRevisor.Notificaciones[0].Mensaje);

        // Otro entrenador edita y registra seguimiento conservando al creador original y notificando a todos
        rutina.Objetivo = "Hipertrofia";
        Assert.True(ctrl.AgregarOActualizarRutina(usuario, rutina, entRevisor).EsValido);
        Assert.Equal("Marcos Valverde", rutina.CreadaPorNombre);
        Assert.Equal("Roberto Castillo", rutina.UltimaModificacionPorNombre);
        Assert.Contains("actualizo", usuario.Notificaciones[0].Mensaje);
        Assert.Contains("Roberto Castillo", entCreador.Notificaciones[0].Mensaje);

        Assert.True(ctrl.RegistrarSeguimientoRutina(usuario, rutina.Id, "Aumentar 2.5 kg la proxima semana", entRevisor).Exito);
        Assert.Contains("Aumentar 2.5 kg", rutina.UltimoSeguimiento);
        Assert.Contains("Seguimiento", usuario.Notificaciones[0].Titulo);
        Assert.Contains("Aumentar 2.5 kg", entCreador.Notificaciones[0].Mensaje);

        // Choque con clase grupal si advierte; choque entre rutinas personales de otros usuarios no bloquea
        repo.Clases.Add(new ClaseGrupal
        {
            Id = "CLS-X",
            Nombre = "Spinning Tarde",
            EntrenadorId = "ENT-2",
            Dia = "Lunes",
            Hora = "18:00",
            HoraFin = "19:00",
            Inscritos = new List<string> { usuario.Id }
        });
        rutina.HoraInicio = "18:30";
        rutina.HoraFin = "19:30";
        var choques = ctrl.VerificarChoqueConClasesGrupales(usuario, rutina, entCreador.Id);
        Assert.Single(choques);
        Assert.Contains("Spinning Tarde", choques[0]);
    }
}
