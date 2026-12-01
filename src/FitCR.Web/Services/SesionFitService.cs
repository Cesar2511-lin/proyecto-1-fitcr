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

    public Persona? UsuarioAutenticado { get; private set; }
    public UsuarioBasico? MiembroActivo { get; private set; }
    public Persona? UsuarioPendienteCambioClave { get; private set; }

    public event Action? OnCambioEstado;

    public SesionFitService(
        UsuarioController usuarioCtrl,
        GamificacionController gamificacionCtrl,
        PagoController pagoCtrl)
    {
        _usuarioCtrl = usuarioCtrl;
        _gamificacionCtrl = gamificacionCtrl;
        _pagoCtrl = pagoCtrl;
    }

    public bool EstaAutenticado => UsuarioAutenticado != null;
    public bool EsAdministrador => UsuarioAutenticado is Administrador;
    public bool EsEntrenador => UsuarioAutenticado is Entrenador;
    public bool EsEntrenadorPersonal => UsuarioAutenticado is EntrenadorPersonal;
    public bool EsEntrenadorGimnasio => UsuarioAutenticado is EntrenadorGimnasio;
    public bool EsMiembro => UsuarioAutenticado is UsuarioBasico;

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

    public void CancelarCambioPrimerInicio()
    {
        UsuarioPendienteCambioClave = null;
        NotificarCambio();
    }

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
