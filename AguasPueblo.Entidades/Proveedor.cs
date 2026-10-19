namespace AguasPueblo.Entidades;

public class Proveedor
{
    public int CodigoProveedor { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string RTN { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string Estado { get; set; } = Estados.Activo;
}