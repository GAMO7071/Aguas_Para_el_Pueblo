namespace AguasPueblo.Entidades;

// Guarda el formato de fecha elegido en Configuración, para los textos que arman las entidades.
// Lo actualiza la clase Formato de Negocio cada vez que carga la configuración.
/// <summary>
/// Formato de presentación vigente, cargado desde la configuración del sistema.
/// </summary>
public static class FormatoActual
{
    /// <summary>
    /// Formato de fecha vigente.
    /// </summary>
    public static string Fecha { get; set; } = OpcionesConfiguracion.FechaDiaMesAnio;
}