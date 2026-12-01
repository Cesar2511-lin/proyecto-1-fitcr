using FitCR.Models;

namespace FitCR.Data;

/// <summary>
/// Contrato de persistencia relacional para todas las entidades del sistema Fit.CR.
/// </summary>
public interface IFitRepository
{
    List<UsuarioBasico> ObtenerUsuarios();
    List<Entrenador> ObtenerEntrenadores();
    List<Administrador> ObtenerAdministradores();
    List<ClaseGrupal> ObtenerClasesGrupales();
    List<PagoMensualidad> ObtenerPagos();
    List<Factura> ObtenerFacturas();

    void GuardarUsuario(UsuarioBasico usuario);
    void EliminarUsuario(string usuarioId);
    void GuardarEntrenador(Entrenador entrenador);
    void GuardarAdministrador(Administrador administrador);
    void GuardarClase(ClaseGrupal clase);
    void GuardarPago(PagoMensualidad pago);
    void GuardarFactura(Factura factura);

    void GuardarCambios();
    void CargarDatos();
}
