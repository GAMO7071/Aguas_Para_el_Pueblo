namespace AguasPueblo.Datos;

/// <summary>
/// Tipos de error que puede devolver la capa de datos.
/// </summary>
public enum TipoErrorDatos
{
    Duplicado,
    Conexion,
    Otro
}

/// <summary>
/// Excepción de la capa de datos con un tipo de error y un mensaje claro.
/// </summary>
public class DatosException : Exception
{
    /// <summary>
    /// Tipo del error.
    /// </summary>
    public TipoErrorDatos Tipo { get; }

    /// <summary>
    /// Inicializa una nueva instancia de «DatosException».
    /// </summary>
    /// <param name="tipo">Tipo.</param>
    /// <param name="mensaje">Mensaje a mostrar.</param>
    /// <param name="interna">Excepción original, si existe.</param>
    public DatosException(TipoErrorDatos tipo, string mensaje, Exception? interna = null)
        : base(mensaje, interna)
    {
        Tipo = tipo;
    }
}