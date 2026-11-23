namespace AguasPueblo.Entidades;

public class Presupuesto
{
    public int CodigoPresupuesto { get; set; }
    public int CodigoProyecto { get; set; }
    public string NombreProyecto { get; set; } = string.Empty;
    public DateTime Fecha { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public decimal MontoAprobado { get; set; }
    public string? Motivo { get; set; }
    public string Estado { get; set; } = Estados.Activo;

    // Se llena al listar: suma de lo asignado a los subproyectos (la entrega el procedimiento).
    public decimal TotalAsignado { get; set; }

    // Lo calcula Negocio: MontoAprobado - TotalAsignado. No viene de la base.
    public decimal Disponible { get; set; }
}