using System.Globalization;
using FitCR.Controllers;
using FitCR.Models;
using Xunit;

namespace FitCR.Tests;

public class GamificacionControllerTests
{
    [Fact]
    public void EvaluarInsignias_OtorgaLogrosDescansoSemanalYSinFalsaAlarmaEnNuevo()
    {
        var repo = new RepositorioMemoriaFake();
        var ctrl = new GamificacionController(repo);
        var nuevo = new UsuarioBasico
        {
            Id = "U1",
            Nombre = "Pedro",
            Apellidos = "Vega",
            FechaRegistro = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            PorcentajeGrasaActual = 16.0,
            GrasaObjetivoPct = 17.0,
            PorcentajeMusculoActual = 40.0,
            MusculoObjetivoPct = 38.0
        };
        nuevo.HistorialMediciones.Add(new Medicion { PesoKg = 72 });
        for (int i = 0; i < 5; i++)
        {
            nuevo.HistorialAsistencias.Add(new Asistencia
            {
                Fecha = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                CaloriasQuemadas = 350,
                VolumenLevantadoKg = 1000
            });
        }

        var insignias = ctrl.EvaluarInsignias(nuevo);

        Assert.Contains(insignias, i => i.Id == "INS-01");
        Assert.Contains(insignias, i => i.Id == "INS-02");
        Assert.Contains(insignias, i => i.Id == "INS-03");
        Assert.Contains(insignias, i => i.Id == "INS-04");
        Assert.DoesNotContain(insignias, i => i.Id == "INS-SHAME-01");
        Assert.Contains(nuevo.Notificaciones, n => n.Titulo.Contains("Descansa esta semana"));
    }

    [Fact]
    public void EvaluarInsignias_AsignaYRetiraFantasmaDelGym_YGeneraAlertasEntrenador()
    {
        var repo = new RepositorioMemoriaFake();
        var ctrl = new GamificacionController(repo);

        var ausente = new UsuarioBasico
        {
            Id = "U2",
            Nombre = "Luis",
            Apellidos = "Gomez",
            EntrenadorAsignadoId = "ENT-1",
            FechaRegistro = DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        };
        ausente.HistorialAsistencias.Add(new Asistencia
        {
            Fecha = DateTime.Today.AddDays(-12).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        });
        ausente.Rutinas.Add(new Rutina
        {
            Id = "R1",
            Nombre = "Fuerza",
            FechaVencimiento = DateTime.Today.AddDays(2).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
        });

        ctrl.EvaluarInsignias(ausente);
        Assert.Contains(ausente.Insignias, i => i.Id == "INS-SHAME-01");

        // Reanuda entrenamientos hoy -> debe retirar Fantasma
        ausente.HistorialAsistencias.Add(new Asistencia { Fecha = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });
        ctrl.EvaluarInsignias(ausente);
        Assert.DoesNotContain(ausente.Insignias, i => i.Id == "INS-SHAME-01");

        ctrl.EvaluarInsigniasMenorAsistenciaGlobal(new List<UsuarioBasico> { ausente });
        Assert.Contains(ausente.Insignias, i => i.Id == "INS-SHAME-02");

        var ent = new EntrenadorPersonal { Id = "ENT-1", Nombre = "Marcos" };
        var alertas = ctrl.EvaluarAlertasEntrenador(ent, new List<UsuarioBasico> { ausente });
        Assert.Contains(alertas, n => n.Titulo.Contains("Rutina por expirar"));
        Assert.Contains(alertas, n => n.Titulo.Contains("Medicion cercana"));
    }
}
