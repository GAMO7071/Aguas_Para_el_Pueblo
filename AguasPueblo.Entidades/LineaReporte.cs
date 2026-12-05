namespace AguasPueblo.Entidades;

// Una línea del reporte: sirve para un ingreso o para un egreso.
// En los ingresos, NombreSubproyecto y NombreProveedor quedan vacíos.
/// <summary>
/// Línea de detalle de un reporte (un ingreso o un egreso).
/// </summary>
public class LineaReporte
{
    /// <summary>
    /// Código del registro.
    /// </summary>
    public int Codigo { get; set; }
    /// <summary>
    /// Fecha del movimiento.
    /// </summary>
    public DateTime Fecha { get; set; }
    /// <summary>
    /// Nombre del proyecto (se llena al consultar).
    /// </summary>
    public string NombreProyecto { get; set; } = string.Empty;
    /// <summary>
    /// Nombre del subproyecto (se llena al consultar).
    /// </summary>
    public string NombreSubproyecto { get; set; } = string.Empty;
    /// <summary>
    /// Nombre del proveedor (se llena al consultar).
    /// </summary>
    public string NombreProveedor { get; set; } = string.Empty;
    /// <summary>
    /// Nombre de la categoría (se llena al consultar).
    /// </summary>
    public string NombreCategoria { get; set; } = string.Empty;
    /// <summary>
    /// Forma de pago.
    /// </summary>
    public string FormaPago { get; set; } = string.Empty;
    /// <summary>
    /// Monto del movimiento.
    /// </summary>
    public decimal Monto { get; set; }
    /// <summary>
    /// Descripción del movimiento.
    /// </summary>
    public string Descripcion { get; set; } = string.Empty;
}