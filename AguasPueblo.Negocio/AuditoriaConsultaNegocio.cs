using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

public class AuditoriaConsultaNegocio
{
    private readonly AuditoriaConsultaDatos _auditoriaConsultaDatos = new AuditoriaConsultaDatos();

    // Consulta el historial con filtros. Un código en 0 o un texto vacío significa "sin filtro".
    public List<RegistroAuditoria> Listar(DateTime? desde, DateTime? hasta, int codigoUsuario,
        int codigoProyecto, string? modulo, string? texto)
    {
        Usuario? actual = Sesion.UsuarioActual;
        if (actual == null)
        {
            throw new NegocioException("Debe iniciar sesión.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Auditoria);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para consultar la auditoría.");
        }

        if (desde != null && hasta != null)
        {
            if (desde.Value > hasta.Value)
            {
                throw new NegocioException("La fecha inicial no puede ser mayor que la fecha final.");
            }
        }

        string? textoLimpio = Validador.TextoOpcional(texto, 100,
            "La búsqueda no puede tener más de 100 caracteres.");

        string? moduloLimpio = Validador.Vacio(modulo);

        int? usuarioFiltro = null;
        if (codigoUsuario > 0)
        {
            usuarioFiltro = codigoUsuario;
        }

        int? proyectoFiltro = null;
        if (codigoProyecto > 0)
        {
            proyectoFiltro = codigoProyecto;
        }

        try
        {
            return _auditoriaConsultaDatos.Listar(desde, hasta, usuarioFiltro, proyectoFiltro,
                moduloLimpio, textoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }
}