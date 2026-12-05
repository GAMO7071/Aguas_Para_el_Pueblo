namespace AguasPueblo.Entidades;

/// <summary>
/// Categoría para clasificar ingresos, egresos y proyectos.
/// </summary>
public class Categoria
{
    /// <summary>
    /// Código de la categoría.
    /// </summary>
    public int CodigoCategoria { get; set; }
    /// <summary>
    /// Nombre de la categoría (único).
    /// </summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>
    /// Tipo de categoría (Ingreso, Egreso o Proyecto).
    /// </summary>
    public string Tipo { get; set; } = string.Empty;
    /// <summary>
    /// Descripción opcional.
    /// </summary>
    public string? Descripcion { get; set; }
    /// <summary>
    /// Estado del registro (Activo, Inactivo o Finalizado).
    /// </summary>
    public string Estado { get; set; } = Estados.Activo;
}