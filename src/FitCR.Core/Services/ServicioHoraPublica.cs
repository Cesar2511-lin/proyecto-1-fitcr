using System.Globalization;
using System.Text.Json;

namespace FitCR.Services;

/// <summary>
/// Consulta la fecha y hora oficial de Costa Rica mediante una API publica con respaldo local.
/// </summary>
public class ServicioHoraPublica
{
    private readonly HttpClient _httpClient;
    private readonly string? _endpointUrl;

    /// <summary>
    /// Inicializa el servicio de hora oficial con el endpoint configurado y un cliente HTTP opcional.
    /// </summary>
    public ServicioHoraPublica(string? endpointUrl = null, HttpClient? httpClient = null)
    {
        _endpointUrl = endpointUrl;
        _httpClient = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
    }

    /// <summary>
    /// Obtiene la fecha y hora real desde la API configurada o usa la hora local si no hay conexion.
    /// </summary>
    public async Task<(DateTime FechaHora, string Origen)> ObtenerFechaHoraRealAsync()
    {
        if (!string.IsNullOrWhiteSpace(_endpointUrl))
        {
            try
            {
                var respuesta = await _httpClient.GetStringAsync(_endpointUrl);
                using var doc = JsonDocument.Parse(respuesta);
                if (doc.RootElement.TryGetProperty("dateTime", out var elem))
                {
                    var texto = elem.GetString();
                    if (DateTime.TryParse(texto, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                    {
                        return (dt, "API Publica (timeapi.io - Costa Rica)");
                    }
                }
            }
            catch (Exception)
            {
                // Si la API publica no responde o no hay red, se usa el reloj del sistema sin interrumpir el registro.
            }
        }

        return (DateTime.Now, "Reloj Local (Respaldo)");
    }
}
