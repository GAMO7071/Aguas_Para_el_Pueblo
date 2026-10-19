using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class CategoriaDatos
{
    // Llama a Categoria_Insertar. Devuelve el código nuevo.
    public int Insertar(Categoria categoria)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Categoria_Insertar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = categoria.Nombre;
            comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = categoria.Tipo;
            comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = (object?)categoria.Descripcion ?? DBNull.Value;

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Categoria_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    public int Modificar(Categoria categoria)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Categoria_Modificar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = categoria.CodigoCategoria;
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = categoria.Nombre;
            comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = categoria.Tipo;
            comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = (object?)categoria.Descripcion ?? DBNull.Value;

            conexion.Open();
            return comando.ExecuteNonQuery();
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Categoria_CambiarEstado (desactivar o reactivar). Devuelve las filas cambiadas.
    public int CambiarEstado(int codigoCategoria, string estado)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Categoria_CambiarEstado", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = codigoCategoria;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;

            conexion.Open();
            return comando.ExecuteNonQuery();
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Categoria_Listar. Los tres filtros son opcionales (null = sin filtro).
    // Sirve también para llenar combos de otras pantallas: Listar(null, TiposCategoria.Egreso, Estados.Activo).
    public List<Categoria> Listar(string? texto, string? tipo, string? estado)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Categoria_Listar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = (object?)texto ?? DBNull.Value;
            comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = (object?)tipo ?? DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = (object?)estado ?? DBNull.Value;

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            List<Categoria> lista = new List<Categoria>();
            while (lector.Read())
            {
                lista.Add(Leer(lector));
            }
            return lista;
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Categoria_ObtenerPorCodigo. Devuelve null si no existe.
    public Categoria? ObtenerPorCodigo(int codigoCategoria)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Categoria_ObtenerPorCodigo", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = codigoCategoria;

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            if (!lector.Read())
            {
                return null;
            }
            return Leer(lector);
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual del lector en una Categoria.
    private static Categoria Leer(SqlDataReader lector)
    {
        int posDescripcion = lector.GetOrdinal("Descripcion");

        return new Categoria
        {
            CodigoCategoria = lector.GetInt32(lector.GetOrdinal("CodigoCategoria")),
            Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
            Tipo = lector.GetString(lector.GetOrdinal("Tipo")),
            Descripcion = lector.IsDBNull(posDescripcion) ? null : lector.GetString(posDescripcion),
            Estado = lector.GetString(lector.GetOrdinal("Estado"))
        };
    }
}