using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas para obtener el balance de un proyecto.
/// </summary>
public class BalanceNegocio
{
    private readonly BalanceDatos _balanceDatos = new BalanceDatos();

    // Devuelve ingresos, egresos y balance (ingresos - egresos) de un proyecto.
    /// <summary>
    /// Obtiene el balance (ingresos, egresos y diferencia) de un proyecto.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>Resultado de la operación.</returns>
    public BalanceProyecto Obtener(int codigoProyecto)
    {
        Usuario? actual = Sesion.UsuarioActual;
        if (actual == null)
        {
            throw new NegocioException("Debe iniciar sesión.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Ingresos);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para consultar el balance.");
        }

        if (codigoProyecto <= 0)
        {
            throw new NegocioException("Seleccione un proyecto.");
        }

        BalanceProyecto balance;
        try
        {
            balance = _balanceDatos.Obtener(codigoProyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        balance.Balance = balance.TotalIngresos - balance.TotalEgresos;
        return balance;
    }
}