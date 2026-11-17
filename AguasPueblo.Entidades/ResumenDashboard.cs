using System.Collections.Generic;

namespace AguasPueblo.Entidades;

public class ResumenDashboard
{
    public decimal TotalIngresos { get; set; }
    public decimal TotalEgresos { get; set; }
    public decimal Balance { get; set; }
    public int ProyectosActivos { get; set; }
    public int SubproyectosActivos { get; set; }
    public int ProveedoresActivos { get; set; }
    public int UsuariosActivos { get; set; }

    // Presupuesto (de los proyectos activos).
    public decimal TotalAprobado { get; set; }
    public decimal TotalAsignado { get; set; }
    public decimal TotalEjecutado { get; set; }
    public decimal PorcentajeEjecutado { get; set; }

    // Subproyectos activos en Excedido, Agotado o Atención.
    public List<MonitoreoPresupuesto> Alertas { get; set; } = new List<MonitoreoPresupuesto>();

    // Las últimas operaciones registradas en la auditoría (la más reciente primero).
    public List<RegistroAuditoria> UltimosMovimientos { get; set; } = new List<RegistroAuditoria>();

    // Los llena la capa de negocio según el perfil de quien consulta.
    public bool IncluyeFinanzas { get; set; }
    public bool IncluyeUsuarios { get; set; }
    public bool IncluyeAlertas { get; set; }
    public bool IncluyeMovimientos { get; set; }
}