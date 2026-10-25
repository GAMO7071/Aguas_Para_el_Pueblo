namespace AguasPueblo.Entidades;

public class Subproyecto
{
    public int CodigoSubproyecto { get; set; }
    public int CodigoProyecto { get; set; }
    public int? CodigoPresupuesto { get; set; }      // vacío hasta que se asigne presupuesto
    public string Nombre { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string? Descripcion { get; set; }
    public string Estado { get; set; } = Estados.Activo;
    public decimal PresupuestoAsignado { get; set; }

    // Solo para mostrar en las listas (lo trae Subproyecto_Listar; no se guarda).
    public string NombreProyecto { get; set; } = string.Empty;
}