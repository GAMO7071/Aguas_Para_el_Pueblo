using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using AguasPueblo.Entidades;
using AguasPueblo.Negocio;

namespace AguasPueblo.WPF;

// Arma el reporte como un documento y lo manda a imprimir con el cuadro de impresión de Windows.
/// <summary>
/// Imprime el reporte que se muestra en pantalla.
/// </summary>
public static class ImpresionReporte
{
    // Abre el cuadro de impresión. Devuelve true si el usuario aceptó e imprimió.
    /// <summary>
    /// Abre el cuadro de impresión y manda el reporte a la impresora. Devuelve true si se imprimió.
    /// </summary>
    /// <param name="reporte">Reporte.</param>
    /// <returns>true si se cumple la condición; false si no.</returns>
    public static bool Imprimir(ReporteFinanciero reporte)
    {
        PrintDialog dialogo = new PrintDialog();

        bool? resultado = dialogo.ShowDialog();
        if (resultado != true)
        {
            return false;
        }

        FlowDocument documento = ArmarDocumento(reporte, dialogo.PrintableAreaWidth, dialogo.PrintableAreaHeight);
        IDocumentPaginatorSource fuente = documento;
        dialogo.PrintDocument(fuente.DocumentPaginator, reporte.TextoTitulo);
        return true;
    }

    // Construye el documento con el encabezado, las tablas y los totales.
    private static FlowDocument ArmarDocumento(ReporteFinanciero reporte, double ancho, double alto)
    {
        FlowDocument documento = new FlowDocument();
        documento.PageWidth = ancho;
        documento.PageHeight = alto;
        documento.PagePadding = new Thickness(40);
        documento.ColumnWidth = ancho;
        documento.FontFamily = new FontFamily("Segoe UI");
        documento.FontSize = 11;

        string numero = "";
        if (reporte.CodigoReporte > 0)
        {
            numero = " N° " + reporte.CodigoReporte.ToString();
        }

        AgregarParrafo(documento, "Agua para el Pueblo", 12, false);
        AgregarParrafo(documento, reporte.TextoTitulo + numero, 18, true);
        AgregarParrafo(documento, "Período: " + Formato.Fecha(reporte.FechaDesde)
            + " al " + Formato.Fecha(reporte.FechaHasta), 11, false);
        AgregarParrafo(documento, "Proyecto: " + reporte.NombreProyecto, 11, false);
        AgregarParrafo(documento, "Generado por: " + reporte.NombreUsuario
            + " el " + Formato.FechaHora(reporte.FechaGeneracion), 11, false);

        bool verIngresos = reporte.Tipo != TiposReporte.Egresos;
        bool verEgresos = reporte.Tipo != TiposReporte.Ingresos;

        if (verIngresos)
        {
            AgregarParrafo(documento, "Ingresos", 13, true);
            AgregarTablaIngresos(documento, reporte);
        }

        if (verEgresos)
        {
            AgregarParrafo(documento, "Egresos", 13, true);
            AgregarTablaEgresos(documento, reporte);
        }

        AgregarParrafo(documento, "Totales", 13, true);

        if (reporte.Tipo == TiposReporte.Ingresos)
        {
            AgregarParrafo(documento, "Total ingresos: " + Formato.Monto(reporte.TotalIngresos), 11, true);
        }
        else if (reporte.Tipo == TiposReporte.Egresos)
        {
            AgregarParrafo(documento, "Total egresos: " + Formato.Monto(reporte.TotalEgresos), 11, true);
        }
        else
        {
            AgregarParrafo(documento, "Total ingresos: " + Formato.Monto(reporte.TotalIngresos), 11, true);
            AgregarParrafo(documento, "Total egresos: " + Formato.Monto(reporte.TotalEgresos), 11, true);
            AgregarParrafo(documento, "Balance (ingresos − egresos): " + Formato.Monto(reporte.Balance), 11, true);
        }

        AgregarParrafo(documento, "Impreso el " + Formato.FechaHora(DateTime.Now), 9, false);

        return documento;
    }

    private static void AgregarParrafo(FlowDocument documento, string texto, double tamano, bool negrita)
    {
        Paragraph parrafo = new Paragraph(new Run(texto));
        parrafo.FontSize = tamano;
        parrafo.Margin = new Thickness(0, 4, 0, 4);

        if (negrita)
        {
            parrafo.FontWeight = FontWeights.Bold;
        }

        documento.Blocks.Add(parrafo);
    }

