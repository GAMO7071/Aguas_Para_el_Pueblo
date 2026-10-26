using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class IngresoDatos
{
    // Llama a Ingreso_Insertar. Devuelve el código nuevo.
    public int Insertar(Ingreso ingreso)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Ingreso_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = ingreso.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(ingreso.Descripcion);
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = ingreso.CodigoProyecto;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = ingreso.CodigoCategoria;

                    SqlParameter parametroMonto = comando.Parameters.Add("@Monto", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = ingreso.Monto;

                    comando.Parameters.Add("@FormaPago", SqlDbType.VarChar, 30).Value = ingreso.FormaPago;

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

    // Llama a Ingreso_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    public int Modificar(Ingreso ingreso)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Ingreso_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoIngreso", SqlDbType.Int).Value = ingreso.CodigoIngreso;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = ingreso.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(ingreso.Descripcion);
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = ingreso.CodigoProyecto;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = ingreso.CodigoCategoria;

                    SqlParameter parametroMonto = comando.Parameters.Add("@Monto", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = ingreso.Monto;

                    comando.Parameters.Add("@FormaPago", SqlDbType.VarChar, 30).Value = ingreso.FormaPago;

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

    // Llama a Ingreso_CambiarEstado (anular o reactivar). Devuelve las filas cambiadas.
    public int CambiarEstado(int codigoIngreso, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Ingreso_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoIngreso", SqlDbType.Int).Value = codigoIngreso;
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

    // Llama a Ingreso_Listar. Los filtros son opcionales (null = sin filtro).
    public List<Ingreso> Listar(int? codigoProyecto, string? texto, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Ingreso_Listar", conexion))
                {
                    object valorProyecto = DBNull.Value;
                    if (codigoProyecto != null)
                    {
                        valorProyecto = codigoProyecto.Value;
                    }

                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = valorProyecto;
                    comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = ValorONulo(texto);
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = ValorONulo(estado);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        List<Ingreso> lista = new List<Ingreso>();
                        while (lector.Read())
                        {
                            Ingreso ingreso = Leer(lector);
                            lista.Add(ingreso);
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

    // Llama a Ingreso_ObtenerPorCodigo. Devuelve null si no existe.
    public Ingreso? ObtenerPorCodigo(int codigoIngreso)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Ingreso_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoIngreso", SqlDbType.Int).Value = codigoIngreso;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Ingreso ingreso = Leer(lector);
                        return ingreso;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Ingreso.
    private static Ingreso Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoIngreso");
        int posFecha = lector.GetOrdinal("Fecha");
        int posDescripcion = lector.GetOrdinal("Descripcion");
        int posProyecto = lector.GetOrdinal("CodigoProyecto");
        int posNombreProyecto = lector.GetOrdinal("NombreProyecto");
        int posCategoria = lector.GetOrdinal("CodigoCategoria");
        int posNombreCategoria = lector.GetOrdinal("NombreCategoria");
        int posMonto = lector.GetOrdinal("Monto");
        int posFormaPago = lector.GetOrdinal("FormaPago");
        int posEstado = lector.GetOrdinal("Estado");

        Ingreso ingreso = new Ingreso();
        ingreso.CodigoIngreso = lector.GetInt32(posCodigo);
        ingreso.Fecha = lector.GetDateTime(posFecha);

        if (!lector.IsDBNull(posDescripcion))
        {
            ingreso.Descripcion = lector.GetString(posDescripcion);
        }

        ingreso.CodigoProyecto = lector.GetInt32(posProyecto);
        ingreso.NombreProyecto = lector.GetString(posNombreProyecto);
        ingreso.CodigoCategoria = lector.GetInt32(posCategoria);
        ingreso.NombreCategoria = lector.GetString(posNombreCategoria);
        ingreso.Monto = lector.GetDecimal(posMonto);
        ingreso.FormaPago = lector.GetString(posFormaPago);
        ingreso.Estado = lector.GetString(posEstado);
        return ingreso;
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