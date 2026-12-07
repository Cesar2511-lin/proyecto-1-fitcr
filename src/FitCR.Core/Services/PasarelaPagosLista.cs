using System.Globalization;

namespace FitCR.Services;

/// <summary>
/// Implementacion lista para conexion de pasarela externa de pagos digitales en Fit.CR.
/// </summary>
public class PasarelaPagosLista : IPasarelaPagos
{
    private static readonly string[] MetodosDigitalesPermitidos = { "Tarjeta", "Sinpe Movil", "Transferencia" };

    /// <summary>
    /// Inicializa el conector con el nombre de proveedor configurado en settings.
    /// </summary>
    public PasarelaPagosLista(string? nombreProveedor = null, bool esModoPreparado = true)
    {
        NombreProveedor = string.IsNullOrWhiteSpace(nombreProveedor)
            ? "Conector Pasarela Fit.CR (Lista para API Externa)"
            : nombreProveedor.Trim();
        EsModoPreparado = esModoPreparado;
    }

    /// <inheritdoc/>
    public string NombreProveedor { get; }

    /// <inheritdoc/>
    public bool EsModoPreparado { get; }

    /// <inheritdoc/>
    public (bool Autorizado, string ReferenciaTransaccion, string Mensaje) SolicitarAutorizacion(
        string pagoId,
        string usuarioId,
        decimal monto,
        string metodoPago,
        string? referenciaExterna = null)
    {
        if (string.IsNullOrWhiteSpace(pagoId) || string.IsNullOrWhiteSpace(usuarioId))
        {
            return (false, string.Empty, "Identificador de pago o usuario invalido para la pasarela.");
        }

        if (monto <= 0)
        {
            return (false, string.Empty, "El monto enviado a la pasarela debe ser mayor a cero.");
        }

        var metodoNormalizado = (metodoPago ?? string.Empty).Trim();
        if (string.Equals(metodoNormalizado, "Efectivo", StringComparison.OrdinalIgnoreCase))
        {
            return (false, string.Empty, "La pasarela digital no procesa pagos en efectivo (solo administracion en recepcion).");
        }

        if (!Array.Exists(MetodosDigitalesPermitidos, m => string.Equals(m, metodoNormalizado, StringComparison.OrdinalIgnoreCase)))
        {
            return (false, string.Empty, $"Metodo '{metodoNormalizado}' no habilitado para pasarela digital.");
        }

        var sufijo = string.IsNullOrWhiteSpace(referenciaExterna)
            ? Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)
            : referenciaExterna.Trim().ToUpper(CultureInfo.InvariantCulture);

        var referencia = $"PAS-{DateTime.UtcNow:yyyyMMdd}-{sufijo}";
        return (true, referencia, $"Autorizacion validada por {NombreProveedor}.");
    }
}
