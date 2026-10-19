using System;
using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmPrincipal : Window
{
    public frmPrincipal()
    {
        InitializeComponent();

        string nombre = string.Empty;
        string perfil = string.Empty;

        if (Sesion.UsuarioActual != null)
        {
            nombre = Sesion.UsuarioActual.Nombre;
            perfil = Sesion.UsuarioActual.Perfil;
        }

        lblUsuarioNombre.Text = nombre;
        lblUsuarioPerfil.Text = perfil;
        lblBienvenida.Text = "Bienvenido, " + nombre;

        // Cada perfil ve solo las opciones que le tocan (la regla vive en Permisos, en Negocio).
        foreach (object hijo in pnlMenu.Children)
        {
            if (hijo is Button)
            {
                Button boton = (Button)hijo;

                OpcionMenu opcion;
                bool tagValido = LeerOpcion(boton, out opcion);

                if (tagValido)
                {
                    bool puedeVer = Permisos.PuedeVer(perfil, opcion);
                    if (puedeVer)
                    {
                        boton.Visibility = Visibility.Visible;
                    }
                    else
                    {
                        boton.Visibility = Visibility.Collapsed;
                    }
                }
            }
        }
    }

    // Lee el Tag del botón y lo convierte en OpcionMenu. Devuelve false si el Tag no es válido.
    private static bool LeerOpcion(Button boton, out OpcionMenu opcion)
    {
        opcion = OpcionMenu.Inicio;

        if (boton.Tag == null)
        {
            return false;
        }

        string? textoTag = boton.Tag.ToString();
        if (textoTag == null)
        {
            return false;
        }

        bool valido = Enum.TryParse(textoTag, out opcion);
        return valido;
    }

    // Todos los botones del menú llegan aquí; el Tag dice cuál se presionó.
    private void btnModulo_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button)
        {
            Button boton = (Button)sender;

            OpcionMenu opcion;
            bool tagValido = LeerOpcion(boton, out opcion);

            if (tagValido)
            {
                string titulo = string.Empty;
                if (boton.Content is string)
                {
                    titulo = (string)boton.Content;
                }

                AbrirModulo(opcion, titulo);
            }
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

        if (opcion == OpcionMenu.Inicio)
        {
            lblBienvenida.Visibility = Visibility.Visible;
        }
        else
        {
            lblBienvenida.Visibility = Visibility.Collapsed;
        }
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