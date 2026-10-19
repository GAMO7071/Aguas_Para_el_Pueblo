using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmCategorias : UserControl
{
    private readonly CategoriaNegocio _categoriaNegocio = new CategoriaNegocio();
    private int _codigoSeleccionado = 0;          // 0 = categoría nueva
    private string _estadoOriginal = Estados.Activo;

    public frmCategorias()
    {
        InitializeComponent();

        // Estados y tipos salen de Estados y TiposCategoria; nadie los escribe a mano.
        rbActivo.Content = Estados.Activo;
        rbInactivo.Content = Estados.Inactivo;

        cmbTipo.Items.Add(TiposCategoria.Ingreso);
        cmbTipo.Items.Add(TiposCategoria.Egreso);
        cmbTipo.Items.Add(TiposCategoria.Proyecto);

        cmbFiltroTipo.Items.Add("Todos");
        cmbFiltroTipo.Items.Add(TiposCategoria.Ingreso);
        cmbFiltroTipo.Items.Add(TiposCategoria.Egreso);
        cmbFiltroTipo.Items.Add(TiposCategoria.Proyecto);
        cmbFiltroTipo.SelectedIndex = 0;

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

            string? tipo = null;
            if (cmbFiltroTipo.SelectedIndex > 0)
            {
                if (cmbFiltroTipo.SelectedItem != null)
                {
                    tipo = cmbFiltroTipo.SelectedItem.ToString();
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

            dgvCategorias.ItemsSource = _categoriaNegocio.Listar(texto, tipo, estado);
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
        txtDescripcion.Text = "";
        cmbTipo.SelectedIndex = -1;

        rbActivo.IsChecked = true;
        pnlEstado.IsEnabled = false;   // una categoría nueva siempre nace Activa
        dgvCategorias.UnselectAll();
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

    private void dgvCategorias_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvCategorias.SelectedItem is Categoria))
        {
            return;
        }

        Categoria categoria = (Categoria)dgvCategorias.SelectedItem;

        _codigoSeleccionado = categoria.CodigoCategoria;
        _estadoOriginal = categoria.Estado;

        txtNombre.Text = categoria.Nombre;

        if (categoria.Descripcion != null)
        {
            txtDescripcion.Text = categoria.Descripcion;
        }
        else
        {
            txtDescripcion.Text = "";
        }

        cmbTipo.SelectedItem = categoria.Tipo;

        rbActivo.IsChecked = categoria.Estado == Estados.Activo;
        rbInactivo.IsChecked = categoria.Estado == Estados.Inactivo;
        pnlEstado.IsEnabled = true;

        lblMensaje.Text = "";
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        string tipo = string.Empty;
        if (cmbTipo.SelectedItem != null)
        {
            tipo = cmbTipo.SelectedItem.ToString();
        }

        Categoria categoria = new Categoria();
        categoria.CodigoCategoria = _codigoSeleccionado;
        categoria.Nombre = txtNombre.Text;
        categoria.Tipo = tipo;
        categoria.Descripcion = txtDescripcion.Text;

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _categoriaNegocio.Insertar(categoria);
            }
            else
            {
                _categoriaNegocio.Modificar(categoria);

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
                    _categoriaNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                }
            }

            LimpiarFormulario();
            CargarLista();
            MostrarMensaje("Categoría guardada correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }
}