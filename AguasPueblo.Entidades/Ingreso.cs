namespace AguasPueblo.Entidades;

public class Ingreso
{
    public int CodigoIngreso { get; set; }
    public DateTime Fecha { get; set; }
    public string? Descripcion { get; set; }
    public int CodigoProyecto { get; set; }
    public int CodigoCategoria { get; set; }
    public decimal Monto { get; set; }
    public string FormaPago { get; set; } = string.Empty;
    public string Estado { get; set; } = Estados.Activo;

    // Solo para mostrar en las listas (los llena el procedimiento de listar)
    public string NombreProyecto { get; set; } = string.Empty;
    public string NombreCategoria { get; set; } = string.Empty;
}