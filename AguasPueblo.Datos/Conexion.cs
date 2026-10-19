using System.Configuration;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public static class Conexion
{
    public static SqlConnection Crear()
    {
        string? cadena = ConfigurationManager.ConnectionStrings["AguasPueblo"]?.ConnectionString;

        if (string.IsNullOrWhiteSpace(cadena))
        {
            throw new DatosException(TipoErrorDatos.Conexion,
                "No se encontro la cadena de conexion 'AguasPueblo' en App.config.");
        }

        return new SqlConnection(cadena);
    }
}