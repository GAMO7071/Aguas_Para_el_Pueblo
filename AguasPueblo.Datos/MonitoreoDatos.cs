using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos del monitoreo de presupuesto.
/// </summary>
public class MonitoreoDatos
{
    // Llama a Monitoreo_Proyectos. Devuelve aprobado, asignado y ejecutado de cada proyecto.
    /// <summary>
    /// Lista por proyecto lo aprobado, asignado y ejecutado.
    /// </summary>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<MonitoreoPresupuesto> ListarProyectos()
    {
        List<MonitoreoPresupuesto> lista = new List<MonitoreoPresupuesto>();

        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Monitoreo_Proyectos", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            int posProyecto = lector.GetOrdinal("CodigoProyecto");
                            int posNombre = lector.GetOrdinal("NombreProyecto");
                            int posEstado = lector.GetOrdinal("Estado");
                            int posAprobado = lector.GetOrdinal("Aprobado");
                            int posAsignado = lector.GetOrdinal("Asignado");
                            int posEjecutado = lector.GetOrdinal("Ejecutado");

                            MonitoreoPresupuesto fila = new MonitoreoPresupuesto();
                            fila.CodigoProyecto = lector.GetInt32(posProyecto);
                            fila.NombreProyecto = lector.GetString(posNombre);
                            fila.Estado = lector.GetString(posEstado);
                            fila.Aprobado = lector.GetDecimal(posAprobado);
                            fila.Asignado = lector.GetDecimal(posAsignado);
                            fila.Ejecutado = lector.GetDecimal(posEjecutado);
                            lista.Add(fila);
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

    // Llama a Monitoreo_Subproyectos (sin filtro: trae todos los subproyectos no inactivos).
    /// <summary>
    /// Lista por subproyecto lo asignado y lo ejecutado.
    /// </summary>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<MonitoreoPresupuesto> ListarSubproyectos()
    {
        List<MonitoreoPresupuesto> lista = new List<MonitoreoPresupuesto>();

        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Monitoreo_Subproyectos", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = DBNull.Value;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            int posProyecto = lector.GetOrdinal("CodigoProyecto");
                            int posNombreProyecto = lector.GetOrdinal("NombreProyecto");
                            int posSubproyecto = lector.GetOrdinal("CodigoSubproyecto");
                            int posNombreSub = lector.GetOrdinal("NombreSubproyecto");
                            int posEstado = lector.GetOrdinal("Estado");
                            int posAsignado = lector.GetOrdinal("Asignado");
                            int posEjecutado = lector.GetOrdinal("Ejecutado");

                            MonitoreoPresupuesto fila = new MonitoreoPresupuesto();
                            fila.CodigoProyecto = lector.GetInt32(posProyecto);
                            fila.NombreProyecto = lector.GetString(posNombreProyecto);
                            fila.CodigoSubproyecto = lector.GetInt32(posSubproyecto);
                            fila.NombreSubproyecto = lector.GetString(posNombreSub);
                            fila.Estado = lector.GetString(posEstado);
                            fila.Asignado = lector.GetDecimal(posAsignado);
                            fila.Ejecutado = lector.GetDecimal(posEjecutado);
                            lista.Add(fila);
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
}