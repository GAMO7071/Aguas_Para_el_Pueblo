using System.Windows.Controls;
using System.Windows.Media;

namespace AguasPueblo.WPF;

// Colores y mensajes comunes de todas las pantallas.
public static class Estilos
{
    public static readonly Brush ColorError = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28));
    public static readonly Brush ColorExito = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32));

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    public static void MostrarMensaje(TextBlock etiqueta, string mensaje, bool esError)
    {
        if (esError)
        {
            etiqueta.Foreground = ColorError;
        }
        else
        {
            etiqueta.Foreground = ColorExito;
        }

        etiqueta.Text = mensaje;
    }
}