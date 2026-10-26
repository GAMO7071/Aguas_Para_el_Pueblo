using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class EgresoDatos
{
    // Llama a Egreso_Insertar. Devuelve el código nuevo.
    public int Insertar(Egreso egreso)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Egreso_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = egreso.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(egreso.Descripcion);
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = egreso.CodigoSubproyecto;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = egreso.CodigoProveedor;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = egreso.CodigoCategoria;

                    SqlParameter parametroMonto = comando.Parameters.Add("@Monto", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = egreso.Monto;

                    comando.Parameters.Add("@FormaPago", SqlDbType.VarChar, 30).Value = egreso.FormaPago;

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

    // Llama a Egreso_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    public int Modificar(Egreso egreso)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Egreso_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoEgreso", SqlDbType.Int).Value = egreso.CodigoEgreso;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = egreso.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(egreso.Descripcion);
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = egreso.CodigoSubproyecto;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = egreso.CodigoProveedor;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = egreso.CodigoCategoria;

                    SqlParameter parametroMonto = comando.Parameters.Add("@Monto", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = egreso.Monto;

                    comando.Parameters.Add("@FormaPago", SqlDbType.VarChar, 30).Value = egreso.FormaPago;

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

    // Llama a Egreso_CambiarEstado (anular o reactivar). Devuelve las filas cambiadas.
    public int CambiarEstado(int codigoEgreso, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Egreso_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoEgreso", SqlDbType.Int).Value = codigoEgreso;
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

    // Llama a Egreso_Listar. Los filtros son opcionales (null = sin filtro).
    public List<Egreso> Listar(int? codigoProyecto, string? texto, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Egreso_Listar", conexion))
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
                        List<Egreso> lista = new List<Egreso>();
                        while (lector.Read())
                        {
                            Egreso egreso = Leer(lector);
                            lista.Add(egreso);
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

    // Llama a Egreso_ObtenerPorCodigo. Devuelve null si no existe.
    public Egreso? ObtenerPorCodigo(int codigoEgreso)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Egreso_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoEgreso", SqlDbType.Int).Value = codigoEgreso;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Egreso egreso = Leer(lector);
                        return egreso;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Egreso_TotalPorSubproyecto: suma de los egresos Activos del subproyecto.
    // codigoEgresoExcluir = el egreso que se está modificando (null = no excluir ninguno).
    public decimal TotalPorSubproyecto(int codigoSubproyecto, int? codigoEgresoExcluir)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Egreso_TotalPorSubproyecto", conexion))
                {
                    object valorExcluir = DBNull.Value;
                    if (codigoEgresoExcluir != null)
                    {
                        valorExcluir = codigoEgresoExcluir.Value;
                    }

                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;
                    comando.Parameters.Add("@CodigoEgresoExcluir", SqlDbType.Int).Value = valorExcluir;

                    conexion.Open();
                    object? resultado = comando.ExecuteScalar();
                    decimal total = Convert.ToDecimal(resultado);
                    return total;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Egreso.
    private static Egreso Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoEgreso");
        int posFecha = lector.GetOrdinal("Fecha");
        int posDescripcion = lector.GetOrdinal("Descripcion");
        int posSubproyecto = lector.GetOrdinal("CodigoSubproyecto");
        int posNombreSubproyecto = lector.GetOrdinal("NombreSubproyecto");
        int posProyecto = lector.GetOrdinal("CodigoProyecto");
        int posNombreProyecto = lector.GetOrdinal("NombreProyecto");
        int posProveedor = lector.GetOrdinal("CodigoProveedor");
        int posNombreProveedor = lector.GetOrdinal("NombreProveedor");
        int posCategoria = lector.GetOrdinal("CodigoCategoria");
        int posNombreCategoria = lector.GetOrdinal("NombreCategoria");
        int posMonto = lector.GetOrdinal("Monto");
        int posFormaPago = lector.GetOrdinal("FormaPago");
        int posEstado = lector.GetOrdinal("Estado");

        Egreso egreso = new Egreso();
        egreso.CodigoEgreso = lector.GetInt32(posCodigo);
        egreso.Fecha = lector.GetDateTime(posFecha);

        if (!lector.IsDBNull(posDescripcion))
        {
            egreso.Descripcion = lector.GetString(posDescripcion);
        }

        egreso.CodigoSubproyecto = lector.GetInt32(posSubproyecto);
        egreso.NombreSubproyecto = lector.GetString(posNombreSubproyecto);
        egreso.CodigoProyecto = lector.GetInt32(posProyecto);
        egreso.NombreProyecto = lector.GetString(posNombreProyecto);
        egreso.CodigoProveedor = lector.GetInt32(posProveedor);
        egreso.NombreProveedor = lector.GetString(posNombreProveedor);
        egreso.CodigoCategoria = lector.GetInt32(posCategoria);
        egreso.NombreCategoria = lector.GetString(posNombreCategoria);
        egreso.Monto = lector.GetDecimal(posMonto);
        egreso.FormaPago = lector.GetString(posFormaPago);
        egreso.Estado = lector.GetString(posEstado);
        return egreso;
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