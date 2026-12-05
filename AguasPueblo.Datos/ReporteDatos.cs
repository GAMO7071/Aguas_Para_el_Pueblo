using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos de los reportes y de las líneas de ingresos y egresos.
/// </summary>
public class ReporteDatos
{
    // Llama a Reporte_Ingresos: ingresos Activos del período (y del proyecto, si se indica).
    /// <summary>
    /// Lista los ingresos activos del periodo, de todos los proyectos o de uno.
    /// </summary>
    /// <param name="desde">Fecha inicial.</param>
    /// <param name="hasta">Fecha final.</param>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<LineaReporte> ListarIngresos(DateTime desde, DateTime hasta, int? codigoProyecto)
    {
        List<LineaReporte> lista = new List<LineaReporte>();

        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Reporte_Ingresos", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@FechaDesde", SqlDbType.Date).Value = desde;
                    comando.Parameters.Add("@FechaHasta", SqlDbType.Date).Value = hasta;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = ValorONulo(codigoProyecto);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        int posCodigo = lector.GetOrdinal("CodigoIngreso");
                        int posFecha = lector.GetOrdinal("Fecha");
                        int posProyecto = lector.GetOrdinal("NombreProyecto");
                        int posCategoria = lector.GetOrdinal("NombreCategoria");
                        int posFormaPago = lector.GetOrdinal("FormaPago");
                        int posMonto = lector.GetOrdinal("Monto");
                        int posDescripcion = lector.GetOrdinal("Descripcion");

