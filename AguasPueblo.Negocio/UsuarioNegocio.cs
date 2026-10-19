using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

public class UsuarioNegocio
{
    private readonly UsuarioDatos _usuarioDatos = new UsuarioDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-01 Iniciar sesión. Devuelve el usuario o lanza NegocioException con el mensaje a mostrar.
    public Usuario IniciarSesion(string email, string contrasena)
    {
        email = email.Trim();

        if (email.Length == 0 || contrasena.Length == 0)
        {
            throw new NegocioException("Ingrese su correo y su contraseña.");
        }

        Usuario? usuario;
        try
        {
            usuario = _usuarioDatos.ObtenerParaLogin(email);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        // Mismo mensaje si el correo no existe o si la contraseña falla,
        // para no revelar qué correos están registrados.
        if (usuario == null || !ContrasenaValida(contrasena, usuario.Contrasena))
        {
            throw new NegocioException("Correo o contraseña incorrectos.");
        }

        if (usuario.Estado != Estados.Activo)
        {
            throw new NegocioException("Su usuario está inactivo. Comuníquese con el administrador.");
        }

        usuario.Contrasena = string.Empty; // el hash no se queda en memoria
        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.InicioSesion,
            AuditoriaNegocio.Modulos.Acceso);

        Sesion.Iniciar(usuario);
        return usuario;
    }

    private static bool ContrasenaValida(string contrasena, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(contrasena, hash);
        }
        catch (Exception)
        {
            // Un hash con formato inválido cuenta como contraseña incorrecta.
            return false;
        }
    }
}