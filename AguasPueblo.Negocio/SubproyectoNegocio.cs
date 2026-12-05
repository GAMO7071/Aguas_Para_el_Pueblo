using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de los subproyectos (CU-18 a CU-21).
/// </summary>
public class SubproyectoNegocio
{
    private readonly SubproyectoDatos _subproyectoDatos = new SubproyectoDatos();
    private readonly ProyectoDatos _proyectoDatos = new ProyectoDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    private readonly ProveedorDatos _proveedorDatos = new ProveedorDatos();
    private readonly SubproyectoProveedorNegocio _subproyectoProveedorNegocio = new SubproyectoProveedorNegocio();
    private readonly PresupuestoDatos _presupuestoDatos = new PresupuestoDatos();
    private readonly EgresoDatos _egresoDatos = new EgresoDatos();

    // CU-18: agrega un subproyecto a un proyecto activo que ya tenga presupuesto activo.
    // Se crea con su monto, que sale del presupuesto del proyecto, y con su proveedor (el que dio
    // la cotización). La fecha no puede ser anterior a la del proyecto. Devuelve el código nuevo.
    /// <summary>
    /// Valida los datos del subproyecto, aplica las reglas de negocio y lo registra. Se audita la acción.
    /// </summary>
    /// <param name="subproyecto">Subproyecto.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    /// <param name="codigoProveedor">Código del proveedor.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Subproyecto subproyecto, string textoMonto, int codigoProveedor)
    {
        Usuario usuario = ValidarPermiso();
        Subproyecto limpio = ValidarYLimpiar(subproyecto);

        if (subproyecto.CodigoProyecto <= 0)
        {
            throw new NegocioException("Seleccione el proyecto del subproyecto.");
        }
        Proyecto proyecto = ValidarProyecto(subproyecto.CodigoProyecto);
        ValidarFechaContraProyecto(limpio.Fecha, proyecto);
        limpio.CodigoProyecto = subproyecto.CodigoProyecto;

        Presupuesto presupuesto = ValidarPresupuestoDelProyecto(subproyecto.CodigoProyecto);
        decimal monto = Validador.Monto(textoMonto, false);
        ValidarMontoDisponible(presupuesto, monto, 0);

        // El proveedor se revisa antes de guardar para no dejar un subproyecto sin proveedor.
        ValidarProveedorInicial(codigoProveedor);

        int codigo;
        try
        {
            codigo = _subproyectoDatos.Insertar(limpio, monto);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        _subproyectoProveedorNegocio.Agregar(codigo, codigoProveedor);

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.CrearSubproyecto,
            AuditoriaNegocio.Modulos.Subproyectos,
            limpio.CodigoProyecto);

        return codigo;
    }

    // CU-19: modifica nombre, fecha y descripción. Si el subproyecto está Activo, también su monto
    // asignado (que sale del presupuesto del proyecto). El proyecto no cambia.
    /// <summary>
    /// Valida y guarda los cambios del subproyecto. Se audita la acción.
    /// </summary>
    /// <param name="subproyecto">Subproyecto.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    public void Modificar(Subproyecto subproyecto, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();

        if (subproyecto.CodigoSubproyecto <= 0)
        {
            throw new NegocioException("Seleccione un subproyecto para modificar.");
        }

        Subproyecto limpio = ValidarYLimpiar(subproyecto);
        limpio.CodigoSubproyecto = subproyecto.CodigoSubproyecto;

        Subproyecto existente = BuscarExistente(subproyecto.CodigoSubproyecto);

        Proyecto proyectoDelSubproyecto = BuscarProyecto(existente.CodigoProyecto);
        ValidarFechaContraProyecto(limpio.Fecha, proyectoDelSubproyecto);

        // El monto solo se cambia en subproyectos Activos. Se valida antes de guardar nada.
        bool cambiaMonto = false;
        decimal montoNuevo = 0;
        if (existente.Estado == Estados.Activo)
        {
            montoNuevo = Validador.Monto(textoMonto, false);
            if (montoNuevo != existente.PresupuestoAsignado)
            {
                Presupuesto presupuesto = ValidarPresupuestoDelProyecto(existente.CodigoProyecto);
                ValidarMontoDisponible(presupuesto, montoNuevo, existente.PresupuestoAsignado);
                ValidarNoMenorQueEjecutado(existente.CodigoSubproyecto, montoNuevo);
                cambiaMonto = true;
            }
        }

        int filas;
        try
        {
            filas = _subproyectoDatos.Modificar(limpio);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El subproyecto ya no existe.");
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.ModificarSubproyecto,
            AuditoriaNegocio.Modulos.Subproyectos,
            existente.CodigoProyecto);

