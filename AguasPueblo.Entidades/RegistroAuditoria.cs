namespace AguasPueblo.Entidades;

// Una fila del historial de operaciones (tabla Auditoria), lista para mostrar.
public class RegistroAuditoria
{
    public int CodigoAuditoria { get; set; }
    public DateTime Fecha { get; set; }
    public int CodigoUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public int? CodigoProyecto { get; set; }
    public string? NombreProyecto { get; set; }
    public string Accion { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
}