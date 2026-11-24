using AguasPueblo.Entidades;
using System;
using System.Net.Mail;

namespace AguasPueblo.Negocio;

// Validaciones que se repiten en todos los módulos.
// Cada método devuelve el valor ya limpio o lanza NegocioException con el mensaje a mostrar.
public static class Validador
{
    // Monto mínimo (en lempiras) para ingresos y para el presupuesto de un proyecto.
    // Los egresos no tienen mínimo.
    public const decimal MontoMinimoPermitido = 100m;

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

    // Nombre de una persona: obligatorio, con largo máximo y que no sea solo números o símbolos
    // (debe tener al menos una letra).
    public static string NombrePersona(string? valor, string mensajeVacio, int maximo, string mensajeLargo)
    {
        string nombre = TextoObligatorio(valor, mensajeVacio, maximo, mensajeLargo);

        bool tieneLetra = false;
        foreach (char caracter in nombre)
        {
            if (char.IsLetter(caracter))
            {
                tieneLetra = true;
            }
        }

        if (!tieneLetra)
        {
            throw new NegocioException("El nombre no puede ser un número; debe contener letras.");
        }

        return nombre;
    }

    // RTN: obligatorio y exactamente 14 números (sin guiones, espacios ni letras).
    public static string Rtn(string? valor)
    {
        string? rtn = Vacio(valor);

        if (rtn == null)
        {
            throw new NegocioException("Ingrese el RTN del proveedor.");
        }

        bool soloNumeros = true;
        foreach (char caracter in rtn)
        {
            if (caracter < '0' || caracter > '9')
            {
                soloNumeros = false;
            }
        }

        if (!soloNumeros || rtn.Length != 14)
        {
            throw new NegocioException("El RTN debe tener exactamente 14 números.");
        }

        return rtn;
    }

    // Teléfono obligatorio: hasta 15 caracteres; solo números y los símbolos + - ( ) y espacio,
    // con al menos un número.
    public static string TelefonoObligatorio(string? valor, string mensajeVacio)
    {
        string telefono = TextoObligatorio(valor, mensajeVacio, 15,
            "El teléfono no puede tener más de 15 caracteres.");

        bool tieneNumero = false;
        foreach (char caracter in telefono)
        {
            if (caracter >= '0' && caracter <= '9')
            {
                tieneNumero = true;
            }
            else if (caracter != '+' && caracter != '-' && caracter != '(' && caracter != ')' && caracter != ' ')
            {
                throw new NegocioException("El teléfono solo puede contener números.");
            }
        }

        if (!tieneNumero)
        {
            throw new NegocioException("El teléfono solo puede contener números.");
        }

        return telefono;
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

    // Convierte el texto de un monto en número. Para ingresos y egresos permitirCero = false;
    // para presupuestos, donde el monto puede ser 0, permitirCero = true.
    public static decimal Monto(string? texto, bool permitirCero)
    {
        string? limpio = Vacio(texto);

        if (limpio == null)
        {
            throw new NegocioException("Ingrese el monto.");
        }

        decimal monto;
        bool esNumero = decimal.TryParse(limpio, out monto);
        if (!esNumero)
        {
            throw new NegocioException("El monto no es un número válido.");
        }
        if (monto < 0)
        {
            throw new NegocioException("El monto no puede ser negativo.");
        }
        if (monto == 0 && !permitirCero)
        {
            throw new NegocioException("El monto debe ser mayor que 0.");
        }
        if (decimal.Round(monto, 2) != monto)
        {
            throw new NegocioException("El monto no puede tener más de 2 decimales.");
        }
        if (monto > 9999999999.99m)
        {
            throw new NegocioException("El monto es demasiado grande.");
        }

        return monto;
    }

    // Igual que Monto(texto, false), pero además exige un mínimo (por ejemplo L 100.00).
    public static decimal MontoConMinimo(string? texto, decimal minimo)
    {
        decimal monto = Monto(texto, false);

        if (monto < minimo)
        {
            throw new NegocioException("El monto debe ser de al menos " + Formato.Monto(minimo) + ".");
        }

        return monto;
    }

    // Revisa el largo y el formato de un correo que ya trae texto.
    // Reglas: una sola @; la parte de antes de la @ lleva al menos una letra (no puede ser solo
    // números) y solo letras, números y . _ - +; el dominio tiene al menos un punto, cada parte
    // solo letras, números y guion, y termina en una extensión de 2 o más letras (.com, .hn).
    private static void ValidarFormatoCorreo(string correo)
    {
        string mensaje = "El correo electrónico no tiene un formato válido.";

        if (correo.Length > 100)
        {
            throw new NegocioException("El correo no puede tener más de 100 caracteres.");
        }

        // MailAddress descarta direcciones mal formadas (espacios, varias @, formas con nombre).
        try
        {
            MailAddress direccion = new MailAddress(correo);
            if (direccion.Address != correo)
            {
                throw new NegocioException(mensaje);
            }
        }
        catch (FormatException)
        {
            throw new NegocioException(mensaje);
        }

        int posArroba = correo.IndexOf('@');
        string local = correo.Substring(0, posArroba);
        string dominio = correo.Substring(posArroba + 1);

        if (!LocalDeCorreoValido(local) || !DominioDeCorreoValido(dominio))
        {
            throw new NegocioException(mensaje);
        }
    }

    // Parte del correo antes de la @.
    private static bool LocalDeCorreoValido(string local)
    {
        if (local.Length == 0 || local.StartsWith(".") || local.EndsWith(".") || local.Contains(".."))
        {
            return false;
        }

        bool tieneLetra = false;
        foreach (char caracter in local)
        {
            if (char.IsLetter(caracter))
            {
                tieneLetra = true;
            }
            else if (!char.IsDigit(caracter) && caracter != '.' && caracter != '_'
                     && caracter != '-' && caracter != '+')
            {
                return false;
            }
        }

        return tieneLetra;
    }

    // Parte del correo después de la @.
    private static bool DominioDeCorreoValido(string dominio)
    {
        string[] partes = dominio.Split('.');
        if (partes.Length < 2)
        {
            return false;
        }

        foreach (string parte in partes)
        {
            if (parte.Length == 0 || parte.StartsWith("-") || parte.EndsWith("-"))
            {
                return false;
            }

            foreach (char caracter in parte)
            {
                bool esLetraAscii = (caracter >= 'a' && caracter <= 'z') || (caracter >= 'A' && caracter <= 'Z');
                if (!esLetraAscii && !char.IsDigit(caracter) && caracter != '-')
                {
                    return false;
                }
            }
        }

        string extension = partes[partes.Length - 1];
        if (extension.Length < 2)
        {
            return false;
        }

        foreach (char caracter in extension)
        {
            bool esLetraAscii = (caracter >= 'a' && caracter <= 'z') || (caracter >= 'A' && caracter <= 'Z');
            if (!esLetraAscii)
            {
                return false;
            }
        }

        return true;
    }

    // La forma de pago debe ser una de FormasPago. Devuelve el valor sin espacios sobrantes.
    public static string FormaPago(string? texto)
    {
        string forma = "";
        if (texto != null)
        {
            forma = texto.Trim();
        }

        if (forma != FormasPago.Efectivo && forma != FormasPago.Transferencia
            && forma != FormasPago.Cheque && forma != FormasPago.Deposito)
        {
            throw new NegocioException("Seleccione una forma de pago válida.");
        }

        return forma;
    }
}