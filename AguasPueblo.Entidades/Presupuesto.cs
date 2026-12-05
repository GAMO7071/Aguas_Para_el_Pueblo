namespace AguasPueblo.Entidades;

/// <summary>
/// Presupuesto aprobado para un proyecto (uno por proyecto).
/// </summary>
public class Presupuesto
{
    /// <summary>
    /// Código del presupuesto.
    /// </summary>
    public int CodigoPresupuesto { get; set; }
    /// <summary>
    /// Código del proyecto.
    /// </summary>
    public int CodigoProyecto { get; set; }
    /// <summary>
    /// Nombre del proyecto (se llena al consultar).
    /// </summary>
    public string NombreProyecto { get; set; } = string.Empty;
    /// <summary>
    /// Fecha del presupuesto.
    /// </summary>
    public DateTime Fecha { get; set; }
    /// <summary>
    /// Tipo de presupuesto (campo de la tabla; el presupuesto es uno por proyecto).
    /// </summary>
    public string Tipo { get; set; } = string.Empty;
    /// <summary>
    /// Monto aprobado para el proyecto.
    /// </summary>
    public decimal MontoAprobado { get; set; }
    /// <summary>
    /// Motivo opcional del presupuesto.
    /// </summary>
    public string? Motivo { get; set; }
    /// <summary>
    /// Estado del presupuesto (Activo o Inactivo).
    /// </summary>
    public string Estado { get; set; } = Estados.Activo;

    // Se llena al listar: suma de lo asignado a los subproyectos (la entrega el procedimiento).
    /// <summary>
    /// Total asignado a los subproyectos.
    /// </summary>
    public decimal TotalAsignado { get; set; }

    // Lo calcula Negocio: MontoAprobado - TotalAsignado. No viene de la base.
    /// <summary>
    /// Monto disponible (aprobado menos asignado, o asignado menos ejecutado).
    /// </summary>
    public decimal Disponible { get; set; }
}