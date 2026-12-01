using FitCR.Data;
using FitCR.Models;

namespace FitCR.Tests;

/// <summary>
/// Doble de pruebas en memoria para aislar las pruebas unitarias de los controladores.
/// </summary>
public class RepositorioMemoriaFake : IFitRepository
{
    public List<UsuarioBasico> Usuarios { get; } = new();
    public List<Entrenador> Entrenadores { get; } = new();
    public List<Administrador> Administradores { get; } = new();
    public List<ClaseGrupal> Clases { get; } = new();
    public List<PagoMensualidad> Pagos { get; } = new();
    public List<Factura> Facturas { get; } = new();

    public List<UsuarioBasico> ObtenerUsuarios() => Usuarios;
    public List<Entrenador> ObtenerEntrenadores() => Entrenadores;
    public List<Administrador> ObtenerAdministradores() => Administradores;
    public List<ClaseGrupal> ObtenerClasesGrupales() => Clases;
    public List<PagoMensualidad> ObtenerPagos() => Pagos;
    public List<Factura> ObtenerFacturas() => Facturas;

    public void GuardarUsuario(UsuarioBasico usuario)
    {
        var idx = Usuarios.FindIndex(u => u.Id == usuario.Id);
        if (idx >= 0) Usuarios[idx] = usuario;
        else Usuarios.Add(usuario);
    }

    public void EliminarUsuario(string usuarioId) => Usuarios.RemoveAll(u => u.Id == usuarioId);

    public void GuardarEntrenador(Entrenador entrenador)
    {
        var idx = Entrenadores.FindIndex(e => e.Id == entrenador.Id);
        if (idx >= 0) Entrenadores[idx] = entrenador;
        else Entrenadores.Add(entrenador);
    }

    public void GuardarAdministrador(Administrador administrador)
    {
        var idx = Administradores.FindIndex(a => a.Id == administrador.Id);
        if (idx >= 0) Administradores[idx] = administrador;
        else Administradores.Add(administrador);
    }

    public void GuardarClase(ClaseGrupal clase)
    {
        var idx = Clases.FindIndex(c => c.Id == clase.Id);
        if (idx >= 0) Clases[idx] = clase;
        else Clases.Add(clase);
    }

    public void GuardarPago(PagoMensualidad pago)
    {
        var idx = Pagos.FindIndex(p => p.Id == pago.Id);
        if (idx >= 0) Pagos[idx] = pago;
        else Pagos.Add(pago);
    }

    public void GuardarFactura(Factura factura)
    {
        var idx = Facturas.FindIndex(f => f.Id == factura.Id);
        if (idx >= 0) Facturas[idx] = factura;
        else Facturas.Add(factura);
    }

    public void GuardarCambios()
    {
        // No requiere persistencia fisica en pruebas unitarias
    }

    public void CargarDatos()
    {
        // Inicializado vacio para control total por cada caso de prueba
    }
}
