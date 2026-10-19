using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmUsuarios : UserControl
{
    private readonly UsuarioNegocio _usuarioNegocio = new UsuarioNegocio();
    private int _codigoSeleccionado = 0;          // 0 = usuario nuevo
    private string _estadoOriginal = Estados.Activo;

    public frmUsuarios()
    {
        InitializeComponent();

        // Estados y perfiles salen de las clases Estados y Perfiles; nadie los escribe a mano.
        rbActivo.Content = Estados.Activo;
        rbInactivo.Content = Estados.Inactivo;

        cmbPerfil.Items.Add(Perfiles.Gerente);
        cmbPerfil.Items.Add(Perfiles.Contador);
        cmbPerfil.Items.Add(Perfiles.Administrador);

        cmbFiltroPerfil.Items.Add("Todos");
        cmbFiltroPerfil.Items.Add(Perfiles.Gerente);
        cmbFiltroPerfil.Items.Add(Perfiles.Contador);
        cmbFiltroPerfil.Items.Add(Perfiles.Administrador);
        cmbFiltroPerfil.SelectedIndex = 0;

        cmbFiltroEstado.Items.Add("Todos");
        cmbFiltroEstado.Items.Add(Estados.Activo);
        cmbFiltroEstado.Items.Add(Estados.Inactivo);
        cmbFiltroEstado.SelectedIndex = 0;

        LimpiarFormulario();

        // Solo el Gerente gestiona usuarios; los demás perfiles solo consultan.
        string perfilActual = Sesion.UsuarioActual?.Perfil ?? string.Empty;
        if (!Permisos.PuedeGestionarUsuarios(perfilActual))
        {
            grpDatos.IsEnabled = false;
            MostrarMensaje("Solo el Gerente puede crear, modificar o desactivar usuarios. Usted puede consultarlos.", false);
        }

        Loaded += (s, e) => CargarLista();
    }

    private void CargarLista()
    {
        try
        {
            string texto = txtBuscar.Text;
            string? perfil = cmbFiltroPerfil.SelectedIndex <= 0
                ? null
                : cmbFiltroPerfil.SelectedItem as string;
            string? estado = cmbFiltroEstado.SelectedIndex <= 0
                ? null
                : cmbFiltroEstado.SelectedItem as string;

            dgvUsuarios.ItemsSource = _usuarioNegocio.Listar(texto, perfil, estado);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    private void LimpiarFormulario()
    {
        _codigoSeleccionado = 0;
        _estadoOriginal = Estados.Activo;

        txtNombre.Text = "";
        txtEmail.Text = "";
        cmbPerfil.SelectedIndex = -1;
        pwdContrasena.Clear();
        lblContrasena.Text = "Contraseña:";

        rbActivo.IsChecked = true;
        pnlEstado.IsEnabled = false;   // un usuario nuevo siempre nace Activo
        dgvUsuarios.UnselectAll();
    }

    private void MostrarMensaje(string mensaje, bool esError)
    {
        lblMensaje.Foreground = esError ? new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28))
                                        : new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32));
        lblMensaje.Text = mensaje;
    }

    private void btnBuscar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        CargarLista();
    }

    private void btnNuevo_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        LimpiarFormulario();
        txtNombre.Focus();
    }

    private void dgvUsuarios_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgvUsuarios.SelectedItem is not Usuario usuario)
        {
            return;
        }

        _codigoSeleccionado = usuario.CodigoUsuario;
        _estadoOriginal = usuario.Estado;

        txtNombre.Text = usuario.Nombre;
        txtEmail.Text = usuario.Email;
        cmbPerfil.SelectedItem = usuario.Perfil;

        pwdContrasena.Clear();
        lblContrasena.Text = "Contraseña (vacía = no cambiar):";

        rbActivo.IsChecked = usuario.Estado == Estados.Activo;
        rbInactivo.IsChecked = usuario.Estado == Estados.Inactivo;
        pnlEstado.IsEnabled = true;

        lblMensaje.Text = "";
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        Usuario usuario = new Usuario
        {
            CodigoUsuario = _codigoSeleccionado,
            Nombre = txtNombre.Text,
            Email = txtEmail.Text,
            Perfil = cmbPerfil.SelectedItem as string ?? string.Empty
        };

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _usuarioNegocio.Insertar(usuario, pwdContrasena.Password);
            }
            else
            {
                _usuarioNegocio.Modificar(usuario, pwdContrasena.Password);

                string estadoNuevo = rbActivo.IsChecked == true ? Estados.Activo : Estados.Inactivo;
                if (estadoNuevo != _estadoOriginal)
                {
                    _usuarioNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                }
            }

            LimpiarFormulario();
            CargarLista();
            MostrarMensaje("Usuario guardado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }
}