                        while (lector.Read())
                        {
                            LineaReporte linea = new LineaReporte();
                            linea.Codigo = lector.GetInt32(posCodigo);
                            linea.Fecha = lector.GetDateTime(posFecha);
                            linea.NombreProyecto = lector.GetString(posProyecto);
                            linea.NombreCategoria = lector.GetString(posCategoria);
                            linea.FormaPago = lector.GetString(posFormaPago);
                            linea.Monto = lector.GetDecimal(posMonto);

                            if (!lector.IsDBNull(posDescripcion))
                            {
                                linea.Descripcion = lector.GetString(posDescripcion);
                            }

                            lista.Add(linea);
                        }
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }

        return lista;
    }

    // Llama a Reporte_Egresos: egresos Activos del período (y del proyecto, si se indica).
    /// <summary>
    /// Lista los egresos activos del periodo, de todos los proyectos o de uno.
    /// </summary>
    /// <param name="desde">Fecha inicial.</param>
    /// <param name="hasta">Fecha final.</param>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<LineaReporte> ListarEgresos(DateTime desde, DateTime hasta, int? codigoProyecto)
    {
        List<LineaReporte> lista = new List<LineaReporte>();

        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Reporte_Egresos", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@FechaDesde", SqlDbType.Date).Value = desde;
                    comando.Parameters.Add("@FechaHasta", SqlDbType.Date).Value = hasta;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = ValorONulo(codigoProyecto);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        int posCodigo = lector.GetOrdinal("CodigoEgreso");
                        int posFecha = lector.GetOrdinal("Fecha");
                        int posProyecto = lector.GetOrdinal("NombreProyecto");
                        int posSubproyecto = lector.GetOrdinal("NombreSubproyecto");
                        int posProveedor = lector.GetOrdinal("NombreProveedor");
                        int posCategoria = lector.GetOrdinal("NombreCategoria");
                        int posFormaPago = lector.GetOrdinal("FormaPago");
                        int posMonto = lector.GetOrdinal("Monto");
                        int posDescripcion = lector.GetOrdinal("Descripcion");

                        while (lector.Read())
                        {
                            LineaReporte linea = new LineaReporte();
                            linea.Codigo = lector.GetInt32(posCodigo);
                            linea.Fecha = lector.GetDateTime(posFecha);
                            linea.NombreProyecto = lector.GetString(posProyecto);
                            linea.NombreSubproyecto = lector.GetString(posSubproyecto);
                            linea.NombreProveedor = lector.GetString(posProveedor);
                            linea.NombreCategoria = lector.GetString(posCategoria);
                            linea.FormaPago = lector.GetString(posFormaPago);
                            linea.Monto = lector.GetDecimal(posMonto);

                            if (!lector.IsDBNull(posDescripcion))
                            {
                                linea.Descripcion = lector.GetString(posDescripcion);
                            }

                            lista.Add(linea);
                        }
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }

        return lista;
    }

    // Llama a Reporte_Insertar. Devuelve el código del reporte nuevo.
    /// <summary>
    /// Inserta un reporte en la base de datos mediante el procedimiento Reporte_Insertar.
    /// </summary>
    /// <param name="reporte">Reporte.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Reporte reporte)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Reporte_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Tipo", SqlDbType.VarChar, 20).Value = reporte.Tipo;
                    comando.Parameters.Add("@FechaDesde", SqlDbType.Date).Value = ValorONulo(reporte.FechaDesde);
                    comando.Parameters.Add("@FechaHasta", SqlDbType.Date).Value = ValorONulo(reporte.FechaHasta);
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = ValorONulo(reporte.CodigoProyecto);
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = reporte.CodigoUsuario;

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

    // Llama a Reporte_Listar. Los tres filtros son opcionales (null = sin filtro).
    // Las fechas filtran por el día en que se generó el reporte.
    /// <summary>
    /// Lista los reportes con los filtros indicados mediante el procedimiento Reporte_Listar.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <param name="desde">Fecha inicial; null para no filtrar.</param>
    /// <param name="hasta">Fecha final; null para no filtrar.</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Reporte> Listar(int? codigoProyecto, DateTime? desde, DateTime? hasta)
    {
        List<Reporte> lista = new List<Reporte>();

        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Reporte_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = ValorONulo(codigoProyecto);
                    comando.Parameters.Add("@FechaDesde", SqlDbType.Date).Value = ValorONulo(desde);
                    comando.Parameters.Add("@FechaHasta", SqlDbType.Date).Value = ValorONulo(hasta);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            Reporte reporte = Leer(lector);
                            lista.Add(reporte);
                        }
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }

        return lista;
    }

    // Llama a Reporte_ObtenerPorCodigo. Devuelve null si no existe.
    /// <summary>
    /// Busca el reporte por su código mediante el procedimiento Reporte_ObtenerPorCodigo.
    /// </summary>
    /// <param name="codigoReporte">Código del reporte.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Reporte? ObtenerPorCodigo(int codigoReporte)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Reporte_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoReporte", SqlDbType.Int).Value = codigoReporte;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Reporte reporte = Leer(lector);
                        return reporte;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Reporte.
    private static Reporte Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoReporte");
        int posTipo = lector.GetOrdinal("Tipo");
        int posFechaGeneracion = lector.GetOrdinal("FechaGeneracion");
        int posProyecto = lector.GetOrdinal("CodigoProyecto");
        int posNombreProyecto = lector.GetOrdinal("NombreProyecto");
        int posUsuario = lector.GetOrdinal("CodigoUsuario");
        int posNombreUsuario = lector.GetOrdinal("NombreUsuario");
        int posDesde = lector.GetOrdinal("FechaDesde");
        int posHasta = lector.GetOrdinal("FechaHasta");

        Reporte reporte = new Reporte();
        reporte.CodigoReporte = lector.GetInt32(posCodigo);
        reporte.Tipo = lector.GetString(posTipo);
        reporte.FechaGeneracion = lector.GetDateTime(posFechaGeneracion);

        if (!lector.IsDBNull(posProyecto))
        {
            reporte.CodigoProyecto = lector.GetInt32(posProyecto);
        }

        if (!lector.IsDBNull(posNombreProyecto))
        {
            reporte.NombreProyecto = lector.GetString(posNombreProyecto);
        }

        reporte.CodigoUsuario = lector.GetInt32(posUsuario);
        reporte.NombreUsuario = lector.GetString(posNombreUsuario);

        if (!lector.IsDBNull(posDesde))
        {
            reporte.FechaDesde = lector.GetDateTime(posDesde);
        }

        if (!lector.IsDBNull(posHasta))
        {
            reporte.FechaHasta = lector.GetDateTime(posHasta);
        }

        return reporte;
    }

    // Si el número es null devuelve DBNull.Value (lo que SQL Server entiende como "sin valor").
    private static object ValorONulo(int? valor)
    {
        if (valor == null)
        {
            return DBNull.Value;
        }

        return valor.Value;
    }

    // Igual, para fechas.
    private static object ValorONulo(DateTime? valor)
    {
        if (valor == null)
        {
            return DBNull.Value;
        }

        return valor.Value;
    }
}