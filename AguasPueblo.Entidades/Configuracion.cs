namespace AguasPueblo.Entidades;

/// <summary>
/// Configuración general del sistema (compañía, moneda, formatos y verificación en dos pasos).
/// </summary>
public class Configuracion
{
    /// <summary>
    /// Nombre de la compañía.
    /// </summary>
    public string NombreCompania { get; set; } = string.Empty;
    /// <summary>
    /// Moneda (HNL o USD).
    /// </summary>
    public string Moneda { get; set; } = string.Empty;
    /// <summary>
    /// Zona horaria.
    /// </summary>
    public string ZonaHoraria { get; set; } = string.Empty;
    /// <summary>
    /// Formato de las fechas.
    /// </summary>
    public string FormatoFecha { get; set; } = string.Empty;
    /// <summary>
    /// Formato de los números.
    /// </summary>
    public string FormatoNumero { get; set; } = string.Empty;
    /// <summary>
    /// Indica si se pide verificación en dos pasos al iniciar sesión.
    /// </summary>
    public bool VerificacionDosPasos { get; set; }
}