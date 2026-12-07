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
}
