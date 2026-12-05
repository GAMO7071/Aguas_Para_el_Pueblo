using System.Globalization;
using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

// Da formato a montos y fechas según la pantalla de Configuración.
// Todas las pantallas usan esta clase; nadie escribe "N2" ni "dd/MM/yyyy" a mano.
/// <summary>
/// Da formato a montos y fechas según la configuración del sistema.
/// </summary>
public static class Formato
{
    private static string _formatoFecha = OpcionesConfiguracion.FechaDiaMesAnio;
    private static string _formatoNumero = OpcionesConfiguracion.NumeroComaPunto;
    private static string _moneda = OpcionesConfiguracion.MonedaLempira;
    private static bool _cargado = false;

    // Vuelve a leer la configuración guardada. Si falla, se quedan los valores por defecto.
    /// <summary>
    /// Vuelve a leer la configuración para actualizar moneda y formatos.
    /// </summary>
    public static void Recargar()
    {
        try
        {
            ConfiguracionDatos configuracionDatos = new ConfiguracionDatos();
            Configuracion? configuracion = configuracionDatos.Obtener();

            if (configuracion != null)
            {
                _formatoFecha = configuracion.FormatoFecha;
                _formatoNumero = configuracion.FormatoNumero;
                _moneda = configuracion.Moneda;
            }
        }
        catch (DatosException)
        {
            // Sin configuración legible se usan los valores por defecto.
        }

        FormatoActual.Fecha = _formatoFecha;
        _cargado = true;
    }

    // Carga la configuración la primera vez que alguien pide un formato.
    private static void AsegurarCarga()
    {
        if (!_cargado)
        {
            Recargar();
        }
    }

    // Devuelve el monto con dos decimales y los separadores elegidos.
    /// <summary>
    /// Da formato a un monto según el formato de número de la configuración.
    /// </summary>
    /// <param name="monto">Monto a asignar.</param>
    /// <returns>Texto resultante.</returns>
    public static string Monto(decimal monto)
    {
        AsegurarCarga();

        NumberFormatInfo separadores = new NumberFormatInfo();
        if (_formatoNumero == OpcionesConfiguracion.NumeroPuntoComa)
        {
            separadores.NumberGroupSeparator = ".";
            separadores.NumberDecimalSeparator = ",";
        }
        else
        {
            separadores.NumberGroupSeparator = ",";
            separadores.NumberDecimalSeparator = ".";
        }

        return monto.ToString("N2", separadores);
    }

    // Devuelve el símbolo de la moneda elegida: "L" o "$".
    /// <summary>
    /// Devuelve el símbolo de la moneda configurada (L o $).
    /// </summary>
    /// <returns>Texto resultante.</returns>
    public static string Simbolo()
    {
        AsegurarCarga();

        if (_moneda == OpcionesConfiguracion.MonedaDolar)
        {
            return "$";
        }

        return "L";
    }

    // Devuelve el monto con el símbolo delante, por ejemplo "L 1,500.00".
    /// <summary>
    /// Da formato a un monto y le antepone el símbolo de la moneda.
    /// </summary>
    /// <param name="monto">Monto a asignar.</param>
    /// <returns>Texto resultante.</returns>
    public static string MontoConSimbolo(decimal monto)
    {
        return Simbolo() + " " + Monto(monto);
    }

    // Devuelve la fecha con el formato elegido.
    /// <summary>
    /// Da formato a una fecha según el formato de fecha de la configuración.
    /// </summary>
    /// <param name="fecha">Fecha.</param>
    /// <returns>Texto resultante.</returns>
    public static string Fecha(DateTime fecha)
    {
        AsegurarCarga();
        return fecha.ToString(_formatoFecha, CultureInfo.InvariantCulture);
    }

    // Devuelve la fecha y la hora con el formato elegido.
    /// <summary>
    /// Da formato a una fecha con hora según la configuración.
    /// </summary>
    /// <param name="fecha">Fecha.</param>
    /// <returns>Texto resultante.</returns>
    public static string FechaHora(DateTime fecha)
    {
        AsegurarCarga();
        return fecha.ToString(_formatoFecha + " HH:mm", CultureInfo.InvariantCulture);
    }
}