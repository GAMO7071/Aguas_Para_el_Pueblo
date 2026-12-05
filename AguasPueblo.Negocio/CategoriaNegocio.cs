using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de las categorías (CU-15).
/// </summary>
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

        bool puede = Permisos.PuedeGestionar(actual.Perfil, OpcionMenu.Categorias);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para gestionar categorías.");
        }

        return actual;
    }

    /// <summary>
    /// Valida los datos de la categoría, aplica las reglas de negocio y la registra. Se audita la acción.
    /// </summary>
    /// <param name="categoria">Categoría.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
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

    /// <summary>
    /// Valida y guarda los cambios de la categoría. Se audita la acción.
    /// </summary>
    /// <param name="categoria">Categoría.</param>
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
    /// <summary>
    /// Cambia el estado de la categoría (Activo, Inactivo o Finalizado) tras comprobar las reglas. Se audita la acción.
    /// </summary>
    /// <param name="codigoCategoria">Código de la categoría.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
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
    /// <summary>
    /// Lista las categorías según los filtros; los filtros se limpian antes de consultar.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="tipo">Tipo.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Categoria> Listar(string? texto, string? tipo, string? estado)
    {
        ValidarPermiso();

        string? textoLimpio = Validador.Vacio(texto);
        string? tipoLimpio = Validador.Vacio(tipo);
        string? estadoLimpio = Validador.Vacio(estado);

        try
        {
            return _categoriaDatos.Listar(textoLimpio, tipoLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    /// <summary>
    /// Obtiene la categoría por su código.
    /// </summary>
    /// <param name="codigoCategoria">Código de la categoría.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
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
        string nombre = Validador.NombrePersona(categoria.Nombre,
            "Ingrese el nombre de la categoría.", 100,
            "El nombre no puede tener más de 100 caracteres.");
        Validador.LargoMinimo(nombre, 4, "El nombre de la categoría debe tener al menos 4 caracteres.");

        string tipo = "";
        if (categoria.Tipo != null)
        {
            tipo = categoria.Tipo.Trim();
        }
        if (tipo != TiposCategoria.Ingreso && tipo != TiposCategoria.Egreso && tipo != TiposCategoria.Proyecto)
        {
            throw new NegocioException("Seleccione el tipo de la categoría.");
        }

        string? descripcion = Validador.TextoOpcional(categoria.Descripcion, 255,
            "La descripción no puede tener más de 255 caracteres.");

        Categoria limpia = new Categoria();
        limpia.Nombre = nombre;
        limpia.Tipo = tipo;
        limpia.Descripcion = descripcion;
        return limpia;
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