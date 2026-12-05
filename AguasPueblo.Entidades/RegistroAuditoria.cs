namespace AguasPueblo.Entidades;

// Una fila del historial de operaciones (tabla Auditoria), lista para mostrar.
/// <summary>
/// Registro de auditoría: quién hizo qué, cuándo y en qué módulo.
/// </summary>
public class RegistroAuditoria
{
    /// <summary>
    /// Código del registro de auditoría.
    /// </summary>
    public int CodigoAuditoria { get; set; }
    /// <summary>
    /// Fecha del registro.
    /// </summary>
    public DateTime Fecha { get; set; }
    /// <summary>
    /// Código del usuario.
    /// </summary>
    public int CodigoUsuario { get; set; }
    /// <summary>
    /// Nombre del usuario (se llena al consultar).
    /// </summary>
    public string NombreUsuario { get; set; } = string.Empty;
    /// <summary>
    /// Código del proyecto.
    /// </summary>
    public int? CodigoProyecto { get; set; }
    /// <summary>
    /// Nombre del proyecto (se llena al consultar).
    /// </summary>
    public string? NombreProyecto { get; set; }
    /// <summary>
    /// Acción realizada.
    /// </summary>
    public string Accion { get; set; } = string.Empty;
    /// <summary>
    /// Módulo donde se realizó la acción.
    /// </summary>
    public string Modulo { get; set; } = string.Empty;
}