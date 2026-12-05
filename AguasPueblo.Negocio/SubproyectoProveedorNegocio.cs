using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas para asignar y quitar proveedores de un subproyecto.
/// </summary>
public class SubproyectoProveedorNegocio
{
    private readonly SubproyectoProveedorDatos _datos = new SubproyectoProveedorDatos();
    private readonly SubproyectoDatos _subproyectoDatos = new SubproyectoDatos();
    private readonly ProveedorDatos _proveedorDatos = new ProveedorDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // Asigna un proveedor a un subproyecto Activo. El proveedor debe estar Activo y no repetirse.
    /// <summary>
    /// Asigna un proveedor Activo a un subproyecto y lo audita.
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <param name="codigoProveedor">Código del proveedor.</param>
    public void Agregar(int codigoSubproyecto, int codigoProveedor)
    {
        Usuario usuario = ValidarPermiso();

        if (codigoSubproyecto <= 0)
        {
            throw new NegocioException("Seleccione un subproyecto.");
        }
        if (codigoProveedor <= 0)
        {
            throw new NegocioException("Seleccione el proveedor.");
        }

        Subproyecto subproyecto = BuscarSubproyecto(codigoSubproyecto);
        if (subproyecto.Estado != Estados.Activo)
        {
            throw new NegocioException("Solo se asignan proveedores a un subproyecto activo.");
        }

        ValidarProveedor(codigoProveedor);

        bool yaExiste;
        try
        {
            yaExiste = _datos.Existe(codigoSubproyecto, codigoProveedor);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (yaExiste)
        {
            throw new NegocioException("El proveedor ya está asignado a este subproyecto.");
        }

        try
        {
            _datos.Agregar(codigoSubproyecto, codigoProveedor);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.AsignarProveedor,
            AuditoriaNegocio.Modulos.Subproyectos,
            subproyecto.CodigoProyecto);
    }

    // Quita un proveedor del subproyecto. No se puede si ya tiene egresos activos ahí.
    /// <summary>
    /// Quita el proveedor del subproyecto si no tiene egresos y lo audita.
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <param name="codigoProveedor">Código del proveedor.</param>
    public void Quitar(int codigoSubproyecto, int codigoProveedor)
    {
        Usuario usuario = ValidarPermiso();

        if (codigoSubproyecto <= 0)
        {
            throw new NegocioException("Seleccione un subproyecto.");
        }
        if (codigoProveedor <= 0)
        {
            throw new NegocioException("Seleccione el proveedor que desea quitar.");
        }

        Subproyecto subproyecto = BuscarSubproyecto(codigoSubproyecto);

        int egresos;
        try
        {
            egresos = _datos.ContarEgresos(codigoSubproyecto, codigoProveedor);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (egresos > 0)
        {
            throw new NegocioException("No puede quitar un proveedor que ya tiene egresos en este subproyecto.");
        }

        int filas;
        try
        {
            filas = _datos.Quitar(codigoSubproyecto, codigoProveedor);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El proveedor no estaba asignado a este subproyecto.");
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.QuitarProveedor,
            AuditoriaNegocio.Modulos.Subproyectos,
            subproyecto.CodigoProyecto);
    }

    // Proveedores asignados a un subproyecto. Consultar no se audita.
    /// <summary>
    /// Lista los proveedores asignados a un subproyecto.
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Proveedor> Listar(int codigoSubproyecto)
    {
        ValidarPermiso();

        try
        {
            return _datos.Listar(codigoSubproyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Solo Gerente y Contador gestionan subproyectos. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        return Permisos.ExigirGestion(OpcionMenu.Proyectos, "No tiene permiso para gestionar los proveedores de un subproyecto.");
    }

    // El subproyecto debe existir.
    private Subproyecto BuscarSubproyecto(int codigoSubproyecto)
    {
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
            throw new NegocioException("El subproyecto ya no existe.");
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
}