    private static void AgregarTablaIngresos(FlowDocument documento, ReporteFinanciero reporte)
    {
        if (reporte.Ingresos.Count == 0)
        {
            AgregarParrafo(documento, "Sin ingresos en el período.", 10, false);
            return;
        }

        string[] encabezados = { "Fecha", "Proyecto", "Categoría", "Forma de pago", "Monto", "Descripción" };
        double[] anchos = { 1.1, 2.0, 1.5, 1.4, 1.3, 2.0 };
        Table tabla = CrearTabla(encabezados, anchos);

        foreach (LineaReporte linea in reporte.Ingresos)
        {
            string descripcion = "";
            if (linea.Descripcion != null)
            {
                descripcion = linea.Descripcion;
            }

            TableRow fila = new TableRow();
            fila.Cells.Add(CrearCelda(Formato.Fecha(linea.Fecha), false));
            fila.Cells.Add(CrearCelda(linea.NombreProyecto, false));
            fila.Cells.Add(CrearCelda(linea.NombreCategoria, false));
            fila.Cells.Add(CrearCelda(linea.FormaPago, false));
            fila.Cells.Add(CrearCelda(Formato.Monto(linea.Monto), true));
            fila.Cells.Add(CrearCelda(descripcion, false));
            tabla.RowGroups[0].Rows.Add(fila);
        }

        documento.Blocks.Add(tabla);
    }

    private static void AgregarTablaEgresos(FlowDocument documento, ReporteFinanciero reporte)
    {
        if (reporte.Egresos.Count == 0)
        {
            AgregarParrafo(documento, "Sin egresos en el período.", 10, false);
            return;
        }

        string[] encabezados = { "Fecha", "Proyecto", "Subproyecto", "Proveedor", "Categoría", "Forma de pago", "Monto" };
        double[] anchos = { 1.1, 1.6, 1.6, 1.6, 1.3, 1.3, 1.3 };
        Table tabla = CrearTabla(encabezados, anchos);

        foreach (LineaReporte linea in reporte.Egresos)
        {
            TableRow fila = new TableRow();
            fila.Cells.Add(CrearCelda(Formato.Fecha(linea.Fecha), false));
            fila.Cells.Add(CrearCelda(linea.NombreProyecto, false));
            fila.Cells.Add(CrearCelda(linea.NombreSubproyecto, false));
            fila.Cells.Add(CrearCelda(linea.NombreProveedor, false));
            fila.Cells.Add(CrearCelda(linea.NombreCategoria, false));
            fila.Cells.Add(CrearCelda(linea.FormaPago, false));
            fila.Cells.Add(CrearCelda(Formato.Monto(linea.Monto), true));
            tabla.RowGroups[0].Rows.Add(fila);
        }

        documento.Blocks.Add(tabla);
    }

    // Crea la tabla con sus columnas y la fila de encabezados.
    private static Table CrearTabla(string[] encabezados, double[] anchos)
    {
        Table tabla = new Table();
        tabla.CellSpacing = 0;
        tabla.FontSize = 9;

        int i = 0;
        while (i < anchos.Length)
        {
            TableColumn columna = new TableColumn();
            columna.Width = new GridLength(anchos[i], GridUnitType.Star);
            tabla.Columns.Add(columna);
            i++;
        }

        TableRowGroup grupo = new TableRowGroup();
        tabla.RowGroups.Add(grupo);

        TableRow filaEncabezado = new TableRow();
        filaEncabezado.Background = Brushes.LightGray;
        filaEncabezado.FontWeight = FontWeights.Bold;

        foreach (string encabezado in encabezados)
        {
            filaEncabezado.Cells.Add(CrearCelda(encabezado, false));
        }

        grupo.Rows.Add(filaEncabezado);
        return tabla;
    }

    private static TableCell CrearCelda(string texto, bool alineadoDerecha)
    {
        Paragraph parrafo = new Paragraph(new Run(texto));
        parrafo.Margin = new Thickness(0);

        if (alineadoDerecha)
        {
            parrafo.TextAlignment = TextAlignment.Right;
        }

        TableCell celda = new TableCell(parrafo);
        celda.Padding = new Thickness(3);
        celda.BorderBrush = Brushes.LightGray;
        celda.BorderThickness = new Thickness(0, 0, 0, 0.5);
        return celda;
    }
}