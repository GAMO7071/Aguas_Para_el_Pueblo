using System.Globalization;

namespace AguasPueblo.Entidades;

// Un reporte guardado en el historial (tabla Reportes).
public class Reporte
{
    public int CodigoReporte { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public DateTime FechaGeneracion { get; set; }
    public int? CodigoProyecto { get; set; }
    public string? NombreProyecto { get; set; }
    public int CodigoUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }

    // Solo para mostrar en la tabla del historial.
    public string TextoProyecto
    {
        get
        {
            if (NombreProyecto == null)
            {
                return "Todos los proyectos";
            }
            return NombreProyecto;
        }
    }

    // Solo para mostrar en la tabla del historial. Usa el formato de fecha de la configuración.
    public string TextoPeriodo
    {
        get
        {
            if (FechaDesde == null || FechaHasta == null)
            {
                return "Sin período";
            }

            string desde = FechaDesde.Value.ToString(FormatoActual.Fecha, CultureInfo.InvariantCulture);
            string hasta = FechaHasta.Value.ToString(FormatoActual.Fecha, CultureInfo.InvariantCulture);
            return desde + " al " + hasta;
        }
    }
}