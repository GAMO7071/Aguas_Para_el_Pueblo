namespace AguasPueblo.Entidades;

/// <summary>
/// Balance financiero de un proyecto: total de ingresos, total de egresos y la diferencia entre ambos.
/// </summary>
public class BalanceProyecto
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
}