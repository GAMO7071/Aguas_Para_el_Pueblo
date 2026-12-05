using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmUsuarios : UserControl
{
    private readonly UsuarioNegocio _usuarioNegocio = new UsuarioNegocio();
    private readonly DosPasosNegocio _dosPasosNegocio = new DosPasosNegocio();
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

        // Solo el Gerente y el Administrador gestionan usuarios; el Contador solo consulta.
        string perfilActual = string.Empty;
        if (Sesion.UsuarioActual != null)
        {
            perfilActual = Sesion.UsuarioActual.Perfil;
        }

        bool puedeGestionar = Permisos.PuedeGestionarUsuarios(perfilActual);
        if (!puedeGestionar)
        {
            grpDatos.IsEnabled = false;
            MostrarMensaje("Solo el Gerente y el Administrador pueden crear, modificar o desactivar usuarios. Usted puede consultarlos.", false);
        }

        Loaded += CargarPantalla;
    }

    // Se ejecuta cuando la pantalla termina de cargar.
    private void CargarPantalla(object sender, RoutedEventArgs e)
    {
        CargarLista();
    }

    private void CargarLista()
    {
        try
        {
            string texto = txtBuscar.Text;

            string? perfil = null;
            if (cmbFiltroPerfil.SelectedIndex > 0)
            {
                if (cmbFiltroPerfil.SelectedItem != null)
                {
                    perfil = cmbFiltroPerfil.SelectedItem.ToString();
                }
            }

            string? estado = null;
            if (cmbFiltroEstado.SelectedIndex > 0)
            {
                if (cmbFiltroEstado.SelectedItem != null)
                {
                    estado = cmbFiltroEstado.SelectedItem.ToString();
                }
            }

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

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        Estilos.MostrarMensaje(lblMensaje, mensaje, esError);
    }

    private void btnBuscar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        CargarLista();
    }

    // Borra la clave del autenticador del usuario seleccionado (perdió o cambió de celular).
    // En su próximo inicio de sesión vuelve a enlazar el celular.
    private void btnRestablecerDosPasos_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        if (_codigoSeleccionado <= 0)
        {
            MostrarMensaje("Seleccione un usuario de la lista.", true);
            return;
        }

        try
        {
            _dosPasosNegocio.Restablecer(_codigoSeleccionado);
            MostrarMensaje("Verificación en dos pasos restablecida. El usuario enlazará su celular de nuevo al iniciar sesión.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    private void btnNuevo_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        LimpiarFormulario();
        txtNombre.Focus();
    }

    private void dgvUsuarios_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvUsuarios.SelectedItem is Usuario))
        {
            return;
        }

        Usuario usuario = (Usuario)dgvUsuarios.SelectedItem;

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

        string perfil = string.Empty;
        if (cmbPerfil.SelectedItem != null)
        {
            perfil = cmbPerfil.SelectedItem.ToString();
        }

        Usuario usuario = new Usuario();
        usuario.CodigoUsuario = _codigoSeleccionado;
        usuario.Nombre = txtNombre.Text;
        usuario.Email = txtEmail.Text;
        usuario.Perfil = perfil;

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _usuarioNegocio.Insertar(usuario, pwdContrasena.Password);
            }
            else
            {
                _usuarioNegocio.Modificar(usuario, pwdContrasena.Password);

                string estadoNuevo;
                if (rbActivo.IsChecked == true)
                {
                    estadoNuevo = Estados.Activo;
                }
                else
                {
                    estadoNuevo = Estados.Inactivo;
                }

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