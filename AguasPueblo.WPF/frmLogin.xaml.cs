using System.Windows;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmLogin : Window
{
    private readonly UsuarioNegocio _usuarioNegocio = new UsuarioNegocio();
    private readonly DosPasosNegocio _dosPasosNegocio = new DosPasosNegocio();

    public frmLogin()
    {
        InitializeComponent();
        txtEmail.Focus();
    }

    private void btnIniciarSesion_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = string.Empty;
        btnIniciarSesion.IsEnabled = false;

        try
        {
            // Paso 1: correo y contraseña.
            Usuario usuario = _usuarioNegocio.ValidarCredenciales(txtEmail.Text, pwdContrasena.Password);

            // Paso 2: código de la app autenticadora, si la verificación está activada.
            bool pideDosPasos = _dosPasosNegocio.EstaActivada();
            if (pideDosPasos)
            {
                frmVerificacion verificacion = new frmVerificacion(usuario);
                verificacion.Owner = this;
                bool? resultado = verificacion.ShowDialog();

                if (resultado != true)
                {
                    lblMensaje.Text = "No se completó la verificación en dos pasos.";
                    pwdContrasena.Clear();
                    pwdContrasena.Focus();
                    return;
                }
            }

            _usuarioNegocio.CompletarInicioSesion(usuario);

            frmPrincipal principal = new frmPrincipal();
            Application.Current.MainWindow = principal;
            principal.Show();
            Close();
        }
        catch (NegocioException ex)
        {
            lblMensaje.Text = ex.Message;
            pwdContrasena.Clear();
            pwdContrasena.Focus();
        }
        finally
        {
            btnIniciarSesion.IsEnabled = true;
        }
    }
}