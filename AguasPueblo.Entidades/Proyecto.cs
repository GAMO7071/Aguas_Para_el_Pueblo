namespace AguasPueblo.Entidades;

/// <summary>
/// Proyecto de la organización, con su responsable y categoría.
/// </summary>
public class Proyecto
{
    /// <summary>
    /// Código del proyecto.
    /// </summary>
    public int CodigoProyecto { get; set; }
    /// <summary>
    /// Nombre del proyecto (único).
    /// </summary>
    public string Nombre { get; set; } = string.Empty;
    /// <summary>
    /// Fecha de inicio del proyecto.
    /// </summary>
    public DateTime Fecha { get; set; }
    /// <summary>
    /// Descripción opcional.
    /// </summary>
    public string? Descripcion { get; set; }
    /// <summary>
    /// Estado del proyecto (Activo, Inactivo o Finalizado).
    /// </summary>
    public string Estado { get; set; } = Estados.Activo;
    /// <summary>
    /// Código del usuario responsable del proyecto.
    /// </summary>
    public int CodigoUsuario { get; set; }          // responsable del proyecto
    /// <summary>
    /// Código de la categoría.
    /// </summary>
    public int CodigoCategoria { get; set; }

    // Solo para mostrar en las listas (los trae Proyecto_Listar; no se guardan).
    /// <summary>
    /// Nombre del responsable del proyecto.
    /// </summary>
    public string NombreResponsable { get; set; } = string.Empty;
    /// <summary>
    /// Nombre de la categoría (se llena al consultar).
    /// </summary>
    public string NombreCategoria { get; set; } = string.Empty;
}