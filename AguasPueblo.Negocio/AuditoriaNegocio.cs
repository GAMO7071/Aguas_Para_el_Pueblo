using AguasPueblo.Datos;

namespace AguasPueblo.Negocio;

public class AuditoriaNegocio
{
    // Textos fijos de la auditoría: se definen aquí y los demás módulos los reutilizan.
    public static class Acciones
    {
        public const string InicioSesion = "Inicio de sesion";
    }

    public static class Modulos
    {
        public const string Acceso = "Acceso";
    }

    private readonly AuditoriaDatos _auditoriaDatos = new AuditoriaDatos();

    public void Registrar(int codigoUsuario, string accion, string modulo, int? codigoProyecto = null)
    {
        try
        {
            _auditoriaDatos.Insertar(codigoUsuario, accion, modulo, codigoProyecto);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }
}
