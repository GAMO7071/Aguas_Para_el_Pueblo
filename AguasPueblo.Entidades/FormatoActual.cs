namespace AguasPueblo.Entidades;

// Guarda el formato de fecha elegido en Configuración, para los textos que arman las entidades.
// Lo actualiza la clase Formato de Negocio cada vez que carga la configuración.
public static class FormatoActual
{
    public static string Fecha { get; set; } = OpcionesConfiguracion.FechaDiaMesAnio;
}