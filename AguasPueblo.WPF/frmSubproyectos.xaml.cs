using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmSubproyectos : UserControl
{
    private readonly SubproyectoNegocio _subproyectoNegocio = new SubproyectoNegocio();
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
        dgvSubproyectos.UnselectAll();
    }

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        Estilos.MostrarMensaje(lblMensaje, mensaje, esError);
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
            MostrarMensaje("Subproyecto guardado correctamente.", false);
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