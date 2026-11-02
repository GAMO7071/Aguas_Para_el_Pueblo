namespace AguasPueblo.Entidades;

// Los niveles de alerta del monitoreo de presupuesto. Único lugar donde se escriben.
public static class NivelesAlerta
{
    public const string Normal = "Normal";
    public const string Atencion = "Atención";
    public const string Agotado = "Agotado";
    public const string Excedido = "Excedido";
    public const string SinPresupuesto = "Sin presupuesto";
}