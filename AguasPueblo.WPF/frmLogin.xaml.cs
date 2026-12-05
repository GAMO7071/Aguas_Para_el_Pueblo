using System.Windows;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Ventana de inicio de sesión (CU-01).
/// </summary>
public partial class frmLogin : Window
{
    private readonly UsuarioNegocio _usuarioNegocio = new UsuarioNegocio();

    /// <summary>
    /// Inicializa una nueva instancia de «frmLogin».
    /// </summary>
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