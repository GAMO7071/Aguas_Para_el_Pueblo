using AguasPueblo.Datos;
using AguasPueblo.Entidades;
using OtpNet;
using QRCoder;

namespace AguasPueblo.Negocio;

// Verificación en dos pasos con una app autenticadora en el celular (Google Authenticator,
// Microsoft Authenticator, etc.). Cada usuario enlaza su celular una sola vez escaneando un QR;
// después, al iniciar sesión, escribe el código de 6 números que muestra la app.
// Se exige cuando la opción está activada en la pantalla de Configuración.
public class DosPasosNegocio
{
    private const string NombreApp = "Agua para el Pueblo";

    private readonly ConfiguracionDatos _configuracionDatos = new ConfiguracionDatos();
    private readonly UsuarioDatos _usuarioDatos = new UsuarioDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // Indica si la verificación en dos pasos está activada en la configuración.
    // Se lee directo de Datos porque todavía no hay sesión iniciada.
    public bool EstaActivada()
    {
        Configuracion? configuracion;
        try
        {
            configuracion = _configuracionDatos.Obtener();
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (configuracion == null)
        {
            return false;
        }

        return configuracion.VerificacionDosPasos;
    }

    // Devuelve la clave guardada del usuario, o null si todavía no enlazó su celular.
    public string? ObtenerSecreto(int codigoUsuario)
    {
        try
        {
            return _usuarioDatos.ObtenerSecretoDosPasos(codigoUsuario);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Crea una clave nueva (aleatoria) para enlazar el celular. Todavía no se guarda:
    // solo se guarda cuando el usuario demuestra que su celular genera el código correcto.
    public string NuevoSecreto()
    {
        byte[] llave = KeyGeneration.GenerateRandomKey(20);
        string secreto = Base32Encoding.ToString(llave);
        return secreto;
    }

    // Texto que va dentro del QR; las apps autenticadoras lo entienden.
    public string ArmarUriOtp(string email, string secreto)
    {
        string app = Uri.EscapeDataString(NombreApp);
        string cuenta = Uri.EscapeDataString(email);

        string uri = "otpauth://totp/" + app + ":" + cuenta
            + "?secret=" + secreto
            + "&issuer=" + app
            + "&digits=6&period=30";
        return uri;
    }

    // Dibuja el QR y devuelve la imagen PNG en bytes.
    public byte[] GenerarQr(string uri)
    {
        using (QRCodeGenerator generador = new QRCodeGenerator())
        {
            QRCodeData datos = generador.CreateQrCode(uri, QRCodeGenerator.ECCLevel.Q);
            PngByteQRCode dibujo = new PngByteQRCode(datos);
            byte[] png = dibujo.GetGraphic(8);
            return png;
        }
    }

    // Comprueba el código de 6 números contra la clave. Acepta el código del momento y el de
    // 30 segundos antes o después, por si el reloj del celular se atrasa un poco.
    // Lanza NegocioException con el mensaje a mostrar si el código no sirve.
    public void Verificar(string secreto, string? codigo)
    {
        string limpio = string.Empty;
        if (codigo != null)
        {
            limpio = codigo.Trim();
        }

        if (limpio.Length == 0)
        {
            throw new NegocioException("Ingrese el código de 6 números que muestra su aplicación.");
        }

        bool soloNumeros = true;
        foreach (char letra in limpio)
        {
            if (letra < '0' || letra > '9')
            {
                soloNumeros = false;
            }
        }

        if (!soloNumeros || limpio.Length != 6)
        {
            throw new NegocioException("El código debe tener exactamente 6 números.");
        }

        byte[] llave = Base32Encoding.ToBytes(secreto);
        Totp totp = new Totp(llave);
        VerificationWindow ventana = new VerificationWindow(1, 1);

        long pasoEncontrado;
        bool correcto = totp.VerifyTotp(limpio, out pasoEncontrado, ventana);
        if (!correcto)
        {
            throw new NegocioException("Código incorrecto o vencido. Revise el código actual de su aplicación.");
        }
    }

    // Guarda la clave del usuario después de verificar su primer código.
    public void GuardarSecreto(int codigoUsuario, string secreto)
    {
        int filas;
        try
        {
            filas = _usuarioDatos.GuardarSecretoDosPasos(codigoUsuario, secreto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El usuario ya no existe.");
        }

        _auditoria.Registrar(codigoUsuario,
            AuditoriaNegocio.Acciones.ActivarDosPasos,
            AuditoriaNegocio.Modulos.Acceso);
    }

    // Borra la clave del usuario (por ejemplo, si perdió o cambió de celular). En su próximo
    // inicio de sesión enlaza el celular de nuevo. Solo Gerente y Administrador.
    public void Restablecer(int codigoUsuario)
    {
        Usuario? actual = Sesion.UsuarioActual;
        if (actual == null)
        {
            throw new NegocioException("No tiene permiso para gestionar usuarios.");
        }

        bool puede = Permisos.PuedeGestionarUsuarios(actual.Perfil);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para gestionar usuarios.");
        }

        if (codigoUsuario <= 0)
        {
            throw new NegocioException("Seleccione un usuario de la lista.");
        }

        int filas;
        try
        {
            filas = _usuarioDatos.GuardarSecretoDosPasos(codigoUsuario, null);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El usuario ya no existe.");
        }

        _auditoria.Registrar(actual.CodigoUsuario,
            AuditoriaNegocio.Acciones.RestablecerDosPasos,
            AuditoriaNegocio.Modulos.Usuarios);
    }
}
