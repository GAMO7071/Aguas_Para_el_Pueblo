using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de los proyectos (CU-16, CU-17, CU-22 y CU-23).
/// </summary>
public class ProyectoNegocio
{
    private readonly ProyectoDatos _proyectoDatos = new ProyectoDatos();
    private readonly UsuarioDatos _usuarioDatos = new UsuarioDatos();
    private readonly SubproyectoDatos _subproyectoDatos = new SubproyectoDatos();
    private readonly CategoriaDatos _categoriaDatos = new CategoriaDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-16: crea el proyecto, agrega al responsable a Detalle_Proyecto y devuelve el código nuevo.
    /// <summary>
    /// Valida los datos del proyecto, aplica las reglas de negocio y lo registra. Se audita la acción.
    /// </summary>
    /// <param name="proyecto">Proyecto.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Proyecto proyecto)
    {
        Usuario usuario = ValidarPermiso();
        Proyecto limpio = ValidarYLimpiar(proyecto);

        int codigo;
        try
        {
            codigo = _proyectoDatos.Insertar(limpio);
            _proyectoDatos.AgregarUsuario(limpio.CodigoUsuario, codigo);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.CrearProyecto,
            AuditoriaNegocio.Modulos.Proyectos,
            codigo);

        return codigo;
    }

    // CU-17: modifica el proyecto. Si cambió el responsable, el nuevo también se agrega a Detalle_Proyecto.
    /// <summary>
    /// Valida y guarda los cambios del proyecto. Se audita la acción.
    /// </summary>
    /// <param name="proyecto">Proyecto.</param>
    public void Modificar(Proyecto proyecto)
    {
        Usuario usuario = ValidarPermiso();

        if (proyecto.CodigoProyecto <= 0)
        {
            throw new NegocioException("Seleccione un proyecto para modificar.");
        }

        Proyecto limpio = ValidarYLimpiar(proyecto);
        limpio.CodigoProyecto = proyecto.CodigoProyecto;

        ValidarFechaContraSubproyectos(proyecto.CodigoProyecto, limpio.Fecha);

        int filas;
        try
        {
            filas = _proyectoDatos.Modificar(limpio);
            if (filas > 0)
            {
                _proyectoDatos.AgregarUsuario(limpio.CodigoUsuario, limpio.CodigoProyecto);
            }
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El proyecto ya no existe.");
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.ModificarProyecto,
            AuditoriaNegocio.Modulos.Proyectos,
            limpio.CodigoProyecto);
    }

    // CU-23: "eliminar" un proyecto es cambiarle el estado. Solo el Gerente lo desactiva.
    // Un proyecto no se desactiva ni se finaliza mientras tenga subproyectos Activos.
    /// <summary>
    /// Cambia el estado del proyecto (Activo, Inactivo o Finalizado) tras comprobar las reglas. Se audita la acción.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    public void CambiarEstado(int codigoProyecto, string estado)
    {
        Usuario usuario = ValidarPermiso();

        if (estado != Estados.Activo && estado != Estados.Inactivo && estado != Estados.Finalizado)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        if (estado == Estados.Inactivo)
        {
            bool puedeDesactivar = Permisos.PuedeEliminarProyectos(usuario.Perfil);
            if (!puedeDesactivar)
            {
                throw new NegocioException("Solo el Gerente puede desactivar un proyecto.");
            }
        }

        if (estado == Estados.Inactivo || estado == Estados.Finalizado)
        {
            ValidarSinSubproyectosActivos(codigoProyecto, estado);
        }

        int filas;
        try
        {
            filas = _proyectoDatos.CambiarEstado(codigoProyecto, estado);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El proyecto ya no existe.");
        }

        string accion;
        if (estado == Estados.Activo)
        {
            accion = AuditoriaNegocio.Acciones.ReactivarProyecto;
        }
        else if (estado == Estados.Inactivo)
        {
            accion = AuditoriaNegocio.Acciones.DesactivarProyecto;
        }
        else
        {
            accion = AuditoriaNegocio.Acciones.FinalizarProyecto;
        }

        _auditoria.Registrar(usuario.CodigoUsuario, accion,
            AuditoriaNegocio.Modulos.Proyectos, codigoProyecto);
    }

