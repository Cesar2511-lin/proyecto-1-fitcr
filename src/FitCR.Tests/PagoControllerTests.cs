using FitCR.Controllers;
using FitCR.Models;
using Xunit;

namespace FitCR.Tests;

public class PagoControllerTests
{
    private static (RepositorioMemoriaFake Repo, PagoController Ctrl) CrearEscenario()
    {
        var repo = new RepositorioMemoriaFake();
        repo.Usuarios.Add(new UsuarioBasico
        {
            Id = "USR-1",
            Nombre = "Carlos",
            Apellidos = "Mora",
            Cedula = "1-1111-0001",
            EntrenadorAsignadoId = "ENT-P1"
        });
        repo.Usuarios.Add(new UsuarioBasico
        {
            Id = "USR-2",
            Nombre = "Maria",
            Apellidos = "Castro",
            Cedula = "1-1111-0002",
            EntrenadorAsignadoId = null
        });
        return (repo, new PagoController(repo));
    }

    [Fact]
    public void CrearCobroMensualidad_EnviaAlertaCon5DiasOmenosYCalculaTarifa()
    {
        var (repo, ctrl) = CrearEscenario();

        var conEntrenador = ctrl.CrearCobroMensualidad("USR-1", "2026-12", fechaVencimiento: DateTime.Today.AddDays(4));
        Assert.True(conEntrenador.Exito);
        Assert.Equal(38000m, conEntrenador.Pago!.Monto);
        Assert.Contains(repo.Usuarios[0].Notificaciones, n => n.Titulo.Contains("Aviso de cobro"));

        var sinEntrenador = ctrl.CrearCobroMensualidad("USR-2", "2026-12", fechaVencimiento: DateTime.Today.AddDays(15));
        Assert.True(sinEntrenador.Exito);
        Assert.Equal(28000m, sinEntrenador.Pago!.Monto);
        Assert.Empty(repo.Usuarios[1].Notificaciones);

        Assert.False(ctrl.CrearCobroMensualidad("NO-EXISTE", "2026-12").Exito);
        Assert.False(ctrl.CrearCobroMensualidad("USR-1", "2026-12", -100m).Exito);
    }

    [Fact]
    public void RegistrarPagoYGenerarFactura_CalculaIvaYMarcaPagado()
    {
        var (_, ctrl) = CrearEscenario();
        var (_, _, pago) = ctrl.CrearCobroMensualidad("USR-2", "2026-12", 28000m, DateTime.Today.AddDays(3));

        var resultado = ctrl.RegistrarPagoYGenerarFactura(pago!.Id, "Sinpe Movil");
        Assert.True(resultado.Exito);
        Assert.NotNull(resultado.Factura);
        Assert.Equal(28000m, resultado.Factura!.Total);
        Assert.Equal(pago.Monto, resultado.Factura.Subtotal + resultado.Factura.ImpuestoIva);
        Assert.Equal("Pagado", pago.Estado);
        Assert.Single(ctrl.ListarFacturas("USR-2"));

        var duplicado = ctrl.RegistrarPagoYGenerarFactura(pago.Id, "Efectivo");
        Assert.False(duplicado.Exito);
        Assert.NotNull(duplicado.Factura);
    }

    [Fact]
    public void GenerarAlertasCobroAnticipado_MarcaVencidosCorrectamente()
    {
        var (repo, ctrl) = CrearEscenario();
        ctrl.CrearCobroMensualidad("USR-1", "2026-11", 30000m, DateTime.Today.AddDays(-2));

        ctrl.GenerarAlertasCobroAnticipado(5);
        Assert.Equal("Vencido", repo.Pagos[0].Estado);
    }
}
