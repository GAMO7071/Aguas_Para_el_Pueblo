using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos de los usuarios mediante procedimientos almacenados.
/// </summary>
public class UsuarioDatos
{
    // Llama a Usuarios_ObtenerParaLogin. Devuelve null si el correo no existe.
    // Es el único método que trae el hash de la contraseña.
    /// <summary>
    /// Busca al usuario por correo para iniciar sesión; es el único método que devuelve el hash de la contraseña.
    /// </summary>
    /// <param name="email">Correo electrónico.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Usuario? ObtenerParaLogin(string email)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Usuarios_ObtenerParaLogin", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Usuario usuario = LeerSinContrasena(lector);
                        int posContrasena = lector.GetOrdinal("Contrasena");
                        usuario.Contrasena = lector.GetString(posContrasena);
                        return usuario;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_Insertar. contrasenaHash es el hash BCrypt (se genera en Negocio).
    // Devuelve el código nuevo.
    /// <summary>
    /// Inserta un usuario en la base de datos mediante el procedimiento Usuarios_Insertar.
    /// </summary>
    /// <param name="usuario">Usuario.</param>
    /// <param name="contrasenaHash">Hash BCrypt de la contraseña.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Usuario usuario, string contrasenaHash)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Usuarios_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = usuario.Nombre;
                    comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = usuario.Email;
                    comando.Parameters.Add("@Perfil", SqlDbType.VarChar, 20).Value = usuario.Perfil;
                    comando.Parameters.Add("@Contrasena", SqlDbType.VarChar, 255).Value = contrasenaHash;

                    conexion.Open();
                    object? resultado = comando.ExecuteScalar();
                    int codigo = Convert.ToInt32(resultado);
                    return codigo;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_Modificar. Si contrasenaHash es null, la contraseña no cambia.
    // Devuelve las filas cambiadas (0 = el código no existe).
    /// <summary>
    /// Modifica los datos del usuario mediante el procedimiento Usuarios_Modificar.
    /// </summary>
    /// <param name="usuario">Usuario.</param>
    /// <param name="contrasenaHash">Hash BCrypt de la contraseña.</param>
    /// <returns>Número de filas afectadas.</returns>
    public int Modificar(Usuario usuario, string? contrasenaHash)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Usuarios_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = usuario.CodigoUsuario;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = usuario.Nombre;
                    comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = usuario.Email;
                    comando.Parameters.Add("@Perfil", SqlDbType.VarChar, 20).Value = usuario.Perfil;
                    comando.Parameters.Add("@Contrasena", SqlDbType.VarChar, 255).Value = ValorONulo(contrasenaHash);

                    conexion.Open();
                    int filas = comando.ExecuteNonQuery();
                    return filas;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_CambiarEstado (desactivar o reactivar). Devuelve las filas cambiadas.
    /// <summary>
    /// Cambia el estado del usuario mediante el procedimiento Usuarios_CambiarEstado.
    /// </summary>
    /// <param name="codigoUsuario">Código del usuario.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Número de filas afectadas.</returns>
    public int CambiarEstado(int codigoUsuario, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Usuarios_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = codigoUsuario;
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;

                    conexion.Open();
                    int filas = comando.ExecuteNonQuery();
                    return filas;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_Listar. Los tres filtros son opcionales (null = sin filtro).
    // La lista nunca trae la contraseña.
    /// <summary>
    /// Lista los usuarios con los filtros indicados mediante el procedimiento Usuarios_Listar.
    /// </summary>
    /// <param name="texto">Texto a buscar en los campos principales; null para no filtrar.</param>
    /// <param name="perfil">Perfil del usuario.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Usuario> Listar(string? texto, string? perfil, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Usuarios_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = ValorONulo(texto);
                    comando.Parameters.Add("@Perfil", SqlDbType.VarChar, 20).Value = ValorONulo(perfil);
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = ValorONulo(estado);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        List<Usuario> lista = new List<Usuario>();
                        while (lector.Read())
                        {
                            Usuario usuario = LeerSinContrasena(lector);
                            lista.Add(usuario);
                        }
                        return lista;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_ObtenerPorCodigo. Devuelve null si no existe.
    /// <summary>
    /// Busca el usuario por su código mediante el procedimiento Usuarios_ObtenerPorCodigo.
    /// </summary>
    /// <param name="codigoUsuario">Código del usuario.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Usuario? ObtenerPorCodigo(int codigoUsuario)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Usuarios_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = codigoUsuario;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Usuario usuario = LeerSinContrasena(lector);
                        return usuario;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Usuario (sin contraseña: esos procedimientos no la devuelven).
    private static Usuario LeerSinContrasena(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoUsuario");
        int posNombre = lector.GetOrdinal("Nombre");
        int posEmail = lector.GetOrdinal("Email");
        int posPerfil = lector.GetOrdinal("Perfil");
        int posEstado = lector.GetOrdinal("Estado");

        Usuario usuario = new Usuario();
        usuario.CodigoUsuario = lector.GetInt32(posCodigo);
        usuario.Nombre = lector.GetString(posNombre);
        usuario.Email = lector.GetString(posEmail);
        usuario.Perfil = lector.GetString(posPerfil);
        usuario.Estado = lector.GetString(posEstado);
        return usuario;
    }

    // Si el texto es null devuelve DBNull.Value (lo que SQL Server entiende como "sin valor").
    private static object ValorONulo(string? texto)
    {
        if (texto == null)
        {
            return DBNull.Value;
        }

        return texto;
    }
}