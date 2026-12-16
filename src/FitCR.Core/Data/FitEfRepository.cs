using System.Globalization;
using FitCR.Models;
using Microsoft.EntityFrameworkCore;

namespace FitCR.Data;

/// <summary>
/// Repositorio relacional sobre SQLite con Entity Framework Core que sustituye la persistencia por archivos.
/// </summary>
public class FitEfRepository : IFitRepository
{
    private static readonly object SyncLock = new();
    private readonly DbContextOptions<FitDbContext> _options;

    /// <summary>Ruta del archivo SQLite o modo en memoria utilizado por el repositorio.</summary>
    public string RutaBaseDatos { get; }

    /// <summary>
    /// Inicializa el repositorio SQLite y ejecuta el sembrado inicial si la base esta vacia.
    /// </summary>
    public FitEfRepository(string? rutaPersonalizada = null)
    {
        RutaBaseDatos = string.IsNullOrWhiteSpace(rutaPersonalizada)
            ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fitcr.db")
            : rutaPersonalizada;

        var builder = new DbContextOptionsBuilder<FitDbContext>();
        if (string.Equals(RutaBaseDatos, ":memory:", StringComparison.OrdinalIgnoreCase))
        {
            builder.UseSqlite("DataSource=:memory:");
        }
        else
        {
            var dir = Path.GetDirectoryName(RutaBaseDatos);
            if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            builder.UseSqlite($"Data Source={RutaBaseDatos}");
        }

        _options = builder.Options;
        CargarDatos();
    }

    /// <summary>
    /// Inicializa el repositorio utilizando opciones de DbContext inyectadas externamente.
    /// </summary>
    public FitEfRepository(DbContextOptions<FitDbContext> options)
    {
        RutaBaseDatos = "CustomOptions";
        _options = options;
        CargarDatos();
    }

    private FitDbContext CrearContexto() => new(_options);

    /// <inheritdoc/>
    public void CargarDatos()
    {
        lock (SyncLock)
        {
            using var db = CrearContexto();
            FitDatabaseSeeder.InicializarSiVacio(db);
        }
    }

    /// <inheritdoc/>
    public List<UsuarioBasico> ObtenerUsuarios()
    {
        using var db = CrearContexto();
        return db.UsuariosBasicos
            .AsNoTracking()
            .Include(u => u.Rutinas)
                .ThenInclude(r => r.Ejercicios)
            .Include(u => u.HistorialAsistencias)
            .Include(u => u.HistorialMediciones)
            .Include(u => u.Insignias)
            .Include(u => u.Notificaciones)
            .OrderBy(u => u.Id)
            .ToList();
    }

    /// <inheritdoc/>
    public List<Entrenador> ObtenerEntrenadores()
    {
        using var db = CrearContexto();
        return db.Entrenadores
            .AsNoTracking()
            .Include(e => e.Notificaciones)
            .OrderBy(e => e.Id)
            .ToList();
    }

    /// <inheritdoc/>
    public List<Administrador> ObtenerAdministradores()
    {
        using var db = CrearContexto();
        return db.Administradores
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .ToList();
    }

    /// <inheritdoc/>
    public List<ClaseGrupal> ObtenerClasesGrupales()
    {
        using var db = CrearContexto();
        var clases = db.ClasesGrupales.AsNoTracking().OrderBy(c => c.Id).ToList();
        var inscripciones = db.InscripcionesClases.AsNoTracking().ToList();
        foreach (var c in clases)
        {
            var relIds = inscripciones
                .Where(i => i.ClaseGrupalId == c.Id)
                .Select(i => i.UsuarioBasicoId)
                .ToList();
            if (relIds.Count > 0)
            {
                c.Inscritos = relIds;
            }
        }
        return clases;
    }

    /// <inheritdoc/>
    public List<PagoMensualidad> ObtenerPagos()
    {
        using var db = CrearContexto();
        return db.PagosMensualidad.AsNoTracking().OrderBy(p => p.FechaVencimiento).ToList();
    }

    /// <inheritdoc/>
    public List<Factura> ObtenerFacturas()
    {
        using var db = CrearContexto();
        return db.Facturas.AsNoTracking().OrderByDescending(f => f.FechaEmision).ToList();
    }

    /// <inheritdoc/>
    public void GuardarUsuario(UsuarioBasico usuario)
    {
        lock (SyncLock)
        {
            using var db = CrearContexto();
            var existente = db.UsuariosBasicos
                .Include(u => u.Rutinas).ThenInclude(r => r.Ejercicios)
                .Include(u => u.HistorialAsistencias)
                .Include(u => u.HistorialMediciones)
                .Include(u => u.Insignias)
                .Include(u => u.Notificaciones)
                .FirstOrDefault(u => u.Id == usuario.Id);

            if (existente == null)
            {
                db.UsuariosBasicos.Add(usuario);
                db.SaveChanges();
                return;
            }

            using var tx = db.Database.BeginTransaction();
            db.Entry(existente).CurrentValues.SetValues(usuario);

            db.Ejercicios.RemoveRange(existente.Rutinas.SelectMany(r => r.Ejercicios));
            db.Rutinas.RemoveRange(existente.Rutinas);
            db.Asistencias.RemoveRange(existente.HistorialAsistencias);
            db.Mediciones.RemoveRange(existente.HistorialMediciones);
            db.Insignias.RemoveRange(existente.Insignias);
            db.Notificaciones.RemoveRange(existente.Notificaciones);
            db.SaveChanges();

            foreach (var rut in usuario.Rutinas)
            {
                existente.Rutinas.Add(rut);
            }
            foreach (var a in usuario.HistorialAsistencias)
            {
                existente.HistorialAsistencias.Add(a);
            }
            foreach (var m in usuario.HistorialMediciones)
            {
                existente.HistorialMediciones.Add(m);
            }
            foreach (var ins in usuario.Insignias)
            {
                existente.Insignias.Add(ins);
            }
            foreach (var n in usuario.Notificaciones)
            {
                existente.Notificaciones.Add(n);
            }

            db.SaveChanges();
            tx.Commit();
        }
    }

