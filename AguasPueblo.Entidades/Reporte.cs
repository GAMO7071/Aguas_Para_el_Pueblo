using System.Globalization;

namespace AguasPueblo.Entidades;

// Un reporte guardado en el historial (tabla Reportes).
/// <summary>
/// Reporte generado y guardado en el historial.
/// </summary>
public class Reporte
{
    /// <summary>
    /// Código del reporte.
    /// </summary>
    public int CodigoReporte { get; set; }
    /// <summary>
    /// Tipo de reporte (Financiero, Ingresos o Egresos).
    /// </summary>
    public string Tipo { get; set; } = string.Empty;
    /// <summary>
    /// Fecha y hora en que se generó el reporte.
    /// </summary>
    public DateTime FechaGeneracion { get; set; }
    /// <summary>
    /// Código del proyecto.
    /// </summary>
    public int? CodigoProyecto { get; set; }
    /// <summary>
    /// Nombre del proyecto (se llena al consultar).
    /// </summary>
    public string? NombreProyecto { get; set; }
    /// <summary>
    /// Código del usuario.
    /// </summary>
    public int CodigoUsuario { get; set; }
    /// <summary>
    /// Nombre del usuario (se llena al consultar).
    /// </summary>
    public string NombreUsuario { get; set; } = string.Empty;
    /// <summary>
    /// Fecha inicial del periodo.
    /// </summary>
    public DateTime? FechaDesde { get; set; }
    /// <summary>
    /// Fecha final del periodo.
    /// </summary>
    public DateTime? FechaHasta { get; set; }

    // Solo para mostrar en la tabla del historial.
    /// <summary>
    /// Texto del proyecto para mostrar («Todos» si no hay uno).
    /// </summary>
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
    /// <summary>
    /// Texto del periodo para mostrar.
    /// </summary>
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