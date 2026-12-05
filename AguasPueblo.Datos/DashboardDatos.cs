using System;
using System.Data;
using Microsoft.Data.SqlClient;
using AguasPueblo.Entidades;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos de los indicadores de la pantalla de inicio.
/// </summary>
public class DashboardDatos
{
    /// <summary>
    /// Obtiene los totales y conteos que se muestran en el inicio.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public ResumenDashboard ObtenerResumen()
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand("Dashboard_Resumen", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        ResumenDashboard resumen = new ResumenDashboard();

                        if (lector.Read())
                        {
                            resumen.TotalIngresos = lector.GetDecimal(lector.GetOrdinal("TotalIngresos"));
                            resumen.TotalEgresos = lector.GetDecimal(lector.GetOrdinal("TotalEgresos"));
                            resumen.ProyectosActivos = lector.GetInt32(lector.GetOrdinal("ProyectosActivos"));
                            resumen.SubproyectosActivos = lector.GetInt32(lector.GetOrdinal("SubproyectosActivos"));
                            resumen.ProveedoresActivos = lector.GetInt32(lector.GetOrdinal("ProveedoresActivos"));
                            resumen.UsuariosActivos = lector.GetInt32(lector.GetOrdinal("UsuariosActivos"));
                        }

                        return resumen;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }
}