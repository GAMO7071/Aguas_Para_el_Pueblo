using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmProveedores : UserControl
{
    private readonly ProveedorNegocio _proveedorNegocio = new ProveedorNegocio();
    private int _codigoSeleccionado = 0;          // 0 = proveedor nuevo
    private string _estadoOriginal = Estados.Activo;

    public frmProveedores()
    {
        InitializeComponent();

        // Los estados salen de Estados; nadie los escribe a mano.
        rbActivo.Content = Estados.Activo;
        rbInactivo.Content = Estados.Inactivo;

        cmbFiltroEstado.Items.Add("Todos");
        cmbFiltroEstado.Items.Add(Estados.Activo);
        cmbFiltroEstado.Items.Add(Estados.Inactivo);
        cmbFiltroEstado.SelectedIndex = 0;

        LimpiarFormulario();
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

            string? estado = null;
            if (cmbFiltroEstado.SelectedIndex > 0)
            {
                if (cmbFiltroEstado.SelectedItem != null)
                {
                    estado = cmbFiltroEstado.SelectedItem.ToString();
                }
            }

            dgvProveedores.ItemsSource = _proveedorNegocio.Listar(texto, estado);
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
        txtRTN.Text = "";
        txtTelefono.Text = "";
        txtEmail.Text = "";

        rbActivo.IsChecked = true;
        pnlEstado.IsEnabled = false;   // un proveedor nuevo siempre nace Activo
        dgvProveedores.UnselectAll();
    }

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        if (esError)
        {
            lblMensaje.Foreground = new SolidColorBrush(Color.FromRgb(0xC6, 0x28, 0x28));
        }
        else
        {
            lblMensaje.Foreground = new SolidColorBrush(Color.FromRgb(0x2E, 0x7D, 0x32));
        }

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

    private void dgvProveedores_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvProveedores.SelectedItem is Proveedor))
        {
            return;
        }

        Proveedor proveedor = (Proveedor)dgvProveedores.SelectedItem;

        _codigoSeleccionado = proveedor.CodigoProveedor;
        _estadoOriginal = proveedor.Estado;

        txtNombre.Text = proveedor.Nombre;
        txtRTN.Text = proveedor.RTN;

        if (proveedor.Telefono != null)
        {
            txtTelefono.Text = proveedor.Telefono;
        }
        else
        {
            txtTelefono.Text = "";
        }

        if (proveedor.Email != null)
        {
            txtEmail.Text = proveedor.Email;
        }
        else
        {
            txtEmail.Text = "";
        }

        rbActivo.IsChecked = proveedor.Estado == Estados.Activo;
        rbInactivo.IsChecked = proveedor.Estado == Estados.Inactivo;
        pnlEstado.IsEnabled = true;

        lblMensaje.Text = "";
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        Proveedor proveedor = new Proveedor();
        proveedor.CodigoProveedor = _codigoSeleccionado;
        proveedor.Nombre = txtNombre.Text;
        proveedor.RTN = txtRTN.Text;
        proveedor.Telefono = txtTelefono.Text;
        proveedor.Email = txtEmail.Text;

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _proveedorNegocio.Insertar(proveedor);
            }
            else
            {
                _proveedorNegocio.Modificar(proveedor);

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
                    _proveedorNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                }
            }

            LimpiarFormulario();
            CargarLista();
            MostrarMensaje("Proveedor guardado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }
}