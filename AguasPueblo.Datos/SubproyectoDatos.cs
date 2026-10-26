using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class SubproyectoDatos
{
    // Llama a Subproyecto_Insertar. Nace sin presupuesto. Devuelve el código nuevo.
    public int Insertar(Subproyecto subproyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = subproyecto.CodigoProyecto;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = subproyecto.Nombre;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = subproyecto.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(subproyecto.Descripcion);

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

    // Llama a Subproyecto_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    public int Modificar(Subproyecto subproyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = subproyecto.CodigoSubproyecto;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = subproyecto.Nombre;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = subproyecto.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(subproyecto.Descripcion);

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

    // Llama a Subproyecto_CambiarEstado (desactivar, reactivar o finalizar). Devuelve las filas cambiadas.
    public int CambiarEstado(int codigoSubproyecto, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;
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

    // Llama a Subproyecto_Listar. Los tres filtros son opcionales (null = sin filtro).
    public List<Subproyecto> Listar(int? codigoProyecto, string? texto, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Listar", conexion))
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
                        List<Subproyecto> lista = new List<Subproyecto>();
                        while (lector.Read())
                        {
                            Subproyecto subproyecto = Leer(lector);
                            lista.Add(subproyecto);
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

    // Llama a Subproyecto_ObtenerPorCodigo. Devuelve null si no existe.
    public Subproyecto? ObtenerPorCodigo(int codigoSubproyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Subproyecto subproyecto = Leer(lector);
                        return subproyecto;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Subproyecto_AsignarPresupuesto. codigoPresupuesto = null quita el presupuesto.
    // Devuelve las filas cambiadas (0 = el subproyecto no existe).
    public int AsignarPresupuesto(int codigoSubproyecto, int? codigoPresupuesto, decimal monto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_AsignarPresupuesto", conexion))
                {
                    object valorPresupuesto = DBNull.Value;
                    if (codigoPresupuesto != null)
                    {
                        valorPresupuesto = codigoPresupuesto.Value;
                    }

                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;
                    comando.Parameters.Add("@CodigoPresupuesto", SqlDbType.Int).Value = valorPresupuesto;

                    SqlParameter parametroMonto = comando.Parameters.Add("@Monto", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = monto;

                    conexion.Open();
                    object? resultado = comando.ExecuteScalar();
                    int filas = Convert.ToInt32(resultado);
                    return filas;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Subproyecto.
    private static Subproyecto Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoSubproyecto");
        int posCodigoProyecto = lector.GetOrdinal("CodigoProyecto");
        int posProyecto = lector.GetOrdinal("NombreProyecto");
        int posPresupuesto = lector.GetOrdinal("CodigoPresupuesto");
        int posNombre = lector.GetOrdinal("Nombre");
        int posFecha = lector.GetOrdinal("Fecha");
        int posDescripcion = lector.GetOrdinal("Descripcion");
        int posEstado = lector.GetOrdinal("Estado");
        int posAsignado = lector.GetOrdinal("PresupuestoAsignado");

        Subproyecto subproyecto = new Subproyecto();
        subproyecto.CodigoSubproyecto = lector.GetInt32(posCodigo);
        subproyecto.CodigoProyecto = lector.GetInt32(posCodigoProyecto);
        subproyecto.NombreProyecto = lector.GetString(posProyecto);

        if (!lector.IsDBNull(posPresupuesto))
        {
            subproyecto.CodigoPresupuesto = lector.GetInt32(posPresupuesto);
        }

        subproyecto.Nombre = lector.GetString(posNombre);
        subproyecto.Fecha = lector.GetDateTime(posFecha);

        if (!lector.IsDBNull(posDescripcion))
        {
            subproyecto.Descripcion = lector.GetString(posDescripcion);
        }

        subproyecto.Estado = lector.GetString(posEstado);
        subproyecto.PresupuestoAsignado = lector.GetDecimal(posAsignado);
        return subproyecto;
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