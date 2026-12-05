using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Pantalla de gestión de presupuestos (CU-24).
/// </summary>
public partial class frmPresupuestos : UserControl
{
    private readonly PresupuestoNegocio _presupuestoNegocio = new PresupuestoNegocio();
    private readonly ProyectoNegocio _proyectoNegocio = new ProyectoNegocio();
    private int _codigoSeleccionado = 0;          // 0 = presupuesto nuevo
    private string _estadoOriginal = Estados.Activo;

    /// <summary>
    /// Inicializa una nueva instancia de «frmPresupuestos».
    /// </summary>
    public frmPresupuestos()
    {
        InitializeComponent();

        // Los estados salen de su clase; nadie los escribe a mano.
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
        CargarProyectosDisponibles();
        CargarLista();
    }

    // Llena el combo con los proyectos activos que todavía NO tienen presupuesto
    // (cada proyecto tiene un solo presupuesto).
    private void CargarProyectosDisponibles()
    {
        try
        {
            List<Proyecto> activos = _proyectoNegocio.Listar(null, Estados.Activo);
            List<Presupuesto> presupuestos = _presupuestoNegocio.Listar(null, null);
            List<Proyecto> disponibles = new List<Proyecto>();

            foreach (Proyecto proyecto in activos)
            {
                bool tienePresupuesto = false;
                foreach (Presupuesto presupuesto in presupuestos)
                {
                    if (presupuesto.CodigoProyecto == proyecto.CodigoProyecto)
                    {
                        tienePresupuesto = true;
                    }
                }

                if (!tienePresupuesto)
                {
                    disponibles.Add(proyecto);
                }
            }

            cmbProyecto.ItemsSource = disponibles;
            cmbProyecto.SelectedIndex = -1;
            cmbProyecto.IsEnabled = true;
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

        cmbProyecto.SelectedIndex = -1;
        cmbProyecto.IsEnabled = true;
        dtpFecha.SelectedDate = DateTime.Today;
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
        CargarProyectosDisponibles();
        cmbProyecto.Focus();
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

        // El proyecto de un presupuesto no cambia: el combo muestra solo ese proyecto y se bloquea.
        Proyecto delPresupuesto = new Proyecto();
        delPresupuesto.CodigoProyecto = presupuesto.CodigoProyecto;
        delPresupuesto.Nombre = presupuesto.NombreProyecto;
        List<Proyecto> unico = new List<Proyecto>();
        unico.Add(delPresupuesto);
        cmbProyecto.ItemsSource = unico;
        cmbProyecto.SelectedIndex = 0;
        cmbProyecto.IsEnabled = false;

        dtpFecha.SelectedDate = presupuesto.Fecha;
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

        // Si no hay proyecto elegido, queda en 0 y Negocio avisa que falta.
        if (cmbProyecto.SelectedItem is Proyecto)
        {
            Proyecto proyecto = (Proyecto)cmbProyecto.SelectedItem;
            presupuesto.CodigoProyecto = proyecto.CodigoProyecto;
        }

        // Si no hay fecha, se deja la fecha vacía y Negocio avisa que falta.
        if (dtpFecha.SelectedDate != null)
        {
            presupuesto.Fecha = dtpFecha.SelectedDate.Value;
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
            CargarProyectosDisponibles();
            CargarLista();
            MostrarMensaje("Presupuesto guardado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }
}