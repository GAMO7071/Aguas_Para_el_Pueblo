namespace AguasPueblo.Entidades;

// Una línea del reporte: sirve para un ingreso o para un egreso.
// En los ingresos, NombreSubproyecto y NombreProveedor quedan vacíos.
public class LineaReporte
{
    public int Codigo { get; set; }
    public DateTime Fecha { get; set; }
    public string NombreProyecto { get; set; } = string.Empty;
    public string NombreSubproyecto { get; set; } = string.Empty;
    public string NombreProveedor { get; set; } = string.Empty;
    public string NombreCategoria { get; set; } = string.Empty;
    public string FormaPago { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string Descripcion { get; set; } = string.Empty;
}