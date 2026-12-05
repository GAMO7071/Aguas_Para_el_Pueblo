using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

// Segundo paso del inicio de sesión. Si el usuario todavía no enlazó su celular, muestra el QR
// para enlazarlo; si ya lo enlazó, solo pide el código. Devuelve true (DialogResult) si el
// código fue correcto.
public partial class frmVerificacion : Window
{
    private const int MaximoIntentos = 5;

    private readonly DosPasosNegocio _dosPasosNegocio = new DosPasosNegocio();
    private readonly Usuario _usuario;
    private string _secreto = string.Empty;
    private bool _esActivacion = false;
    private int _intentos = 0;

    public frmVerificacion(Usuario usuario)
    {
        InitializeComponent();
        _usuario = usuario;

        try
        {
            PrepararPantalla();
        }
        catch (NegocioException ex)
        {
            lblMensaje.Text = ex.Message;
            btnVerificar.IsEnabled = false;
        }

        txtCodigo.Focus();
    }

    private void PrepararPantalla()
    {
        string? guardado = _dosPasosNegocio.ObtenerSecreto(_usuario.CodigoUsuario);

        if (string.IsNullOrEmpty(guardado))
        {
            // Primera vez: se crea la clave y se muestra el QR para enlazar el celular.
            _esActivacion = true;
            _secreto = _dosPasosNegocio.NuevoSecreto();

            string uri = _dosPasosNegocio.ArmarUriOtp(_usuario.Email, _secreto);
            byte[] png = _dosPasosNegocio.GenerarQr(uri);

            BitmapImage imagen = new BitmapImage();
            using (MemoryStream flujo = new MemoryStream(png))
            {
                imagen.BeginInit();
                imagen.CacheOption = BitmapCacheOption.OnLoad;
                imagen.StreamSource = flujo;
                imagen.EndInit();
            }
            imagen.Freeze();

            imgQr.Source = imagen;
            txtClave.Text = _secreto;
            pnlActivacion.Visibility = Visibility.Visible;
            lblInstruccion.Text = "Para proteger su cuenta, enlace su celular. Solo se hace una vez.";
        }
        else
        {
            _esActivacion = false;
            _secreto = guardado;
            lblInstruccion.Text = "Escriba el código de 6 números que muestra su aplicación autenticadora.";
        }
    }

    private void btnVerificar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = string.Empty;

        try
        {
            _dosPasosNegocio.Verificar(_secreto, txtCodigo.Text);

            if (_esActivacion)
            {
                _dosPasosNegocio.GuardarSecreto(_usuario.CodigoUsuario, _secreto);
            }

            DialogResult = true;
        }
        catch (NegocioException ex)
        {
            _intentos++;
            if (_intentos >= MaximoIntentos)
            {
                DialogResult = false;
                return;
            }

            lblMensaje.Text = ex.Message;
            txtCodigo.Clear();
            txtCodigo.Focus();
        }
    }
}
