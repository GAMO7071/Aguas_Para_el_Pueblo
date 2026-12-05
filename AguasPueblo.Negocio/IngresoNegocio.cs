using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de los ingresos (CU-06 a CU-09).
/// </summary>
public class IngresoNegocio
{
    private readonly IngresoDatos _ingresoDatos = new IngresoDatos();
    private readonly ProyectoDatos _proyectoDatos = new ProyectoDatos();
    private readonly CategoriaDatos _categoriaDatos = new CategoriaDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-06: registra un ingreso. El monto llega como texto. Devuelve el código nuevo.
    /// <summary>
    /// Valida los datos del ingreso, aplica las reglas de negocio y lo registra. Se audita la acción.
    /// </summary>
    /// <param name="ingreso">Ingreso.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Ingreso ingreso, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();
        Ingreso limpio = ValidarYLimpiar(ingreso, textoMonto);

        int codigo;
        try
        {
            codigo = _ingresoDatos.Insertar(limpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.RegistrarIngreso,
            AuditoriaNegocio.Modulos.Ingresos,
            limpio.CodigoProyecto);

        return codigo;
    }

    // CU-07: modifica un ingreso Activo.
    /// <summary>
    /// Valida y guarda los cambios del ingreso. Se audita la acción.
    /// </summary>
    /// <param name="ingreso">Ingreso.</param>
    /// <param name="textoMonto">Monto tal como lo escribió el usuario.</param>
    public void Modificar(Ingreso ingreso, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();

        if (ingreso.CodigoIngreso <= 0)
        {
            throw new NegocioException("Seleccione un ingreso para modificar.");
        }

        Ingreso existente = BuscarExistente(ingreso.CodigoIngreso);
        if (existente.Estado != Estados.Activo)
        {
            throw new NegocioException("No puede modificar un ingreso anulado. Reactívelo primero.");
        }

        Ingreso limpio = ValidarYLimpiar(ingreso, textoMonto);
        limpio.CodigoIngreso = ingreso.CodigoIngreso;

        int filas;
        try
        {
            filas = _ingresoDatos.Modificar(limpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El ingreso ya no existe.");
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.ModificarIngreso,
            AuditoriaNegocio.Modulos.Ingresos,
            limpio.CodigoProyecto);
    }

    // CU-09: "eliminar" un ingreso es anularlo (Inactivo). También se puede reactivar.
    /// <summary>
    /// Cambia el estado del ingreso (Activo, Inactivo o Finalizado) tras comprobar las reglas. Se audita la acción.
    /// </summary>
    /// <param name="codigoIngreso">Código del ingreso.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    public void CambiarEstado(int codigoIngreso, string estado)
    {
        Usuario usuario = ValidarPermiso();

        if (estado != Estados.Activo && estado != Estados.Inactivo)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        Ingreso existente = BuscarExistente(codigoIngreso);

        int filas;
        try
        {
            filas = _ingresoDatos.CambiarEstado(codigoIngreso, estado);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El ingreso ya no existe.");
        }

        string accion;
        if (estado == Estados.Activo)
        {
            accion = AuditoriaNegocio.Acciones.ReactivarIngreso;
        }
        else
        {
            accion = AuditoriaNegocio.Acciones.AnularIngreso;
        }

        _auditoria.Registrar(usuario.CodigoUsuario, accion,
            AuditoriaNegocio.Modulos.Ingresos, existente.CodigoProyecto);
    }

    // CU-08: historial de ingresos (de un proyecto o de todos). Consultar no se audita.
    /// <summary>
    /// Lista los ingresos según los filtros; los filtros se limpian antes de consultar.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Ingreso> Listar(int? codigoProyecto, string? texto, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Validador.Vacio(texto);
        string? estadoLimpio = Validador.Vacio(estado);

        try
        {
            return _ingresoDatos.Listar(codigoProyecto, textoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    /// <summary>
    /// Obtiene el ingreso por su código.
    /// </summary>
    /// <param name="codigoIngreso">Código del ingreso.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Ingreso? ObtenerPorCodigo(int codigoIngreso)
    {
        ValidarPermiso();

        try
        {
            return _ingresoDatos.ObtenerPorCodigo(codigoIngreso);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Solo Gerente y Contador gestionan ingresos. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        return Permisos.ExigirGestion(OpcionMenu.Ingresos, "No tiene permiso para gestionar ingresos.");
    }

    // Valida todos los datos y devuelve una copia limpia.
    private Ingreso ValidarYLimpiar(Ingreso ingreso, string textoMonto)
    {
        if (ingreso.Fecha == DateTime.MinValue)
        {
            throw new NegocioException("Seleccione la fecha del ingreso.");
        }

        if (ingreso.CodigoProyecto <= 0)
        {
            throw new NegocioException("Seleccione el proyecto del ingreso.");
        }
        ValidarProyecto(ingreso.CodigoProyecto);

        if (ingreso.CodigoCategoria <= 0)
        {
            throw new NegocioException("Seleccione la categoría del ingreso.");
        }
        ValidarCategoria(ingreso.CodigoCategoria);

        decimal monto = Validador.MontoConMinimo(textoMonto, Validador.MontoMinimoPermitido);
        string formaPago = Validador.FormaPago(ingreso.FormaPago);

        string? descripcion = Validador.TextoOpcional(ingreso.Descripcion, 255,
            "La descripción no puede tener más de 255 caracteres.");

        Ingreso limpio = new Ingreso();
        limpio.Fecha = ingreso.Fecha;
        limpio.Descripcion = descripcion;
        limpio.CodigoProyecto = ingreso.CodigoProyecto;
        limpio.CodigoCategoria = ingreso.CodigoCategoria;
        limpio.Monto = monto;
        limpio.FormaPago = formaPago;
        return limpio;
    }

    // El proyecto debe existir y estar activo.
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

    // La categoría debe existir, estar activa y ser de tipo Ingreso.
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
        if (categoria.Tipo != TiposCategoria.Ingreso)
        {
            throw new NegocioException("La categoría seleccionada no es de tipo Ingreso.");
        }
    }

    // Busca el ingreso actual (para comparar su estado y auditar con su proyecto).
    private Ingreso BuscarExistente(int codigoIngreso)
    {
        Ingreso? existente;
        try
        {
            existente = _ingresoDatos.ObtenerPorCodigo(codigoIngreso);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (existente == null)
        {
            throw new NegocioException("El ingreso ya no existe.");
        }

        return existente;
    }
}