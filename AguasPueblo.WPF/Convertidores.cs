using System.Globalization;
using System.Windows.Data;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

// Muestra un monto con el formato de la configuración.
// Si se manda un ConverterParameter, ese texto se pone delante (por ejemplo "disponible ").
/// <summary>
/// Convierte un monto a texto con el formato de la configuración.
/// </summary>
public class ConvMonto : IValueConverter
{
    /// <summary>
    /// Convierte el monto a texto.
    /// </summary>
    /// <param name="value">Valor a convertir.</param>
    /// <param name="targetType">Tipo de destino.</param>
    /// <param name="parameter">Parámetro opcional.</param>
    /// <param name="culture">Cultura de la conversión.</param>
    /// <returns>Resultado de la operación.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
        {
            return "";
        }

        decimal monto = System.Convert.ToDecimal(value);
        string texto = Formato.Monto(monto);

        if (parameter != null)
        {
            string? prefijo = parameter.ToString();
            if (prefijo != null)
            {
                texto = prefijo + texto;
            }
        }

        return texto;
    }

    /// <summary>
    /// No se usa: la conversión es solo de ida.
    /// </summary>
    /// <param name="value">Valor a convertir.</param>
    /// <param name="targetType">Tipo de destino.</param>
    /// <param name="parameter">Parámetro opcional.</param>
    /// <param name="culture">Cultura de la conversión.</param>
    /// <returns>Resultado de la operación.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}

// Muestra una fecha con el formato de la configuración.
/// <summary>
/// Convierte una fecha a texto con el formato de la configuración.
/// </summary>
public class ConvFecha : IValueConverter
{
    /// <summary>
    /// Convierte la fecha a texto.
    /// </summary>
    /// <param name="value">Valor a convertir.</param>
    /// <param name="targetType">Tipo de destino.</param>
    /// <param name="parameter">Parámetro opcional.</param>
    /// <param name="culture">Cultura de la conversión.</param>
    /// <returns>Resultado de la operación.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
        {
            return "";
        }

        DateTime fecha = System.Convert.ToDateTime(value);
        return Formato.Fecha(fecha);
    }

    /// <summary>
    /// No se usa: la conversión es solo de ida.
    /// </summary>
    /// <param name="value">Valor a convertir.</param>
    /// <param name="targetType">Tipo de destino.</param>
    /// <param name="parameter">Parámetro opcional.</param>
    /// <param name="culture">Cultura de la conversión.</param>
    /// <returns>Resultado de la operación.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}

// Muestra una fecha con hora con el formato de la configuración.
/// <summary>
/// Convierte una fecha y hora a texto con el formato de la configuración.
/// </summary>
public class ConvFechaHora : IValueConverter
{
    /// <summary>
    /// Convierte la fecha y hora a texto.
    /// </summary>
    /// <param name="value">Valor a convertir.</param>
    /// <param name="targetType">Tipo de destino.</param>
    /// <param name="parameter">Parámetro opcional.</param>
    /// <param name="culture">Cultura de la conversión.</param>
    /// <returns>Resultado de la operación.</returns>
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
        {
            return "";
        }

        DateTime fecha = System.Convert.ToDateTime(value);
        return Formato.FechaHora(fecha);
    }

    /// <summary>
    /// No se usa: la conversión es solo de ida.
    /// </summary>
    /// <param name="value">Valor a convertir.</param>
    /// <param name="targetType">Tipo de destino.</param>
    /// <param name="parameter">Parámetro opcional.</param>
    /// <param name="culture">Cultura de la conversión.</param>
    /// <returns>Resultado de la operación.</returns>
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}