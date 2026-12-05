using AguasPueblo.Entidades;
using System;
using System.Net.Mail;

namespace AguasPueblo.Negocio;

// Validaciones que se repiten en todos los módulos.
// Cada método devuelve el valor ya limpio o lanza NegocioException con el mensaje a mostrar.
/// <summary>
/// Validaciones repetidas del sistema (textos, montos, correo, RTN, teléfono y contraseña).
/// </summary>
public static class Validador
{
    // Monto mínimo (en lempiras) para ingresos y para el presupuesto de un proyecto.
    // Los egresos no tienen mínimo.
    /// <summary>
    /// Monto mínimo permitido en ingresos y presupuestos (L 100.00).
    /// </summary>
    public const decimal MontoMinimoPermitido = 100m;

    // Texto vacío o con solo espacios = null. Si trae texto, lo devuelve sin espacios sobrantes.
    /// <summary>
    /// Quita los espacios de los extremos; devuelve null si el texto queda vacío.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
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
    // Usa Vacio para limpiar el texto, así la limpieza vive en un solo método.
    /// <summary>
    /// Valida un texto obligatorio: largo, un solo espacio entre palabras y no más de dos letras iguales seguidas.
    /// </summary>
    /// <param name="valor">Valor escrito por el usuario.</param>
    /// <param name="mensajeVacio">Mensaje si el valor está vacío.</param>
    /// <param name="maximo">Largo máximo permitido.</param>
    /// <param name="mensajeLargo">Mensaje si el valor es demasiado largo.</param>
    /// <returns>Texto resultante.</returns>
    public static string TextoObligatorio(string? valor, string mensajeVacio, int maximo, string mensajeLargo)
    {
        string? limpio = Vacio(valor);

        if (limpio == null)
        {
            throw new NegocioException(mensajeVacio);
        }
        if (limpio.Length > maximo)
        {
            throw new NegocioException(mensajeLargo);
        }

        ValidarCadena(limpio);
        return limpio;
    }

    // Texto que puede quedar vacío (devuelve null), pero no pasar del largo máximo.
    /// <summary>
    /// Valida un texto opcional con las mismas reglas; devuelve null si está vacío.
    /// </summary>
    /// <param name="valor">Valor escrito por el usuario.</param>
    /// <param name="maximo">Largo máximo permitido.</param>
    /// <param name="mensajeLargo">Mensaje si el valor es demasiado largo.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public static string? TextoOpcional(string? valor, int maximo, string mensajeLargo)
    {
        string? limpio = Vacio(valor);

        if (limpio != null && limpio.Length > maximo)
        {
            throw new NegocioException(mensajeLargo);
        }
        if (limpio != null)
        {
            ValidarCadena(limpio);
        }

        return limpio;
    }

    // Reglas para cualquier texto escrito por el usuario (ya sin espacios al inicio ni al final):
    // un solo espacio entre palabras y no más de dos letras iguales seguidas.
    private static void ValidarCadena(string texto)
    {
        int repetidas = 1;
        char anterior = ' ';
        bool primero = true;

        foreach (char caracter in texto)
        {
            if (!primero)
            {
                if (caracter == ' ' && anterior == ' ')
                {
                    throw new NegocioException("Use un solo espacio entre las palabras.");
                }

                bool mismaLetra = char.IsLetter(caracter) && char.IsLetter(anterior)
                    && char.ToLower(caracter) == char.ToLower(anterior);
                if (mismaLetra)
                {
                    repetidas = repetidas + 1;
                }
                else
                {
                    repetidas = 1;
                }

                if (repetidas > 2)
                {
                    throw new NegocioException("No puede repetir la misma letra más de dos veces seguidas.");
                }
            }

            anterior = caracter;
            primero = false;
        }
    }

    // Nombre de una persona: obligatorio, con largo máximo y que no sea solo números o símbolos
    // (debe tener al menos una letra).
    /// <summary>
    /// Valida el nombre de una persona o proveedor: solo letras y mínimo 2.
    /// </summary>
    /// <param name="valor">Valor escrito por el usuario.</param>
    /// <param name="mensajeVacio">Mensaje si el valor está vacío.</param>
    /// <param name="maximo">Largo máximo permitido.</param>
    /// <param name="mensajeLargo">Mensaje si el valor es demasiado largo.</param>
    /// <returns>Texto resultante.</returns>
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
        if (nombre.Length < 2)
        {
            throw new NegocioException("El nombre debe tener al menos 2 letras.");
        }

