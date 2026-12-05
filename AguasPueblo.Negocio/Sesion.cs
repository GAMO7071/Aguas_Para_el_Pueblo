using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

// Guarda quien inició sesión. Los demás módulos la usan para la auditoría y los permisos.
/// <summary>
/// Guarda el usuario que inició sesión mientras la aplicación está abierta.
/// </summary>
public static class Sesion
{
    /// <summary>
    /// Usuario con la sesión iniciada, o null si no hay sesión.
    /// </summary>
    public static Usuario? UsuarioActual { get; private set; }

    /// <summary>
    /// Guarda al usuario que inició sesión.
    /// </summary>
    /// <param name="usuario">Usuario.</param>
    public static void Iniciar(Usuario usuario)
    {
        UsuarioActual = usuario;
    }

    /// <summary>
    /// Cierra la sesión actual.
    /// </summary>
    public static void Cerrar()
    {
        UsuarioActual = null;
    }
}