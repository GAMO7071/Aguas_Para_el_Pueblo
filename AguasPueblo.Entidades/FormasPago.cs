namespace AguasPueblo.Entidades;

// Formas de pago / tipos de presupuesto. Se escriben aquí una sola vez.
/// <summary>
/// Formas de pago permitidas en ingresos y egresos.
/// </summary>
public static class FormasPago
{
    /// <summary>
    /// Forma de pago «Efectivo».
    /// </summary>
    public const string Efectivo = "Efectivo";
    /// <summary>
    /// Forma de pago «Transferencia».
    /// </summary>
    public const string Transferencia = "Transferencia";
    /// <summary>
    /// Forma de pago «Cheque».
    /// </summary>
    public const string Cheque = "Cheque";
    /// <summary>
    /// Forma de pago «Deposito».
    /// </summary>
    public const string Deposito = "Deposito";
}