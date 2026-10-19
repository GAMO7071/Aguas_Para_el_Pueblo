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
}