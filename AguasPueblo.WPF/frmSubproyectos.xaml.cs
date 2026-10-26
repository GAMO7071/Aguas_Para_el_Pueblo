using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmSubproyectos : UserControl
{
    private readonly SubproyectoNegocio _subproyectoNegocio = new SubproyectoNegocio();
    private readonly PresupuestoNegocio _presupuestoNegocio = new PresupuestoNegocio();
    private readonly ProveedorNegocio _proveedorNegocio = new ProveedorNegocio();
    private readonly SubproyectoProveedorNegocio _subproyectoProveedorNegocio = new SubproyectoProveedorNegocio();
    private readonly int _codigoProyecto;         // proyecto al que pertenecen estos subproyectos
    private int _codigoSeleccionado = 0;          // 0 = subproyecto nuevo
    private string _estadoOriginal = Estados.Activo;

    // Se avisa a frmProyectos cuando el usuario pulsa "Volver a proyectos".
    public event RoutedEventHandler? Volver;

    public frmSubproyectos(Proyecto proyecto)
    {
        InitializeComponent();

        _codigoProyecto = proyecto.CodigoProyecto;
        lblTitulo.Text = "Subproyectos de " + proyecto.Nombre;

        // Los estados salen de Estados; nadie los escribe a mano.
        rbActivo.Content = Estados.Activo;
        rbInactivo.Content = Estados.Inactivo;
        rbFinalizado.Content = Estados.Finalizado;

        cmbFiltroEstado.Items.Add("Todos");
        cmbFiltroEstado.Items.Add(Estados.Activo);
        cmbFiltroEstado.Items.Add(Estados.Inactivo);
        cmbFiltroEstado.Items.Add(Estados.Finalizado);
        cmbFiltroEstado.SelectedIndex = 0;

        LimpiarFormulario();
        Loaded += CargarPantalla;
    }

    // Se ejecuta cuando la pantalla termina de cargar.
    private void CargarPantalla(object sender, RoutedEventArgs e)
    {
        CargarPresupuestos();
        CargarProveedores();
        CargarLista();
    }

    // Llena el combo con los presupuestos activos (muestra cuánto queda disponible en cada uno).
    private void CargarPresupuestos()
    {
        try
        {
            cmbPresupuesto.ItemsSource = _presupuestoNegocio.Listar(null, Estados.Activo);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Llena el combo con los proveedores activos.
    private void CargarProveedores()
    {
        try
        {
            cmbProveedor.ItemsSource = _proveedorNegocio.Listar(null, Estados.Activo);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Muestra los proveedores ya asignados al subproyecto seleccionado.
    private void CargarProveedoresDelSubproyecto()
    {
        try
        {
            dgvProveedores.ItemsSource = _subproyectoProveedorNegocio.Listar(_codigoSeleccionado);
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

            dgvSubproyectos.ItemsSource = _subproyectoNegocio.Listar(_codigoProyecto, texto, estado);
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
        dtpFecha.SelectedDate = DateTime.Today;

        rbActivo.IsChecked = true;
        pnlEstado.IsEnabled = false;    // un subproyecto nuevo siempre nace Activo

        cmbPresupuesto.SelectedIndex = -1;
        txtMontoAsignado.Text = "";
        grpPresupuesto.IsEnabled = false;   // se activa al seleccionar un subproyecto

        cmbProveedor.SelectedIndex = -1;
        dgvProveedores.ItemsSource = null;
        grpProveedores.IsEnabled = false;   // se activa al seleccionar un subproyecto

        dgvSubproyectos.UnselectAll();
    }

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        Estilos.MostrarMensaje(lblMensaje, mensaje, esError);
    }

    // Selecciona en el combo el presupuesto con ese código (si no está en la lista, queda vacío).
    private void SeleccionarPresupuesto(int? codigoPresupuesto)
    {
        cmbPresupuesto.SelectedIndex = -1;

        if (codigoPresupuesto == null)
        {
            return;
        }

        for (int i = 0; i < cmbPresupuesto.Items.Count; i++)
        {
            Presupuesto presupuesto = (Presupuesto)cmbPresupuesto.Items[i];
            if (presupuesto.CodigoPresupuesto == codigoPresupuesto.Value)
            {
                cmbPresupuesto.SelectedIndex = i;
            }
        }
    }

    private void btnVolver_Click(object sender, RoutedEventArgs e)
    {
        if (Volver != null)
        {
            Volver(this, e);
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
        txtNombre.Focus();
    }

    private void dgvSubproyectos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvSubproyectos.SelectedItem is Subproyecto))
        {
            return;
        }

        Subproyecto subproyecto = (Subproyecto)dgvSubproyectos.SelectedItem;

        _codigoSeleccionado = subproyecto.CodigoSubproyecto;
        _estadoOriginal = subproyecto.Estado;

        txtNombre.Text = subproyecto.Nombre;
        dtpFecha.SelectedDate = subproyecto.Fecha;

        if (subproyecto.Descripcion != null)
        {
            txtDescripcion.Text = subproyecto.Descripcion;
        }
        else
        {
            txtDescripcion.Text = "";
        }

        rbActivo.IsChecked = subproyecto.Estado == Estados.Activo;
        rbInactivo.IsChecked = subproyecto.Estado == Estados.Inactivo;
        rbFinalizado.IsChecked = subproyecto.Estado == Estados.Finalizado;
        pnlEstado.IsEnabled = true;

        // Presupuesto actual del subproyecto
        SeleccionarPresupuesto(subproyecto.CodigoPresupuesto);
        if (subproyecto.CodigoPresupuesto != null)
        {
            txtMontoAsignado.Text = subproyecto.PresupuestoAsignado.ToString("0.00");
        }
        else
        {
            txtMontoAsignado.Text = "";
        }
        grpPresupuesto.IsEnabled = true;

        // Proveedores asignados al subproyecto
        cmbProveedor.SelectedIndex = -1;
        grpProveedores.IsEnabled = true;
        CargarProveedoresDelSubproyecto();

        lblMensaje.Text = "";
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        Subproyecto subproyecto = new Subproyecto();
        subproyecto.CodigoSubproyecto = _codigoSeleccionado;
        subproyecto.CodigoProyecto = _codigoProyecto;
        subproyecto.Nombre = txtNombre.Text;
        subproyecto.Descripcion = txtDescripcion.Text;

        // Si no hay fecha, se deja la fecha vacía y Negocio avisa que falta.
        if (dtpFecha.SelectedDate != null)
        {
            subproyecto.Fecha = dtpFecha.SelectedDate.Value;
        }

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _subproyectoNegocio.Insertar(subproyecto);
            }
            else
            {
                _subproyectoNegocio.Modificar(subproyecto);

                string estadoNuevo = LeerEstado();
                if (estadoNuevo != _estadoOriginal)
                {
                    _subproyectoNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                }
            }

            LimpiarFormulario();
            CargarLista();
            CargarPresupuestos();   // un cambio de estado puede liberar o tomar dinero de un presupuesto
            MostrarMensaje("Subproyecto guardado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Asigna al subproyecto seleccionado el presupuesto y el monto elegidos.
    private void btnAsignar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        if (_codigoSeleccionado == 0)
        {
            MostrarMensaje("Seleccione un subproyecto de la lista.", true);
            return;
        }

        if (!(cmbPresupuesto.SelectedItem is Presupuesto))
        {
            MostrarMensaje("Seleccione el presupuesto.", true);
            return;
        }

        Presupuesto presupuesto = (Presupuesto)cmbPresupuesto.SelectedItem;

        try
        {
            _subproyectoNegocio.AsignarPresupuesto(_codigoSeleccionado,
                presupuesto.CodigoPresupuesto, txtMontoAsignado.Text);

            LimpiarFormulario();
            CargarLista();
            CargarPresupuestos();
            MostrarMensaje("Presupuesto asignado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Quita el presupuesto del subproyecto seleccionado (el monto vuelve a 0).
    private void btnQuitar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        if (_codigoSeleccionado == 0)
        {
            MostrarMensaje("Seleccione un subproyecto de la lista.", true);
            return;
        }

        try
        {
            _subproyectoNegocio.AsignarPresupuesto(_codigoSeleccionado, null, "");

            LimpiarFormulario();
            CargarLista();
            CargarPresupuestos();
            MostrarMensaje("Presupuesto retirado del subproyecto.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Asigna al subproyecto seleccionado el proveedor elegido en el combo.
    private void btnAgregarProveedor_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        if (_codigoSeleccionado == 0)
        {
            MostrarMensaje("Seleccione un subproyecto de la lista.", true);
            return;
        }

        if (cmbProveedor.SelectedValue == null)
        {
            MostrarMensaje("Seleccione el proveedor.", true);
            return;
        }

        int codigoProveedor = Convert.ToInt32(cmbProveedor.SelectedValue);

        try
        {
            _subproyectoProveedorNegocio.Agregar(_codigoSeleccionado, codigoProveedor);

            cmbProveedor.SelectedIndex = -1;
            CargarProveedoresDelSubproyecto();
            MostrarMensaje("Proveedor asignado al subproyecto.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Quita del subproyecto el proveedor seleccionado en la lista de abajo.
    private void btnQuitarProveedor_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        if (_codigoSeleccionado == 0)
        {
            MostrarMensaje("Seleccione un subproyecto de la lista.", true);
            return;
        }

        if (!(dgvProveedores.SelectedItem is Proveedor))
        {
            MostrarMensaje("Seleccione en la lista el proveedor que desea quitar.", true);
            return;
        }

        Proveedor proveedor = (Proveedor)dgvProveedores.SelectedItem;

        try
        {
            _subproyectoProveedorNegocio.Quitar(_codigoSeleccionado, proveedor.CodigoProveedor);

            CargarProveedoresDelSubproyecto();
            MostrarMensaje("Proveedor retirado del subproyecto.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Estado marcado en los radio buttons.
    private string LeerEstado()
    {
        if (rbInactivo.IsChecked == true)
        {
            return Estados.Inactivo;
        }
        if (rbFinalizado.IsChecked == true)
        {
            return Estados.Finalizado;
        }
        return Estados.Activo;
    }
}