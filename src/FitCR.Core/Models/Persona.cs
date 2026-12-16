using System.Globalization;

namespace FitCR.Models;

/// <summary>
/// Clase base para las personas registradas en el sistema.
/// </summary>
public abstract class Persona
{
    /// <summary>Identificador unico del usuario en el sistema.</summary>
    public string Id { get; set; } = string.Empty;
    /// <summary>Numero de cedula o documento de identidad.</summary>
    public string Cedula { get; set; } = string.Empty;
    /// <summary>Nombre de pila de la persona.</summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>Apellidos de la persona.</summary>
    public string Apellidos { get; set; } = string.Empty;
    /// <summary>Correo electronico utilizado para contacto e inicio de sesion.</summary>
    public string Correo { get; set; } = string.Empty;
    /// <summary>Edad registrada en años.</summary>
    public int Edad { get; set; }
    /// <summary>Rol operativo dentro de Fit.CR.</summary>
    public string Rol { get; set; } = string.Empty;
    /// <summary>Estado de acceso de la cuenta (Activo, Inactivo o Bloqueado).</summary>
    public string Estado { get; set; } = "Activo";
    /// <summary>Contraseña de acceso de la cuenta.</summary>
    public string Contrasena { get; set; } = "FitCR2026!";
    /// <summary>Indica si el usuario debe definir una nueva clave al iniciar sesion.</summary>
    public bool RequiereCambioContrasena { get; set; }
    /// <summary>Fecha de alta de la cuenta en formato yyyy-MM-dd.</summary>
    public string FechaRegistro { get; set; } = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Nombre y apellidos concatenados.</summary>
    public string NombreCompleto => $"{Nombre} {Apellidos}".Trim();

    /// <summary>Fecha de registro parseada para calculos de antiguedad.</summary>
    public DateTime FechaRegistroParsed => DateTime.TryParse(
        FechaRegistro,
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out var dt)
        ? dt
        : DateTime.Today;

    /// <inheritdoc />
    public override string ToString() => $"{NombreCompleto} ({Rol})";
}
