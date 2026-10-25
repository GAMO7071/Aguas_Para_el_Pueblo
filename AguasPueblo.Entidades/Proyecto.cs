namespace AguasPueblo.Entidades;

public class Proyecto
{
    public int CodigoProyecto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string? Descripcion { get; set; }
    public string Estado { get; set; } = Estados.Activo;
    public int CodigoUsuario { get; set; }          // responsable del proyecto
    public int CodigoCategoria { get; set; }

    // Solo para mostrar en las listas (los trae Proyecto_Listar; no se guardan).
    public string NombreResponsable { get; set; } = string.Empty;
    public string NombreCategoria { get; set; } = string.Empty;
}