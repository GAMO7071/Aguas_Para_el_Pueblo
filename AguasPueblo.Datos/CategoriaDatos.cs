using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos de las categorías mediante procedimientos almacenados.
/// </summary>
public class CategoriaDatos
{
    // Llama a Categoria_Insertar. Devuelve el código nuevo.
    /// <summary>
    /// Inserta una categoría en la base de datos mediante el procedimiento Categoria_Insertar.
    /// </summary>
    /// <param name="categoria">Categoría.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Categoria categoria)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Categoria_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = categoria.Nombre;
                    comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = categoria.Tipo;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(categoria.Descripcion);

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

    // Llama a Categoria_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    /// <summary>
    /// Modifica los datos de la categoría mediante el procedimiento Categoria_Modificar.
    /// </summary>
    /// <param name="categoria">Categoría.</param>
    /// <returns>Número de filas afectadas.</returns>
    public int Modificar(Categoria categoria)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Categoria_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = categoria.CodigoCategoria;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = categoria.Nombre;
                    comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = categoria.Tipo;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(categoria.Descripcion);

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

    // Llama a Categoria_CambiarEstado (desactivar o reactivar). Devuelve las filas cambiadas.
    /// <summary>
    /// Cambia el estado de la categoría mediante el procedimiento Categoria_CambiarEstado.
    /// </summary>
    /// <param name="codigoCategoria">Código de la categoría.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Número de filas afectadas.</returns>
    public int CambiarEstado(int codigoCategoria, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Categoria_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = codigoCategoria;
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

    // Llama a Categoria_Listar. Los tres filtros son opcionales (null = sin filtro).
    // Sirve también para llenar combos de otras pantallas: Listar(null, TiposCategoria.Egreso, Estados.Activo).
    /// <summary>
    /// Lista las categorías con los filtros indicados mediante el procedimiento Categoria_Listar.
    /// </summary>
    /// <param name="texto">Texto a buscar en los campos principales; null para no filtrar.</param>
    /// <param name="tipo">Tipo.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Categoria> Listar(string? texto, string? tipo, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Categoria_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = ValorONulo(texto);
                    comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 10).Value = ValorONulo(tipo);
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = ValorONulo(estado);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        List<Categoria> lista = new List<Categoria>();
                        while (lector.Read())
                        {
                            Categoria categoria = Leer(lector);
                            lista.Add(categoria);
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

    // Llama a Categoria_ObtenerPorCodigo. Devuelve null si no existe.
    /// <summary>
    /// Busca la categoría por su código mediante el procedimiento Categoria_ObtenerPorCodigo.
    /// </summary>
    /// <param name="codigoCategoria">Código de la categoría.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Categoria? ObtenerPorCodigo(int codigoCategoria)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Categoria_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = codigoCategoria;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Categoria categoria = Leer(lector);
                        return categoria;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual del lector en una Categoria.
    private static Categoria Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoCategoria");
        int posNombre = lector.GetOrdinal("Nombre");
        int posTipo = lector.GetOrdinal("Tipo");
        int posDescripcion = lector.GetOrdinal("Descripcion");
        int posEstado = lector.GetOrdinal("Estado");

        string? descripcion = null;
        if (!lector.IsDBNull(posDescripcion))
        {
            descripcion = lector.GetString(posDescripcion);
        }

        Categoria categoria = new Categoria();
        categoria.CodigoCategoria = lector.GetInt32(posCodigo);
        categoria.Nombre = lector.GetString(posNombre);
        categoria.Tipo = lector.GetString(posTipo);
        categoria.Descripcion = descripcion;
        categoria.Estado = lector.GetString(posEstado);
        return categoria;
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