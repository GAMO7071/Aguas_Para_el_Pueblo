using System.Data;
using Microsoft.Data.SqlClient;
using AguasPueblo.Entidades;

namespace AguasPueblo.Datos;

public class CategoriaDatos
{
    public int Insertar(Categoria categoria)
    {
        try
        {
            using var conexion = Conexion.Crear();
            using var comando = new SqlCommand("Categoria_Insertar", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = categoria.Nombre;
            comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 30).Value = categoria.Tipo;
            comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = (object?)categoria.Descripcion ?? DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = categoria.Estado;

            conexion.Open();
            var resultado = comando.ExecuteScalar();
            return Convert.ToInt32(resultado);
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    public bool Modificar(Categoria categoria)
    {
        try
        {
            using var conexion = Conexion.Crear();
            using var comando = new SqlCommand("Categoria_Modificar", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = categoria.CodigoCategoria;
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = categoria.Nombre;
            comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 30).Value = categoria.Tipo;
            comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = (object?)categoria.Descripcion ?? DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = categoria.Estado;

            conexion.Open();
            int filasAfectadas = comando.ExecuteNonQuery();
            return filasAfectadas > 0;
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    public bool CambiarEstado(int codigoCategoria, string nuevoEstado)
    {
        try
        {
            using var conexion = Conexion.Crear();
            using var comando = new SqlCommand("Categoria_CambiarEstado", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = codigoCategoria;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = nuevoEstado;

            conexion.Open();
            int filasAfectadas = comando.ExecuteNonQuery();
            return filasAfectadas > 0;
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    public List<Categoria> Listar(string? texto, string? tipo, string? estado)
    {
        var lista = new List<Categoria>();

        try
        {
            using var conexion = Conexion.Crear();
            using var comando = new SqlCommand("Categoria_Listar", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = (object?)texto ?? DBNull.Value;
            comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 30).Value = (object?)tipo ?? DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = (object?)estado ?? DBNull.Value;

            conexion.Open();
            using var lector = comando.ExecuteReader();

            while (lector.Read())
            {
                lista.Add(new Categoria
                {
                    CodigoCategoria = Convert.ToInt32(lector["CodigoCategoria"]),
                    Nombre = lector["Nombre"].ToString() ?? string.Empty,
                    Tipo = lector["Tipo"].ToString() ?? string.Empty,
                    Descripcion = lector["Descripcion"] == DBNull.Value ? null : lector["Descripcion"].ToString(),
                    Estado = lector["Estado"].ToString() ?? string.Empty
                });
            }

            return lista;
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    public Categoria? ObtenerPorCodigo(int codigoCategoria)
    {
        try
        {
            using var conexion = Conexion.Crear();
            using var comando = new SqlCommand("Categoria_ObtenerPorCodigo", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = codigoCategoria;

            conexion.Open();
            using var lector = comando.ExecuteReader();

            if (lector.Read())
            {
                return new Categoria
                {
                    CodigoCategoria = Convert.ToInt32(lector["CodigoCategoria"]),
                    Nombre = lector["Nombre"].ToString() ?? string.Empty,
                    Tipo = lector["Tipo"].ToString() ?? string.Empty,
                    Descripcion = lector["Descripcion"] == DBNull.Value ? null : lector["Descripcion"].ToString(),
                    Estado = lector["Estado"].ToString() ?? string.Empty
                };
            }

            return null;
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }
}
