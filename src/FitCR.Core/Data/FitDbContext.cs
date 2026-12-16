using System.Text.Json;
using FitCR.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FitCR.Data;

/// <summary>
/// Contexto de base de datos relacional Entity Framework Core sobre SQLite para Fit.CR v2.
/// </summary>
public class FitDbContext : DbContext
{
    /// <summary>
    /// Inicializa el contexto de Entity Framework Core con las opciones configuradas.
    /// </summary>
    public FitDbContext(DbContextOptions<FitDbContext> options) : base(options)
    {
    }

    /// <summary>Conjunto de miembros regulares registrados.</summary>
    public DbSet<UsuarioBasico> UsuariosBasicos => Set<UsuarioBasico>();
    /// <summary>Conjunto base de entrenadores (personales y de gimnasio).</summary>
    public DbSet<Entrenador> Entrenadores => Set<Entrenador>();
    /// <summary>Conjunto de entrenadores personales.</summary>
    public DbSet<EntrenadorPersonal> EntrenadoresPersonales => Set<EntrenadorPersonal>();
    /// <summary>Conjunto de entrenadores de gimnasio.</summary>
    public DbSet<EntrenadorGimnasio> EntrenadoresGimnasio => Set<EntrenadorGimnasio>();
    /// <summary>Conjunto de administradores del sistema.</summary>
    public DbSet<Administrador> Administradores => Set<Administrador>();
    /// <summary>Conjunto de rutinas de entrenamiento.</summary>
    public DbSet<Rutina> Rutinas => Set<Rutina>();
    /// <summary>Conjunto de ejercicios incluidos en rutinas.</summary>
    public DbSet<Ejercicio> Ejercicios => Set<Ejercicio>();
    /// <summary>Conjunto de asistencias registradas.</summary>
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();
    /// <summary>Conjunto de mediciones antropometricas.</summary>
    public DbSet<Medicion> Mediciones => Set<Medicion>();
    /// <summary>Conjunto de insignias obtenidas por los miembros.</summary>
    public DbSet<Insignia> Insignias => Set<Insignia>();
    /// <summary>Conjunto de notificaciones dirigidas a miembros y entrenadores.</summary>
    public DbSet<Notificacion> Notificaciones => Set<Notificacion>();
    /// <summary>Conjunto de clases grupales programadas.</summary>
    public DbSet<ClaseGrupal> ClasesGrupales => Set<ClaseGrupal>();
    /// <summary>Conjunto de inscripciones N:M entre miembros y clases grupales.</summary>
    public DbSet<InscripcionClase> InscripcionesClases => Set<InscripcionClase>();
    /// <summary>Conjunto de cobros de mensualidad.</summary>
    public DbSet<PagoMensualidad> PagosMensualidad => Set<PagoMensualidad>();
    /// <summary>Conjunto de facturas electronicas emitidas.</summary>
    public DbSet<Factura> Facturas => Set<Factura>();

    /// <summary>Configura el mapeo de tablas, claves, relaciones y herencia TPH en SQLite.</summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var listaStringConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => string.IsNullOrWhiteSpace(v)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>());

