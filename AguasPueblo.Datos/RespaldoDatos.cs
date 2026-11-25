using System.Data;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class RespaldoDatos
{
    // Llama a Respaldo_Generar. Devuelve la ruta completa del archivo .bak creado.
    public string Generar()
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Respaldo_Generar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    // El respaldo puede tardar más que los 30 segundos normales.
                    comando.CommandTimeout = 300;

                    conexion.Open();
                    object? resultado = comando.ExecuteScalar();
                    if (resultado == null)
                    {
                        return "";
                    }

                    string? archivo = resultado.ToString();
                    if (archivo == null)
                    {
                        return "";
                    }
                    return archivo;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }
}