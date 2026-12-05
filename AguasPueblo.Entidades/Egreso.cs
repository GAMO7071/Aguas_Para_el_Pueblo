namespace AguasPueblo.Entidades;

/// <summary>
/// Egreso (gasto) registrado en un subproyecto, pagado a un proveedor.
/// </summary>
public class Egreso
{
    /// <summary>
    /// Código del egreso.
    /// </summary>
    public int CodigoEgreso { get; set; }
    /// <summary>
    /// Fecha del egreso.
    /// </summary>
    public DateTime Fecha { get; set; }
    /// <summary>
    /// Descripción opcional del egreso.
    /// </summary>
    public string? Descripcion { get; set; }
    /// <summary>
    /// Código del subproyecto.
    /// </summary>
    public int CodigoSubproyecto { get; set; }
    /// <summary>
    /// Código del proveedor.
    /// </summary>
    public int CodigoProveedor { get; set; }
    /// <summary>
    /// Código de la categoría.
    /// </summary>
    public int CodigoCategoria { get; set; }
    /// <summary>
    /// Monto del egreso.
    /// </summary>
    public decimal Monto { get; set; }
    /// <summary>
    /// Forma de pago del egreso.
    /// </summary>
    public string FormaPago { get; set; } = string.Empty;
    /// <summary>
    /// Estado del registro (Activo, Inactivo o Finalizado).
    /// </summary>
    public string Estado { get; set; } = Estados.Activo;

    // Solo para mostrar en las listas (los llena el procedimiento de listar)
    /// <summary>
    /// Código del proyecto.
    /// </summary>
    public int CodigoProyecto { get; set; }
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
}