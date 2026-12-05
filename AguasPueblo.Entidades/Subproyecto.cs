namespace AguasPueblo.Entidades;

/// <summary>
/// Subproyecto de un proyecto, con el monto asignado de su presupuesto.
/// </summary>
public class Subproyecto
{
    /// <summary>
    /// Código del subproyecto.
    /// </summary>
    public int CodigoSubproyecto { get; set; }
    /// <summary>
    /// Código del proyecto.
    /// </summary>
    public int CodigoProyecto { get; set; }
    /// <summary>
    /// Código del presupuesto del proyecto, vacío hasta que se asigne monto.
    /// </summary>
    public int? CodigoPresupuesto { get; set; }      // vacío hasta que se asigne presupuesto
    /// <summary>
    /// Nombre del subproyecto.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>
    /// Fecha de inicio del subproyecto.
    /// </summary>
    public DateTime Fecha { get; set; }
    /// <summary>
    /// Descripción opcional.
    /// </summary>
    public string? Descripcion { get; set; }
    /// <summary>
    /// Estado del subproyecto (Activo, Inactivo o Finalizado).
    /// </summary>
    public string Estado { get; set; } = Estados.Activo;
    /// <summary>
    /// Monto asignado al subproyecto.
    /// </summary>
    public decimal PresupuestoAsignado { get; set; }

    // Solo para mostrar en las listas (lo trae Subproyecto_Listar; no se guarda).
    /// <summary>
    /// Nombre del proyecto (se llena al consultar).
    /// </summary>
    public string NombreProyecto { get; set; } = string.Empty;
}