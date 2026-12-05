using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Pantalla de configuración del sistema y generación de respaldos.
/// </summary>
public partial class frmConfiguracion : UserControl
{
    private readonly ConfiguracionNegocio _configuracionNegocio = new ConfiguracionNegocio();
    private readonly RespaldoNegocio _respaldoNegocio = new RespaldoNegocio();

    /// <summary>
    /// Inicializa una nueva instancia de «frmConfiguracion».
    /// </summary>
    public frmConfiguracion()
    {
        InitializeComponent();

        // Las opciones salen de OpcionesConfiguracion; nadie las escribe a mano.
        cmbMoneda.Items.Add(OpcionesConfiguracion.MonedaLempira);
        cmbMoneda.Items.Add(OpcionesConfiguracion.MonedaDolar);

        cmbFormatoFecha.Items.Add(OpcionesConfiguracion.FechaDiaMesAnio);
        cmbFormatoFecha.Items.Add(OpcionesConfiguracion.FechaMesDiaAnio);
        cmbFormatoFecha.Items.Add(OpcionesConfiguracion.FechaAnioMesDia);

        cmbFormatoNumero.Items.Add(OpcionesConfiguracion.NumeroComaPunto);
        cmbFormatoNumero.Items.Add(OpcionesConfiguracion.NumeroPuntoComa);

        cmbZonaHoraria.ItemsSource = TimeZoneInfo.GetSystemTimeZones();

        Loaded += CargarPantalla;
    }

    // Se ejecuta cuando la pantalla termina de cargar.
    private void CargarPantalla(object sender, RoutedEventArgs e)
    {
        CargarConfiguracion();
    }

    // Lee la configuración guardada y la muestra en el formulario.
    private void CargarConfiguracion()
    {
        try
        {
            Configuracion configuracion = _configuracionNegocio.Obtener();

            cmbMoneda.SelectedItem = configuracion.Moneda;
            cmbZonaHoraria.SelectedValue = configuracion.ZonaHoraria;
            cmbFormatoFecha.SelectedItem = configuracion.FormatoFecha;
            cmbFormatoNumero.SelectedItem = configuracion.FormatoNumero;
            chkVerificacion.IsChecked = configuracion.VerificacionDosPasos;
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Muestra el mensaje en rojo si es error y en verde si salió bien.
    private void MostrarMensaje(string mensaje, bool esError)
    {
        Estilos.MostrarMensaje(lblMensaje, mensaje, esError);
    }

    private void btnRestablecer_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";
        CargarConfiguracion();
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = "";

        Configuracion configuracion = new Configuracion();
        configuracion.VerificacionDosPasos = chkVerificacion.IsChecked == true;

        // Lo que no se elija queda vacío y Negocio avisa que falta.
        if (cmbMoneda.SelectedItem != null)
        {
            string? moneda = cmbMoneda.SelectedItem.ToString();
            if (moneda != null)
            {
                configuracion.Moneda = moneda;
            }
        }

        if (cmbZonaHoraria.SelectedValue != null)
        {
            string? zona = cmbZonaHoraria.SelectedValue.ToString();
            if (zona != null)
            {
                configuracion.ZonaHoraria = zona;
            }
        }

        if (cmbFormatoFecha.SelectedItem != null)
        {
            string? formatoFecha = cmbFormatoFecha.SelectedItem.ToString();
            if (formatoFecha != null)
            {
                configuracion.FormatoFecha = formatoFecha;
            }
        }

        if (cmbFormatoNumero.SelectedItem != null)
        {
            string? formatoNumero = cmbFormatoNumero.SelectedItem.ToString();
            if (formatoNumero != null)
            {
                configuracion.FormatoNumero = formatoNumero;
            }
        }

        try
        {
            _configuracionNegocio.Actualizar(configuracion);
            MostrarMensaje("Configuración guardada correctamente.", false);
        }
        catch (NegocioException ex)
        {
            MostrarMensaje(ex.Message, true);
        }
    }

    // Genera el respaldo de la base de datos y muestra dónde quedó guardado.
    private void btnRespaldo_Click(object sender, RoutedEventArgs e)
    {
        lblMensajeRespaldo.Text = "";
        btnRespaldo.IsEnabled = false;
        Mouse.OverrideCursor = Cursors.Wait;

        try
        {
            string archivo = _respaldoNegocio.Generar();
            Estilos.MostrarMensaje(lblMensajeRespaldo, "Respaldo generado correctamente en: " + archivo, false);
        }
        catch (NegocioException ex)
        {
            Estilos.MostrarMensaje(lblMensajeRespaldo, ex.Message, true);
        }
        finally
        {
            Mouse.OverrideCursor = null;
            btnRespaldo.IsEnabled = true;
        }
    }
}