namespace AguasPueblo.Entidades;

/// <summary>
/// Usuario del sistema con su perfil y estado.
/// </summary>
public class Usuario
{
    /// <summary>
    /// Código del usuario.
    /// </summary>
    public int CodigoUsuario { get; set; }
    /// <summary>
    /// Nombre de la persona.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>
    /// Correo electrónico (único), usado para iniciar sesión.
    /// </summary>
    public string Email { get; set; } = string.Empty;
    /// <summary>
    /// Perfil del usuario (Gerente, Contador o Administrador).
    /// </summary>
    public string Perfil { get; set; } = string.Empty;

    // Hash BCrypt. Solo viene lleno cuando se consulta para iniciar sesion.
    /// <summary>
    /// Contraseña (hash BCrypt cuando viene de la base de datos).
    /// </summary>
    public string Contrasena { get; set; } = string.Empty;

    /// <summary>
    /// Estado del usuario (Activo o Inactivo).
    /// </summary>
    public string Estado { get; set; } = string.Empty;
}