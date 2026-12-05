namespace AguasPueblo.Entidades;

// Una fila del monitoreo: sirve para un proyecto o para un subproyecto.
// En las filas de proyecto, CodigoSubproyecto es 0 y NombreSubproyecto queda vacío.
// Aprobado solo se llena en las filas de proyecto.
/// <summary>
/// Fila del monitoreo de presupuesto: lo aprobado, asignado y ejecutado con su alerta.
/// </summary>
public class MonitoreoPresupuesto
{
    /// <summary>
    /// Código del proyecto.
    /// </summary>
    public int CodigoProyecto { get; set; }
    /// <summary>
    /// Nombre del proyecto (se llena al consultar).
    /// </summary>
    public string NombreProyecto { get; set; } = string.Empty;
    /// <summary>
    /// Código del subproyecto.
    /// </summary>
    public int CodigoSubproyecto { get; set; }
    /// <summary>
    /// Nombre del subproyecto (se llena al consultar).
    /// </summary>
    public string NombreSubproyecto { get; set; } = string.Empty;
    /// <summary>
    /// Estado del proyecto o subproyecto.
    /// </summary>
    public string Estado { get; set; } = string.Empty;
    /// <summary>
    /// Monto aprobado.
    /// </summary>
    public decimal Aprobado { get; set; }
    /// <summary>
    /// Monto asignado a subproyectos.
    /// </summary>
    public decimal Asignado { get; set; }
    /// <summary>
    /// Monto ejecutado en egresos.
    /// </summary>
    public decimal Ejecutado { get; set; }
    /// <summary>
    /// Monto disponible (aprobado menos asignado, o asignado menos ejecutado).
    /// </summary>
    public decimal Disponible { get; set; }
    /// <summary>
    /// Porcentaje ejecutado (máximo 100).
    /// </summary>
    public decimal Porcentaje { get; set; }
    /// <summary>
    /// Nivel de alerta (Normal, Atención, Agotado, Excedido o Sin presupuesto).
    /// </summary>
    public string Alerta { get; set; } = string.Empty;
}