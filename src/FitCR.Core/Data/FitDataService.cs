namespace FitCR.Data;

/// <summary>
/// Fachada Singleton del repositorio relacional EF Core SQLite para acceso compartido en capa de presentacion.
/// Sustituye el almacenamiento anterior en archivos JSON por base de datos relacional.
/// </summary>
public sealed class FitDataService : FitEfRepository
{
    private static FitDataService? _instancia;

    /// <summary>
    /// Obtiene la instancia unica compartida del servicio relacional.
    /// </summary>
    public static FitDataService Instancia => _instancia ??= new FitDataService();

    /// <summary>
    /// Lee o actualiza la contraseña de la cuenta administrativa principal.
    /// </summary>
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

    /// <summary>
    /// Inicializa el servicio apuntando opcionalmente a una ruta personalizada de SQLite.
    /// </summary>
    public FitDataService(string? rutaBaseDatos = null) : base(rutaBaseDatos)
    {
    }
}
