using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Pantalla de gestión de ingresos (CU-06 a CU-09).
/// </summary>
public partial class frmIngresos : UserControl
{
    private readonly IngresoNegocio _ingresoNegocio = new IngresoNegocio();
    private readonly ProyectoNegocio _proyectoNegocio = new ProyectoNegocio();
    private readonly CategoriaNegocio _categoriaNegocio = new CategoriaNegocio();
    private int _codigoSeleccionado = 0;          // 0 = ingreso nuevo
    private string _estadoOriginal = Estados.Activo;
    private int _codigoProyectoBalance = 0;       // último proyecto cuyo balance se muestra

    /// <summary>
    /// Inicializa una nueva instancia de «frmIngresos».
    /// </summary>
    public frmIngresos()
    {
        InitializeComponent();

        // Los estados y las formas de pago salen de sus clases; nadie los escribe a mano.
        rbActivo.Content = Estados.Activo;
        rbInactivo.Content = Estados.Inactivo;

        cmbFormaPago.Items.Add(FormasPago.Efectivo);
        cmbFormaPago.Items.Add(FormasPago.Transferencia);
        cmbFormaPago.Items.Add(FormasPago.Cheque);
        cmbFormaPago.Items.Add(FormasPago.Deposito);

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
        CargarCombos();
        CargarLista();
    }

    // Llena los combos de proyecto (activos) y categoría (activas de tipo Ingreso).
    private void CargarCombos()
    {
        try
        {
            cmbProyecto.ItemsSource = _proyectoNegocio.Listar(null, Estados.Activo);
            cmbCategoria.ItemsSource = _categoriaNegocio.Listar(null, TiposCategoria.Ingreso, Estados.Activo);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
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

            dgvIngresos.ItemsSource = _ingresoNegocio.Listar(null, texto, estado);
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
        cmbProyecto.SelectedIndex = -1;
        cmbCategoria.SelectedIndex = -1;
        cmbFormaPago.SelectedIndex = -1;
        txtMonto.Text = "";
        txtDescripcion.Text = "";

        rbActivo.IsChecked = true;
        pnlEstado.IsEnabled = false;   // un ingreso nuevo siempre nace Activo
        dgvIngresos.UnselectAll();
    }

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        Estilos.MostrarMensaje(lblMensaje, mensaje, esError);
    }

    // Devuelve el código del elemento elegido en un combo (0 si no hay ninguno).
    private int LeerCodigo(ComboBox combo)
    {
        if (combo.SelectedValue == null)
        {
            return 0;
        }

        int codigo = Convert.ToInt32(combo.SelectedValue);
        return codigo;
    }

    // Muestra el balance de un proyecto y lo recuerda para refrescarlo después de guardar.
    // Si no hay proyecto (0), deja el recuadro como estaba.
    private void MostrarBalance(int codigoProyecto)
    {
        if (codigoProyecto > 0)
        {
            _codigoProyectoBalance = codigoProyecto;
            ctlBalanceProyecto.Mostrar(codigoProyecto);
        }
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

    // Al elegir un proyecto en el formulario, el recuadro muestra su balance.
    private void cmbProyecto_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        MostrarBalance(LeerCodigo(cmbProyecto));
    }

    private void dgvIngresos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvIngresos.SelectedItem is Ingreso))
        {
            return;
        }

        Ingreso ingreso = (Ingreso)dgvIngresos.SelectedItem;

        _codigoSeleccionado = ingreso.CodigoIngreso;
        _estadoOriginal = ingreso.Estado;

        dtpFecha.SelectedDate = ingreso.Fecha;
        cmbProyecto.SelectedValue = ingreso.CodigoProyecto;
        cmbCategoria.SelectedValue = ingreso.CodigoCategoria;
        cmbFormaPago.SelectedItem = ingreso.FormaPago;
        txtMonto.Text = ingreso.Monto.ToString("0.00");

        if (ingreso.Descripcion != null)
        {
            txtDescripcion.Text = ingreso.Descripcion;
        }
        else
        {
            txtDescripcion.Text = "";
        }

        rbActivo.IsChecked = ingreso.Estado == Estados.Activo;
        rbInactivo.IsChecked = ingreso.Estado == Estados.Inactivo;
        pnlEstado.IsEnabled = true;

        // El combo solo tiene proyectos activos; por eso se pide el balance directo.
        MostrarBalance(ingreso.CodigoProyecto);

        lblMensaje.Text = "";
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        Ingreso ingreso = new Ingreso();
        ingreso.CodigoIngreso = _codigoSeleccionado;
        ingreso.CodigoProyecto = LeerCodigo(cmbProyecto);
        ingreso.CodigoCategoria = LeerCodigo(cmbCategoria);
        ingreso.Descripcion = txtDescripcion.Text;

        // Si no hay fecha, se deja la fecha vacía y Negocio avisa que falta.
        if (dtpFecha.SelectedDate != null)
        {
            ingreso.Fecha = dtpFecha.SelectedDate.Value;
        }

        // Si no hay forma de pago elegida, queda vacía y Negocio avisa que falta.
        if (cmbFormaPago.SelectedItem != null)
        {
            string? formaPago = cmbFormaPago.SelectedItem.ToString();
            if (formaPago != null)
            {
                ingreso.FormaPago = formaPago;
            }
        }

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _ingresoNegocio.Insertar(ingreso, txtMonto.Text);
            }
            else
            {
                string estadoNuevo = Estados.Activo;
                if (rbInactivo.IsChecked == true)
                {
                    estadoNuevo = Estados.Inactivo;
                }

                if (estadoNuevo == Estados.Activo && _estadoOriginal != Estados.Activo)
                {
                    // Un ingreso anulado se reactiva primero y después se modifica.
                    _ingresoNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                    _ingresoNegocio.Modificar(ingreso, txtMonto.Text);
                }
                else
                {
                    _ingresoNegocio.Modificar(ingreso, txtMonto.Text);

                    if (estadoNuevo != _estadoOriginal)
                    {
                        _ingresoNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                    }
                }
            }

            LimpiarFormulario();
            CargarLista();

            // El formulario se limpia, pero el balance se refresca con el último proyecto.
            MostrarBalance(_codigoProyectoBalance);

            MostrarMensaje("Ingreso guardado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }
}