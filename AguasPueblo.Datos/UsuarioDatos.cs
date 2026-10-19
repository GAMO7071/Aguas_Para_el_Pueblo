using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class UsuarioDatos
{
    // Llama a Usuarios_ObtenerParaLogin. Devuelve null si el correo no existe.
    public Usuario? ObtenerParaLogin(string email)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Usuarios_ObtenerParaLogin", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = email;

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            if (!lector.Read())
            {
                return null;
            }

            return new Usuario
            {
                CodigoUsuario = lector.GetInt32(lector.GetOrdinal("CodigoUsuario")),
                Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                Email = lector.GetString(lector.GetOrdinal("Email")),
                Perfil = lector.GetString(lector.GetOrdinal("Perfil")),
                Contrasena = lector.GetString(lector.GetOrdinal("Contrasena")),
                Estado = lector.GetString(lector.GetOrdinal("Estado"))
            };
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_Insertar. contrasenaHash es el hash BCrypt (se genera en Negocio).
    // Devuelve el código nuevo.
    public int Insertar(Usuario usuario, string contrasenaHash)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Usuarios_Insertar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = usuario.Nombre;
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = usuario.Email;
            comando.Parameters.Add("@Perfil", SqlDbType.VarChar, 20).Value = usuario.Perfil;
            comando.Parameters.Add("@Contrasena", SqlDbType.VarChar, 255).Value = contrasenaHash;

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_Modificar. Si contrasenaHash es null, la contraseña no cambia.
    // Devuelve las filas cambiadas (0 = el código no existe).
    public int Modificar(Usuario usuario, string? contrasenaHash)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Usuarios_Modificar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = usuario.CodigoUsuario;
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = usuario.Nombre;
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = usuario.Email;
            comando.Parameters.Add("@Perfil", SqlDbType.VarChar, 20).Value = usuario.Perfil;
            comando.Parameters.Add("@Contrasena", SqlDbType.VarChar, 255).Value = (object?)contrasenaHash ?? DBNull.Value;

            conexion.Open();
            return comando.ExecuteNonQuery();
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_CambiarEstado (desactivar o reactivar). Devuelve las filas cambiadas.
    public int CambiarEstado(int codigoUsuario, string estado)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Usuarios_CambiarEstado", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = codigoUsuario;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;

            conexion.Open();
            return comando.ExecuteNonQuery();
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_Listar. Los tres filtros son opcionales (null = sin filtro).
    // La lista nunca trae la contraseña.
    public List<Usuario> Listar(string? texto, string? perfil, string? estado)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Usuarios_Listar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = (object?)texto ?? DBNull.Value;
            comando.Parameters.Add("@Perfil", SqlDbType.VarChar, 20).Value = (object?)perfil ?? DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = (object?)estado ?? DBNull.Value;

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            List<Usuario> lista = new List<Usuario>();
            while (lector.Read())
            {
                lista.Add(LeerSinContrasena(lector));
            }
            return lista;
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Usuarios_ObtenerPorCodigo. Devuelve null si no existe.
    public Usuario? ObtenerPorCodigo(int codigoUsuario)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Usuarios_ObtenerPorCodigo", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = codigoUsuario;

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            if (!lector.Read())
            {
                return null;
            }
            return LeerSinContrasena(lector);
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Usuario (sin contraseña: esos procedimientos no la devuelven).
    private static Usuario LeerSinContrasena(SqlDataReader lector)
    {
        return new Usuario
        {
            CodigoUsuario = lector.GetInt32(lector.GetOrdinal("CodigoUsuario")),
            Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
            Email = lector.GetString(lector.GetOrdinal("Email")),
            Perfil = lector.GetString(lector.GetOrdinal("Perfil")),
            Estado = lector.GetString(lector.GetOrdinal("Estado"))
        };
    }
}