using System.Net;
using System.Text;

namespace FitCR.Tests;

/// <summary>
/// Manejador HTTP simulado para probar el cliente de hora publica sin depender de red externa.
/// </summary>
internal sealed class ManejadorHttpSimulado : HttpMessageHandler
{
    private readonly HttpStatusCode _codigo;
    private readonly string _contenido;

    public ManejadorHttpSimulado(HttpStatusCode codigo, string contenido)
    {
        _codigo = codigo;
        _contenido = contenido;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new HttpResponseMessage(_codigo)
        {
            Content = new StringContent(_contenido, Encoding.UTF8, "application/json")
        });
    }
}
