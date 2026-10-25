using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

public class ProyectoNegocio
{
    private readonly ProyectoDatos _proyectoDatos = new ProyectoDatos();
    private readonly UsuarioDatos _usuarioDatos = new UsuarioDatos();
    private readonly CategoriaDatos _categoriaDatos = new CategoriaDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-16: crea el proyecto, agrega al responsable a Detalle_Proyecto y devuelve el código nuevo.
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
    public void Modificar(Proyecto proyecto)
    {
        Usuario usuario = ValidarPermiso();

        if (proyecto.CodigoProyecto <= 0)
        {
            throw new NegocioException("Seleccione un proyecto para modificar.");
        }

        Proyecto limpio = ValidarYLimpiar(proyecto);
        limpio.CodigoProyecto = proyecto.CodigoProyecto;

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

    // CU-22: consultar proyectos. Consultar no se audita.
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
        Usuario? actual = Sesion.UsuarioActual;

        if (actual == null)
        {
            throw new NegocioException("No tiene permiso para gestionar proyectos.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Proyectos);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para gestionar proyectos.");
        }

        return actual;
    }

    // Valida los datos y devuelve una copia limpia (sin espacios sobrantes).
    private Proyecto ValidarYLimpiar(Proyecto proyecto)
    {
        string nombre = Validador.TextoObligatorio(proyecto.Nombre,
            "Ingrese el nombre del proyecto.", 100,
            "El nombre no puede tener más de 100 caracteres.");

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