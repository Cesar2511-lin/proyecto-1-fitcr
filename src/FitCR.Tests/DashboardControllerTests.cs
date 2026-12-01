using System.Globalization;
using FitCR.Controllers;
using FitCR.Models;
using Xunit;

namespace FitCR.Tests;

public class DashboardControllerTests
{
    [Fact]
    public void UsuarioNuevo_MuestraCeroDiasInactivoYCeroVolumenRealLevantado()
    {
        var ctrl = new DashboardController();
        var nuevo = new UsuarioBasico
        {
            Id = "U-NEW",
            Nombre = "Julio",
            Apellidos = "Nuevo",
            PesoKg = 70,
            AlturaM = 1.70,
            FechaRegistro = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        };
        nuevo.ActualizarIMC();
        nuevo.Rutinas.Add(RutinaController.ConstruirVariantePorObjetivo(nuevo, "Adaptacion", "Lunes"));

        var m = ctrl.CalcularMetricas(nuevo);

        Assert.Equal(0, m.DiasInactividad);
        Assert.Equal(0, m.VolumenTotalLevantadoKg);
        Assert.True(m.VolumenProgramadoKg > 0);
        Assert.Equal("Normopeso (Saludable)", m.ClasificacionImc);
    }

    [Fact]
    public void Top10YMetricasGlobales_FiltraPorRangoYValidaFechas()
    {
        var ctrl = new DashboardController();
        var usuarios = new List<UsuarioBasico>();

        for (int i = 1; i <= 12; i++)
        {
            var u = new UsuarioBasico
            {
                Id = $"U-{i}",
                Nombre = $"User{i}",
                Apellidos = "Test",
                Estado = i % 3 == 0 ? "Inactivo" : "Activo",
                PesoKg = 60 + i,
                AlturaM = 1.70
            };
            u.ActualizarIMC();
            for (int a = 0; a < i; a++)
            {
                u.HistorialAsistencias.Add(new Asistencia
                {
                    Fecha = DateTime.Today.AddDays(-a).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    CaloriasQuemadas = 300,
                    VolumenLevantadoKg = 1500
                });
            }
            usuarios.Add(u);
        }

        var rangoInvalido = DashboardController.ObtenerTop10Visitantes(usuarios, DateTime.Today, DateTime.Today.AddDays(-5));
        Assert.False(rangoInvalido.EsValido);

        var topVis = DashboardController.ObtenerTop10Visitantes(usuarios, DateTime.Today.AddDays(-30), DateTime.Today);
        var topAus = DashboardController.ObtenerTop10Ausentes(usuarios, DateTime.Today.AddDays(-30), DateTime.Today);
        Assert.True(topVis.EsValido);
        Assert.Equal(10, topVis.Reporte.Count);
        Assert.Equal("U-12", topVis.Reporte[0].UsuarioId);
        Assert.Equal("U-1", topAus.Reporte[0].UsuarioId);

        var globales = ctrl.CalcularMetricasGlobales(
            usuarios,
            new List<Entrenador> { new EntrenadorPersonal { Id = "E1" }, new EntrenadorGimnasio { Id = "E2" } },
            new List<ClaseGrupal> { new ClaseGrupal { Id = "C1", CupoMaximo = 20, Inscritos = new() { "U-1" } } });

        Assert.Equal(12, globales.TotalMiembros);
        Assert.Equal(2, globales.TotalEntrenadores);
        Assert.Equal(5.0, globales.OcupacionAforoPct);
    }
}
