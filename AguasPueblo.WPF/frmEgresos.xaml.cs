using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Pantalla de gestión de egresos (CU-10 a CU-13).
/// </summary>
public partial class frmEgresos : UserControl
{
    private readonly EgresoNegocio _egresoNegocio = new EgresoNegocio();
    private readonly SubproyectoNegocio _subproyectoNegocio = new SubproyectoNegocio();
    private readonly SubproyectoProveedorNegocio _subproyectoProveedorNegocio = new SubproyectoProveedorNegocio();
    private readonly CategoriaNegocio _categoriaNegocio = new CategoriaNegocio();
    private int _codigoSeleccionado = 0;          // 0 = egreso nuevo
    private string _estadoOriginal = Estados.Activo;
    private int _codigoProyectoBalance = 0;       // último proyecto cuyo balance se muestra

    /// <summary>
    /// Inicializa una nueva instancia de «frmEgresos».
    /// </summary>
    public frmEgresos()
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

    // Llena los combos de subproyecto y categoría (solo lo activo; categorías de tipo Egreso).
    // El de proveedor se llena al elegir el subproyecto.
    private void CargarCombos()
    {
        try
        {
            cmbSubproyecto.ItemsSource = _subproyectoNegocio.Listar(null, null, Estados.Activo);
            cmbCategoria.ItemsSource = _categoriaNegocio.Listar(null, TiposCategoria.Egreso, Estados.Activo);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Llena el combo de proveedores solo con los activos asignados al subproyecto elegido.
    private void CargarProveedoresDelSubproyecto()
    {
        List<Proveedor> activos = new List<Proveedor>();
        int codigoSubproyecto = LeerCodigo(cmbSubproyecto);

        if (codigoSubproyecto > 0)
        {
            try
            {
                List<Proveedor> asignados = _subproyectoProveedorNegocio.Listar(codigoSubproyecto);
                foreach (Proveedor proveedor in asignados)
                {
                    if (proveedor.Estado == Estados.Activo)
                    {
                        activos.Add(proveedor);
                    }
                }
            }
            catch (NegocioException ex)
            {
                MostrarMensaje(ex.Message, true);
            }
        }

        cmbProveedor.ItemsSource = activos;

        if (codigoSubproyecto > 0 && activos.Count == 0)
        {
            MostrarMensaje("Este subproyecto no tiene proveedores asignados. Asígnelos en Proyectos, en los subproyectos.", true);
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

            dgvEgresos.ItemsSource = _egresoNegocio.Listar(null, texto, estado);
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
        cmbSubproyecto.SelectedIndex = -1;
        cmbProveedor.SelectedIndex = -1;
        cmbCategoria.SelectedIndex = -1;
        cmbFormaPago.SelectedIndex = -1;
        txtMonto.Text = "";
        txtDescripcion.Text = "";

        rbActivo.IsChecked = true;
        pnlEstado.IsEnabled = false;   // un egreso nuevo siempre nace Activo
        dgvEgresos.UnselectAll();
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

    // Al cambiar el subproyecto, el combo de proveedores muestra solo los de ese subproyecto
    // y el recuadro muestra el balance del proyecto al que pertenece.
    private void cmbSubproyecto_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        lblMensaje.Text = "";
        CargarProveedoresDelSubproyecto();

        if (cmbSubproyecto.SelectedItem is Subproyecto)
        {
            Subproyecto subproyecto = (Subproyecto)cmbSubproyecto.SelectedItem;
            MostrarBalance(subproyecto.CodigoProyecto);
        }
    }

    private void dgvEgresos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvEgresos.SelectedItem is Egreso))
        {
            return;
        }

        Egreso egreso = (Egreso)dgvEgresos.SelectedItem;

        _codigoSeleccionado = egreso.CodigoEgreso;
        _estadoOriginal = egreso.Estado;

        dtpFecha.SelectedDate = egreso.Fecha;

        // Primero el subproyecto (así se llena el combo de proveedores) y después el proveedor.
        cmbSubproyecto.SelectedValue = egreso.CodigoSubproyecto;
        cmbProveedor.SelectedValue = egreso.CodigoProveedor;
        cmbCategoria.SelectedValue = egreso.CodigoCategoria;
        cmbFormaPago.SelectedItem = egreso.FormaPago;
        txtMonto.Text = egreso.Monto.ToString("0.00");

        if (egreso.Descripcion != null)
        {
            txtDescripcion.Text = egreso.Descripcion;
        }
        else
        {
            txtDescripcion.Text = "";
        }

        rbActivo.IsChecked = egreso.Estado == Estados.Activo;
        rbInactivo.IsChecked = egreso.Estado == Estados.Inactivo;
        pnlEstado.IsEnabled = true;

        // El combo solo tiene subproyectos activos; por eso se pide el balance directo.
        MostrarBalance(egreso.CodigoProyecto);

        lblMensaje.Text = "";
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        Egreso egreso = new Egreso();
        egreso.CodigoEgreso = _codigoSeleccionado;
        egreso.CodigoSubproyecto = LeerCodigo(cmbSubproyecto);
        egreso.CodigoProveedor = LeerCodigo(cmbProveedor);
        egreso.CodigoCategoria = LeerCodigo(cmbCategoria);
        egreso.Descripcion = txtDescripcion.Text;

        // Si no hay fecha, se deja la fecha vacía y Negocio avisa que falta.
        if (dtpFecha.SelectedDate != null)
        {
            egreso.Fecha = dtpFecha.SelectedDate.Value;
        }

        // Si no hay forma de pago elegida, queda vacía y Negocio avisa que falta.
        if (cmbFormaPago.SelectedItem != null)
        {
            string? formaPago = cmbFormaPago.SelectedItem.ToString();
            if (formaPago != null)
            {
                egreso.FormaPago = formaPago;
            }
        }

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _egresoNegocio.Insertar(egreso, txtMonto.Text);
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
                    // Un egreso anulado se reactiva primero y después se modifica.
                    _egresoNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                    _egresoNegocio.Modificar(egreso, txtMonto.Text);
                }
                else
                {
                    _egresoNegocio.Modificar(egreso, txtMonto.Text);

                    if (estadoNuevo != _estadoOriginal)
                    {
                        _egresoNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                    }
                }
            }

            LimpiarFormulario();
            CargarLista();

            // El formulario se limpia, pero el balance se refresca con el último proyecto.
            MostrarBalance(_codigoProyectoBalance);

            MostrarMensaje("Egreso guardado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }
}