using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de los egresos (CU-10 a CU-13).
/// </summary>
public class EgresoNegocio
{
    private readonly EgresoDatos _egresoDatos = new EgresoDatos();
    private readonly SubproyectoDatos _subproyectoDatos = new SubproyectoDatos();
    private readonly SubproyectoProveedorDatos _subproyectoProveedorDatos = new SubproyectoProveedorDatos();
    private readonly ProveedorDatos _proveedorDatos = new ProveedorDatos();
    private readonly CategoriaDatos _categoriaDatos = new CategoriaDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-10: registra un egreso. El monto llega como texto. Devuelve el código nuevo.
    /// <summary>
    /// Valida los datos del egreso, aplica las reglas de negocio y lo registra. Se audita la acción.
    /// </summary>
    /// <param name="egreso">Egreso.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Egreso egreso, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();
        Subproyecto subproyecto = ValidarSubproyecto(egreso.CodigoSubproyecto);
        Egreso limpio = ValidarYLimpiar(egreso, textoMonto);

        // El proveedor debe estar asignado a este subproyecto.
        ValidarProveedorDelSubproyecto(subproyecto.CodigoSubproyecto, limpio.CodigoProveedor);

        // REGLA DEL SALDO (se puede quitar): el egreso no puede superar lo que le queda al subproyecto.
        ValidarSaldo(subproyecto, limpio.Monto, null);

        int codigo;
        try
        {
            codigo = _egresoDatos.Insertar(limpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.RegistrarEgreso,
            AuditoriaNegocio.Modulos.Egresos,
            subproyecto.CodigoProyecto);

        return codigo;
    }

    // CU-11: modifica un egreso Activo.
    /// <summary>
    /// Valida y guarda los cambios del egreso. Se audita la acción.
    /// </summary>
    /// <param name="egreso">Egreso.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    public void Modificar(Egreso egreso, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();

        if (egreso.CodigoEgreso <= 0)
        {
            throw new NegocioException("Seleccione un egreso para modificar.");
        }

        Egreso existente = BuscarExistente(egreso.CodigoEgreso);
        if (existente.Estado != Estados.Activo)
        {
            throw new NegocioException("No puede modificar un egreso anulado. Reactívelo primero.");
        }

        Subproyecto subproyecto = ValidarSubproyecto(egreso.CodigoSubproyecto);
        Egreso limpio = ValidarYLimpiar(egreso, textoMonto);
        limpio.CodigoEgreso = egreso.CodigoEgreso;

        // El proveedor debe estar asignado a este subproyecto.
        ValidarProveedorDelSubproyecto(subproyecto.CodigoSubproyecto, limpio.CodigoProveedor);

        // REGLA DEL SALDO: no se cuenta a sí mismo, porque su monto viejo se reemplaza por el nuevo.
        ValidarSaldo(subproyecto, limpio.Monto, egreso.CodigoEgreso);

        int filas;
        try
        {
            filas = _egresoDatos.Modificar(limpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El egreso ya no existe.");
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.ModificarEgreso,
            AuditoriaNegocio.Modulos.Egresos,
            subproyecto.CodigoProyecto);
    }

    // CU-13: "eliminar" un egreso es anularlo (Inactivo). También se puede reactivar.
    /// <summary>
    /// Cambia el estado del egreso (Activo, Inactivo o Finalizado) tras comprobar las reglas. Se audita la acción.
    /// </summary>
    /// <param name="codigoEgreso">Código del egreso.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    public void CambiarEstado(int codigoEgreso, string estado)
    {
        Usuario usuario = ValidarPermiso();

        if (estado != Estados.Activo && estado != Estados.Inactivo)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        Egreso existente = BuscarExistente(codigoEgreso);

        // Al reactivar, el egreso vuelve a contar: su proveedor debe seguir asignado
        // y no debe pasarse del saldo.
        if (estado == Estados.Activo)
        {
            Subproyecto subproyecto = ValidarSubproyecto(existente.CodigoSubproyecto);
            ValidarProveedorDelSubproyecto(existente.CodigoSubproyecto, existente.CodigoProveedor);
            ValidarSaldo(subproyecto, existente.Monto, codigoEgreso);
        }

        int filas;
        try
        {
            filas = _egresoDatos.CambiarEstado(codigoEgreso, estado);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El egreso ya no existe.");
        }

        string accion;
        if (estado == Estados.Activo)
        {
            accion = AuditoriaNegocio.Acciones.ReactivarEgreso;
        }
        else
        {
            accion = AuditoriaNegocio.Acciones.AnularEgreso;
        }

        _auditoria.Registrar(usuario.CodigoUsuario, accion,
            AuditoriaNegocio.Modulos.Egresos, existente.CodigoProyecto);
    }

    // CU-12: consultar egresos (de un proyecto o de todos). Consultar no se audita.
    /// <summary>
    /// Lista los egresos según los filtros; los filtros se limpian antes de consultar.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Egreso> Listar(int? codigoProyecto, string? texto, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Validador.Vacio(texto);
        string? estadoLimpio = Validador.Vacio(estado);

