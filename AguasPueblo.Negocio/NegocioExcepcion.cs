using AguasPueblo.Datos;

namespace AguasPueblo.Negocio;

// Error con un mensaje listo para mostrar al usuario.
/// <summary>
/// Excepción de la capa de negocio; su mensaje se muestra al usuario.
/// </summary>
public class NegocioException : Exception
{
    /// <summary>
    /// Inicializa una nueva instancia de «NegocioException».
    /// </summary>
    /// <param name="mensaje">Mensaje a mostrar.</param>
    /// <param name="interna">Excepción original, si existe.</param>
    public NegocioException(string mensaje, Exception? interna = null)
        : base(mensaje, interna)
    {
    }

    // Convierte un error de la capa de datos en un mensaje claro.
    /// <summary>
    /// Convierte una DatosException en una NegocioException con el mismo mensaje.
    /// </summary>
    /// <param name="ex">Excepción original.</param>
    /// <returns>Resultado de la operación.</returns>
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