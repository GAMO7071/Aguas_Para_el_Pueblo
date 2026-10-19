using AguasPueblo.Datos;

namespace AguasPueblo.Negocio;

// Error con un mensaje listo para mostrar al usuario.
public class NegocioException : Exception
{
    public NegocioException(string mensaje, Exception? interna = null)
        : base(mensaje, interna)
    {
    }

    // Convierte un error de la capa de datos en un mensaje claro.
    public static NegocioException Desde(DatosException ex)
    {
        switch (ex.Tipo)
        {
            case TipoErrorDatos.Conexion:
                return new NegocioException(
                    "No se pudo conectar con la base de datos. Revise la configuración e intente de nuevo.", ex);
            case TipoErrorDatos.Duplicado:
                return new NegocioException("Ya existe un registro con esos datos.", ex);
            default:
                return new NegocioException("Ocurrió un error inesperado. Intente de nuevo.", ex);
        }
    }
}