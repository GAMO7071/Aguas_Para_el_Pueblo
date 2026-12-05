using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de la configuración del sistema.
/// </summary>
public class ConfiguracionNegocio
{
    private readonly ConfiguracionDatos _configuracionDatos = new ConfiguracionDatos();

    // Devuelve la configuración actual.
    /// <summary>
    /// Obtiene la configuración vigente; si no existe devuelve los valores por defecto.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    public Configuracion Obtener()
    {
        ValidarPermiso();

        Configuracion? configuracion;
        try
        {
            configuracion = _configuracionDatos.Obtener();
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (configuracion == null)
        {
            throw new NegocioException("No se encontró la configuración del sistema. Avise a quien administra la base de datos.");
        }

        return configuracion;
    }

    // Guarda los cambios de la configuración. La pantalla de Configuración no se audita.
    /// <summary>
    /// Valida y guarda la configuración (solo con permiso de gestión) y recarga el formato.
    /// </summary>
    /// <param name="configuracion">Configuración.</param>
    public void Actualizar(Configuracion configuracion)
    {
        ValidarPermiso();
        Configuracion limpia = ValidarYLimpiar(configuracion);

        int filas;
        try
        {
            // El nombre de la compañía ya no se edita en pantalla: se conserva el que está guardado.
            Configuracion? actual = _configuracionDatos.Obtener();
            if (actual == null)
            {
                throw new NegocioException("No se encontró la configuración del sistema. Avise a quien administra la base de datos.");
            }
            limpia.NombreCompania = actual.NombreCompania;

            filas = _configuracionDatos.Actualizar(limpia);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("No se encontró la configuración del sistema. Avise a quien administra la base de datos.");
        }
    }

    // Solo Gerente y Administrador gestionan la configuración.
    private static Usuario ValidarPermiso()
    {
        return Permisos.ExigirGestion(OpcionMenu.Configuracion, "No tiene permiso para gestionar la configuración.");
    }

    // Valida todos los campos y devuelve una copia limpia.
    private static Configuracion ValidarYLimpiar(Configuracion configuracion)
    {
        string moneda = "";
        if (configuracion.Moneda != null)
        {
            moneda = configuracion.Moneda.Trim();
        }
        if (moneda != OpcionesConfiguracion.MonedaLempira && moneda != OpcionesConfiguracion.MonedaDolar)
        {
            throw new NegocioException("Seleccione una moneda válida.");
        }

        string zona = "";
        if (configuracion.ZonaHoraria != null)
        {
            zona = configuracion.ZonaHoraria.Trim();
        }
        if (zona.Length == 0)
        {
            throw new NegocioException("Seleccione la zona horaria.");
        }
        if (zona.Length > 50)
        {
            throw new NegocioException("La zona horaria no es válida.");
        }
        bool zonaValida;
        try
        {
            TimeZoneInfo.FindSystemTimeZoneById(zona);
            zonaValida = true;
        }
        catch (Exception)
        {
            zonaValida = false;
        }
        if (!zonaValida)
        {
            throw new NegocioException("La zona horaria no es válida.");
        }

        string formatoFecha = "";
        if (configuracion.FormatoFecha != null)
        {
            formatoFecha = configuracion.FormatoFecha.Trim();
        }
        if (formatoFecha != OpcionesConfiguracion.FechaDiaMesAnio
            && formatoFecha != OpcionesConfiguracion.FechaMesDiaAnio
            && formatoFecha != OpcionesConfiguracion.FechaAnioMesDia)
        {
            throw new NegocioException("Seleccione un formato de fecha válido.");
        }

        string formatoNumero = "";
        if (configuracion.FormatoNumero != null)
        {
            formatoNumero = configuracion.FormatoNumero.Trim();
        }
        if (formatoNumero != OpcionesConfiguracion.NumeroComaPunto
            && formatoNumero != OpcionesConfiguracion.NumeroPuntoComa)
        {
            throw new NegocioException("Seleccione un formato de número válido.");
        }

        Configuracion limpia = new Configuracion();
        limpia.Moneda = moneda;
        limpia.ZonaHoraria = zona;
        limpia.FormatoFecha = formatoFecha;
        limpia.FormatoNumero = formatoNumero;
        limpia.VerificacionDosPasos = configuracion.VerificacionDosPasos;
        return limpia;
    }
}