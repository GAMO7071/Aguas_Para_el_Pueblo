using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class BalanceDatos
{
    // Llama a Proyecto_Balance. Devuelve los dos totales; el balance lo calcula Negocio.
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