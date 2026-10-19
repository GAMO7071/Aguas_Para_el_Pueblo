namespace AguasPueblo.Datos;

public enum TipoErrorDatos
{
    Duplicado,
    Conexion,
    Otro
}

public class DatosException : Exception
{
    public TipoErrorDatos Tipo { get; }

    public DatosException(TipoErrorDatos tipo, string mensaje, Exception? interna = null)
        : base(mensaje, interna)
    {
        Tipo = tipo;
    }
}