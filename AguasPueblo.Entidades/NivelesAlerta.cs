namespace AguasPueblo.Entidades;

// Los niveles de alerta del monitoreo de presupuesto. Único lugar donde se escriben.
/// <summary>
/// Niveles de alerta del monitoreo de presupuesto.
/// </summary>
public static class NivelesAlerta
{
    /// <summary>
    /// Nivel de alerta «Normal».
    /// </summary>
    public const string Normal = "Normal";
    /// <summary>
    /// Nivel de alerta «Atención».
    /// </summary>
    public const string Atencion = "Atención";
    /// <summary>
    /// Nivel de alerta «Agotado».
    /// </summary>
    public const string Agotado = "Agotado";
    /// <summary>
    /// Nivel de alerta «Excedido».
    /// </summary>
    public const string Excedido = "Excedido";
    /// <summary>
    /// Nivel de alerta «Sin presupuesto».
    /// </summary>
    public const string SinPresupuesto = "Sin presupuesto";
}