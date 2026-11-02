namespace AguasPueblo.Entidades;

// Los tipos de reporte que se pueden generar y se guardan en el historial.
public static class TiposReporte
{
    public const string Financiero = "Financiero";
    public const string Ingresos = "Ingresos";
    public const string Egresos = "Egresos";

    // Los tres tipos, para llenar el combo de la pantalla.
    public static List<string> Todos()
    {
        List<string> lista = new List<string>();
        lista.Add(Financiero);
        lista.Add(Ingresos);
        lista.Add(Egresos);
        return lista;
    }

    // Dice si el texto es uno de los tipos permitidos.
    public static bool EsValido(string tipo)
    {
        return tipo == Financiero || tipo == Ingresos || tipo == Egresos;
    }
}