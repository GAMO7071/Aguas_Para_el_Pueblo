using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class ctlDashboard : UserControl
{
    public ctlDashboard()
    {
        InitializeComponent();

        string nombre = string.Empty;

        if (Sesion.UsuarioActual != null)
        {
            nombre = Sesion.UsuarioActual.Nombre;
        }

        lblSaludo.Text = "Bienvenido, " + nombre;
        lblFecha.Text = DateTime.Now.ToString("dd/MM/yyyy");

        Cargar();
    }

    private void Cargar()
    {
        try
        {
            DashboardNegocio negocio = new DashboardNegocio();
            ResumenDashboard resumen = negocio.ObtenerResumen();

            if (resumen.IncluyeFinanzas)
            {
                pnlFinanzas.Visibility = Visibility.Visible;

                lblIngresos.Text = resumen.TotalIngresos.ToString("N2");
                lblEgresos.Text = resumen.TotalEgresos.ToString("N2");
                lblBalance.Text = resumen.Balance.ToString("N2");
                lblProyectos.Text = resumen.ProyectosActivos.ToString();
                lblSubproyectos.Text = resumen.SubproyectosActivos.ToString();
                lblProveedores.Text = resumen.ProveedoresActivos.ToString();

                if (resumen.Balance < 0)
                {
                    lblBalance.Foreground = (Brush)FindResource("ColorError");
                }
            }
            else
            {
                pnlFinanzas.Visibility = Visibility.Collapsed;
            }

            if (resumen.IncluyeAlertas)
            {
                pnlPresupuesto.Visibility = Visibility.Visible;
                pnlAlertas.Visibility = Visibility.Visible;

                lblAprobado.Text = resumen.TotalAprobado.ToString("N2");
                lblAsignado.Text = resumen.TotalAsignado.ToString("N2");
                lblEjecutado.Text = resumen.TotalEjecutado.ToString("N2");
                lblPorcentaje.Text = resumen.PorcentajeEjecutado.ToString("N1") + " % de lo asignado";

                dgAlertas.ItemsSource = resumen.Alertas;

                if (resumen.Alertas.Count == 0)
                {
                    lblSinAlertas.Visibility = Visibility.Visible;
                    dgAlertas.Visibility = Visibility.Collapsed;
                }
                else
                {
                    lblSinAlertas.Visibility = Visibility.Collapsed;
                    dgAlertas.Visibility = Visibility.Visible;
                }
            }
            else
            {
                pnlPresupuesto.Visibility = Visibility.Collapsed;
                pnlAlertas.Visibility = Visibility.Collapsed;
            }

            if (resumen.IncluyeUsuarios)
            {
                pnlUsuarios.Visibility = Visibility.Visible;
                lblUsuarios.Text = resumen.UsuariosActivos.ToString();
            }
            else
            {
                pnlUsuarios.Visibility = Visibility.Collapsed;
            }

            if (resumen.IncluyeMovimientos)
            {
                pnlMovimientos.Visibility = Visibility.Visible;

                dgMovimientos.ItemsSource = resumen.UltimosMovimientos;

                if (resumen.UltimosMovimientos.Count == 0)
                {
                    lblSinMovimientos.Visibility = Visibility.Visible;
                    dgMovimientos.Visibility = Visibility.Collapsed;
                }
                else
                {
                    lblSinMovimientos.Visibility = Visibility.Collapsed;
                    dgMovimientos.Visibility = Visibility.Visible;
                }
            }
            else
            {
                pnlMovimientos.Visibility = Visibility.Collapsed;
            }
        }
        catch (NegocioException ex)
        {
            pnlFinanzas.Visibility = Visibility.Collapsed;
            pnlPresupuesto.Visibility = Visibility.Collapsed;
            pnlAlertas.Visibility = Visibility.Collapsed;
            pnlUsuarios.Visibility = Visibility.Collapsed;
            pnlMovimientos.Visibility = Visibility.Collapsed;
            Estilos.MostrarMensaje(lblMensaje, ex.Message, true);
        }
    }
}