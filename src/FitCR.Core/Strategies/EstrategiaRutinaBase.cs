using System.Globalization;
using FitCR.Models;

namespace FitCR.Strategies;

/// <summary>
/// Implementacion base compartida para estrategias de variacion de rutinas por objetivo.
/// </summary>
public abstract class EstrategiaRutinaBase : IEstrategiaRutina
{
    public abstract string NombreObjetivo { get; }
    protected abstract int SeriesBase { get; }
    protected abstract int RepeticionesBase { get; }
    protected abstract int DescansoSegundos { get; }
    protected abstract int DuracionMinutos { get; }
    protected abstract double FactorCargaSobrePeso { get; }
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
