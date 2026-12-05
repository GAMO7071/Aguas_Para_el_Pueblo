using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

/// <summary>
/// Ventana principal con el menú lateral y el área donde se muestra cada módulo.
/// </summary>
public partial class frmPrincipal : Window
{
    /// <summary>
    /// Inicializa una nueva instancia de «frmPrincipal».
    /// </summary>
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

                OpcionMenu? opcion = LeerOpcion(boton);

                if (opcion != null)
                {
                    bool puedeVer = Permisos.PuedeVer(perfil, opcion.Value);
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

        // Al entrar se muestra el dashboard de Inicio.
        AbrirModulo(OpcionMenu.Inicio, "Inicio");
    }

    // Lee el Tag del botón y lo convierte en OpcionMenu con un switch.
    // Devuelve null si el Tag no es válido. Si se agrega una opción nueva a OpcionMenu, se agrega aquí su case.
    private static OpcionMenu? LeerOpcion(Button boton)
    {
        if (boton.Tag == null)
        {
            return null;
        }

        string? textoTag = boton.Tag.ToString();
        if (textoTag == null)
        {
            return null;
        }

        switch (textoTag)
        {
            case "Inicio":
                return OpcionMenu.Inicio;

            case "Ingresos":
                return OpcionMenu.Ingresos;

            case "Egresos":
                return OpcionMenu.Egresos;

            case "Proyectos":
                return OpcionMenu.Proyectos;

            case "Presupuestos":
                return OpcionMenu.Presupuestos;

            case "Monitoreo":
                return OpcionMenu.Monitoreo;

            case "Reportes":
                return OpcionMenu.Reportes;

            case "Proveedores":
                return OpcionMenu.Proveedores;

            case "Usuarios":
                return OpcionMenu.Usuarios;

            case "Categorias":
                return OpcionMenu.Categorias;

            case "Auditoria":
                return OpcionMenu.Auditoria;

            case "Configuracion":
                return OpcionMenu.Configuracion;

            default:
                return null;
        }
    }

    // Todos los botones del menú llegan aquí; el Tag dice cuál se presionó.
    private void btnModulo_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button)
        {
            Button boton = (Button)sender;

            OpcionMenu? opcion = LeerOpcion(boton);

            if (opcion != null)
            {
                string titulo = string.Empty;
                if (boton.Content is string)
                {
                    titulo = (string)boton.Content;
                }

                AbrirModulo(opcion.Value, titulo);
            }
        }
    }

    // Aquí se "enciende" cada módulo: al terminar una pantalla, se agrega su case.
    private void AbrirModulo(OpcionMenu opcion, string titulo)
    {
        switch (opcion)
        {
            case OpcionMenu.Inicio:
                pnlContenido.Content = new ctlDashboard();
                break;

            case OpcionMenu.Proveedores:
                pnlContenido.Content = new frmProveedores();
                break;

            case OpcionMenu.Proyectos:
                pnlContenido.Content = new frmProyectos();
                break;

            case OpcionMenu.Usuarios:
                pnlContenido.Content = new frmUsuarios();
                break;

            case OpcionMenu.Categorias:
                pnlContenido.Content = new frmCategorias();
                break;

            case OpcionMenu.Presupuestos:
                pnlContenido.Content = new frmPresupuestos();
                break;

            case OpcionMenu.Monitoreo:
                pnlContenido.Content = new frmMonitoreo();
                break;

            case OpcionMenu.Ingresos:
                pnlContenido.Content = new frmIngresos();
                break;

            case OpcionMenu.Egresos:
                pnlContenido.Content = new frmEgresos();
                break;

            case OpcionMenu.Configuracion:
                pnlContenido.Content = new frmConfiguracion();
                break;

            case OpcionMenu.Auditoria:
                pnlContenido.Content = new frmAuditoria();
                break;

            case OpcionMenu.Reportes:
                pnlContenido.Content = new frmReportes();
                break;

            default:
                MessageBox.Show("Este módulo todavía no está disponible.",
                                "Agua para el Pueblo",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
        }

        lblSeccion.Text = titulo;

        // El dashboard trae su propio saludo; el logo y el texto viejos quedan ocultos.
        lblBienvenida.Visibility = Visibility.Collapsed;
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