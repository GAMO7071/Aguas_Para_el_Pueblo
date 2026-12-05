using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Pantalla de gestión de proyectos (CU-16, CU-17, CU-22 y CU-23).
/// </summary>
public partial class frmProyectos : UserControl
{
    private readonly ProyectoNegocio _proyectoNegocio = new ProyectoNegocio();
    private readonly UsuarioNegocio _usuarioNegocio = new UsuarioNegocio();
    private readonly CategoriaNegocio _categoriaNegocio = new CategoriaNegocio();
    private int _codigoSeleccionado = 0;          // 0 = proyecto nuevo
    private string _estadoOriginal = Estados.Activo;

    /// <summary>
    /// Inicializa una nueva instancia de «frmProyectos».
    /// </summary>
    public frmProyectos()
    {
        InitializeComponent();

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
        CargarCombos();
        CargarLista();
    }

    // Llena los combos del formulario: responsables activos y categorías de tipo Proyecto activas.
    private void CargarCombos()
    {
        try
        {
            cmbResponsable.ItemsSource = _usuarioNegocio.Listar(null, null, Estados.Activo);
            cmbCategoria.ItemsSource = _categoriaNegocio.Listar(null, TiposCategoria.Proyecto, Estados.Activo);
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

            dgvProyectos.ItemsSource = _proyectoNegocio.Listar(texto, estado);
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
        cmbResponsable.SelectedIndex = -1;
        cmbCategoria.SelectedIndex = -1;

        rbActivo.IsChecked = true;
        pnlEstado.IsEnabled = false;         // un proyecto nuevo siempre nace Activo
        btnSubproyectos.IsEnabled = false;   // se activa al seleccionar un proyecto
        dgvProyectos.UnselectAll();
    }

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        Estilos.MostrarMensaje(lblMensaje, mensaje, esError);
    }

    // Selecciona en el combo al responsable con ese código (si no está en la lista, queda vacío).
    private void SeleccionarResponsable(int codigoUsuario)
    {
        cmbResponsable.SelectedIndex = -1;
        for (int i = 0; i < cmbResponsable.Items.Count; i++)
        {
            Usuario usuario = (Usuario)cmbResponsable.Items[i];
            if (usuario.CodigoUsuario == codigoUsuario)
            {
                cmbResponsable.SelectedIndex = i;
            }
        }
    }

    // Selecciona en el combo la categoría con ese código (si no está en la lista, queda vacío).
    private void SeleccionarCategoria(int codigoCategoria)
    {
        cmbCategoria.SelectedIndex = -1;
        for (int i = 0; i < cmbCategoria.Items.Count; i++)
        {
            Categoria categoria = (Categoria)cmbCategoria.Items[i];
            if (categoria.CodigoCategoria == codigoCategoria)
            {
                cmbCategoria.SelectedIndex = i;
            }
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

    private void dgvProyectos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvProyectos.SelectedItem is Proyecto))
        {
            return;
        }

        Proyecto proyecto = (Proyecto)dgvProyectos.SelectedItem;

        _codigoSeleccionado = proyecto.CodigoProyecto;
        _estadoOriginal = proyecto.Estado;

        txtNombre.Text = proyecto.Nombre;
        dtpFecha.SelectedDate = proyecto.Fecha;

        if (proyecto.Descripcion != null)
        {
            txtDescripcion.Text = proyecto.Descripcion;
        }
        else
        {
            txtDescripcion.Text = "";
        }

        SeleccionarResponsable(proyecto.CodigoUsuario);
        SeleccionarCategoria(proyecto.CodigoCategoria);

        rbActivo.IsChecked = proyecto.Estado == Estados.Activo;
        rbInactivo.IsChecked = proyecto.Estado == Estados.Inactivo;
        rbFinalizado.IsChecked = proyecto.Estado == Estados.Finalizado;
        pnlEstado.IsEnabled = true;
        btnSubproyectos.IsEnabled = true;

        lblMensaje.Text = "";
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        Proyecto proyecto = new Proyecto();
        proyecto.CodigoProyecto = _codigoSeleccionado;
        proyecto.Nombre = txtNombre.Text;
        proyecto.Descripcion = txtDescripcion.Text;

        // Si no hay fecha, se deja la fecha vacía y Negocio avisa que falta.
        if (dtpFecha.SelectedDate != null)
        {
            proyecto.Fecha = dtpFecha.SelectedDate.Value;
        }

        if (cmbResponsable.SelectedItem is Usuario)
        {
            Usuario responsable = (Usuario)cmbResponsable.SelectedItem;
            proyecto.CodigoUsuario = responsable.CodigoUsuario;
        }

        if (cmbCategoria.SelectedItem is Categoria)
        {
            Categoria categoria = (Categoria)cmbCategoria.SelectedItem;
            proyecto.CodigoCategoria = categoria.CodigoCategoria;
        }

        try
        {
            if (_codigoSeleccionado == 0)
            {
                _proyectoNegocio.Insertar(proyecto);
            }
            else
            {
                _proyectoNegocio.Modificar(proyecto);

                string estadoNuevo = LeerEstado();
                if (estadoNuevo != _estadoOriginal)
                {
                    _proyectoNegocio.CambiarEstado(_codigoSeleccionado, estadoNuevo);
                }
            }

            LimpiarFormulario();
            CargarLista();
            MostrarMensaje("Proyecto guardado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Muestra los subproyectos del proyecto seleccionado en lugar de la lista de proyectos.
    private void btnSubproyectos_Click(object sender, RoutedEventArgs e)
    {
        if (!(dgvProyectos.SelectedItem is Proyecto))
        {
            return;
        }

        Proyecto proyecto = (Proyecto)dgvProyectos.SelectedItem;

        frmSubproyectos pantalla = new frmSubproyectos(proyecto);
        pantalla.Volver += VolverDeSubproyectos;

        pnlDetalle.Content = pantalla;
        pnlPrincipal.Visibility = Visibility.Collapsed;
        pnlDetalle.Visibility = Visibility.Visible;
    }

    // Se ejecuta cuando se pulsa "Volver" en la pantalla de subproyectos.
    private void VolverDeSubproyectos(object sender, RoutedEventArgs e)
    {
        pnlDetalle.Content = null;
        pnlDetalle.Visibility = Visibility.Collapsed;
        pnlPrincipal.Visibility = Visibility.Visible;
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