using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Pantalla de monitoreo de presupuesto y alertas (CU-25).
/// </summary>
public partial class frmMonitoreo : UserControl
{
    private readonly MonitoreoNegocio _monitoreoNegocio = new MonitoreoNegocio();
    private List<MonitoreoPresupuesto> _subproyectos = new List<MonitoreoPresupuesto>();

    /// <summary>
    /// Inicializa una nueva instancia de «frmMonitoreo».
    /// </summary>
    public frmMonitoreo()
    {
        InitializeComponent();
        Loaded += CargarPantalla;
    }

    // Se ejecuta cuando la pantalla termina de cargar.
    private void CargarPantalla(object sender, RoutedEventArgs e)
    {
        CargarDatos();
    }

    // Lee los datos, llena las dos tablas y calcula el resumen y las alertas.
    private void CargarDatos()
    {
        lblMensaje.Text = "";

        try
        {
            List<MonitoreoPresupuesto> proyectos = _monitoreoNegocio.ListarProyectos();
            _subproyectos = _monitoreoNegocio.ListarSubproyectos();

            dgvProyectos.ItemsSource = proyectos;
            MostrarSubproyectos(0, "");
            MostrarResumen(proyectos);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Muestra los subproyectos de un proyecto (código 0 = todos).
    private void MostrarSubproyectos(int codigoProyecto, string nombreProyecto)
    {
        List<MonitoreoPresupuesto> filtrados = new List<MonitoreoPresupuesto>();

        foreach (MonitoreoPresupuesto fila in _subproyectos)
        {
            if (codigoProyecto == 0 || fila.CodigoProyecto == codigoProyecto)
            {
                filtrados.Add(fila);
            }
        }

        dgvSubproyectos.ItemsSource = filtrados;

        if (codigoProyecto == 0)
        {
            lblSubproyectos.Text = "Subproyectos de todos los proyectos";
        }
        else
        {
            lblSubproyectos.Text = "Subproyectos de: " + nombreProyecto;
        }
    }

    // Totales generales y conteo de alertas (Atención, Agotado y Excedido).
    private void MostrarResumen(List<MonitoreoPresupuesto> proyectos)
    {
        decimal aprobado = 0;
        decimal asignado = 0;
        decimal ejecutado = 0;

        foreach (MonitoreoPresupuesto fila in proyectos)
        {
            aprobado = aprobado + fila.Aprobado;
            asignado = asignado + fila.Asignado;
            ejecutado = ejecutado + fila.Ejecutado;
        }

        decimal disponible = asignado - ejecutado;

        lblResumen.Text = "Aprobado: " + Formato.Monto(aprobado)
            + "   |   Asignado: " + Formato.Monto(asignado)
            + "   |   Ejecutado: " + Formato.Monto(ejecutado)
            + "   |   Disponible: " + Formato.Monto(disponible);

        int conAlerta = 0;
        foreach (MonitoreoPresupuesto fila in _subproyectos)
        {
            if (fila.Alerta == NivelesAlerta.Atencion
                || fila.Alerta == NivelesAlerta.Agotado
                || fila.Alerta == NivelesAlerta.Excedido)
            {
                conAlerta = conAlerta + 1;
            }
        }

        if (conAlerta > 0)
        {
            Estilos.MostrarMensaje(lblAlertas,
                "Alertas: " + conAlerta.ToString() + " subproyecto(s) con presupuesto en atención, agotado o excedido.",
                true);
        }
        else
        {
            Estilos.MostrarMensaje(lblAlertas, "Sin alertas: ningún subproyecto está cerca de agotar su presupuesto.", false);
        }
    }

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        Estilos.MostrarMensaje(lblMensaje, mensaje, esError);
    }

    private void btnActualizar_Click(object sender, RoutedEventArgs e)
    {
        CargarDatos();
    }

    // Al elegir un proyecto, abajo se ven solo sus subproyectos.
    private void dgvProyectos_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!(dgvProyectos.SelectedItem is MonitoreoPresupuesto))
        {
            return;
        }

        MonitoreoPresupuesto proyecto = (MonitoreoPresupuesto)dgvProyectos.SelectedItem;
        MostrarSubproyectos(proyecto.CodigoProyecto, proyecto.NombreProyecto);
    }

    private void btnVerTodos_Click(object sender, RoutedEventArgs e)
    {
        dgvProyectos.UnselectAll();
        MostrarSubproyectos(0, "");
    }
}