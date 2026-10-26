using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

public class PresupuestoNegocio
{
    private readonly PresupuestoDatos _presupuestoDatos = new PresupuestoDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-24 Formular presupuesto. El monto llega como texto. Devuelve el código nuevo.
    public int Insertar(Presupuesto presupuesto, string textoMonto)
    {
        Usuario usuario = ValidarPermiso();
        Presupuesto limpio = ValidarYLimpiar(presupuesto, textoMonto);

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
            AuditoriaNegocio.Modulos.Presupuesto);

        return codigo;
    }

    // Modifica el presupuesto. El monto aprobado no puede quedar por debajo de lo ya asignado.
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
                + existente.TotalAsignado.ToString("N2") + ").");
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
            AuditoriaNegocio.Modulos.Presupuesto);
    }

    // Desactiva o reactiva un presupuesto. No se desactiva si tiene montos asignados.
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

        _auditoria.Registrar(usuario.CodigoUsuario, accion, AuditoriaNegocio.Modulos.Presupuesto);
    }

    // Consultar presupuestos. Calcula el disponible de cada uno. Consultar no se audita.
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

    // Solo Gerente y Contador gestionan presupuestos. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        Usuario? actual = Sesion.UsuarioActual;

        if (actual == null)
        {
            throw new NegocioException("No tiene permiso para gestionar presupuestos.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Presupuestos);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para gestionar presupuestos.");
        }

        return actual;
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

        string tipo = "";
        if (presupuesto.Tipo != null)
        {
            tipo = presupuesto.Tipo.Trim();
        }
        if (tipo != FormasPago.Efectivo && tipo != FormasPago.Transferencia
            && tipo != FormasPago.Cheque && tipo != FormasPago.Deposito)
        {
            throw new NegocioException("Seleccione un tipo de presupuesto válido.");
        }

        decimal monto = Validador.Monto(textoMonto, true);

        string? motivo = Validador.TextoOpcional(presupuesto.Motivo, 255,
            "El motivo no puede tener más de 255 caracteres.");

        Presupuesto limpio = new Presupuesto();
        limpio.Fecha = presupuesto.Fecha;
        limpio.Tipo = tipo;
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
}