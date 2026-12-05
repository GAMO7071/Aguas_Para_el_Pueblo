namespace AguasPueblo.Entidades;

/// <summary>
/// Estados posibles de un registro del sistema.
/// </summary>
public static class Estados
{
    /// <summary>
    /// Registro en uso.
    /// </summary>
    public const string Activo = "Activo";
    /// <summary>
    /// Registro desactivado o anulado; se conserva el historial.
    /// </summary>
    public const string Inactivo = "Inactivo";
    /// <summary>
    /// Proyecto o subproyecto terminado.
    /// </summary>
    public const string Finalizado = "Finalizado";
}