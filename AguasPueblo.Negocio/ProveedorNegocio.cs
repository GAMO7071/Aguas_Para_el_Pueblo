using System.Net.Mail;
using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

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
        if (usuario.Perfil != Perfiles.Gerente && usuario.Perfil != Perfiles.Contador)
        {
            throw new NegocioException("No tiene permiso para gestionar proveedores.");
        }

        return usuario;
    }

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
    public List<Proveedor> Listar(string? texto, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Vacio(texto);
        string? estadoLimpio = Vacio(estado);

        try
        {
            return _proveedorDatos.Listar(textoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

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
        string nombre = "";
        if (proveedor.Nombre != null)
        {
            nombre = proveedor.Nombre.Trim();
        }

        string rtn = "";
        if (proveedor.RTN != null)
        {
            rtn = proveedor.RTN.Trim();
        }

        string? telefono = Vacio(proveedor.Telefono);
        string? email = Vacio(proveedor.Email);

        if (nombre == "")
        {
            throw new NegocioException("Ingrese el nombre del proveedor.");
        }
        if (nombre.Length > 100)
        {
            throw new NegocioException("El nombre no puede tener más de 100 caracteres.");
        }
        if (rtn == "")
        {
            throw new NegocioException("Ingrese el RTN del proveedor.");
        }
        if (rtn.Length > 20)
        {
            throw new NegocioException("El RTN no puede tener más de 20 caracteres.");
        }
        if (telefono != null && telefono.Length > 15)
        {
            throw new NegocioException("El teléfono no puede tener más de 15 caracteres.");
        }
        if (email != null)
        {
            if (email.Length > 100)
            {
                throw new NegocioException("El correo no puede tener más de 100 caracteres.");
            }

            MailAddress? direccion;
            bool formatoValido = MailAddress.TryCreate(email, out direccion);
            if (!formatoValido)
            {
                throw new NegocioException("El correo electrónico no tiene un formato válido.");
            }
        }

        Proveedor limpio = new Proveedor();
        limpio.Nombre = nombre;
        limpio.RTN = rtn;
        limpio.Telefono = telefono;
        limpio.Email = email;
        return limpio;
    }

    // Texto vacío o con solo espacios = null.
    private static string? Vacio(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return null;
        }

        string limpio = texto.Trim();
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