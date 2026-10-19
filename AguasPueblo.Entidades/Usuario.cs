namespace AguasPueblo.Entidades;

public class Usuario
{
    public int CodigoUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;

    // Hash BCrypt. Solo viene lleno cuando se consulta para iniciar sesion.
    public string Contrasena { get; set; } = string.Empty;

    public string Estado { get; set; } = string.Empty;
}