    // La fecha del proyecto no puede quedar después de la fecha de alguno de sus subproyectos
    // (un subproyecto no puede haber empezado antes que el proyecto).
    private void ValidarFechaContraSubproyectos(int codigoProyecto, DateTime fechaProyecto)
    {
        List<Subproyecto> subproyectos;
        try
        {
            subproyectos = _subproyectoDatos.Listar(codigoProyecto, null, null);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        bool hayAlguno = false;
        DateTime masAntigua = DateTime.MinValue;
        foreach (Subproyecto subproyecto in subproyectos)
        {
            if (!hayAlguno || subproyecto.Fecha < masAntigua)
            {
                masAntigua = subproyecto.Fecha;
                hayAlguno = true;
            }
        }

        if (hayAlguno && fechaProyecto.Date > masAntigua.Date)
        {
            throw new NegocioException("La fecha del proyecto no puede ser posterior a la de su subproyecto más antiguo ("
                + masAntigua.ToString("dd/MM/yyyy") + ").");
        }
    }

    // Si el proyecto tiene subproyectos Activos, no se puede desactivar ni finalizar.
    private void ValidarSinSubproyectosActivos(int codigoProyecto, string estado)
    {
        int activos;
        try
        {
            activos = _proyectoDatos.ContarSubproyectosActivos(codigoProyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (activos > 0)
        {
            string accion;
            if (estado == Estados.Finalizado)
            {
                accion = "finalizar";
            }
            else
            {
                accion = "desactivar";
            }

            throw new NegocioException("No se puede " + accion
                + " el proyecto porque tiene " + activos.ToString()
                + " subproyecto(s) activo(s). Finalice o desactive primero sus subproyectos.");
        }
    }

    // CU-22: consultar proyectos. Consultar no se audita.
    /// <summary>
    /// Lista los proyectos según los filtros; los filtros se limpian antes de consultar.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Proyecto> Listar(string? texto, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Validador.Vacio(texto);
        string? estadoLimpio = Validador.Vacio(estado);

        try
        {
            return _proyectoDatos.Listar(textoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    /// <summary>
    /// Obtiene el proyecto por su código.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Proyecto? ObtenerPorCodigo(int codigoProyecto)
    {
        ValidarPermiso();

        try
        {
            return _proyectoDatos.ObtenerPorCodigo(codigoProyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Solo Gerente y Contador gestionan proyectos. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        return Permisos.ExigirGestion(OpcionMenu.Proyectos, "No tiene permiso para gestionar proyectos.");
    }

    // Valida los datos y devuelve una copia limpia (sin espacios sobrantes).
    private Proyecto ValidarYLimpiar(Proyecto proyecto)
    {
        string nombre = Validador.NombrePersona(proyecto.Nombre,
            "Ingrese el nombre del proyecto.", 100,
            "El nombre no puede tener más de 100 caracteres.");
        Validador.LargoMinimo(nombre, 4, "El nombre del proyecto debe tener al menos 4 caracteres.");

        string? descripcion = Validador.TextoOpcional(proyecto.Descripcion, 255,
            "La descripción no puede tener más de 255 caracteres.");

        if (proyecto.Fecha == DateTime.MinValue)
        {
            throw new NegocioException("Seleccione la fecha del proyecto.");
        }
        if (proyecto.CodigoUsuario <= 0)
        {
            throw new NegocioException("Seleccione el responsable del proyecto.");
        }
        if (proyecto.CodigoCategoria <= 0)
        {
            throw new NegocioException("Seleccione la categoría del proyecto.");
        }

        ValidarResponsable(proyecto.CodigoUsuario);
        ValidarCategoria(proyecto.CodigoCategoria);

        Proyecto limpio = new Proyecto();
        limpio.Nombre = nombre;
        limpio.Descripcion = descripcion;
        limpio.Fecha = proyecto.Fecha;
        limpio.CodigoUsuario = proyecto.CodigoUsuario;
        limpio.CodigoCategoria = proyecto.CodigoCategoria;
        return limpio;
    }

    // El responsable debe existir y estar activo.
    private void ValidarResponsable(int codigoUsuario)
    {
        Usuario? responsable;
        try
        {
            responsable = _usuarioDatos.ObtenerPorCodigo(codigoUsuario);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (responsable == null)
        {
            throw new NegocioException("El responsable seleccionado no existe.");
        }
        if (responsable.Estado != Estados.Activo)
        {
            throw new NegocioException("El responsable seleccionado está inactivo.");
        }
    }

    // La categoría debe existir, estar activa y ser de tipo Proyecto.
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
        if (categoria.Tipo != TiposCategoria.Proyecto)
        {
            throw new NegocioException("La categoría seleccionada no es de tipo Proyecto.");
        }
    }

    // En proyectos lo único repetible que la base rechaza es el nombre.
    private static NegocioException Traducir(DatosException ex)
    {
        if (ex.Tipo == TipoErrorDatos.Duplicado)
        {
            return new NegocioException("Ya existe un proyecto con ese nombre.", ex);
        }
        return NegocioException.Desde(ex);
    }
}