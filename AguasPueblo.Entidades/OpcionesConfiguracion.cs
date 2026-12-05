namespace AguasPueblo.Entidades;

// Valores que se pueden elegir en la pantalla de Configuración.
/// <summary>
/// Valores permitidos para la moneda y los formatos de fecha y número.
/// </summary>
public static class OpcionesConfiguracion
{
    /// <summary>
    /// Opción de configuración «HNL».
    /// </summary>
    public const string MonedaLempira = "HNL";
    /// <summary>
    /// Opción de configuración «USD».
    /// </summary>
    public const string MonedaDolar = "USD";

    /// <summary>
    /// Opción de configuración «dd/MM/yyyy».
    /// </summary>
    public const string FechaDiaMesAnio = "dd/MM/yyyy";
    /// <summary>
    /// Opción de configuración «MM/dd/yyyy».
    /// </summary>
    public const string FechaMesDiaAnio = "MM/dd/yyyy";
    /// <summary>
    /// Opción de configuración «yyyy-MM-dd».
    /// </summary>
    public const string FechaAnioMesDia = "yyyy-MM-dd";

    /// <summary>
    /// Opción de configuración «#,##0.00».
    /// </summary>
    public const string NumeroComaPunto = "#,##0.00";
    /// <summary>
    /// Opción de configuración «#.##0,00».
    /// </summary>
    public const string NumeroPuntoComa = "#.##0,00";
}