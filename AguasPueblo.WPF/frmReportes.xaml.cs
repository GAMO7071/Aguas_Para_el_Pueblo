using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Pantalla de generación, visualización e historial de reportes (CU-26 a CU-28).
/// </summary>
public partial class frmReportes : UserControl
{
    private readonly ReporteNegocio _reporteNegocio = new ReporteNegocio();
    private readonly ProyectoNegocio _proyectoNegocio = new ProyectoNegocio();

    // El reporte que se está viendo en la pestaña "Reporte" (generado o abierto del historial).
    private ReporteFinanciero? _reporteActual = null;

    /// <summary>
    /// Inicializa una nueva instancia de «frmReportes».
    /// </summary>
    public frmReportes()
    {
        InitializeComponent();
        Loaded += CargarPantalla;
    }

    // Se ejecuta cuando la pantalla termina de cargar.
    private void CargarPantalla(object sender, RoutedEventArgs e)
    {
        // Se lee la configuración al abrir, para que el historial use el formato de fecha vigente.
        Formato.Recargar();

        cmbTipo.ItemsSource = TiposReporte.Todos();
        cmbTipo.SelectedIndex = 0;

        CargarProyectos();
        PonerPeriodoPorDefecto();
        CargarHistorial();
    }

    // Llena los dos combos de proyecto; el primer elemento es "Todos los proyectos".
    private void CargarProyectos()
    {
        try
        {
            List<Proyecto> proyectos = _proyectoNegocio.Listar(null, null);

            cmbProyecto.ItemsSource = ConTodos(proyectos);
            cmbProyecto.SelectedIndex = 0;

            cmbProyectoHistorial.ItemsSource = ConTodos(proyectos);
            cmbProyectoHistorial.SelectedIndex = 0;
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Devuelve una lista nueva con "Todos los proyectos" al inicio.
    private static List<Proyecto> ConTodos(List<Proyecto> proyectos)
    {
        List<Proyecto> lista = new List<Proyecto>();

        Proyecto todos = new Proyecto();
        todos.CodigoProyecto = 0;
        todos.Nombre = "Todos los proyectos";
        lista.Add(todos);

        foreach (Proyecto proyecto in proyectos)
        {
            lista.Add(proyecto);
        }

        return lista;
    }

    // Por defecto el período es del primer día del mes de hoy a hoy.
    private void PonerPeriodoPorDefecto()
    {
        DateTime hoy = DateTime.Today;
        dpDesde.SelectedDate = new DateTime(hoy.Year, hoy.Month, 1);
        dpHasta.SelectedDate = hoy;
    }

    // Lee el código del proyecto elegido en un combo (0 = todos).
    private static int LeerProyecto(ComboBox combo)
    {
        int codigo = 0;
        if (combo.SelectedValue != null)
        {
            codigo = Convert.ToInt32(combo.SelectedValue);
        }
        return codigo;
    }

    // Lee el tipo de reporte elegido (por defecto, Financiero).
    private string LeerTipo()
    {
        string tipo = TiposReporte.Financiero;

        if (cmbTipo.SelectedItem != null)
        {
            string? texto = cmbTipo.SelectedItem.ToString();
            if (texto != null)
            {
                tipo = texto;
            }
        }

        return tipo;
    }

    // Llena la tabla del historial con los filtros actuales.
    private bool CargarHistorial()
    {
        try
        {
            int codigoProyecto = LeerProyecto(cmbProyectoHistorial);
            List<Reporte> historial = _reporteNegocio.ListarHistorial(
                codigoProyecto, dpHistorialDesde.SelectedDate, dpHistorialHasta.SelectedDate);
            dgvHistorial.ItemsSource = historial;
            return true;
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
            return false;
        }
    }

    // Muestra u oculta cada tabla según el tipo de reporte.
    // Ingresos: solo la tabla de ingresos. Egresos: solo la de egresos. Financiero: las dos.
    private void MostrarSecciones(string tipo)
    {
        bool verIngresos = tipo != TiposReporte.Egresos;
        bool verEgresos = tipo != TiposReporte.Ingresos;

        if (verIngresos)
        {
            pnlIngresos.Visibility = Visibility.Visible;
            rowIngresos.Height = new GridLength(1, GridUnitType.Star);
        }
        else
        {
            pnlIngresos.Visibility = Visibility.Collapsed;
            rowIngresos.Height = new GridLength(0);
        }

        if (verEgresos)
        {
            pnlEgresos.Visibility = Visibility.Visible;
            rowEgresos.Height = new GridLength(1, GridUnitType.Star);
        }
        else
        {
            pnlEgresos.Visibility = Visibility.Collapsed;
            rowEgresos.Height = new GridLength(0);
        }
    }

    // Muestra un reporte en la pestaña "Reporte" (solo lectura).
    // Muestra solo los totales y las tablas que corresponden al tipo de reporte.
    private void MostrarReporte(ReporteFinanciero reporte)
    {
        _reporteActual = reporte;

        string numero = "";
        if (reporte.CodigoReporte > 0)
        {
            numero = " N° " + reporte.CodigoReporte.ToString();
        }

        lblEncabezado.Text = reporte.TextoTitulo + numero
            + "   |   Período: " + Formato.Fecha(reporte.FechaDesde)
            + " al " + Formato.Fecha(reporte.FechaHasta)
            + "   |   Proyecto: " + reporte.NombreProyecto
            + "   |   Generado por: " + reporte.NombreUsuario
            + " el " + Formato.FechaHora(reporte.FechaGeneracion);

        if (reporte.Tipo == TiposReporte.Ingresos)
        {
            lblTotales.Text = "Total ingresos: " + Formato.Monto(reporte.TotalIngresos);
            lblBalance.Text = "";
        }
        else if (reporte.Tipo == TiposReporte.Egresos)
        {
            lblTotales.Text = "Total egresos: " + Formato.Monto(reporte.TotalEgresos);
            lblBalance.Text = "";
        }
        else
        {
            lblTotales.Text = "Total ingresos: " + Formato.Monto(reporte.TotalIngresos)
                + "   |   Total egresos: " + Formato.Monto(reporte.TotalEgresos);

            bool esNegativo = reporte.Balance < 0;
            Estilos.MostrarMensaje(lblBalance,
                "Balance (ingresos − egresos): " + Formato.Monto(reporte.Balance),
                esNegativo);
        }

        dgvIngresos.ItemsSource = reporte.Ingresos;
        dgvEgresos.ItemsSource = reporte.Egresos;

        MostrarSecciones(reporte.Tipo);

        tabReportes.SelectedIndex = 0;
    }

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        Estilos.MostrarMensaje(lblMensaje, mensaje, esError);
    }

    private void btnGenerar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        try
        {
            string tipo = LeerTipo();
            int codigoProyecto = LeerProyecto(cmbProyecto);
            ReporteFinanciero reporte = _reporteNegocio.Generar(
                tipo, dpDesde.SelectedDate, dpHasta.SelectedDate, codigoProyecto);

            MostrarReporte(reporte);
            CargarHistorial();
            MostrarMensaje("Reporte generado correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    private void btnLimpiar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        cmbTipo.SelectedIndex = 0;
        cmbProyecto.SelectedIndex = 0;
        PonerPeriodoPorDefecto();
    }

    // Imprime el reporte que está en pantalla (generado o abierto del historial).
    private void btnImprimir_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        if (_reporteActual == null)
        {
            MostrarMensaje("Genere un reporte o abra uno del historial para imprimirlo.", true);
            return;
        }

        try
        {
            bool impreso = ImpresionReporte.Imprimir(_reporteActual);
            if (impreso)
            {
                MostrarMensaje("Reporte enviado a la impresora.", false);
            }
        }
        catch (Exception)
        {
            MostrarMensaje("No se pudo imprimir el reporte.", true);
        }
    }

    private void btnBuscarHistorial_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        CargarHistorial();
    }

    private void btnLimpiarHistorial_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        cmbProyectoHistorial.SelectedIndex = 0;
        dpHistorialDesde.SelectedDate = null;
        dpHistorialHasta.SelectedDate = null;
        CargarHistorial();
    }

    // Abre en la pestaña "Reporte" el reporte elegido del historial.
    private void btnVerReporte_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        if (!(dgvHistorial.SelectedItem is Reporte))
        {
            MostrarMensaje("Seleccione un reporte del historial.", true);
            return;
        }

        Reporte elegido = (Reporte)dgvHistorial.SelectedItem;

        try
        {
            ReporteFinanciero reporte = _reporteNegocio.Visualizar(elegido.CodigoReporte);
            MostrarReporte(reporte);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }
}