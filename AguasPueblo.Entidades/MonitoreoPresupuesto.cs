namespace AguasPueblo.Entidades;

// Una fila del monitoreo: sirve para un proyecto o para un subproyecto.
// En las filas de proyecto, CodigoSubproyecto es 0 y NombreSubproyecto queda vacío.
// Aprobado solo se llena en las filas de proyecto.
public class MonitoreoPresupuesto
{
    public int CodigoProyecto { get; set; }
    public string NombreProyecto { get; set; } = string.Empty;
    public int CodigoSubproyecto { get; set; }
    public string NombreSubproyecto { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public decimal Aprobado { get; set; }
    public decimal Asignado { get; set; }
    public decimal Ejecutado { get; set; }
    public decimal Disponible { get; set; }
    public decimal Porcentaje { get; set; }
    public string Alerta { get; set; } = string.Empty;
}