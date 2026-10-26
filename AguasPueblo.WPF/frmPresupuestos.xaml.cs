using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmPresupuestos : UserControl
{
    private readonly PresupuestoNegocio _presupuestoNegocio = new PresupuestoNegocio();
    private int _codigoSeleccionado = 0;          // 0 = presupuesto nuevo
    private string _estadoOriginal = Estados.Activo;

    public frmPresupuestos()
    {
        InitializeComponent();

        // Los estados y los tipos salen de sus clases; nadie los escribe a mano.
        rbActivo.Content = Estados.Activo;
        rbInactivo.Content = Estados.Inactivo;

        cmbTipo.Items.Add(FormasPago.Efectivo);
        cmbTipo.Items.Add(FormasPago.Transferencia);
        cmbTipo.Items.Add(FormasPago.Cheque);
        cmbTipo.Items.Add(FormasPago.Deposito);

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

            dgvPresupuestos.ItemsSource = _presupuestoNegocio.Listar(texto, estado);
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

        dtpFecha.SelectedDate = DateTime.Today;
        cmbTipo.SelectedIndex = -1;
        txtMonto.Text = "";
        txtMotivo.Text = "";

        rbActivo.IsChecked = true;
        pnlEstado.IsEnabled = false;   // un presupuesto nuevo siempre nace Activo
        dgvPresupuestos.UnselectAll();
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

    private void btnNuevo_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        LimpiarFormulario();
        dtpFecha.Focus();
    }

    private void dgvPresupuestos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvPresupuestos.SelectedItem is Presupuesto))
        {
            return;
        }

        Presupuesto presupuesto = (Presupuesto)dgvPresupuestos.SelectedItem;

        _codigoSeleccionado = presupuesto.CodigoPresupuesto;
        _estadoOriginal = presupuesto.Estado;

        dtpFecha.SelectedDate = presupuesto.Fecha;
        cmbTipo.SelectedItem = presupuesto.Tipo;
        txtMonto.Text = presupuesto.MontoAprobado.ToString("0.00");

        if (presupuesto.Motivo != null)
        {
            txtMotivo.Text = presupuesto.Motivo;
        }
        else
        {
            txtMotivo.Text = "";
        }

        rbActivo.IsChecked = presupuesto.Estado == Estados.Activo;
        rbInactivo.IsChecked = presupuesto.Estado == Estados.Inactivo;
        pnlEstado.IsEnabled = true;

        lblMensaje.Text = "";
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        Presupuesto presupuesto = new Presupuesto();
        presupuesto.CodigoPresupuesto = _codigoSeleccionado;
        presupuesto.Motivo = txtMotivo.Text;

        // Si no hay fecha, se deja la fecha vacía y Negocio avisa que falta.
        if (dtpFecha.SelectedDate != null)
        {
            presupuesto.Fecha = dtpFecha.SelectedDate.Value;
        }

        // Si no hay tipo elegido, queda vacío y Negocio avisa que falta.
        if (cmbTipo.SelectedItem != null)
        {
            string? tipo = cmbTipo.SelectedItem.ToString();
            if (tipo != null)
            {
                presupuesto.Tipo = tipo;
            }
        }

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _presupuestoNegocio.Insertar(presupuesto, txtMonto.Text);
            }
            else
            {
                _presupuestoNegocio.Modificar(presupuesto, txtMonto.Text);

                string estadoNuevo = Estados.Activo;
                if (rbInactivo.IsChecked == true)
                {
                    estadoNuevo = Estados.Inactivo;
                }

                if (estadoNuevo != _estadoOriginal)
                {
                    _presupuestoNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                }
            }

            LimpiarFormulario();
            CargarLista();
            MostrarMensaje("Presupuesto guardado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }
}