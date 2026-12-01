using FitCR.Models;

namespace FitCR.Strategies;

/// <summary>
/// Contrato del patron Strategy para variar rutinas segun el objetivo fisico del miembro.
/// </summary>
public interface IEstrategiaRutina
{
    string NombreObjetivo { get; }
    Rutina GenerarRutinaAdaptada(UsuarioBasico usuario, string diaSemana, string? nombrePersonalizado = null);
}
