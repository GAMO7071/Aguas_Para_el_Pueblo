using System.Collections.Generic;
using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Arma los indicadores de la pantalla de inicio según el perfil.
/// </summary>
public class DashboardNegocio
{
    // Cuántos movimientos de auditoría se muestran en el dashboard.
    private const int CantidadMovimientos = 8;

    private readonly DashboardDatos _dashboardDatos = new DashboardDatos();

    /// <summary>
    /// Arma los indicadores del inicio con lo que el perfil de la sesión puede ver.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public ResumenDashboard ObtenerResumen()
    {
        if (Sesion.UsuarioActual == null)
        {
            throw new NegocioException("Debe iniciar sesión.");
        }

        string perfil = Sesion.UsuarioActual.Perfil;

        ResumenDashboard resumen;

        try
        {
            resumen = _dashboardDatos.ObtenerResumen();
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        resumen.Balance = resumen.TotalIngresos - resumen.TotalEgresos;
        resumen.IncluyeFinanzas = Permisos.PuedeVer(perfil, OpcionMenu.Ingresos);
        resumen.IncluyeUsuarios = Permisos.PuedeVer(perfil, OpcionMenu.Usuarios);
        resumen.IncluyeAlertas = Permisos.PuedeVer(perfil, OpcionMenu.Presupuestos);
        resumen.IncluyeMovimientos = Permisos.PuedeVer(perfil, OpcionMenu.Auditoria);

        // Quien no tiene permiso no recibe esas cifras, aunque la pantalla las ocultara.
        if (!resumen.IncluyeFinanzas)
        {
            resumen.TotalIngresos = 0;
            resumen.TotalEgresos = 0;
            resumen.Balance = 0;
            resumen.ProyectosActivos = 0;
            resumen.SubproyectosActivos = 0;
            resumen.ProveedoresActivos = 0;
        }

        if (!resumen.IncluyeUsuarios)
        {
            resumen.UsuariosActivos = 0;
        }

        if (resumen.IncluyeAlertas)
        {
            CargarPresupuesto(resumen);
        }

        if (resumen.IncluyeMovimientos)
        {
            CargarMovimientos(resumen);
        }

        return resumen;
    }

    // Totales de presupuesto y alertas, con las mismas reglas del módulo Monitoreo.
    private static void CargarPresupuesto(ResumenDashboard resumen)
    {
        MonitoreoNegocio monitoreo = new MonitoreoNegocio();

        List<MonitoreoPresupuesto> proyectos = monitoreo.ListarProyectos();

        foreach (MonitoreoPresupuesto proyecto in proyectos)
        {
            if (proyecto.Estado == Estados.Activo)
            {
                resumen.TotalAprobado = resumen.TotalAprobado + proyecto.Aprobado;
                resumen.TotalAsignado = resumen.TotalAsignado + proyecto.Asignado;
                resumen.TotalEjecutado = resumen.TotalEjecutado + proyecto.Ejecutado;
            }
        }

        if (resumen.TotalAsignado > 0)
        {
            resumen.PorcentajeEjecutado = decimal.Round(resumen.TotalEjecutado * 100 / resumen.TotalAsignado, 1);

            // Si se ejecutó más de lo asignado, se muestra 100 % (la alerta "Excedido" indica el exceso).
            if (resumen.PorcentajeEjecutado > 100)
            {
                resumen.PorcentajeEjecutado = 100;
            }
        }
        else
        {
            resumen.PorcentajeEjecutado = 0;
        }

        List<MonitoreoPresupuesto> subproyectos = monitoreo.ListarSubproyectos();

        // Primero los más graves.
        AgregarAlertas(resumen.Alertas, subproyectos, NivelesAlerta.Excedido);
        AgregarAlertas(resumen.Alertas, subproyectos, NivelesAlerta.Agotado);
        AgregarAlertas(resumen.Alertas, subproyectos, NivelesAlerta.Atencion);
    }

    private static void AgregarAlertas(List<MonitoreoPresupuesto> destino, List<MonitoreoPresupuesto> origen, string nivel)
    {
        foreach (MonitoreoPresupuesto fila in origen)
        {
            if (fila.Estado == Estados.Activo && fila.Alerta == nivel)
            {
                destino.Add(fila);
            }
        }
    }

    // Toma de la auditoría las operaciones más recientes (por fecha; si empatan, la de código mayor).
    private static void CargarMovimientos(ResumenDashboard resumen)
    {
        AuditoriaConsultaNegocio consulta = new AuditoriaConsultaNegocio();

        List<RegistroAuditoria> todos = consulta.Listar(null, null, 0, 0, null, string.Empty);

        List<RegistroAuditoria> pendientes = new List<RegistroAuditoria>(todos);

        while (resumen.UltimosMovimientos.Count < CantidadMovimientos && pendientes.Count > 0)
        {
            int posicionMayor = 0;

            for (int i = 1; i < pendientes.Count; i++)
            {
                RegistroAuditoria candidato = pendientes[i];
                RegistroAuditoria actual = pendientes[posicionMayor];

                bool esMasReciente = candidato.Fecha > actual.Fecha;
                bool empataYTieneMayorCodigo = candidato.Fecha == actual.Fecha
                                               && candidato.CodigoAuditoria > actual.CodigoAuditoria;

                if (esMasReciente || empataYTieneMayorCodigo)
                {
                    posicionMayor = i;
                }
            }

            resumen.UltimosMovimientos.Add(pendientes[posicionMayor]);
            pendientes.RemoveAt(posicionMayor);
        }
    }
}