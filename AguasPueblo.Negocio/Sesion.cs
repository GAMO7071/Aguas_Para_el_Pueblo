using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

// Guarda quien inició sesión. Los demás módulos la usan para la auditoría y los permisos.
public static class Sesion
{
    public static Usuario? UsuarioActual { get; private set; }

    public static void Iniciar(Usuario usuario)
    {
        UsuarioActual = usuario;
    }

    public static void Cerrar()
    {
        UsuarioActual = null;
    }
}