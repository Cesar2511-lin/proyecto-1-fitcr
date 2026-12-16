using System.Globalization;
using FitCR.Models;

namespace FitCR.Strategies;

/// <summary>
/// Implementacion base compartida para estrategias de variacion de rutinas por objetivo.
/// </summary>
public abstract class EstrategiaRutinaBase : IEstrategiaRutina
{
    /// <summary>Nombre del objetivo fisico que representa la estrategia.</summary>
    public abstract string NombreObjetivo { get; }
    /// <summary>Cantidad base de series sugeridas por ejercicio.</summary>
    protected abstract int SeriesBase { get; }
    /// <summary>Cantidad base de repeticiones sugeridas por serie.</summary>
    protected abstract int RepeticionesBase { get; }
    /// <summary>Tiempo de descanso base en segundos entre series.</summary>
    protected abstract int DescansoSegundos { get; }
    /// <summary>Duracion estimada de la sesion en minutos.</summary>
    protected abstract int DuracionMinutos { get; }
    /// <summary>Factor de carga calculado respecto al peso corporal del miembro.</summary>
    protected abstract double FactorCargaSobrePeso { get; }
    /// <summary>Lista base de ejercicios, multiplicador de carga y calorias estimadas.</summary>
    protected abstract (string Nombre, double Multiplicador, int Calorias)[] EjerciciosPlantilla { get; }

    /// <summary>
    /// Construye una rutina personalizada usando los parametros de volumen e intensidad de la estrategia concreta.
    /// </summary>
    public Rutina GenerarRutinaAdaptada(UsuarioBasico usuario, string diaSemana, string? nombrePersonalizado = null)
    {
        var pesoReferencia = Math.Max(40.0, usuario.PesoKg);
        var ejercicios = EjerciciosPlantilla.Select(p => new Ejercicio
        {
            Nombre = p.Nombre,
            Series = SeriesBase,
            Repeticiones = RepeticionesBase,
            PesoKg = Math.Round(pesoReferencia * FactorCargaSobrePeso * p.Multiplicador, 1),
            DescansoSeg = DescansoSegundos,
            CaloriasEstimadas = p.Calorias
        }).ToList();

        return new Rutina
        {
            Id = $"RUT-{Guid.NewGuid().ToString()[..6].ToUpper(CultureInfo.InvariantCulture)}",
            Nombre = string.IsNullOrWhiteSpace(nombrePersonalizado)
                ? $"Rutina {NombreObjetivo} - {diaSemana}"
                : nombrePersonalizado.Trim(),
            DiaSemana = string.IsNullOrWhiteSpace(diaSemana) ? "Lunes" : diaSemana,
            Objetivo = NombreObjetivo,
            DuracionMinutos = DuracionMinutos,
            FechaAsignacion = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            FechaVencimiento = DateTime.Today.AddDays(30).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Ejercicios = ejercicios
        };
    }
}
