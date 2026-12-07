using FitCR.Models;

namespace FitCR.Data;

/// <summary>
/// Contrato de persistencia relacional para todas las entidades del sistema Fit.CR.
/// </summary>
public interface IFitRepository
{
    /// <summary>Obtiene todos los miembros registrados.</summary>
    List<UsuarioBasico> ObtenerUsuarios();

    /// <summary>Obtiene todos los entrenadores registrados.</summary>
    List<Entrenador> ObtenerEntrenadores();

    /// <summary>Obtiene las cuentas de administrador registradas.</summary>
    List<Administrador> ObtenerAdministradores();

    /// <summary>Obtiene las clases grupales con sus inscritos.</summary>
    List<ClaseGrupal> ObtenerClasesGrupales();

    /// <summary>Obtiene los registros de cobros de mensualidades.</summary>
    List<PagoMensualidad> ObtenerPagos();

    /// <summary>Obtiene el historial de facturas emitidas.</summary>
    List<Factura> ObtenerFacturas();

    /// <summary>Inserta o actualiza un miembro y sus colecciones relacionadas.</summary>
    void GuardarUsuario(UsuarioBasico usuario);

    /// <summary>Elimina un miembro por su identificador.</summary>
    void EliminarUsuario(string usuarioId);

    /// <summary>Inserta o actualiza un entrenador y sus notificaciones.</summary>
    void GuardarEntrenador(Entrenador entrenador);

    /// <summary>Inserta o actualiza la cuenta de un administrador.</summary>
    void GuardarAdministrador(Administrador administrador);

    /// <summary>Guarda o actualiza una clase grupal y sus inscripciones.</summary>
    void GuardarClase(ClaseGrupal clase);

    /// <summary>Guarda o actualiza el estado de una mensualidad.</summary>
    void GuardarPago(PagoMensualidad pago);

    /// <summary>Registra una factura emitida en la base de datos.</summary>
    void GuardarFactura(Factura factura);

    /// <summary>Inicializa la base de datos y carga los registros iniciales si esta vacia.</summary>
    void CargarDatos();
}
