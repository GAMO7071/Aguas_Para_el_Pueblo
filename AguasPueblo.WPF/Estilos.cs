using System.Windows.Controls;

namespace AguasPueblo.WPF;

// Mensajes comunes de todas las pantallas. Los colores están en Colores.xaml.
public static class Estilos
{
    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    public static void MostrarMensaje(TextBlock etiqueta, string mensaje, bool esError)
    {
        if (esError)
        {
            etiqueta.SetResourceReference(TextBlock.ForegroundProperty, "ColorError");
        }
        else
        {
            etiqueta.SetResourceReference(TextBlock.ForegroundProperty, "ColorExito");
        }

        etiqueta.Text = mensaje;
    }
}