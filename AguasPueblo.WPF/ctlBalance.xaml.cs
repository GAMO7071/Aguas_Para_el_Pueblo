using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class ctlBalance : UserControl
{
    private readonly BalanceNegocio _balanceNegocio = new BalanceNegocio();

    public ctlBalance()
    {
        InitializeComponent();
    }

    // Deja el recuadro sin cifras (cuando no hay proyecto elegido).
    public void Limpiar()
    {
        lblTotalIngresos.Text = "-";
        lblTotalEgresos.Text = "-";
        lblBalance.Text = "-";
        lblBalance.SetResourceReference(TextBlock.ForegroundProperty, "ColorTexto");
    }

    // Calcula y muestra el balance del proyecto elegido.
    public void Mostrar(int codigoProyecto)
    {
        if (codigoProyecto <= 0)
        {
            Limpiar();
            return;
        }

        try
        {
            BalanceProyecto balance = _balanceNegocio.Obtener(codigoProyecto);

            lblTotalIngresos.Text = Formato.MontoConSimbolo(balance.TotalIngresos);
            lblTotalEgresos.Text = Formato.MontoConSimbolo(balance.TotalEgresos);
            lblBalance.Text = Formato.MontoConSimbolo(balance.Balance);

            // Si se gastó más de lo que entró, el balance sale en rojo.
            if (balance.Balance < 0)
            {
                lblBalance.SetResourceReference(TextBlock.ForegroundProperty, "ColorError");
            }
            else
            {
                lblBalance.SetResourceReference(TextBlock.ForegroundProperty, "ColorTexto");
            }
        }
        catch (NegocioException)
        {
            Limpiar();
        }
    }
}