        if (cambiaMonto)
        {
            AsignarPresupuesto(subproyecto.CodigoSubproyecto, montoNuevo.ToString("0.00"));
        }
    }

    // CU-21: "eliminar" un subproyecto es cambiarle el estado (Inactivo o Finalizado).
    /// <summary>
    /// Cambia el estado del subproyecto (Activo, Inactivo o Finalizado) tras comprobar las reglas. Se audita la acción.
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    public void CambiarEstado(int codigoSubproyecto, string estado)
    {
        Usuario usuario = ValidarPermiso();

        if (estado != Estados.Activo && estado != Estados.Inactivo && estado != Estados.Finalizado)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        Subproyecto existente = BuscarExistente(codigoSubproyecto);

        // Al reactivar un subproyecto, lo que tiene asignado vuelve a contar contra el presupuesto.
        if (estado != Estados.Inactivo && existente.Estado == Estados.Inactivo
            && existente.PresupuestoAsignado > 0)
        {
            Presupuesto? presupuestoProyecto = BuscarPresupuestoDelProyecto(existente.CodigoProyecto);
            if (presupuestoProyecto != null)
            {
                decimal libre = presupuestoProyecto.MontoAprobado - presupuestoProyecto.TotalAsignado;
                if (existente.PresupuestoAsignado > libre)
                {
                    throw new NegocioException("No se puede reactivar: lo asignado a este subproyecto supera el presupuesto disponible del proyecto ("
                        + Formato.Monto(libre) + ").");
                }
            }
        }

        int filas;
        try
        {
            filas = _subproyectoDatos.CambiarEstado(codigoSubproyecto, estado);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El subproyecto ya no existe.");
        }

        string accion;
        if (estado == Estados.Activo)
        {
            accion = AuditoriaNegocio.Acciones.ReactivarSubproyecto;
        }
        else if (estado == Estados.Inactivo)
        {
            accion = AuditoriaNegocio.Acciones.DesactivarSubproyecto;
        }
        else
        {
            accion = AuditoriaNegocio.Acciones.FinalizarSubproyecto;
        }

        _auditoria.Registrar(usuario.CodigoUsuario, accion,
            AuditoriaNegocio.Modulos.Subproyectos, existente.CodigoProyecto);
    }

    // CU-24 Asignar presupuesto a un subproyecto activo. El monto sale del presupuesto de su
    // proyecto y reemplaza la asignación anterior. La suma de los subproyectos no puede pasar
    // del monto aprobado del proyecto.
    /// <summary>
    /// Cambia el monto del subproyecto: debe caber en el presupuesto del proyecto y no ser menor a lo ejecutado.
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    public void AsignarPresupuesto(int codigoSubproyecto, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();

        Subproyecto existente = BuscarExistente(codigoSubproyecto);

        if (existente.Estado != Estados.Activo)
        {
            throw new NegocioException("Solo se puede asignar presupuesto a un subproyecto activo.");
        }

        decimal monto = Validador.Monto(textoMonto, false);

        Presupuesto presupuesto = ValidarPresupuestoDelProyecto(existente.CodigoProyecto);
        ValidarMontoDisponible(presupuesto, monto, existente.PresupuestoAsignado);
        ValidarNoMenorQueEjecutado(codigoSubproyecto, monto);

        int filas;
        try
        {
            filas = _subproyectoDatos.AsignarPresupuesto(codigoSubproyecto, monto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El subproyecto ya no existe.");
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.AsignarPresupuesto,
            AuditoriaNegocio.Modulos.Presupuesto,
            existente.CodigoProyecto);
    }

    // CU-20: consultar subproyectos (de un proyecto o de todos). Consultar no se audita.
    /// <summary>
    /// Lista los subproyectos según los filtros; los filtros se limpian antes de consultar.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Subproyecto> Listar(int? codigoProyecto, string? texto, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Validador.Vacio(texto);
        string? estadoLimpio = Validador.Vacio(estado);

        try
        {
            return _subproyectoDatos.Listar(codigoProyecto, textoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    /// <summary>
    /// Obtiene el subproyecto por su código.
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Subproyecto? ObtenerPorCodigo(int codigoSubproyecto)
    {
        ValidarPermiso();

        try
        {
            return _subproyectoDatos.ObtenerPorCodigo(codigoSubproyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Solo Gerente y Contador gestionan subproyectos. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        return Permisos.ExigirGestion(OpcionMenu.Proyectos, "No tiene permiso para gestionar subproyectos.");
    }

    // Valida nombre, descripción y fecha. Devuelve una copia limpia (sin espacios sobrantes).
    private static Subproyecto ValidarYLimpiar(Subproyecto subproyecto)
    {
        string nombre = Validador.NombrePersona(subproyecto.Nombre,
            "Ingrese el nombre del subproyecto.", 100,
            "El nombre no puede tener más de 100 caracteres.");
        Validador.LargoMinimo(nombre, 4, "El nombre del subproyecto debe tener al menos 4 caracteres.");

        string? descripcion = Validador.TextoOpcional(subproyecto.Descripcion, 255,
            "La descripción no puede tener más de 255 caracteres.");

        if (subproyecto.Fecha == DateTime.MinValue)
        {
            throw new NegocioException("Seleccione la fecha del subproyecto.");
        }

        Subproyecto limpio = new Subproyecto();
        limpio.Nombre = nombre;
        limpio.Descripcion = descripcion;
        limpio.Fecha = subproyecto.Fecha;
        return limpio;
    }

    // Busca el proyecto; si no existe, avisa. Devuelve el proyecto.
    private Proyecto BuscarProyecto(int codigoProyecto)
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

        return proyecto;
    }

    // El proyecto debe existir y estar activo. Devuelve el proyecto.
    private Proyecto ValidarProyecto(int codigoProyecto)
    {
        Proyecto proyecto = BuscarProyecto(codigoProyecto);

        if (proyecto.Estado != Estados.Activo)
        {
            throw new NegocioException("El proyecto seleccionado no está activo.");
        }

        return proyecto;
    }

    // Un subproyecto no puede empezar antes que su proyecto.
    private static void ValidarFechaContraProyecto(DateTime fecha, Proyecto proyecto)
    {
        if (fecha.Date < proyecto.Fecha.Date)
        {
            throw new NegocioException("La fecha del subproyecto no puede ser anterior a la del proyecto ("
                + proyecto.Fecha.ToString("dd/MM/yyyy") + ").");
        }
    }

    // Al crear un subproyecto se elige su proveedor: debe existir y estar activo.
    private void ValidarProveedorInicial(int codigoProveedor)
    {
        if (codigoProveedor <= 0)
        {
            throw new NegocioException("Seleccione el proveedor del subproyecto.");
        }

        Proveedor? proveedor;
        try
        {
            proveedor = _proveedorDatos.ObtenerPorCodigo(codigoProveedor);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (proveedor == null)
        {
            throw new NegocioException("El proveedor seleccionado no existe.");
        }
        if (proveedor.Estado != Estados.Activo)
        {
            throw new NegocioException("El proveedor seleccionado está inactivo.");
        }
    }

    // El monto debe caber en lo que queda del presupuesto del proyecto.
    // montoActual es lo que el subproyecto ya tiene asignado (se libera al reemplazarlo; 0 si es nuevo).
    private static void ValidarMontoDisponible(Presupuesto presupuesto, decimal monto, decimal montoActual)
    {
        decimal disponible = presupuesto.MontoAprobado - presupuesto.TotalAsignado + montoActual;

        if (disponible <= 0)
        {
            throw new NegocioException("El presupuesto del proyecto no tiene saldo disponible. "
                + "Aumente el presupuesto o reduzca lo asignado a otro subproyecto.");
        }
        if (monto > disponible)
        {
            throw new NegocioException("El monto supera el presupuesto disponible del proyecto ("
                + Formato.Monto(disponible) + ").");
        }
    }

    // El monto asignado no puede quedar por debajo de lo ya gastado (egresos activos del subproyecto).
    private void ValidarNoMenorQueEjecutado(int codigoSubproyecto, decimal monto)
    {
        decimal ejecutado;
        try
        {
            ejecutado = _egresoDatos.TotalPorSubproyecto(codigoSubproyecto, null);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (monto < ejecutado)
        {
            throw new NegocioException("El monto no puede ser menor que lo ya ejecutado en egresos de este subproyecto ("
                + Formato.Monto(ejecutado) + ").");
        }
    }

    // El proyecto debe tener un presupuesto Activo. Devuelve ese presupuesto.
    private Presupuesto ValidarPresupuestoDelProyecto(int codigoProyecto)
    {
        Presupuesto? presupuesto = BuscarPresupuestoDelProyecto(codigoProyecto);

        if (presupuesto == null)
        {
            throw new NegocioException("El proyecto no tiene presupuesto. Asígnele un presupuesto antes de agregar o presupuestar subproyectos.");
        }
        if (presupuesto.Estado != Estados.Activo)
        {
            throw new NegocioException("El presupuesto del proyecto está inactivo. Reactívelo primero.");
        }

        return presupuesto;
    }

    private Presupuesto? BuscarPresupuestoDelProyecto(int codigoProyecto)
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

    // Busca el subproyecto actual (se necesita su proyecto para la auditoría).
    private Subproyecto BuscarExistente(int codigoSubproyecto)
    {
        Subproyecto? existente;
        try
        {
            existente = _subproyectoDatos.ObtenerPorCodigo(codigoSubproyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (existente == null)
        {
            throw new NegocioException("El subproyecto ya no existe.");
        }

        return existente;
    }

    // En subproyectos lo repetible que la base rechaza es el nombre dentro de un mismo proyecto.
    private static NegocioException Traducir(DatosException ex)
    {
        if (ex.Tipo == TipoErrorDatos.Duplicado)
        {
            return new NegocioException("Ya existe un subproyecto con ese nombre en este proyecto.", ex);
        }
        return NegocioException.Desde(ex);
    }
}