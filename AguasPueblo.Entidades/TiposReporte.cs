namespace AguasPueblo.Entidades;

// Los tipos de reporte que se pueden generar y se guardan en el historial.
/// <summary>
/// Tipos de reporte que se pueden generar.
/// </summary>
public static class TiposReporte
{
    /// <summary>
    /// Tipo de reporte «Financiero».
    /// </summary>
    public const string Financiero = "Financiero";
    /// <summary>
    /// Tipo de reporte «Ingresos».
    /// </summary>
    public const string Ingresos = "Ingresos";
    /// <summary>
    /// Tipo de reporte «Egresos».
    /// </summary>
    public const string Egresos = "Egresos";

    // Los tres tipos, para llenar el combo de la pantalla.
    /// <summary>
    /// Devuelve la lista de tipos de reporte.
    /// </summary>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public static List<string> Todos()
    {
        List<string> lista = new List<string>();
        lista.Add(Financiero);
        lista.Add(Ingresos);
        lista.Add(Egresos);
        return lista;
    }

    // Dice si el texto es uno de los tipos permitidos.
    /// <summary>
    /// Indica si el texto es un tipo de reporte válido.
    /// </summary>
    /// <param name="tipo">Tipo.</param>
    /// <returns>true si se cumple la condición; false si no.</returns>
    public static bool EsValido(string tipo)
    {
        return tipo == Financiero || tipo == Ingresos || tipo == Egresos;
    }
}