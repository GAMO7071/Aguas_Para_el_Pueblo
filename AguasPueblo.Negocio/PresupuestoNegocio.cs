using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de los presupuestos (CU-24).
/// </summary>
public class PresupuestoNegocio
{
    private readonly PresupuestoDatos _presupuestoDatos = new PresupuestoDatos();
    private readonly ProyectoDatos _proyectoDatos = new ProyectoDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-24 Formular presupuesto de un proyecto (un solo presupuesto por proyecto).
    // El monto llega como texto. Devuelve el código nuevo.
    /// <summary>
    /// Valida los datos del presupuesto, aplica las reglas de negocio y lo registra. Se audita la acción.
    /// </summary>
    /// <param name="presupuesto">Presupuesto.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Presupuesto presupuesto, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();

        if (presupuesto.CodigoProyecto <= 0)
        {
            throw new NegocioException("Seleccione el proyecto del presupuesto.");
        }
        ValidarProyecto(presupuesto.CodigoProyecto);

        Presupuesto? delProyecto = BuscarDelProyecto(presupuesto.CodigoProyecto);
        if (delProyecto != null)
        {
            throw new NegocioException("El proyecto ya tiene un presupuesto. Para cambiar el monto, modifique el presupuesto existente.");
        }

        Presupuesto limpio = ValidarYLimpiar(presupuesto, textoMonto);
        limpio.CodigoProyecto = presupuesto.CodigoProyecto;

        int codigo;
        try
        {
            codigo = _presupuestoDatos.Insertar(limpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.FormularPresupuesto,
            AuditoriaNegocio.Modulos.Presupuesto,
            limpio.CodigoProyecto);

        return codigo;
    }

    // Modifica el presupuesto (el monto puede subir o bajar, pero no quedar por debajo de lo ya
    // asignado a los subproyectos). El proyecto del presupuesto no cambia.
    /// <summary>
    /// Valida y guarda los cambios del presupuesto. Se audita la acción.
    /// </summary>
    /// <param name="presupuesto">Presupuesto.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    public void Modificar(Presupuesto presupuesto, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();

        if (presupuesto.CodigoPresupuesto <= 0)
        {
            throw new NegocioException("Seleccione un presupuesto para modificar.");
        }

        Presupuesto limpio = ValidarYLimpiar(presupuesto, textoMonto);
        limpio.CodigoPresupuesto = presupuesto.CodigoPresupuesto;

        Presupuesto existente = BuscarExistente(presupuesto.CodigoPresupuesto);
        if (limpio.MontoAprobado < existente.TotalAsignado)
        {
            throw new NegocioException("El monto aprobado no puede ser menor que lo ya asignado a los subproyectos ("
               + Formato.Monto(existente.TotalAsignado) + ").");
        }

        int filas;
        try
        {
            filas = _presupuestoDatos.Modificar(limpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El presupuesto ya no existe.");
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.ModificarPresupuesto,
            AuditoriaNegocio.Modulos.Presupuesto,
            existente.CodigoProyecto);
    }

    // Desactiva o reactiva un presupuesto. No se desactiva si tiene montos asignados.
    /// <summary>
    /// Cambia el estado del presupuesto (Activo, Inactivo o Finalizado) tras comprobar las reglas. Se audita la acción.
    /// </summary>
    /// <param name="codigoPresupuesto">Código del presupuesto.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    public void CambiarEstado(int codigoPresupuesto, string estado)
    {
        Usuario usuario = ValidarPermiso();

        if (estado != Estados.Activo && estado != Estados.Inactivo)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        Presupuesto existente = BuscarExistente(codigoPresupuesto);
        if (estado == Estados.Inactivo && existente.TotalAsignado > 0)
        {
            throw new NegocioException("No puede desactivar un presupuesto que tiene montos asignados a subproyectos.");
        }

        int filas;
        try
        {
            filas = _presupuestoDatos.CambiarEstado(codigoPresupuesto, estado);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El presupuesto ya no existe.");
        }

        string accion;
        if (estado == Estados.Activo)
        {
            accion = AuditoriaNegocio.Acciones.ReactivarPresupuesto;
        }
        else
        {
            accion = AuditoriaNegocio.Acciones.DesactivarPresupuesto;
        }

        _auditoria.Registrar(usuario.CodigoUsuario, accion,
            AuditoriaNegocio.Modulos.Presupuesto, existente.CodigoProyecto);
    }

