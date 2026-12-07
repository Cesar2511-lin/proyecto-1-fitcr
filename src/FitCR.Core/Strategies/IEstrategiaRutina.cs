using FitCR.Models;

namespace FitCR.Strategies;

/// <summary>
/// Contrato del patron Strategy para variar rutinas segun el objetivo fisico del miembro.
/// </summary>
public interface IEstrategiaRutina
{
    /// <summary>Nombre descriptivo del objetivo fisico que representa la estrategia.</summary>
    string NombreObjetivo { get; }

    /// <summary>Genera una rutina con ejercicios, series, repeticiones y cargas adaptadas al usuario.</summary>
    Rutina GenerarRutinaAdaptada(UsuarioBasico usuario, string diaSemana, string? nombrePersonalizado = null);
}
