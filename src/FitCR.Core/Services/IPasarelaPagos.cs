namespace FitCR.Services;

/// <summary>
/// Contrato de integracion para conectar una pasarela externa de pagos digitales sin almacenar datos de tarjeta.
/// </summary>
public interface IPasarelaPagos
{
    /// <summary>
    /// Nombre descriptivo del conector o proveedor de pasarela configurado.
    /// </summary>
    string NombreProveedor { get; }

    /// <summary>
    /// Indica si la aplicacion opera en modo preparado sin credenciales bancarias productivas.
    /// </summary>
    bool EsModoPreparado { get; }

    /// <summary>
    /// Valida y solicita autorizacion de cobro digital previo a la emision de factura.
    /// </summary>
    (bool Autorizado, string ReferenciaTransaccion, string Mensaje) SolicitarAutorizacion(
        string pagoId,
        string usuarioId,
        decimal monto,
        string metodoPago,
        string? referenciaExterna = null);
}
