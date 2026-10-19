using System.Configuration;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public static class Conexion
{
    // Crea la conexión con la cadena 'AguasPueblo' de App.config.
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