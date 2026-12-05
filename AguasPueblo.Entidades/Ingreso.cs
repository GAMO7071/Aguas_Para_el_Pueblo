namespace AguasPueblo.Entidades;

/// <summary>
/// Ingreso (donación o aporte) registrado en un proyecto.
/// </summary>
public class Ingreso
{
    /// <summary>
    /// Código del ingreso.
    /// </summary>
    public int CodigoIngreso { get; set; }
    /// <summary>
    /// Fecha del ingreso.
    /// </summary>
    public DateTime Fecha { get; set; }
    /// <summary>
    /// Descripción opcional del ingreso.
    /// </summary>
    public string? Descripcion { get; set; }
    /// <summary>
    /// Código del proyecto.
    /// </summary>
    public int CodigoProyecto { get; set; }
    /// <summary>
    /// Código de la categoría.
    /// </summary>
    public int CodigoCategoria { get; set; }
    /// <summary>
    /// Monto del ingreso.
    /// </summary>
    public decimal Monto { get; set; }
    /// <summary>
    /// Forma de pago del ingreso.
    /// </summary>
    public string FormaPago { get; set; } = string.Empty;
    /// <summary>
    /// Estado del registro (Activo, Inactivo o Finalizado).
    /// </summary>
    public string Estado { get; set; } = Estados.Activo;

    // Solo para mostrar en las listas (los llena el procedimiento de listar)
    /// <summary>
    /// Nombre del proyecto (se llena al consultar).
    /// </summary>
    public string NombreProyecto { get; set; } = string.Empty;
    /// <summary>
    /// Nombre de la categoría (se llena al consultar).
    /// </summary>
    public string NombreCategoria { get; set; } = string.Empty;
}