    /// <inheritdoc/>
    public void EliminarUsuario(string usuarioId)
    {
        lock (SyncLock)
        {
            using var db = CrearContexto();
            var existente = db.UsuariosBasicos.FirstOrDefault(u => u.Id == usuarioId);
            if (existente != null)
            {
                var inscripciones = db.InscripcionesClases.Where(i => i.UsuarioBasicoId == usuarioId).ToList();
                db.InscripcionesClases.RemoveRange(inscripciones);
                db.UsuariosBasicos.Remove(existente);
                db.SaveChanges();
            }
        }
    }

    /// <inheritdoc/>
    public void GuardarEntrenador(Entrenador entrenador)
    {
        lock (SyncLock)
        {
            using var db = CrearContexto();
            var existente = db.Entrenadores
                .Include(e => e.Notificaciones)
                .FirstOrDefault(e => e.Id == entrenador.Id);

            if (existente == null)
            {
                db.Entrenadores.Add(entrenador);
                db.SaveChanges();
                return;
            }

            using var tx = db.Database.BeginTransaction();
            db.Entry(existente).CurrentValues.SetValues(entrenador);
            existente.Certificaciones = new List<string>(entrenador.Certificaciones);

            if (existente is EntrenadorPersonal epDest && entrenador is EntrenadorPersonal epOrig)
            {
                epDest.ClientesAsignadosIds = new List<string>(epOrig.ClientesAsignadosIds);
            }
            else if (existente is EntrenadorGimnasio egDest && entrenador is EntrenadorGimnasio egOrig)
            {
                egDest.ClasesImpartidasIds = new List<string>(egOrig.ClasesImpartidasIds);
            }

            db.Notificaciones.RemoveRange(existente.Notificaciones);
            db.SaveChanges();

            foreach (var n in entrenador.Notificaciones)
            {
                existente.Notificaciones.Add(n);
            }

            db.SaveChanges();
            tx.Commit();
        }
    }

    /// <inheritdoc/>
    public void GuardarAdministrador(Administrador administrador)
    {
        lock (SyncLock)
        {
            using var db = CrearContexto();
            var existente = db.Administradores.FirstOrDefault(a => a.Id == administrador.Id);
            if (existente == null)
            {
                db.Administradores.Add(administrador);
            }
            else
            {
                db.Entry(existente).CurrentValues.SetValues(administrador);
            }
            db.SaveChanges();
        }
    }

    /// <inheritdoc/>
    public void GuardarClase(ClaseGrupal clase)
    {
        lock (SyncLock)
        {
            using var db = CrearContexto();
            var existente = db.ClasesGrupales.FirstOrDefault(c => c.Id == clase.Id);
            if (existente == null)
            {
                db.ClasesGrupales.Add(clase);
            }
            else
            {
                db.Entry(existente).CurrentValues.SetValues(clase);
                existente.Inscritos = new List<string>(clase.Inscritos);
            }

            var actuales = db.InscripcionesClases.Where(i => i.ClaseGrupalId == clase.Id).ToList();
            db.InscripcionesClases.RemoveRange(actuales);
            foreach (var uId in clase.Inscritos.Distinct())
            {
                db.InscripcionesClases.Add(new InscripcionClase
                {
                    ClaseGrupalId = clase.Id,
                    UsuarioBasicoId = uId,
                    FechaInscripcion = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                });
            }

            db.SaveChanges();
        }
    }

    /// <inheritdoc/>
    public void GuardarPago(PagoMensualidad pago)
    {
        lock (SyncLock)
        {
            using var db = CrearContexto();
            var existente = db.PagosMensualidad.FirstOrDefault(p => p.Id == pago.Id);
            if (existente == null)
            {
                db.PagosMensualidad.Add(pago);
            }
            else
            {
                db.Entry(existente).CurrentValues.SetValues(pago);
            }
            db.SaveChanges();
        }
    }

    /// <inheritdoc/>
    public void GuardarFactura(Factura factura)
    {
        lock (SyncLock)
        {
            using var db = CrearContexto();
            var existente = db.Facturas.FirstOrDefault(f => f.Id == factura.Id);
            if (existente == null)
            {
                db.Facturas.Add(factura);
            }
            else
            {
                db.Entry(existente).CurrentValues.SetValues(factura);
            }
            db.SaveChanges();
        }
    }
}
