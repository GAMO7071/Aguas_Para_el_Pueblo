using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

public class CategoriaNegocio
{
    private readonly CategoriaDatos _categoriaDatos = new CategoriaDatos();
    private readonly AuditoriaNegocio _auditoriaNegocio = new AuditoriaNegocio();

    // CU-15: solo Gerente y Contador gestionan categorías. Devuelve el usuario de la sesión.
    private static Usuario ValidarPermiso()
    {
        Usuario? actual = Sesion.UsuarioActual;

        if (actual == null)
        {
            throw new NegocioException("No tiene permiso para gestionar categorías.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Categorias);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para gestionar categorías.");
        }

        return actual;
    }

    public int Insertar(Categoria categoria)
    {
        Usuario actual = ValidarPermiso();
        Categoria limpia = ValidarYLimpiar(categoria);

        int codigo;
        try
        {
            codigo = _categoriaDatos.Insertar(limpia);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        _auditoriaNegocio.Registrar(actual.CodigoUsuario,
            AuditoriaNegocio.Acciones.CrearCategoria,
            AuditoriaNegocio.Modulos.Categorias);

        return codigo;
    }

    public void Modificar(Categoria categoria)
    {
        Usuario actual = ValidarPermiso();

        if (categoria.CodigoCategoria <= 0)
        {
            throw new NegocioException("Seleccione una categoría para modificar.");
        }

        Categoria limpia = ValidarYLimpiar(categoria);
        limpia.CodigoCategoria = categoria.CodigoCategoria;

        int filas;
        try
        {
            filas = _categoriaDatos.Modificar(limpia);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("La categoría ya no existe.");
        }

        _auditoriaNegocio.Registrar(actual.CodigoUsuario,
            AuditoriaNegocio.Acciones.ModificarCategoria,
            AuditoriaNegocio.Modulos.Categorias);
    }

    // Desactiva o reactiva una categoría según el estado que reciba.
    public void CambiarEstado(int codigoCategoria, string estado)
    {
        Usuario actual = ValidarPermiso();

        if (estado != Estados.Activo && estado != Estados.Inactivo)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        int filas;
        try
        {
            filas = _categoriaDatos.CambiarEstado(codigoCategoria, estado);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("La categoría ya no existe.");
        }

        string accion;
        if (estado == Estados.Activo)
        {
            accion = AuditoriaNegocio.Acciones.ReactivarCategoria;
        }
        else
        {
            accion = AuditoriaNegocio.Acciones.DesactivarCategoria;
        }

        _auditoriaNegocio.Registrar(actual.CodigoUsuario, accion, AuditoriaNegocio.Modulos.Categorias);
    }

    // Consultar no se audita.
    public List<Categoria> Listar(string? texto, string? tipo, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Vacio(texto);
        string? tipoLimpio = Vacio(tipo);
        string? estadoLimpio = Vacio(estado);

        try
        {
            return _categoriaDatos.Listar(textoLimpio, tipoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    public Categoria? ObtenerPorCodigo(int codigoCategoria)
    {
        ValidarPermiso();

        try
        {
            return _categoriaDatos.ObtenerPorCodigo(codigoCategoria);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Valida los datos y devuelve una copia limpia (sin espacios sobrantes, vacíos como null).
    private static Categoria ValidarYLimpiar(Categoria categoria)
    {
        string nombre = "";
        if (categoria.Nombre != null)
        {
            nombre = categoria.Nombre.Trim();
        }

        string tipo = "";
        if (categoria.Tipo != null)
        {
            tipo = categoria.Tipo.Trim();
        }

        string? descripcion = Vacio(categoria.Descripcion);

        if (nombre == "")
        {
            throw new NegocioException("Ingrese el nombre de la categoría.");
        }
        if (nombre.Length > 100)
        {
            throw new NegocioException("El nombre no puede tener más de 100 caracteres.");
        }
        if (tipo != TiposCategoria.Ingreso && tipo != TiposCategoria.Egreso && tipo != TiposCategoria.Proyecto)
        {
            throw new NegocioException("Seleccione el tipo de la categoría.");
        }
        if (descripcion != null && descripcion.Length > 255)
        {
            throw new NegocioException("La descripción no puede tener más de 255 caracteres.");
        }

        Categoria limpia = new Categoria();
        limpia.Nombre = nombre;
        limpia.Tipo = tipo;
        limpia.Descripcion = descripcion;
        return limpia;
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

    // En categorías lo único repetible que la base rechaza es el nombre.
    private static NegocioException Traducir(DatosException ex)
    {
        if (ex.Tipo == TipoErrorDatos.Duplicado)
        {
            return new NegocioException("Ya existe una categoría con ese nombre.", ex);
        }
        return NegocioException.Desde(ex);
    }
}