        return nombre;
    }

    // Revisa que un texto ya limpio tenga al menos el largo mínimo indicado.
    /// <summary>
    /// Lanza una NegocioException si el texto es más corto que el mínimo.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="minimo">Valor o largo mínimo permitido.</param>
    /// <param name="mensaje">Mensaje a mostrar.</param>
    public static void LargoMinimo(string texto, int minimo, string mensaje)
    {
        if (texto.Length < minimo)
        {
            throw new NegocioException(mensaje);
        }
    }

    // RTN: obligatorio y exactamente 14 números (sin guiones, espacios ni letras).
    /// <summary>
    /// Valida el RTN: 14 números que no pueden ser todos iguales.
    /// </summary>
    /// <param name="valor">Valor escrito por el usuario.</param>
    /// <returns>Texto resultante.</returns>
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

        // Un RTN con todos los números iguales (por ejemplo 11111111111111) no es válido.
        bool todosIguales = true;
        foreach (char caracter in rtn)
        {
            if (caracter != rtn[0])
            {
                todosIguales = false;
            }
        }
        if (todosIguales)
        {
            throw new NegocioException("El RTN no puede tener todos los números iguales.");
        }

        return rtn;
    }

    // Teléfono obligatorio: exactamente 8 números, solo números, y el primero debe ser
    // 2, 3, 8 o 9 (números de Honduras).
    /// <summary>
    /// Valida el teléfono: 8 números que empiezan con 2, 3, 8 o 9.
    /// </summary>
    /// <param name="valor">Valor escrito por el usuario.</param>
    /// <param name="mensajeVacio">Mensaje si el valor está vacío.</param>
    /// <returns>Texto resultante.</returns>
    public static string TelefonoObligatorio(string? valor, string mensajeVacio)
    {
        string? telefono = Vacio(valor);

        if (telefono == null)
        {
            throw new NegocioException(mensajeVacio);
        }

        foreach (char caracter in telefono)
        {
            if (caracter < '0' || caracter > '9')
            {
                throw new NegocioException("El teléfono solo puede contener números.");
            }
        }

        if (telefono.Length != 8)
        {
            throw new NegocioException("El teléfono debe tener exactamente 8 números.");
        }

        char primero = telefono[0];
        if (primero != '2' && primero != '3' && primero != '8' && primero != '9')
        {
            throw new NegocioException("El teléfono debe empezar con 2, 3, 8 o 9.");
        }

        return telefono;
    }

    // Contraseña: de 8 a 72 caracteres y que no esté formada solo por espacios.
    /// <summary>
    /// Valida la contraseña: de 8 a 72 caracteres y no formada solo por espacios.
    /// </summary>
    /// <param name="contrasena">Contraseña escrita por el usuario.</param>
    public static void Contrasena(string contrasena)
    {
        if (contrasena.Trim().Length == 0)
        {
            throw new NegocioException("La contraseña no puede estar formada solo por espacios.");
        }
        if (contrasena.Length < 8)
        {
            throw new NegocioException("La contraseña debe tener al menos 8 caracteres.");
        }
        if (contrasena.Length > 72)
        {
            throw new NegocioException("La contraseña no puede tener más de 72 caracteres.");
        }
    }

    // Correo que no puede quedar vacío, de hasta 100 caracteres y con formato válido.
    /// <summary>
    /// Valida un correo obligatorio.
    /// </summary>
    /// <param name="valor">Valor escrito por el usuario.</param>
    /// <param name="mensajeVacio">Mensaje si el valor está vacío.</param>
    /// <returns>Texto resultante.</returns>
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
    /// <summary>
    /// Valida un correo opcional; devuelve null si está vacío.
    /// </summary>
    /// <param name="valor">Valor escrito por el usuario.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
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
    /// <summary>
    /// Convierte el texto a monto positivo con máximo 2 decimales.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="permitirCero">Indica si se acepta el monto cero.</param>
    /// <returns>Monto calculado.</returns>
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
    /// <summary>
    /// Convierte el texto a monto y exige que no sea menor al mínimo.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="minimo">Valor o largo mínimo permitido.</param>
    /// <returns>Monto calculado.</returns>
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
    /// <summary>
    /// Valida que la forma de pago sea una de las permitidas.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <returns>Texto resultante.</returns>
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