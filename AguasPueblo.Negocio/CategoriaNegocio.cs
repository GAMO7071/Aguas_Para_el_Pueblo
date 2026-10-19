using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

public class CategoriaNegocio
{
    private readonly CategoriaDatos _datos = new();

    private void ValidarPermiso()
    {
        var usuario = Sesion.UsuarioActual;
        if (usuario == null)
        {
            throw new NegocioException("No hay una sesión activa en el sistema.");
        }

        // Permisos definidos para CU-15: Gerente = Sí, Contador = Sí, Administrador = No
        if (usuario.Perfil == Perfiles.Administrador)
        {
            throw new NegocioException("No tiene permiso para gestionar categorías.");
        }
    }

    public List<Categoria> Listar(string? texto = null, string? tipo = null, string? estado = null)
    {
        ValidarPermiso();

        try
        {
            return _datos.Listar(texto, tipo, estado);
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
            return _datos.ObtenerPorCodigo(codigoCategoria);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    public int Insertar(Categoria categoria)
    {
        ValidarPermiso();
        ValidarDatos(categoria);

        try
        {
            int nuevoCodigo = _datos.Insertar(categoria);

            // Registrar auditoría al crear usando instancia
            new AuditoriaNegocio().Registrar(
                Sesion.UsuarioActual!.CodigoUsuario,
                AuditoriaNegocio.Acciones.CrearCategoria,
                AuditoriaNegocio.Modulos.Categorias
            );

            return nuevoCodigo;
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    public bool Modificar(Categoria categoria)
    {
        ValidarPermiso();

        if (categoria.CodigoCategoria <= 0)
        {
            throw new NegocioException("El código de la categoría no es válido.");
        }

        ValidarDatos(categoria);

        try
        {
            bool exito = _datos.Modificar(categoria);

            if (exito)
            {
                // Registrar auditoría al modificar usando instancia
                new AuditoriaNegocio().Registrar(
                    Sesion.UsuarioActual!.CodigoUsuario,
                    AuditoriaNegocio.Acciones.ModificarCategoria,
                    AuditoriaNegocio.Modulos.Categorias
                );
            }

            return exito;
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    public bool CambiarEstado(int codigoCategoria, string nuevoEstado)
    {
        ValidarPermiso();

        if (codigoCategoria <= 0)
        {
            throw new NegocioException("El código de la categoría no es válido.");
        }

        if (nuevoEstado != Estados.Activo && nuevoEstado != Estados.Inactivo)
        {
            throw new NegocioException("El estado seleccionado no es válido.");
        }

        try
        {
            bool exito = _datos.CambiarEstado(codigoCategoria, nuevoEstado);

            if (exito && nuevoEstado == Estados.Inactivo)
            {
                // Registrar auditoría al desactivar usando instancia
                new AuditoriaNegocio().Registrar(
                    Sesion.UsuarioActual!.CodigoUsuario,
                    AuditoriaNegocio.Acciones.DesactivarCategoria,
                    AuditoriaNegocio.Modulos.Categorias
                );
            }

            return exito;
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    private static void ValidarDatos(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
        {
            throw new NegocioException("El nombre de la categoría es obligatorio.");
        }

        if (categoria.Nombre.Length > 100)
        {
            throw new NegocioException("El nombre de la categoría no puede superar los 100 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(categoria.Tipo) ||
            (categoria.Tipo != TiposCategoria.Ingreso &&
             categoria.Tipo != TiposCategoria.Egreso &&
             categoria.Tipo != TiposCategoria.Proyecto))
        {
            throw new NegocioException("Debe seleccionar un tipo de categoría válido.");
        }

        if (!string.IsNullOrEmpty(categoria.Descripcion) && categoria.Descripcion.Length > 255)
        {
            throw new NegocioException("La descripción no puede superar los 255 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(categoria.Estado) ||
            (categoria.Estado != Estados.Activo && categoria.Estado != Estados.Inactivo))
        {
            throw new NegocioException("Debe seleccionar un estado válido.");
        }
    }
}