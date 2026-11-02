namespace AguasPueblo.Entidades;

// El reporte ya armado (financiero, de ingresos o de egresos):
// período, proyecto, ingresos, egresos y totales.
public class ReporteFinanciero
{
    public int CodigoReporte { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public DateTime FechaDesde { get; set; }
    public DateTime FechaHasta { get; set; }
    public string NombreProyecto { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public DateTime FechaGeneracion { get; set; }
    public List<LineaReporte> Ingresos { get; set; } = new List<LineaReporte>();
    public List<LineaReporte> Egresos { get; set; } = new List<LineaReporte>();
    public decimal TotalIngresos { get; set; }
    public decimal TotalEgresos { get; set; }
    public decimal Balance { get; set; }

    // Título que se muestra según el tipo de reporte.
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