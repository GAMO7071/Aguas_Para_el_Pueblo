namespace AguasPueblo.Entidades;

/// <summary>
/// Proveedor al que se le compra o paga con los egresos.
/// </summary>
public class Proveedor
{
    /// <summary>
    /// Código del proveedor.
    /// </summary>
    public int CodigoProveedor { get; set; }
    /// <summary>
    /// Nombre del proveedor.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>
    /// Registro Tributario Nacional (14 números).
    /// </summary>
    public string RTN { get; set; } = string.Empty;
    /// <summary>
    /// Teléfono (8 números).
    /// </summary>
    public string? Telefono { get; set; }
    /// <summary>
    /// Correo electrónico.
    /// </summary>
    public string? Email { get; set; }
    /// <summary>
    /// Estado del registro (Activo, Inactivo o Finalizado).
    /// </summary>
    public string Estado { get; set; } = Estados.Activo;
}