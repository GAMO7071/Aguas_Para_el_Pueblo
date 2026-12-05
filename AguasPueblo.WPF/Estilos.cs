using System.Windows.Controls;

namespace AguasPueblo.WPF;

// Mensajes comunes de todas las pantallas. Los colores están en Colores.xaml.
/// <summary>
/// Utilidades de presentación comunes a todas las pantallas.
/// </summary>
public static class Estilos
{
    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    /// <summary>
    /// Muestra un mensaje debajo del formulario, en verde si es un éxito o en rojo si es un error.
    /// </summary>
    /// <param name="etiqueta">Etiqueta donde se muestra el mensaje.</param>
    /// <param name="mensaje">Mensaje a mostrar.</param>
    /// <param name="esError">true si es un error (rojo); false si es un éxito (verde).</param>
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