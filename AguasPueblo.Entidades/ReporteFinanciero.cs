namespace AguasPueblo.Entidades;

// El reporte ya armado (financiero, de ingresos o de egresos):
// período, proyecto, ingresos, egresos y totales.
/// <summary>
/// Reporte financiero con sus totales y el balance del periodo.
/// </summary>
public class ReporteFinanciero
{
    /// <summary>
    /// Código del reporte.
    /// </summary>
    public int CodigoReporte { get; set; }
    /// <summary>
    /// Tipo de reporte.
    /// </summary>
    public string Tipo { get; set; } = string.Empty;
    /// <summary>
    /// Fecha inicial del periodo.
    /// </summary>
    public DateTime FechaDesde { get; set; }
    /// <summary>
    /// Fecha final del periodo.
    /// </summary>
    public DateTime FechaHasta { get; set; }
    /// <summary>
    /// Nombre del proyecto (se llena al consultar).
    /// </summary>
    public string NombreProyecto { get; set; } = string.Empty;
    /// <summary>
    /// Nombre del usuario (se llena al consultar).
    /// </summary>
    public string NombreUsuario { get; set; } = string.Empty;
    /// <summary>
    /// Fecha y hora en que se generó el reporte.
    /// </summary>
    public DateTime FechaGeneracion { get; set; }
    public List<LineaReporte> Ingresos { get; set; } = new List<LineaReporte>();
    public List<LineaReporte> Egresos { get; set; } = new List<LineaReporte>();
    /// <summary>
    /// Total de ingresos activos.
    /// </summary>
    public decimal TotalIngresos { get; set; }
    /// <summary>
    /// Total de egresos activos.
    /// </summary>
    public decimal TotalEgresos { get; set; }
    /// <summary>
    /// Ingresos menos egresos.
    /// </summary>
    public decimal Balance { get; set; }

    // Título que se muestra según el tipo de reporte.
    /// <summary>
    /// Título del reporte para mostrar.
    /// </summary>
    public string TextoTitulo
    {
        get
        {
            if (Tipo == TiposReporte.Ingresos)
            {
                return "Reporte de ingresos";
            }
            if (Tipo == TiposReporte.Egresos)
            {
                return "Reporte de egresos";
            }
            return "Reporte financiero";
        }
    }
}