        try
        {
            return _egresoDatos.Listar(codigoProyecto, textoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    /// <summary>
    /// Obtiene el egreso por su código.
    /// </summary>
    /// <param name="codigoEgreso">Código del egreso.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Egreso? ObtenerPorCodigo(int codigoEgreso)
    {
        ValidarPermiso();

        try
        {
            return _egresoDatos.ObtenerPorCodigo(codigoEgreso);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Solo Gerente y Contador gestionan egresos. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        return Permisos.ExigirGestion(OpcionMenu.Egresos, "No tiene permiso para gestionar egresos.");
    }

    // Valida fecha, proveedor, categoría, monto, forma de pago y descripción. Devuelve una copia limpia.
    private Egreso ValidarYLimpiar(Egreso egreso, string textoMonto)
    {
        if (egreso.Fecha == DateTime.MinValue)
        {
            throw new NegocioException("Seleccione la fecha del egreso.");
        }

        if (egreso.CodigoProveedor <= 0)
        {
            throw new NegocioException("Seleccione el proveedor del egreso.");
        }
        ValidarProveedor(egreso.CodigoProveedor);

        if (egreso.CodigoCategoria <= 0)
        {
            throw new NegocioException("Seleccione la categoría del egreso.");
        }
        ValidarCategoria(egreso.CodigoCategoria);

        decimal monto = Validador.Monto(textoMonto, false);
        string formaPago = Validador.FormaPago(egreso.FormaPago);

        string? descripcion = Validador.TextoOpcional(egreso.Descripcion, 255,
            "La descripción no puede tener más de 255 caracteres.");

        Egreso limpio = new Egreso();
        limpio.Fecha = egreso.Fecha;
        limpio.Descripcion = descripcion;
        limpio.CodigoSubproyecto = egreso.CodigoSubproyecto;
        limpio.CodigoProveedor = egreso.CodigoProveedor;
        limpio.CodigoCategoria = egreso.CodigoCategoria;
        limpio.Monto = monto;
        limpio.FormaPago = formaPago;
        return limpio;
    }

    // El subproyecto debe existir y estar activo. Devuelve el subproyecto (trae su proyecto y su presupuesto).
    private Subproyecto ValidarSubproyecto(int codigoSubproyecto)
    {
        if (codigoSubproyecto <= 0)
        {
            throw new NegocioException("Seleccione el subproyecto del egreso.");
        }

        Subproyecto? subproyecto;
        try
        {
            subproyecto = _subproyectoDatos.ObtenerPorCodigo(codigoSubproyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (subproyecto == null)
        {
            throw new NegocioException("El subproyecto seleccionado no existe.");
        }
        if (subproyecto.Estado != Estados.Activo)
        {
            throw new NegocioException("El subproyecto seleccionado no está activo.");
        }

        return subproyecto;
    }

    // El proveedor debe existir y estar activo.
    private void ValidarProveedor(int codigoProveedor)
    {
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

    // El proveedor debe estar asignado al subproyecto (se asigna en Proyectos, en los subproyectos).
    private void ValidarProveedorDelSubproyecto(int codigoSubproyecto, int codigoProveedor)
    {
        bool asignado;
        try
        {
            asignado = _subproyectoProveedorDatos.Existe(codigoSubproyecto, codigoProveedor);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (!asignado)
        {
            throw new NegocioException("El proveedor no está asignado a este subproyecto. Asígnelo primero en Proyectos, en los subproyectos.");
        }
    }

    // La categoría debe existir, estar activa y ser de tipo Egreso.
    private void ValidarCategoria(int codigoCategoria)
    {
        Categoria? categoria;
        try
        {
            categoria = _categoriaDatos.ObtenerPorCodigo(codigoCategoria);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (categoria == null)
        {
            throw new NegocioException("La categoría seleccionada no existe.");
        }
        if (categoria.Estado != Estados.Activo)
        {
            throw new NegocioException("La categoría seleccionada está inactiva.");
        }
        if (categoria.Tipo != TiposCategoria.Egreso)
        {
            throw new NegocioException("La categoría seleccionada no es de tipo Egreso.");
        }
    }

    // Saldo = presupuesto asignado al subproyecto - egresos Activos que ya tiene.
    private void ValidarSaldo(Subproyecto subproyecto, decimal monto, int? codigoEgresoExcluir)
    {
        decimal ejecutado;
        try
        {
            ejecutado = _egresoDatos.TotalPorSubproyecto(subproyecto.CodigoSubproyecto, codigoEgresoExcluir);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        decimal saldo = subproyecto.PresupuestoAsignado - ejecutado;
        if (monto > saldo)
        {
            throw new NegocioException("El monto supera el saldo disponible del subproyecto ("
                + Formato.Monto(saldo) + ").");
        }
    }

    // Busca el egreso actual (para comparar su estado y auditar con su proyecto).
    private Egreso BuscarExistente(int codigoEgreso)
    {
        Egreso? existente;
        try
        {
            existente = _egresoDatos.ObtenerPorCodigo(codigoEgreso);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (existente == null)
        {
            throw new NegocioException("El egreso ya no existe.");
        }

        return existente;
    }
}