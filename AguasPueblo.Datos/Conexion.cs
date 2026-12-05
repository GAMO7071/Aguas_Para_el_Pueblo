using System.Configuration;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Crea las conexiones a SQL Server con la cadena de conexión de App.config.
/// </summary>
public static class Conexion
{
    // Crea la conexión con la cadena 'AguasPueblo' de App.config.
    /// <summary>
    /// Crea una conexión nueva a SQL Server con la cadena de conexión de App.config.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public static SqlConnection Crear()
    {
        string? cadena = null;

        ConnectionStringSettings? configuracion = ConfigurationManager.ConnectionStrings["AguasPueblo"];
        if (configuracion != null)
        {
            cadena = configuracion.ConnectionString;
        }

        if (string.IsNullOrWhiteSpace(cadena))
        {
            throw new DatosException(TipoErrorDatos.Conexion,
                "No se encontro la cadena de conexion 'AguasPueblo' en App.config.");
        }

        SqlConnection conexion = new SqlConnection(cadena);
        return conexion;
    }
}