    // Consultar presupuestos. Calcula el disponible de cada uno. Consultar no se audita.
    /// <summary>
    /// Lista los presupuestos según los filtros; los filtros se limpian antes de consultar.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Presupuesto> Listar(string? texto, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Validador.Vacio(texto);
        string? estadoLimpio = Validador.Vacio(estado);

        List<Presupuesto> lista;
        try
        {
            lista = _presupuestoDatos.Listar(textoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        foreach (Presupuesto presupuesto in lista)
        {
            CalcularDisponible(presupuesto);
        }

        return lista;
    }

    /// <summary>
    /// Obtiene el presupuesto por su código.
    /// </summary>
    /// <param name="codigoPresupuesto">Código del presupuesto.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Presupuesto? ObtenerPorCodigo(int codigoPresupuesto)
    {
        ValidarPermiso();

        Presupuesto? presupuesto;
        try
        {
            presupuesto = _presupuestoDatos.ObtenerPorCodigo(codigoPresupuesto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (presupuesto != null)
        {
            CalcularDisponible(presupuesto);
        }

        return presupuesto;
    }

    // El presupuesto de un proyecto (null si todavía no tiene).
    /// <summary>
    /// Obtiene el presupuesto de un proyecto, o null si no tiene.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Presupuesto? ObtenerPorProyecto(int codigoProyecto)
    {
        ValidarPermiso();

        Presupuesto? presupuesto = BuscarDelProyecto(codigoProyecto);

        if (presupuesto != null)
        {
            CalcularDisponible(presupuesto);
        }

        return presupuesto;
    }

    // Solo Gerente y Contador gestionan presupuestos. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        return Permisos.ExigirGestion(OpcionMenu.Presupuestos, "No tiene permiso para gestionar presupuestos.");
    }

    // Disponible = monto aprobado - lo asignado a subproyectos.
    private static void CalcularDisponible(Presupuesto presupuesto)
    {
        presupuesto.Disponible = presupuesto.MontoAprobado - presupuesto.TotalAsignado;
    }

    // Valida los datos y devuelve una copia limpia (sin espacios sobrantes).
    private static Presupuesto ValidarYLimpiar(Presupuesto presupuesto, string textoMonto)
    {
        if (presupuesto.Fecha == DateTime.MinValue)
        {
            throw new NegocioException("Seleccione la fecha del presupuesto.");
        }

        decimal monto = Validador.MontoConMinimo(textoMonto, Validador.MontoMinimoPermitido);

        string? motivo = Validador.TextoOpcional(presupuesto.Motivo, 255,
            "El motivo no puede tener más de 255 caracteres.");

        Presupuesto limpio = new Presupuesto();
        limpio.Fecha = presupuesto.Fecha;
        limpio.MontoAprobado = monto;
        limpio.Motivo = motivo;
        return limpio;
    }

    // Busca el presupuesto actual (para comparar con lo ya asignado).
    private Presupuesto BuscarExistente(int codigoPresupuesto)
    {
        Presupuesto? existente;
        try
        {
            existente = _presupuestoDatos.ObtenerPorCodigo(codigoPresupuesto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (existente == null)
        {
            throw new NegocioException("El presupuesto ya no existe.");
        }

        return existente;
    }

    // Busca el presupuesto de un proyecto (null si no tiene).
    private Presupuesto? BuscarDelProyecto(int codigoProyecto)
    {
        try
        {
            return _presupuestoDatos.ObtenerPorProyecto(codigoProyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // El proyecto debe existir y estar activo para recibir un presupuesto.
    private void ValidarProyecto(int codigoProyecto)
    {
        Proyecto? proyecto;
        try
        {
            proyecto = _proyectoDatos.ObtenerPorCodigo(codigoProyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (proyecto == null)
        {
            throw new NegocioException("El proyecto seleccionado no existe.");
        }
        if (proyecto.Estado != Estados.Activo)
        {
            throw new NegocioException("El proyecto seleccionado no está activo.");
        }
    }
}