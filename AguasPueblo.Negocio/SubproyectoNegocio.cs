using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

public class SubproyectoNegocio
{
    private readonly SubproyectoDatos _subproyectoDatos = new SubproyectoDatos();
    private readonly ProyectoDatos _proyectoDatos = new ProyectoDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    private readonly PresupuestoDatos _presupuestoDatos = new PresupuestoDatos();

    // CU-18: agrega un subproyecto a un proyecto activo. Devuelve el código nuevo.
    public int Insertar(Subproyecto subproyecto)
    {
        Usuario usuario = ValidarPermiso();
        Subproyecto limpio = ValidarYLimpiar(subproyecto);

        if (subproyecto.CodigoProyecto <= 0)
        {
            throw new NegocioException("Seleccione el proyecto del subproyecto.");
        }
        ValidarProyecto(subproyecto.CodigoProyecto);
        limpio.CodigoProyecto = subproyecto.CodigoProyecto;

        int codigo;
        try
        {
            codigo = _subproyectoDatos.Insertar(limpio);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.CrearSubproyecto,
            AuditoriaNegocio.Modulos.Subproyectos,
            limpio.CodigoProyecto);

        return codigo;
    }

    // CU-19: modifica nombre, fecha y descripción. El proyecto y el presupuesto no cambian aquí.
    public void Modificar(Subproyecto subproyecto)
    {
        Usuario usuario = ValidarPermiso();

        if (subproyecto.CodigoSubproyecto <= 0)
        {
            throw new NegocioException("Seleccione un subproyecto para modificar.");
        }

        Subproyecto limpio = ValidarYLimpiar(subproyecto);
        limpio.CodigoSubproyecto = subproyecto.CodigoSubproyecto;

        Subproyecto existente = BuscarExistente(subproyecto.CodigoSubproyecto);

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
    }

    // CU-21: "eliminar" un subproyecto es cambiarle el estado (Inactivo o Finalizado).
    public void CambiarEstado(int codigoSubproyecto, string estado)
    {
        Usuario usuario = ValidarPermiso();

        if (estado != Estados.Activo && estado != Estados.Inactivo && estado != Estados.Finalizado)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        Subproyecto existente = BuscarExistente(codigoSubproyecto);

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

    // CU-24 Asignar presupuesto a un subproyecto activo. Reemplaza la asignación anterior.
    // codigoPresupuesto = null quita el presupuesto del subproyecto.
    public void AsignarPresupuesto(int codigoSubproyecto, int? codigoPresupuesto, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();

        Subproyecto existente = BuscarExistente(codigoSubproyecto);

        decimal monto = 0;
        if (codigoPresupuesto != null)
        {
            if (existente.Estado != Estados.Activo)
            {
                throw new NegocioException("Solo se puede asignar presupuesto a un subproyecto activo.");
            }

            monto = Validador.Monto(textoMonto, false);

            Presupuesto? presupuesto;
            try
            {
                presupuesto = _presupuestoDatos.ObtenerPorCodigo(codigoPresupuesto.Value);
            }
            catch (DatosException ex)
            {
                throw NegocioException.Desde(ex);
            }

            if (presupuesto == null)
            {
                throw new NegocioException("El presupuesto seleccionado no existe.");
            }
            if (presupuesto.Estado != Estados.Activo)
            {
                throw new NegocioException("El presupuesto seleccionado está inactivo.");
            }

            // Lo que ya tiene este subproyecto en ese presupuesto se libera al reemplazarlo.
            decimal otrosAsignados = presupuesto.TotalAsignado;
            if (existente.CodigoPresupuesto == codigoPresupuesto && existente.Estado != Estados.Inactivo)
            {
                otrosAsignados = otrosAsignados - existente.PresupuestoAsignado;
            }

            decimal disponible = presupuesto.MontoAprobado - otrosAsignados;
            if (monto > disponible)
            {
                throw new NegocioException("El monto supera el presupuesto disponible ("
                    + disponible.ToString("N2") + ").");
            }
        }

        int filas;
        try
        {
            filas = _subproyectoDatos.AsignarPresupuesto(codigoSubproyecto, codigoPresupuesto, monto);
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
        Usuario? actual = Sesion.UsuarioActual;

        if (actual == null)
        {
            throw new NegocioException("No tiene permiso para gestionar subproyectos.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Proyectos);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para gestionar subproyectos.");
        }

        return actual;
    }

    // Valida nombre, descripción y fecha. Devuelve una copia limpia (sin espacios sobrantes).
    private static Subproyecto ValidarYLimpiar(Subproyecto subproyecto)
    {
        string nombre = Validador.TextoObligatorio(subproyecto.Nombre,
            "Ingrese el nombre del subproyecto.", 100,
            "El nombre no puede tener más de 100 caracteres.");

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