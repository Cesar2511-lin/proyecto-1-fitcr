using System.Net;
using FitCR.Services;
using Xunit;

namespace FitCR.Tests;

public class ServicioHoraPublicaTests
{
    [Fact]
    public async Task ObtenerFechaHoraRealAsync_ParseaRespuestaDeApiPublica()
    {
        var json = "{\"dateTime\":\"2026-12-07T14:25:33.123456\"}";
        using var cliente = new HttpClient(new ManejadorHttpSimulado(HttpStatusCode.OK, json));
        var servicio = new ServicioHoraPublica("https://localhost/api/time", cliente);

        var (fechaHora, origen) = await servicio.ObtenerFechaHoraRealAsync();

        Assert.Equal(2026, fechaHora.Year);
        Assert.Equal(12, fechaHora.Month);
        Assert.Equal(7, fechaHora.Day);
        Assert.Equal(14, fechaHora.Hour);
        Assert.Equal(25, fechaHora.Minute);
        Assert.Equal(33, fechaHora.Second);
        Assert.Contains("API Publica", origen);
    }

    [Fact]
    public async Task ObtenerFechaHoraRealAsync_UsaRespaldoLocalSiFallaLaApi()
    {
        using var cliente = new HttpClient(new ManejadorHttpSimulado(HttpStatusCode.ServiceUnavailable, ""));
        var servicio = new ServicioHoraPublica("https://localhost/api/time", cliente);

        var (fechaHora, origen) = await servicio.ObtenerFechaHoraRealAsync();

        Assert.True(fechaHora.Year >= 2026);
        Assert.Contains("Respaldo", origen);
    }
}
