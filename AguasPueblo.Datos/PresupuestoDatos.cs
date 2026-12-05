using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos de los presupuestos mediante procedimientos almacenados.
/// </summary>
public class PresupuestoDatos
{
    // Llama a Presupuesto_Insertar. Devuelve el código nuevo.
    /// <summary>
    /// Inserta un presupuesto en la base de datos mediante el procedimiento Presupuesto_Insertar.
    /// </summary>
    /// <param name="presupuesto">Presupuesto.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Presupuesto presupuesto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Presupuesto_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = presupuesto.CodigoProyecto;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = presupuesto.Fecha;

                    SqlParameter parametroMonto = comando.Parameters.Add("@MontoAprobado", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = presupuesto.MontoAprobado;

                    comando.Parameters.Add("@Motivo", SqlDbType.VarChar, 255).Value = ValorONulo(presupuesto.Motivo);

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

    // Llama a Presupuesto_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    /// <summary>
    /// Modifica los datos del presupuesto mediante el procedimiento Presupuesto_Modificar.
    /// </summary>
    /// <param name="presupuesto">Presupuesto.</param>
    /// <returns>Número de filas afectadas.</returns>
    public int Modificar(Presupuesto presupuesto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Presupuesto_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoPresupuesto", SqlDbType.Int).Value = presupuesto.CodigoPresupuesto;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = presupuesto.Fecha;

                    SqlParameter parametroMonto = comando.Parameters.Add("@MontoAprobado", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = presupuesto.MontoAprobado;

                    comando.Parameters.Add("@Motivo", SqlDbType.VarChar, 255).Value = ValorONulo(presupuesto.Motivo);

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

    // Llama a Presupuesto_CambiarEstado (desactivar o reactivar). Devuelve las filas cambiadas.
    /// <summary>
    /// Cambia el estado del presupuesto mediante el procedimiento Presupuesto_CambiarEstado.
    /// </summary>
    /// <param name="codigoPresupuesto">Código del presupuesto.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Número de filas afectadas.</returns>
    public int CambiarEstado(int codigoPresupuesto, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Presupuesto_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoPresupuesto", SqlDbType.Int).Value = codigoPresupuesto;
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

    // Llama a Presupuesto_Listar. Los dos filtros son opcionales (null = sin filtro).
    /// <summary>
    /// Lista los presupuestos con los filtros indicados mediante el procedimiento Presupuesto_Listar.
    /// </summary>
    /// <param name="texto">Texto a buscar en los campos principales; null para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Presupuesto> Listar(string? texto, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Presupuesto_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = ValorONulo(texto);
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = ValorONulo(estado);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        List<Presupuesto> lista = new List<Presupuesto>();
                        while (lector.Read())
                        {
                            Presupuesto presupuesto = Leer(lector);
                            lista.Add(presupuesto);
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

    // Llama a Presupuesto_ObtenerPorCodigo. Devuelve null si no existe.
    /// <summary>
    /// Busca el presupuesto por su código mediante el procedimiento Presupuesto_ObtenerPorCodigo.
    /// </summary>
    /// <param name="codigoPresupuesto">Código del presupuesto.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Presupuesto? ObtenerPorCodigo(int codigoPresupuesto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Presupuesto_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoPresupuesto", SqlDbType.Int).Value = codigoPresupuesto;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Presupuesto presupuesto = Leer(lector);
                        return presupuesto;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Presupuesto_ObtenerPorProyecto. Devuelve null si el proyecto no tiene presupuesto.
    /// <summary>
    /// Busca el presupuesto de un proyecto mediante el procedimiento Presupuesto_ObtenerPorProyecto.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Presupuesto? ObtenerPorProyecto(int codigoProyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Presupuesto_ObtenerPorProyecto", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = codigoProyecto;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Presupuesto presupuesto = Leer(lector);
                        return presupuesto;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Presupuesto (Disponible lo calcula Negocio).
    private static Presupuesto Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoPresupuesto");
        int posProyecto = lector.GetOrdinal("CodigoProyecto");
        int posNombreProyecto = lector.GetOrdinal("NombreProyecto");
        int posFecha = lector.GetOrdinal("Fecha");
        int posMonto = lector.GetOrdinal("MontoAprobado");
        int posMotivo = lector.GetOrdinal("Motivo");
        int posEstado = lector.GetOrdinal("Estado");
        int posAsignado = lector.GetOrdinal("TotalAsignado");

        Presupuesto presupuesto = new Presupuesto();
        presupuesto.CodigoPresupuesto = lector.GetInt32(posCodigo);
        presupuesto.CodigoProyecto = lector.GetInt32(posProyecto);
        presupuesto.NombreProyecto = lector.GetString(posNombreProyecto);
        presupuesto.Fecha = lector.GetDateTime(posFecha);
        presupuesto.MontoAprobado = lector.GetDecimal(posMonto);

        if (!lector.IsDBNull(posMotivo))
        {
            presupuesto.Motivo = lector.GetString(posMotivo);
        }

        presupuesto.Estado = lector.GetString(posEstado);
        presupuesto.TotalAsignado = lector.GetDecimal(posAsignado);
        return presupuesto;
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