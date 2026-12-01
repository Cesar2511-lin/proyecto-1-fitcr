namespace FitCR.Data;

/// <summary>
/// Fachada Singleton del repositorio relacional EF Core SQLite para acceso compartido en capa de presentacion.
/// Sustituye el almacenamiento anterior en archivos JSON por base de datos relacional.
/// </summary>
public sealed class FitDataService : FitEfRepository
{
    private static FitDataService? _instancia;

    public static FitDataService Instancia => _instancia ??= new FitDataService();

    public string ContrasenaAdmin
    {
        get
        {
            var admin = ObtenerAdministradores().FirstOrDefault();
            return admin?.Contrasena ?? "FitCR2026!";
        }
        set
        {
            var admin = ObtenerAdministradores().FirstOrDefault();
            if (admin != null)
            {
                admin.Contrasena = value;
                GuardarAdministrador(admin);
            }
        }
    }

    public FitDataService(string? rutaBaseDatos = null) : base(rutaBaseDatos)
    {
    }
}
