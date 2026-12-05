using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos del balance de un proyecto.
/// </summary>
public class BalanceDatos
{
    // Llama a Proyecto_Balance. Devuelve los dos totales; el balance lo calcula Negocio.
    /// <summary>
    /// Obtiene los totales de ingresos y egresos de un proyecto mediante Proyecto_Balance.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>Resultado de la operación.</returns>
    public BalanceProyecto Obtener(int codigoProyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proyecto_Balance", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = codigoProyecto;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        BalanceProyecto balance = new BalanceProyecto();
                        if (lector.Read())
                        {
                            int posIngresos = lector.GetOrdinal("TotalIngresos");
                            int posEgresos = lector.GetOrdinal("TotalEgresos");
                            balance.TotalIngresos = lector.GetDecimal(posIngresos);
                            balance.TotalEgresos = lector.GetDecimal(posEgresos);
                        }
                        return balance;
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