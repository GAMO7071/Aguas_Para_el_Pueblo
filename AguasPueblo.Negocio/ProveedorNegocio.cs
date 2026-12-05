using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de los proveedores (CU-14).
/// </summary>
public class ProveedorNegocio
{
    private readonly ProveedorDatos _proveedorDatos = new ProveedorDatos();
    private readonly AuditoriaNegocio _auditoriaNegocio = new AuditoriaNegocio();

    // CU-14: solo Gerente y Contador gestionan proveedores. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        Usuario? usuario = Sesion.UsuarioActual;

        if (usuario == null)
        {
            throw new NegocioException("No tiene permiso para gestionar proveedores.");
        }
        bool puede = Permisos.PuedeGestionar(usuario.Perfil, OpcionMenu.Proveedores);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para gestionar proveedores.");
        }

        return usuario;
    }

    /// <summary>
    /// Valida los datos del proveedor, aplica las reglas de negocio y lo registra. Se audita la acción.
    /// </summary>
    /// <param name="proveedor">Proveedor.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Proveedor proveedor)
    {
        Usuario usuario = ValidarPermiso();
        Proveedor limpio = ValidarYLimpiar(proveedor);

        int codigo;
        try
        {
            codigo = _proveedorDatos.Insertar(limpio);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        _auditoriaNegocio.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.CrearProveedor,
            AuditoriaNegocio.Modulos.Proveedores);

        return codigo;
    }

    /// <summary>
    /// Valida y guarda los cambios del proveedor. Se audita la acción.
    /// </summary>
    /// <param name="proveedor">Proveedor.</param>
    public void Modificar(Proveedor proveedor)
    {
        Usuario usuario = ValidarPermiso();

        if (proveedor.CodigoProveedor <= 0)
        {
            throw new NegocioException("Seleccione un proveedor para modificar.");
        }

        Proveedor limpio = ValidarYLimpiar(proveedor);
        limpio.CodigoProveedor = proveedor.CodigoProveedor;

        int filas;
        try
        {
            filas = _proveedorDatos.Modificar(limpio);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El proveedor ya no existe.");
        }

        _auditoriaNegocio.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.ModificarProveedor,
            AuditoriaNegocio.Modulos.Proveedores);
    }

    // Desactiva o reactiva un proveedor según el estado que reciba.
    /// <summary>
    /// Cambia el estado del proveedor (Activo, Inactivo o Finalizado) tras comprobar las reglas. Se audita la acción.
    /// </summary>
    /// <param name="codigoProveedor">Código del proveedor.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    public void CambiarEstado(int codigoProveedor, string estado)
    {
        Usuario usuario = ValidarPermiso();

        if (estado != Estados.Activo && estado != Estados.Inactivo)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        int filas;
        try
        {
            filas = _proveedorDatos.CambiarEstado(codigoProveedor, estado);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El proveedor ya no existe.");
        }

        string accion;
        if (estado == Estados.Activo)
        {
            accion = AuditoriaNegocio.Acciones.ReactivarProveedor;
        }
        else
        {
            accion = AuditoriaNegocio.Acciones.DesactivarProveedor;
        }

        _auditoriaNegocio.Registrar(usuario.CodigoUsuario, accion, AuditoriaNegocio.Modulos.Proveedores);
    }

    // Consultar no se audita.
    /// <summary>
    /// Lista los proveedores según los filtros; los filtros se limpian antes de consultar.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Proveedor> Listar(string? texto, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Validador.Vacio(texto);
        string? estadoLimpio = Validador.Vacio(estado);

        try
        {
            return _proveedorDatos.Listar(textoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    /// <summary>
    /// Obtiene el proveedor por su código.
    /// </summary>
    /// <param name="codigoProveedor">Código del proveedor.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Proveedor? ObtenerPorCodigo(int codigoProveedor)
    {
        ValidarPermiso();

        try
        {
            return _proveedorDatos.ObtenerPorCodigo(codigoProveedor);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Valida los datos y devuelve una copia limpia (sin espacios sobrantes, vacíos como null).
    private static Proveedor ValidarYLimpiar(Proveedor proveedor)
    {
        string nombre = Validador.NombrePersona(proveedor.Nombre,
            "Ingrese el nombre del proveedor.", 100,
            "El nombre no puede tener más de 100 caracteres.");

        string rtn = Validador.Rtn(proveedor.RTN);

        string telefono = Validador.TelefonoObligatorio(proveedor.Telefono,
            "Ingrese el teléfono del proveedor.");

        string? email = Validador.CorreoOpcional(proveedor.Email);

        Proveedor limpio = new Proveedor();
        limpio.Nombre = nombre;
        limpio.RTN = rtn;
        limpio.Telefono = telefono;
        limpio.Email = email;
        return limpio;
    }

    // En proveedores lo único repetible que la base rechaza es el RTN.
    private static NegocioException Traducir(DatosException ex)
    {
        if (ex.Tipo == TipoErrorDatos.Duplicado)
        {
            return new NegocioException("Ya existe un proveedor con ese RTN.", ex);
        }
        return NegocioException.Desde(ex);
    }
}