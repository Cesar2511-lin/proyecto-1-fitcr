using FitCR.Controllers;
using FitCR.Models;

namespace FitCR.Web.Services;

/// <summary>
/// Mantiene el estado de sesion web en Blazor para el usuario autenticado y el miembro monitoreado.
/// </summary>
public class SesionFitService
{
    private readonly UsuarioController _usuarioCtrl;
    private readonly GamificacionController _gamificacionCtrl;
    private readonly PagoController _pagoCtrl;

    /// <summary>Usuario que inicio sesion actualmente en la aplicacion web.</summary>
    public Persona? UsuarioAutenticado { get; private set; }
    /// <summary>Miembro seleccionado para monitoreo o operacion en el panel.</summary>
    public UsuarioBasico? MiembroActivo { get; private set; }
    /// <summary>Cuenta temporal que debe actualizar su clave antes de entrar.</summary>
    public Persona? UsuarioPendienteCambioClave { get; private set; }

    /// <summary>Evento disparado cuando cambia el usuario autenticado, el miembro activo o los datos mostrados.</summary>
    public event Action? OnCambioEstado;

    /// <summary>
    /// Inicializa el servicio de sesion con los controladores requeridos.
    /// </summary>
    public SesionFitService(
        UsuarioController usuarioCtrl,
        GamificacionController gamificacionCtrl,
        PagoController pagoCtrl)
    {
        _usuarioCtrl = usuarioCtrl;
        _gamificacionCtrl = gamificacionCtrl;
        _pagoCtrl = pagoCtrl;
    }

    /// <summary>Indica si hay una sesion iniciada.</summary>
    public bool EstaAutenticado => UsuarioAutenticado != null;
    /// <summary>Indica si el usuario autenticado tiene rol de administrador.</summary>
    public bool EsAdministrador => UsuarioAutenticado is Administrador;
    /// <summary>Indica si el usuario autenticado es entrenador.</summary>
    public bool EsEntrenador => UsuarioAutenticado is Entrenador;
    /// <summary>Indica si el usuario autenticado es entrenador personal.</summary>
    public bool EsEntrenadorPersonal => UsuarioAutenticado is EntrenadorPersonal;
    /// <summary>Indica si el usuario autenticado es entrenador de gimnasio.</summary>
    public bool EsEntrenadorGimnasio => UsuarioAutenticado is EntrenadorGimnasio;
    /// <summary>Indica si el usuario autenticado es miembro regular.</summary>
    public bool EsMiembro => UsuarioAutenticado is UsuarioBasico;

    /// <summary>
    /// Autentica al usuario y verifica si requiere cambio obligatorio de contraseña en primer ingreso.
    /// </summary>
    public (bool Exito, bool RequiereCambioClave, string Mensaje) IniciarSesion(string credencial, string contrasena)
    {
        var (exito, mensaje, persona) = _usuarioCtrl.Autenticar(credencial, contrasena);
        if (!exito || persona == null)
        {
            return (false, false, mensaje);
        }

        if (persona.RequiereCambioContrasena)
        {
            UsuarioPendienteCambioClave = persona;
            NotificarCambio();
            return (true, true, "Debe establecer y confirmar su nueva contraseña personal en su primer ingreso.");
        }

        EstablecerSesionActiva(persona);
        return (true, false, mensaje);
    }

    /// <summary>
    /// Confirma la nueva contraseña del usuario pendiente en su primer inicio de sesion y habilita el acceso.
    /// </summary>
    public (bool Exito, string Mensaje) CompletarCambioClavePrimerInicio(string nuevaClave, string confirmacion)
    {
        if (UsuarioPendienteCambioClave == null)
        {
            return (false, "No hay ninguna sesion pendiente de cambio de clave.");
        }

        var (exito, mensaje) = _usuarioCtrl.CambiarContrasenaConConfirmacion(
            UsuarioPendienteCambioClave,
            nuevaClave,
            confirmacion);

        if (exito)
        {
            var persona = UsuarioPendienteCambioClave;
            UsuarioPendienteCambioClave = null;
            EstablecerSesionActiva(persona);
        }

        return (exito, mensaje);
    }

    /// <summary>
    /// Cancela el flujo de cambio de contraseña de primer ingreso y regresa al formulario de acceso.
    /// </summary>
    public void CancelarCambioPrimerInicio()
    {
        UsuarioPendienteCambioClave = null;
        NotificarCambio();
    }

    /// <summary>
    /// Establece el miembro seleccionado en la vista superior de entrenadores y administradores.
    /// </summary>
    public void SeleccionarMiembro(string? usuarioId)
    {
        if (string.IsNullOrWhiteSpace(usuarioId))
        {
            MiembroActivo = null;
        }
        else
        {
            MiembroActivo = _usuarioCtrl.ListarUsuarios().Find(u => u.Id == usuarioId);
            if (MiembroActivo != null)
            {
                _gamificacionCtrl.EvaluarInsignias(MiembroActivo);
            }
        }
        NotificarCambio();
    }

    /// <summary>
    /// Recarga desde la base de datos las entidades activas de la sesion actual.
    /// </summary>
    public void RefrescarDatos()
    {
        if (UsuarioAutenticado is UsuarioBasico ub)
        {
            var actualizado = _usuarioCtrl.ListarUsuarios().Find(u => u.Id == ub.Id);
            if (actualizado != null)
            {
                UsuarioAutenticado = actualizado;
                MiembroActivo = actualizado;
            }
        }
        else if (UsuarioAutenticado is Entrenador ent)
        {
            var actualizado = _usuarioCtrl.ListarEntrenadores().Find(e => e.Id == ent.Id);
            if (actualizado != null)
            {
                UsuarioAutenticado = actualizado;
            }
            if (MiembroActivo != null)
            {
                MiembroActivo = _usuarioCtrl.ListarUsuarios().Find(u => u.Id == MiembroActivo.Id);
            }
        }
        else if (MiembroActivo != null)
        {
            MiembroActivo = _usuarioCtrl.ListarUsuarios().Find(u => u.Id == MiembroActivo.Id);
        }

        NotificarCambio();
    }

    /// <summary>
    /// Cierra la sesion activa y limpia el miembro seleccionado.
    /// </summary>
    public void CerrarSesion()
    {
        UsuarioAutenticado = null;
        MiembroActivo = null;
        UsuarioPendienteCambioClave = null;
        NotificarCambio();
    }

    private void EstablecerSesionActiva(Persona persona)
    {
        UsuarioAutenticado = persona;
        _pagoCtrl.GenerarAlertasCobroAnticipado(5);

        if (persona is UsuarioBasico ub)
        {
            _gamificacionCtrl.EvaluarInsignias(ub);
            MiembroActivo = _usuarioCtrl.ListarUsuarios().Find(u => u.Id == ub.Id) ?? ub;
            UsuarioAutenticado = MiembroActivo;
        }
        else if (persona is Entrenador ent)
        {
            _gamificacionCtrl.EvaluarAlertasEntrenador(ent, _usuarioCtrl.ListarUsuarios());
            MiembroActivo = null;
        }
        else
        {
            MiembroActivo = null;
        }

        NotificarCambio();
    }

    private void NotificarCambio() => OnCambioEstado?.Invoke();
}
