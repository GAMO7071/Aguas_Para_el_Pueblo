namespace AguasPueblo.Entidades;

public class Categoria
{
    public int CodigoCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string Estado { get; set; } = Estados.Activo;
}