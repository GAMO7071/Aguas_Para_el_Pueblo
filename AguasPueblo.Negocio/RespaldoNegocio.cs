using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio del respaldo de la base de datos.
/// </summary>
public class RespaldoNegocio
{
    private readonly RespaldoDatos _respaldoDatos = new RespaldoDatos();
    private readonly AuditoriaNegocio _auditoriaNegocio = new AuditoriaNegocio();

    // Genera un respaldo completo de la base de datos y devuelve la ruta del archivo.
    // Solo Gerente y Administrador (los que gestionan la configuración). La restauración sigue siendo manual.
    /// <summary>
    /// Exige permiso de gestión de Configuración, genera el respaldo y lo audita. Devuelve la ruta del archivo.
    /// </summary>
    /// <returns>Texto resultante.</returns>
    public string Generar()
    {
        Usuario usuario = Permisos.ExigirGestion(OpcionMenu.Configuracion, "No tiene permiso para generar respaldos.");

        string archivo;
        try
        {
            archivo = _respaldoDatos.Generar();
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (archivo.Length == 0)
        {
            throw new NegocioException("No se pudo confirmar la creación del respaldo. Avise a quien administra la base de datos.");
        }

        _auditoriaNegocio.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.GenerarRespaldo,
            AuditoriaNegocio.Modulos.Configuracion);

        return archivo;
    }
}