        var listaStringComparer = new ValueComparer<List<string>>(
            (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList());

        // UsuarioBasico y relaciones 1:N
        modelBuilder.Entity<UsuarioBasico>(e =>
        {
            e.ToTable("UsuariosBasicos");
            e.HasKey(u => u.Id);
            e.Ignore(u => u.NombreCompleto);
            e.Ignore(u => u.FechaRegistroParsed);

            e.HasMany(u => u.Rutinas).WithOne().HasForeignKey("UsuarioBasicoId").OnDelete(DeleteBehavior.Cascade);
            e.HasMany(u => u.HistorialAsistencias).WithOne().HasForeignKey("UsuarioBasicoId").OnDelete(DeleteBehavior.Cascade);
            e.HasMany(u => u.HistorialMediciones).WithOne().HasForeignKey("UsuarioBasicoId").OnDelete(DeleteBehavior.Cascade);
            e.HasMany(u => u.Insignias).WithOne().HasForeignKey("UsuarioBasicoId").OnDelete(DeleteBehavior.Cascade);
            e.HasMany(u => u.Notificaciones).WithOne().HasForeignKey("UsuarioBasicoId").OnDelete(DeleteBehavior.Cascade);
        });

        // Jerarquia Entrenador (TPH)
        modelBuilder.Entity<Entrenador>(e =>
        {
            e.ToTable("Entrenadores");
            e.HasKey(x => x.Id);
            e.Ignore(x => x.NombreCompleto);
            e.Ignore(x => x.FechaRegistroParsed);
            e.HasDiscriminator<string>("Rol")
                .HasValue<EntrenadorPersonal>("EntrenadorPersonal")
                .HasValue<EntrenadorGimnasio>("EntrenadorGimnasio");

            e.Property(x => x.Certificaciones)
                .HasConversion(listaStringConverter)
                .Metadata.SetValueComparer(listaStringComparer);

            e.HasMany(x => x.Notificaciones).WithOne().HasForeignKey("EntrenadorId").OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EntrenadorPersonal>(e =>
        {
            e.Property(x => x.ClientesAsignadosIds)
                .HasConversion(listaStringConverter)
                .Metadata.SetValueComparer(listaStringComparer);
        });

        modelBuilder.Entity<EntrenadorGimnasio>(e =>
        {
            e.Property(x => x.ClasesImpartidasIds)
                .HasConversion(listaStringConverter)
                .Metadata.SetValueComparer(listaStringComparer);
        });

        modelBuilder.Entity<Administrador>(e =>
        {
            e.ToTable("Administradores");
            e.HasKey(x => x.Id);
            e.Ignore(x => x.NombreCompleto);
            e.Ignore(x => x.FechaRegistroParsed);
        });

        modelBuilder.Entity<Rutina>(e =>
        {
            e.ToTable("Rutinas");
            e.HasKey(x => x.Id);
            e.Ignore(x => x.VolumenTotalKg);
            e.Ignore(x => x.CaloriasTotales);
            e.Ignore(x => x.FechaVencimientoParsed);
            e.HasMany(r => r.Ejercicios).WithOne().HasForeignKey("RutinaId").OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Ejercicio>(e =>
        {
            e.ToTable("Ejercicios");
            e.HasKey(x => x.Id);
            e.Ignore(x => x.VolumenLevantadoKg);
        });

        modelBuilder.Entity<Asistencia>(e =>
        {
            e.ToTable("Asistencias");
            e.HasKey(x => x.Id);
            e.Ignore(x => x.FechaParsed);
        });

        modelBuilder.Entity<Medicion>(e =>
        {
            e.ToTable("Mediciones");
            e.HasKey(x => x.Id);
            e.Ignore(x => x.FechaParsed);
        });

        modelBuilder.Entity<Insignia>(e =>
        {
            e.ToTable("Insignias");
            e.HasKey(x => x.RegistroId);
            e.Ignore(x => x.EsVerguenza);
        });

        modelBuilder.Entity<Notificacion>(e =>
        {
            e.ToTable("Notificaciones");
            e.HasKey(x => x.Id);
        });

        modelBuilder.Entity<ClaseGrupal>(e =>
        {
            e.ToTable("ClasesGrupales");
            e.HasKey(x => x.Id);
            e.Ignore(x => x.RangoHorario);
            e.Ignore(x => x.CuposDisponibles);
            e.Ignore(x => x.HayCupo);
            e.Property(x => x.Inscritos)
                .HasConversion(listaStringConverter)
                .Metadata.SetValueComparer(listaStringComparer);
        });

        modelBuilder.Entity<InscripcionClase>(e =>
        {
            e.ToTable("InscripcionesClases");
            e.HasKey(x => x.Id);
        });

        modelBuilder.Entity<PagoMensualidad>(e =>
        {
            e.ToTable("PagosMensualidad");
            e.HasKey(x => x.Id);
            e.Ignore(x => x.FechaVencimientoParsed);
            e.Ignore(x => x.DiasParaVencimiento);
        });

        modelBuilder.Entity<Factura>(e =>
        {
            e.ToTable("Facturas");
            e.HasKey(x => x.Id);
        });
    }
}
