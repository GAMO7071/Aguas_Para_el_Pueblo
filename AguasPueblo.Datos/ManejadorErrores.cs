using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Traduce los errores de SQL Server a excepciones de la capa de datos.
/// </summary>
public static class ManejadorErrores
{
    // Convierte un error tecnico de SQL Server en uno que la capa de negocio entienda.
    /// <summary>
    /// Convierte un error de SQL Server (por ejemplo, claves duplicadas 2627 y 2601 o THROW 50001 a 50006) en una DatosException con mensaje claro.
    /// </summary>
    /// <param name="ex">Excepción original.</param>
    /// <returns>Resultado de la operación.</returns>
    public static DatosException Convertir(SqlException ex)
    {
        switch (ex.Number)
        {
            case 2627:
            case 2601:
                return new DatosException(TipoErrorDatos.Duplicado,
                    "Ya existe un registro con esos datos.", ex);

            case -1:
            case 2:
            case 53:
            case 4060:
            case 18456:
                return new DatosException(TipoErrorDatos.Conexion,
                    "No se pudo conectar con la base de datos.", ex);

            default:
                return new DatosException(TipoErrorDatos.Otro,
                    "Ocurrio un error al acceder a la base de datos.", ex);
        }
    }
}