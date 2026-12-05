using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos de la configuración del sistema.
/// </summary>
public class ConfiguracionDatos
{
    // Llama a Configuracion_Obtener. Devuelve null si la tabla no tiene su fila.
    /// <summary>
    /// Obtiene la configuración del sistema, o null si no existe.
    /// </summary>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Configuracion? Obtener()
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Configuracion_Obtener", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        int posNombre = lector.GetOrdinal("NombreCompania");
                        int posMoneda = lector.GetOrdinal("Moneda");
                        int posZona = lector.GetOrdinal("ZonaHoraria");
                        int posFecha = lector.GetOrdinal("FormatoFecha");
                        int posNumero = lector.GetOrdinal("FormatoNumero");
                        int posDosPasos = lector.GetOrdinal("VerificacionDosPasos");

                        Configuracion configuracion = new Configuracion();
                        configuracion.NombreCompania = lector.GetString(posNombre);
                        configuracion.Moneda = lector.GetString(posMoneda);
                        configuracion.ZonaHoraria = lector.GetString(posZona);
                        configuracion.FormatoFecha = lector.GetString(posFecha);
                        configuracion.FormatoNumero = lector.GetString(posNumero);
                        configuracion.VerificacionDosPasos = lector.GetBoolean(posDosPasos);
                        return configuracion;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Configuracion_Actualizar. Devuelve las filas cambiadas (0 = la tabla no tiene su fila).
    /// <summary>
    /// Actualiza la configuración del sistema.
    /// </summary>
    /// <param name="configuracion">Configuración.</param>
    /// <returns>Valor entero resultante.</returns>
    public int Actualizar(Configuracion configuracion)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Configuracion_Actualizar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@NombreCompania", SqlDbType.VarChar, 100).Value = configuracion.NombreCompania;
                    comando.Parameters.Add("@Moneda", SqlDbType.VarChar, 10).Value = configuracion.Moneda;
                    comando.Parameters.Add("@ZonaHoraria", SqlDbType.VarChar, 50).Value = configuracion.ZonaHoraria;
                    comando.Parameters.Add("@FormatoFecha", SqlDbType.VarChar, 20).Value = configuracion.FormatoFecha;
                    comando.Parameters.Add("@FormatoNumero", SqlDbType.VarChar, 20).Value = configuracion.FormatoNumero;
                    comando.Parameters.Add("@VerificacionDosPasos", SqlDbType.Bit).Value = configuracion.VerificacionDosPasos;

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
}