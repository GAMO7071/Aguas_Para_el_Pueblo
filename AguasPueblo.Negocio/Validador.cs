using System;
using System.Net.Mail;

namespace AguasPueblo.Negocio;

// Validaciones que se repiten en todos los módulos.
// Cada método devuelve el valor ya limpio o lanza NegocioException con el mensaje a mostrar.
public static class Validador
{
    // Texto vacío o con solo espacios = null. Si trae texto, lo devuelve sin espacios sobrantes.
    public static string? Vacio(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }

        string limpio = texto.Trim();
        return limpio;
    }

    // Texto que no puede quedar vacío ni pasar del largo máximo.
    public static string TextoObligatorio(string? valor, string mensajeVacio, int maximo, string mensajeLargo)
    {
        string limpio = "";
        if (valor != null)
        {
            limpio = valor.Trim();
        }

        if (limpio == "")
        {
            throw new NegocioException(mensajeVacio);
        }
        if (limpio.Length > maximo)
        {
            throw new NegocioException(mensajeLargo);
        }

        return limpio;
    }

    // Texto que puede quedar vacío (devuelve null), pero no pasar del largo máximo.
    public static string? TextoOpcional(string? valor, int maximo, string mensajeLargo)
    {
        string? limpio = Vacio(valor);

        if (limpio != null && limpio.Length > maximo)
        {
            throw new NegocioException(mensajeLargo);
        }

        return limpio;
    }

    // Correo que no puede quedar vacío, de hasta 100 caracteres y con formato válido.
    public static string CorreoObligatorio(string? valor, string mensajeVacio)
    {
        string? correo = Vacio(valor);

        if (correo == null)
        {
            throw new NegocioException(mensajeVacio);
        }

        ValidarFormatoCorreo(correo);
        return correo;
    }

    // Correo que puede quedar vacío (devuelve null); si trae texto, se valida igual.
    public static string? CorreoOpcional(string? valor)
    {
        string? correo = Vacio(valor);

        if (correo != null)
        {
            ValidarFormatoCorreo(correo);
        }

        return correo;
    }

    // Revisa el largo y el formato de un correo que ya trae texto.
    // Si el formato es malo, MailAddress lanza FormatException y se convierte en mensaje claro.
    private static void ValidarFormatoCorreo(string correo)
    {
        if (correo.Length > 100)
        {
            throw new NegocioException("El correo no puede tener más de 100 caracteres.");
        }

        try
        {
            MailAddress direccion = new MailAddress(correo);
        }
        catch (FormatException)
        {
            throw new NegocioException("El correo electrónico no tiene un formato válido.");
        }
    }
}