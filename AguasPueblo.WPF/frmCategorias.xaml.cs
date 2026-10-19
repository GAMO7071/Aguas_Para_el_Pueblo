using System;
using System.Windows;
using System.Windows.Controls;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

public partial class frmCategorias : Window
{
    private readonly CategoriaNegocio _negocio = new();
    private int _codigoSeleccionado = 0;

    public frmCategorias()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        CargarCombosFiltro();
        CargarComboFormulario();
        LimpiarFormulario();
        CargarCategorias();
    }

    private void CargarCombosFiltro()
    {
        cmbFiltroTipo.Items.Clear();
        cmbFiltroTipo.Items.Add("Todos");
        cmbFiltroTipo.Items.Add(TiposCategoria.Ingreso);
        cmbFiltroTipo.Items.Add(TiposCategoria.Egreso);
        cmbFiltroTipo.Items.Add(TiposCategoria.Proyecto);
        cmbFiltroTipo.SelectedIndex = 0;

        cmbFiltroEstado.Items.Clear();
        cmbFiltroEstado.Items.Add("Todos");
        cmbFiltroEstado.Items.Add(Estados.Activo);
        cmbFiltroEstado.Items.Add(Estados.Inactivo);
        cmbFiltroEstado.SelectedIndex = 0;
    }

    private void CargarComboFormulario()
    {
        cmbTipo.Items.Clear();
        cmbTipo.Items.Add(TiposCategoria.Ingreso);
        cmbTipo.Items.Add(TiposCategoria.Egreso);
        cmbTipo.Items.Add(TiposCategoria.Proyecto);
        cmbTipo.SelectedIndex = -1;
    }

    private void CargarCategorias()
    {
        lblMensaje.Text = string.Empty;

        try
        {
            string? texto = string.IsNullOrWhiteSpace(txtBuscar.Text) ? null : txtBuscar.Text.Trim();
            string? tipo = cmbFiltroTipo.SelectedIndex > 0 ? cmbFiltroTipo.SelectedItem?.ToString() : null;
            string? estado = cmbFiltroEstado.SelectedIndex > 0 ? cmbFiltroEstado.SelectedItem?.ToString() : null;

            var lista = _negocio.Listar(texto, tipo, estado);
            dgvCategorias.ItemsSource = lista;
        }
        catch (NegocioException ex)
        {
            lblMensaje.Text = ex.Message;
        }
        catch (Exception ex)
        {
            lblMensaje.Text = "Error al cargar categorías: " + ex.Message;
        }
    }

    private void LimpiarFormulario()
    {
        _codigoSeleccionado = 0;
        txtNombre.Text = string.Empty;
        cmbTipo.SelectedIndex = -1;
        txtDescripcion.Text = string.Empty;
        rbActivo.IsChecked = true;
        lblMensaje.Text = string.Empty;
        dgvCategorias.UnselectAll();
    }

    private void dgvCategorias_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgvCategorias.SelectedItem is Categoria seleccionada)
        {
            _codigoSeleccionado = seleccionada.CodigoCategoria;
            txtNombre.Text = seleccionada.Nombre;
            cmbTipo.SelectedItem = seleccionada.Tipo;
            txtDescripcion.Text = seleccionada.Descripcion;

            if (seleccionada.Estado == Estados.Activo)
            {
                rbActivo.IsChecked = true;
            }
            else
            {
                rbInactivo.IsChecked = true;
            }

            lblMensaje.Text = string.Empty;
        }
    }

    private void btnNuevo_Click(object sender, RoutedEventArgs e)
    {
        LimpiarFormulario();
    }

    private void btnGuardar_Click(object sender, RoutedEventArgs e)
    {
        lblMensaje.Text = string.Empty;

        try
        {
            string tipoSeleccionado = string.Empty;
            if (cmbTipo.SelectedItem is ComboBoxItem cbi)
            {
                tipoSeleccionado = cbi.Content?.ToString() ?? string.Empty;
            }
            else if (cmbTipo.SelectedItem != null)
            {
                tipoSeleccionado = cmbTipo.SelectedItem.ToString() ?? string.Empty;
            }

            var categoria = new Categoria
            {
                CodigoCategoria = _codigoSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Tipo = tipoSeleccionado.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(txtDescripcion.Text) ? null : txtDescripcion.Text.Trim(),
                Estado = rbActivo.IsChecked == true ? Estados.Activo : Estados.Inactivo
            };

            if (_codigoSeleccionado == 0)
            {
                _negocio.Insertar(categoria);
                MessageBox.Show("Categoría creada con éxito.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                _negocio.Modificar(categoria);
                MessageBox.Show("Categoría modificada con éxito.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            LimpiarFormulario();
            CargarCategorias();
        }
        catch (NegocioException ex)
        {
            lblMensaje.Text = ex.Message;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Detalle técnico del error:\n\n" + ex.ToString(), "Error al Guardar Categoría", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
    {
        CargarCategorias();
    }

    private void cmbFiltro_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        CargarCategorias();
    }

    private void btnLimpiarFiltros_Click(object sender, RoutedEventArgs e)
    {
        txtBuscar.Text = string.Empty;
        cmbFiltroTipo.SelectedIndex = 0;
        cmbFiltroEstado.SelectedIndex = 0;
        CargarCategorias();
    }
}