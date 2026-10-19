using System.Windows;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmLogin : Window
{
    private readonly UsuarioNegocio _usuarioNegocio = new UsuarioNegocio();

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
            _usuarioNegocio.IniciarSesion(txtEmail.Text, pwdContrasena.Password);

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