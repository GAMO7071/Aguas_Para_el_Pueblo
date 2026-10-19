using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public static class ManejadorErrores
{
    // Convierte un error tecnico de SQL Server en uno que la capa de negocio entienda.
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