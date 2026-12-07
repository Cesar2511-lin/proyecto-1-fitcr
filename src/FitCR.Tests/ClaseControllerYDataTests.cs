using FitCR.Controllers;
using FitCR.Data;
using FitCR.Models;
using Xunit;

namespace FitCR.Tests;

public class ClaseControllerYDataTests
{
    [Fact]
    public void ClaseController_ValidaPermisosPolimorficosCupoEInscripcion()
    {
        var repo = new RepositorioMemoriaFake();
        var entGim = new EntrenadorGimnasio { Id = "EG-1", Nombre = "Andrea", Turno = "Vespertino" };
        var entPer = new EntrenadorPersonal { Id = "EP-1", Nombre = "Marcos", TarifaHora = 18000m, ImparteClasesGrupales = true };
        var entPerSoloPrivado = new EntrenadorPersonal { Id = "EP-2", Nombre = "Laura", TarifaHora = 18000m, ImparteClasesGrupales = false };
        repo.Entrenadores.AddRange(new Entrenador[] { entGim, entPer, entPerSoloPrivado });
        repo.Usuarios.Add(new UsuarioBasico { Id = "U1", Nombre = "Carlos" });
        repo.Usuarios.Add(new UsuarioBasico { Id = "U2", Nombre = "Maria" });

        var ctrl = new ClaseController(repo);
        var claseSinRutina = new ClaseGrupal { Id = "C-0", Nombre = "Yoga", Dia = "Lunes", Hora = "07:00", HoraFin = "08:00", RutinaDescripcion = "", CupoMaximo = 1, EntrenadorId = "EG-1" };
        Assert.False(ctrl.GuardarClase(claseSinRutina, entGim).Exito);

        var clase = new ClaseGrupal { Id = "C-1", Nombre = "Yoga", Dia = "Lunes", Hora = "07:00", HoraFin = "08:00", RutinaDescripcion = "Respiracion y estiramiento", CupoMaximo = 1, EntrenadorId = "EG-1" };
        var clasePersonal = new ClaseGrupal { Id = "C-2", Nombre = "Funcional Pro", Dia = "Martes", Hora = "18:00", HoraFin = "19:00", RutinaDescripcion = "Circuito fuerza y core", CupoMaximo = 10, EntrenadorId = "EP-1" };

        Assert.False(ctrl.GuardarClase(clase, entPerSoloPrivado).Exito);
        Assert.True(ctrl.GuardarClase(clasePersonal, entPer).Exito);
        Assert.True(ctrl.GuardarClase(clase, entGim).Exito);
        Assert.Equal("07:00 - 08:00", clase.RangoHorario);
        Assert.Contains("C-1", entGim.ClasesImpartidasIds);

        Assert.True(ctrl.InscribirUsuario("C-1", "U1").Exito);
        Assert.False(ctrl.InscribirUsuario("C-1", "U1").Exito);
        Assert.False(ctrl.InscribirUsuario("C-1", "U2").Exito);
        Assert.True(ctrl.CancelarInscripcion("C-1", "U1").Exito);
        Assert.False(ctrl.CancelarInscripcion("C-1", "U1").Exito);

        // Deteccion de choques con turno laboral, otra clase y rutina personalizada con horario
        entGim.HoraEntradaTrabajo = "08:00";
        entGim.HoraSalidaTrabajo = "12:00";
        entGim.DiasLaborales = "Lunes,Martes";
        repo.Usuarios[0].EntrenadorAsignadoId = entGim.Id;
        repo.Usuarios[0].Rutinas.Add(new Rutina
        {
            Id = "R-COL",
            Nombre = "Pierna 1 a 1",
            DiaSemana = "Martes",
            HoraInicio = "09:00",
            HoraFin = "10:00",
            CreadaPorId = entGim.Id
        });

        var claseChoque = new ClaseGrupal
        {
            Id = "C-CHOQUE",
            Nombre = "HIIT Choque",
            Dia = "Martes",
            Hora = "09:30",
            HoraFin = "10:30",
            RutinaDescripcion = "Circuito intenso",
            CupoMaximo = 10,
            EntrenadorId = entGim.Id
        };
        var conflictos = ctrl.VerificarConflictosHorario(claseChoque);
        Assert.Contains(conflictos, x => x.Contains("Choque con rutina personalizada"));
        Assert.False(ctrl.GuardarClase(claseChoque, entGim, confirmarConAdvertencias: false).Exito);
        Assert.True(ctrl.GuardarClase(claseChoque, entGim, confirmarConAdvertencias: true).Exito);
    }

    [Fact]
    public void FitEfRepository_GeneraBaseDatosConAlMenos40UsuariosYPersisteCambios()
    {
        var tempDb = Path.Combine(Path.GetTempPath(), $"fitcr_test_{Guid.NewGuid():N}.db");
        try
        {
            var repo = new FitEfRepository(tempDb);

            var usuarios = repo.ObtenerUsuarios();
            var entrenadores = repo.ObtenerEntrenadores();
            var clases = repo.ObtenerClasesGrupales();
            var pagos = repo.ObtenerPagos();

            Assert.True(usuarios.Count >= 40);
            Assert.Equal(5, entrenadores.Count);
            Assert.Equal(7, clases.Count);
            Assert.Equal(40, pagos.Count);

            var u1 = usuarios[0];
            u1.ObjetivoFitness = "Fuerza";
            repo.GuardarUsuario(u1);

            var recargado = repo.ObtenerUsuarios().Find(u => u.Id == u1.Id);
            Assert.Equal("Fuerza", recargado?.ObjetivoFitness);
        }
        finally
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (File.Exists(tempDb)) File.Delete(tempDb);
        }
    }
}
