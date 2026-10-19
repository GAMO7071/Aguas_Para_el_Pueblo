using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmPrincipal : Window
{
    public frmPrincipal()
    {
        InitializeComponent();

        string nombre = Sesion.UsuarioActual?.Nombre ?? string.Empty;
        string perfil = Sesion.UsuarioActual?.Perfil ?? string.Empty;

        lblUsuarioNombre.Text = nombre;
        lblUsuarioPerfil.Text = perfil;
        lblBienvenida.Text = $"Bienvenido, {nombre}";

        // Cada perfil ve solo las opciones que le tocan (la regla vive en Permisos, en Negocio).
        foreach (Button boton in pnlMenu.Children.OfType<Button>())
        {
            if (Enum.TryParse(boton.Tag as string, out OpcionMenu opcion))
            {
                boton.Visibility = Permisos.PuedeVer(perfil, opcion)
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }
    }

    // Todos los botones del menú llegan aquí; el Tag dice cuál se presionó.
    private void btnModulo_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button boton && Enum.TryParse(boton.Tag as string, out OpcionMenu opcion))
        {
            AbrirModulo(opcion, boton.Content as string ?? string.Empty);
        }
    }

    // Aquí se "enciende" cada módulo: al terminar una pantalla, se agrega su case.
    private void AbrirModulo(OpcionMenu opcion, string titulo)
    {
        switch (opcion)
        {
            case OpcionMenu.Inicio:
                pnlContenido.Content = null;
                break;

            case OpcionMenu.Proveedores:
                pnlContenido.Content = new frmProveedores();
                break;

            case OpcionMenu.Usuarios:
                pnlContenido.Content = new frmUsuarios();
                break;

            case OpcionMenu.Categorias:
                pnlContenido.Content = new frmCategorias();
                break;

            default:
                MessageBox.Show("Este módulo todavía no está disponible.",
                                "Agua para el Pueblo",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
        }

        lblSeccion.Text = titulo;
        lblBienvenida.Visibility = opcion == OpcionMenu.Inicio ? Visibility.Visible : Visibility.Collapsed;
    }

    private void btnCerrarSesion_Click(object sender, RoutedEventArgs e)
    {
        Sesion.Cerrar();

        frmLogin login = new frmLogin();
        Application.Current.MainWindow = login;
        login.Show();
        Close();
    }
}