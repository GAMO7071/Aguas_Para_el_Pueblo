
using System.Windows;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Title = $"Agua para el Pueblo - {Sesion.UsuarioActual?.Nombre} ({Sesion.UsuarioActual?.Perfil})";
        frmCategorias ventana = new frmCategorias();
        ventana.Show();
    }
}