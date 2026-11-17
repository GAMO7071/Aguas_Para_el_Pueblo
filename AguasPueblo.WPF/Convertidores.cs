using System.Globalization;
using System.Windows.Data;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

// Muestra un monto con el formato de la configuración.
// Si se manda un ConverterParameter, ese texto se pone delante (por ejemplo "disponible ").
public class ConvMonto : IValueConverter
{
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

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}

// Muestra una fecha con el formato de la configuración.
public class ConvFecha : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
        {
            return "";
        }

        DateTime fecha = System.Convert.ToDateTime(value);
        return Formato.Fecha(fecha);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}

// Muestra una fecha con hora con el formato de la configuración.
public class ConvFechaHora : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null)
        {
            return "";
        }

        DateTime fecha = System.Convert.ToDateTime(value);
        return Formato.FechaHora(fecha);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Binding.DoNothing;
    }
}