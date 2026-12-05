using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de los reportes (CU-26 a CU-28).
/// </summary>
public class ReporteNegocio
{
    private readonly ReporteDatos _reporteDatos = new ReporteDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-26: genera el reporte del tipo elegido (financiero, de ingresos o de egresos)
    // para el período (y el proyecto, si se elige), lo guarda en el historial y registra la auditoría.
    // codigoProyecto = 0 significa todos los proyectos.
    /// <summary>
    /// Valida el periodo, calcula totales y balance, guarda el reporte en el historial y lo audita.
    /// </summary>
    /// <param name="tipo">Tipo.</param>
    /// <param name="desde">Fecha inicial; null para no filtrar.</param>
    /// <param name="hasta">Fecha final; null para no filtrar.</param>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>Resultado de la operación.</returns>
    public ReporteFinanciero Generar(string tipo, DateTime? desde, DateTime? hasta, int codigoProyecto)
    {
        Usuario usuario = Permisos.ExigirGestion(OpcionMenu.Reportes,
            "No tiene permiso para generar reportes.");

        if (!TiposReporte.EsValido(tipo))
        {
            throw new NegocioException("Seleccione el tipo de reporte.");
        }
        if (desde == null)
        {
            throw new NegocioException("Seleccione la fecha inicial del reporte.");
        }
        if (hasta == null)
        {
            throw new NegocioException("Seleccione la fecha final del reporte.");
        }

        DateTime fechaDesde = desde.Value.Date;
        DateTime fechaHasta = hasta.Value.Date;

        if (fechaDesde > fechaHasta)
        {
            throw new NegocioException("La fecha inicial no puede ser mayor que la fecha final.");
        }

        int? filtroProyecto = null;
        if (codigoProyecto > 0)
        {
            filtroProyecto = codigoProyecto;
        }

        ReporteFinanciero reporte;
        try
        {
            reporte = ArmarReporte(tipo, fechaDesde, fechaHasta, filtroProyecto);

            Reporte nuevo = new Reporte();
            nuevo.Tipo = tipo;
            nuevo.FechaDesde = fechaDesde;
            nuevo.FechaHasta = fechaHasta;
            nuevo.CodigoProyecto = filtroProyecto;
            nuevo.CodigoUsuario = usuario.CodigoUsuario;

            int codigoReporte = _reporteDatos.Insertar(nuevo);

            Reporte? guardado = _reporteDatos.ObtenerPorCodigo(codigoReporte);
            if (guardado != null)
            {
                LlenarCabecera(reporte, guardado);
            }
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (codigoProyecto > 0)
        {
            _auditoria.Registrar(usuario.CodigoUsuario,
                AuditoriaNegocio.Acciones.GenerarReporte,
                AuditoriaNegocio.Modulos.Reportes,
                codigoProyecto);
        }
        else
        {
            _auditoria.Registrar(usuario.CodigoUsuario,
                AuditoriaNegocio.Acciones.GenerarReporte,
                AuditoriaNegocio.Modulos.Reportes);
        }

        return reporte;
    }

    // CU-27: vuelve a mostrar un reporte del historial (solo lectura).
    // Se arma de nuevo con el tipo, el período y el proyecto guardados. Consultar no se audita.
    /// <summary>
    /// Vuelve a armar un reporte guardado para verlo en solo lectura.
    /// </summary>
    /// <param name="codigoReporte">Código del reporte.</param>
    /// <returns>Resultado de la operación.</returns>
    public ReporteFinanciero Visualizar(int codigoReporte)
    {
        ValidarVer();

        if (codigoReporte <= 0)
        {
            throw new NegocioException("Seleccione un reporte del historial.");
        }

        ReporteFinanciero reporte;
        try
        {
            Reporte? guardado = _reporteDatos.ObtenerPorCodigo(codigoReporte);
            if (guardado == null)
            {
                throw new NegocioException("El reporte ya no existe.");
            }

            if (guardado.FechaDesde == null || guardado.FechaHasta == null)
            {
                throw new NegocioException("Este reporte no tiene período guardado y no se puede mostrar.");
            }

            string tipo = guardado.Tipo;
            if (!TiposReporte.EsValido(tipo))
            {
                tipo = TiposReporte.Financiero;
            }

            reporte = ArmarReporte(tipo, guardado.FechaDesde.Value, guardado.FechaHasta.Value, guardado.CodigoProyecto);
            LlenarCabecera(reporte, guardado);
            reporte.Tipo = tipo;
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        return reporte;
    }

    // CU-28: historial de reportes generados. codigoProyecto = 0 significa todos.
    // Las fechas filtran por el día en que se generó el reporte. Consultar no se audita.
    /// <summary>
    /// Lista los reportes generados con filtros de proyecto y fechas.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <param name="desde">Fecha inicial; null para no filtrar.</param>
    /// <param name="hasta">Fecha final; null para no filtrar.</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Reporte> ListarHistorial(int codigoProyecto, DateTime? desde, DateTime? hasta)
    {
        ValidarVer();

        if (desde != null && hasta != null)
        {
            if (desde.Value.Date > hasta.Value.Date)
            {
                throw new NegocioException("La fecha inicial no puede ser mayor que la fecha final.");
            }
        }

        int? filtroProyecto = null;
        if (codigoProyecto > 0)
        {
            filtroProyecto = codigoProyecto;
        }

        try
        {
            return _reporteDatos.Listar(filtroProyecto, desde, hasta);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Lee solo lo que el tipo pide (ingresos, egresos o ambos) y calcula los totales.
    // El balance solo se calcula en el reporte financiero.
    private ReporteFinanciero ArmarReporte(string tipo, DateTime desde, DateTime hasta, int? codigoProyecto)
    {
        ReporteFinanciero reporte = new ReporteFinanciero();
        reporte.Tipo = tipo;
        reporte.FechaDesde = desde;
        reporte.FechaHasta = hasta;

        if (tipo == TiposReporte.Financiero || tipo == TiposReporte.Ingresos)
        {
            reporte.Ingresos = _reporteDatos.ListarIngresos(desde, hasta, codigoProyecto);
        }

        if (tipo == TiposReporte.Financiero || tipo == TiposReporte.Egresos)
        {
            reporte.Egresos = _reporteDatos.ListarEgresos(desde, hasta, codigoProyecto);
        }

        decimal totalIngresos = 0;
        foreach (LineaReporte linea in reporte.Ingresos)
        {
            totalIngresos = totalIngresos + linea.Monto;
        }

        decimal totalEgresos = 0;
        foreach (LineaReporte linea in reporte.Egresos)
        {
            totalEgresos = totalEgresos + linea.Monto;
        }

        reporte.TotalIngresos = totalIngresos;
        reporte.TotalEgresos = totalEgresos;

        if (tipo == TiposReporte.Financiero)
        {
            reporte.Balance = totalIngresos - totalEgresos;
        }

        return reporte;
    }

    // Copia al reporte los datos del historial: código, proyecto, quién y cuándo lo generó.
    private static void LlenarCabecera(ReporteFinanciero reporte, Reporte guardado)
    {
        reporte.CodigoReporte = guardado.CodigoReporte;
        reporte.NombreUsuario = guardado.NombreUsuario;
        reporte.FechaGeneracion = guardado.FechaGeneracion;

        if (guardado.NombreProyecto == null)
        {
            reporte.NombreProyecto = "Todos los proyectos";
        }
        else
        {
            reporte.NombreProyecto = guardado.NombreProyecto;
        }
    }

    // Quienes ven Reportes (Gerente y Contador) pueden consultarlos.
    private static void ValidarVer()
    {
        Usuario? actual = Sesion.UsuarioActual;
        if (actual == null)
        {
            throw new NegocioException("Debe iniciar sesión.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Reportes);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para consultar reportes.");
        }
    }
}