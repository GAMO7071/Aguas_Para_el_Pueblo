using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Calcula porcentajes y alertas del monitoreo de presupuesto (CU-25).
/// </summary>
public class MonitoreoNegocio
{
    private readonly MonitoreoDatos _monitoreoDatos = new MonitoreoDatos();

    // A partir de este porcentaje ejecutado, la alerta pasa a "Atención".
    private const decimal LimiteAtencion = 80;

    // El porcentaje que se muestra nunca pasa de 100 (el exceso se indica con la alerta "Excedido").
    private const decimal PorcentajeMaximo = 100;

    // Monitoreo por proyecto.
    /// <summary>
    /// Lista los proyectos con porcentaje (máximo 100 %) y alerta.
    /// </summary>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<MonitoreoPresupuesto> ListarProyectos()
    {
        ValidarPermiso();

        List<MonitoreoPresupuesto> lista;
        try
        {
            lista = _monitoreoDatos.ListarProyectos();
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        foreach (MonitoreoPresupuesto fila in lista)
        {
            Calcular(fila);
        }

        return lista;
    }

    // Monitoreo por subproyecto (todos los que no están inactivos).
    /// <summary>
    /// Lista los subproyectos con porcentaje (máximo 100 %) y alerta.
    /// </summary>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<MonitoreoPresupuesto> ListarSubproyectos()
    {
        ValidarPermiso();

        List<MonitoreoPresupuesto> lista;
        try
        {
            lista = _monitoreoDatos.ListarSubproyectos();
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        foreach (MonitoreoPresupuesto fila in lista)
        {
            Calcular(fila);
        }

        return lista;
    }

    // Solo quienes ven Presupuestos (Gerente y Contador) monitorean el presupuesto.
    private static void ValidarPermiso()
    {
        Usuario? actual = Sesion.UsuarioActual;
        if (actual == null)
        {
            throw new NegocioException("Debe iniciar sesión.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Presupuestos);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para monitorear el presupuesto.");
        }
    }

    // Calcula disponible, porcentaje ejecutado y alerta de una fila.
    private static void Calcular(MonitoreoPresupuesto fila)
    {
        fila.Disponible = fila.Asignado - fila.Ejecutado;

        if (fila.Asignado > 0)
        {
            fila.Porcentaje = decimal.Round(fila.Ejecutado * 100 / fila.Asignado, 1);
        }
        else
        {
            fila.Porcentaje = 0;
        }

        if (fila.Asignado <= 0)
        {
            fila.Alerta = NivelesAlerta.SinPresupuesto;
        }
        else if (fila.Ejecutado > fila.Asignado)
        {
            fila.Alerta = NivelesAlerta.Excedido;
        }
        else if (fila.Ejecutado == fila.Asignado)
        {
            fila.Alerta = NivelesAlerta.Agotado;
        }
        else if (fila.Porcentaje >= LimiteAtencion)
        {
            fila.Alerta = NivelesAlerta.Atencion;
        }
        else
        {
            fila.Alerta = NivelesAlerta.Normal;
        }

        // Se limita después de decidir la alerta, para no cambiar ninguna regla.
        if (fila.Porcentaje > PorcentajeMaximo)
        {
            fila.Porcentaje = PorcentajeMaximo;
        }
    }
}