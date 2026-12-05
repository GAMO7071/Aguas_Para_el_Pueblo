using System.Collections.Generic;

namespace AguasPueblo.Entidades;

/// <summary>
/// Indicadores que se muestran en la pantalla de inicio, según el perfil.
/// </summary>
public class ResumenDashboard
{
    /// <summary>
    /// Total de ingresos activos.
    /// </summary>
    public decimal TotalIngresos { get; set; }
    /// <summary>
    /// Total de egresos activos.
    /// </summary>
    public decimal TotalEgresos { get; set; }
    /// <summary>
    /// Ingresos menos egresos.
    /// </summary>
    public decimal Balance { get; set; }
    /// <summary>
    /// Cantidad de proyectos activos.
    /// </summary>
    public int ProyectosActivos { get; set; }
    /// <summary>
    /// Cantidad de subproyectos activos.
    /// </summary>
    public int SubproyectosActivos { get; set; }
    /// <summary>
    /// Cantidad de proveedores activos.
    /// </summary>
    public int ProveedoresActivos { get; set; }
    /// <summary>
    /// Cantidad de usuarios activos.
    /// </summary>
    public int UsuariosActivos { get; set; }

    // Presupuesto (de los proyectos activos).
    /// <summary>
    /// Total aprobado en presupuestos.
    /// </summary>
    public decimal TotalAprobado { get; set; }
    /// <summary>
    /// Total asignado a los subproyectos.
    /// </summary>
    public decimal TotalAsignado { get; set; }
    /// <summary>
    /// Total ejecutado en egresos.
    /// </summary>
    public decimal TotalEjecutado { get; set; }
    /// <summary>
    /// Porcentaje del presupuesto ejecutado.
    /// </summary>
    public decimal PorcentajeEjecutado { get; set; }

    // Subproyectos activos en Excedido, Agotado o Atención.
    public List<MonitoreoPresupuesto> Alertas { get; set; } = new List<MonitoreoPresupuesto>();

    // Las últimas operaciones registradas en la auditoría (la más reciente primero).
    public List<RegistroAuditoria> UltimosMovimientos { get; set; } = new List<RegistroAuditoria>();

    // Los llena la capa de negocio según el perfil de quien consulta.
    /// <summary>
    /// Indica si el perfil ve los indicadores financieros.
    /// </summary>
    public bool IncluyeFinanzas { get; set; }
    /// <summary>
    /// Indica si el perfil ve los usuarios.
    /// </summary>
    public bool IncluyeUsuarios { get; set; }
    /// <summary>
    /// Indica si el perfil ve las alertas.
    /// </summary>
    public bool IncluyeAlertas { get; set; }
    /// <summary>
    /// Indica si el perfil ve los últimos movimientos.
    /// </summary>
    public bool IncluyeMovimientos { get; set; }
}