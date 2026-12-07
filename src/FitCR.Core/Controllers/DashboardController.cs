using FitCR.Models;

namespace FitCR.Controllers;

/// <summary>
/// Provee calculos estadisticos por rango de fechas, metricas globales y reportes Top 10.
/// </summary>
public class DashboardController
{
    /// <summary>
    /// Calcula las metricas fisicas de un miembro para los ultimos 30 dias.
    /// </summary>
    public MetricasDashboard CalcularMetricas(UsuarioBasico usuario)
    {
        return CalcularMetricasEnRango(usuario, DateTime.Today.AddDays(-30), DateTime.Today);
    }

    /// <summary>
    /// Calcula adherencia, tonelaje real levantado, calorias e IMC dentro del rango de fechas indicado.
    /// </summary>
    public MetricasDashboard CalcularMetricasEnRango(UsuarioBasico usuario, DateTime fechaInicio, DateTime fechaFin)
    {
        var inicio = fechaInicio.Date;
        var fin = fechaFin.Date;

        var asistenciasEnRango = usuario.HistorialAsistencias
            .Where(a => a.FechaParsed.Date >= inicio && a.FechaParsed.Date <= fin)
            .ToList();

        var m = new MetricasDashboard
        {
            TotalRutinas = usuario.Rutinas.Count,
            DiasInactividad = usuario.DiasDesdeUltimoEntrenamiento(),
            TotalInsignias = usuario.Insignias.Count,
            ImcActual = usuario.IMC,
            ObjetivoFitness = usuario.ObjetivoFitness,
            PesoObjetivoKg = usuario.PesoObjetivoKg,
            VolumenProgramadoKg = usuario.Rutinas.Sum(r => r.VolumenTotalKg),
            VolumenTotalLevantadoKg = asistenciasEnRango.Sum(a => a.VolumenLevantadoKg),
            CaloriasTotalesQuemadas = asistenciasEnRango.Sum(a => a.CaloriasQuemadas)
        };

        var diasPeriodo = Math.Max(7, (fin - inicio).Days + 1);
        var semanasPeriodo = Math.Max(1.0, diasPeriodo / 7.0);
        var metaPeriodo = Math.Max(1.0, semanasPeriodo * Math.Max(1, usuario.FrecuenciaSemanalObjetivo));
        m.AdherenciaSemanalPct = Math.Min(100.0, Math.Round((asistenciasEnRango.Count / metaPeriodo) * 100.0, 1));

        m.ClasificacionImc = usuario.IMC switch
        {
            < 18.5 => "Bajo peso",
            < 25.0 => "Normopeso (Saludable)",
            < 30.0 => "Sobrepeso",
            _ => "Obesidad"
        };

        return m;
    }

    /// <summary>
    /// Consolida los indicadores globales del gimnasio para el panel del Administrador.
    /// </summary>
    public MetricasGlobalesGimnasio CalcularMetricasGlobales(
        List<UsuarioBasico> usuarios,
        List<Entrenador> entrenadores,
        List<ClaseGrupal> clases)
    {
        var m = new MetricasGlobalesGimnasio
        {
            TotalMiembros = usuarios.Count,
            MiembrosActivos = usuarios.Count(u => string.Equals(u.Estado, "Activo", StringComparison.OrdinalIgnoreCase)),
            MiembrosInactivos = usuarios.Count(u => string.Equals(u.Estado, "Inactivo", StringComparison.OrdinalIgnoreCase)),
            MiembrosBloqueados = usuarios.Count(u => string.Equals(u.Estado, "Bloqueado", StringComparison.OrdinalIgnoreCase)),
            TotalEntrenadores = entrenadores.Count,
            EntrenadoresPersonales = entrenadores.Count(e => e is EntrenadorPersonal),
            EntrenadoresGimnasio = entrenadores.Count(e => e is EntrenadorGimnasio),
            ClasesProgramadas = clases.Count,
            CuposTotales = clases.Sum(c => c.CupoMaximo),
            CuposOcupados = clases.Sum(c => c.Inscritos.Count),
            MiembrosEnRiesgoDesercion = usuarios.Count(u => u.DiasDesdeUltimoEntrenamiento() > 7),
            TotalInsigniasOtorgadas = usuarios.Sum(u => u.Insignias.Count),
            InsigniasInactividad = usuarios.Sum(u => u.Insignias.Count(i => i.EsVerguenza))
        };

        if (m.CuposTotales > 0)
        {
            m.OcupacionAforoPct = Math.Round(((double)m.CuposOcupados / m.CuposTotales) * 100.0, 1);
        }

        return m;
    }

    /// <summary>
    /// Obtiene los 10 miembros con mayor cantidad de visitas dentro del rango de fechas especificado.
    /// </summary>
    public static (bool EsValido, string Mensaje, List<TopUsuarioReporte> Reporte) ObtenerTop10Visitantes(
        List<UsuarioBasico> usuarios,
        DateTime fechaInicio,
        DateTime fechaFin)
    {
        if (fechaFin.Date < fechaInicio.Date)
        {
            return (false, "La fecha final no puede ser menor que la fecha inicial.", new List<TopUsuarioReporte>());
        }

        var resultado = usuarios
            .Select(u => CrearFilaReporte(u, fechaInicio.Date, fechaFin.Date))
            .OrderByDescending(r => r.CantidadVisitas)
            .ThenByDescending(r => r.CaloriasPeriodo)
            .Take(10)
            .ToList();

        return (true, "Top 10 visitantes generado correctamente.", resultado);
    }

    /// <summary>
    /// Obtiene los 10 miembros con menor asistencia y mayor ausentismo en el rango especificado.
    /// </summary>
    public static (bool EsValido, string Mensaje, List<TopUsuarioReporte> Reporte) ObtenerTop10Ausentes(
        List<UsuarioBasico> usuarios,
        DateTime fechaInicio,
        DateTime fechaFin)
    {
        if (fechaFin.Date < fechaInicio.Date)
        {
            return (false, "La fecha final no puede ser menor que la fecha inicial.", new List<TopUsuarioReporte>());
        }

        var resultado = usuarios
            .Select(u => CrearFilaReporte(u, fechaInicio.Date, fechaFin.Date))
            .OrderBy(r => r.CantidadVisitas)
            .ThenByDescending(r => r.DiasInactivo)
            .Take(10)
            .ToList();

        return (true, "Top 10 ausentes generado correctamente.", resultado);
    }

    private static TopUsuarioReporte CrearFilaReporte(UsuarioBasico usuario, DateTime inicio, DateTime fin)
    {
        var enRango = usuario.HistorialAsistencias
            .Where(a => a.FechaParsed.Date >= inicio && a.FechaParsed.Date <= fin)
            .ToList();

        return new TopUsuarioReporte
        {
            UsuarioId = usuario.Id,
            NombreCompleto = usuario.NombreCompleto,
            CantidadVisitas = enRango.Count,
            DiasInactivo = usuario.DiasDesdeUltimoEntrenamiento(),
            CaloriasPeriodo = enRango.Sum(a => a.CaloriasQuemadas)
        };
    }
}
