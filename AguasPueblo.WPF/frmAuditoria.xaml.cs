using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Pantalla de consulta de auditoría (CU-29).
/// </summary>
public partial class frmAuditoria : UserControl
{
    private readonly AuditoriaConsultaNegocio _auditoriaNegocio = new AuditoriaConsultaNegocio();
    private readonly UsuarioNegocio _usuarioNegocio = new UsuarioNegocio();
    private readonly ProyectoNegocio _proyectoNegocio = new ProyectoNegocio();

    /// <summary>
    /// Inicializa una nueva instancia de «frmAuditoria».
    /// </summary>
    public frmAuditoria()
    {
        InitializeComponent();
        Loaded += CargarPantalla;
    }

    // Se ejecuta cuando la pantalla termina de cargar.
    private void CargarPantalla(object sender, RoutedEventArgs e)
    {
        CargarCombos();
        CargarLista();
    }

    // Llena los combos de usuario, proyecto y módulo.
    private void CargarCombos()
    {
        try
        {
            cmbUsuario.ItemsSource = _usuarioNegocio.Listar(null, null, null);
            cmbProyecto.ItemsSource = _proyectoNegocio.Listar(null, null);

            // Los módulos salen de lo que ya hay registrado en la auditoría.
            List<RegistroAuditoria> todos = _auditoriaNegocio.Listar(null, null, 0, 0, null, null);
            List<string> modulos = new List<string>();
            foreach (RegistroAuditoria registro in todos)
            {
                if (!modulos.Contains(registro.Modulo))
                {
                    modulos.Add(registro.Modulo);
                }
            }
            modulos.Sort();
            cmbModulo.ItemsSource = modulos;
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Consulta con los filtros que haya elegido el usuario.
    private void CargarLista()
    {
        try
        {
            string? modulo = null;
            if (cmbModulo.SelectedItem != null)
            {
                modulo = cmbModulo.SelectedItem.ToString();
            }

            List<RegistroAuditoria> lista = _auditoriaNegocio.Listar(
                dtpDesde.SelectedDate,
                dtpHasta.SelectedDate,
                LeerCodigo(cmbUsuario),
                LeerCodigo(cmbProyecto),
                modulo,
                txtBuscar.Text);

            dgvAuditoria.ItemsSource = lista;
            lblTotal.Text = "Registros encontrados: " + lista.Count.ToString();
        }
        catch (NegocioException ex)
        {
            dgvAuditoria.ItemsSource = null;
            lblTotal.Text = "";
            MostrarMensaje(ex.Message, true);
        }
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

    private void btnBuscar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        CargarLista();
    }

    // Deja todos los filtros vacíos y vuelve a consultar todo.
    private void btnLimpiar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        dtpDesde.SelectedDate = null;
        dtpHasta.SelectedDate = null;
        cmbUsuario.SelectedIndex = -1;
        cmbProyecto.SelectedIndex = -1;
        cmbModulo.SelectedIndex = -1;
        txtBuscar.Text = "";
        CargarLista();
    }
}