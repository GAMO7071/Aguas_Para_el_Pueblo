using AguasPueblo.Datos;

namespace AguasPueblo.Negocio;

public class AuditoriaNegocio
{
    // Textos fijos de la auditoría: se definen aquí y los demás módulos los reutilizan.
    // Nadie escribe estos textos a mano en otro lugar. Van sin tildes y con un máximo de 50 caracteres.
    public static class Acciones
    {
        // Acceso
        public const string InicioSesion = "Inicio de sesion";

        // Usuarios
        public const string CrearUsuario = "Creacion de usuario";
        public const string ModificarUsuario = "Modificacion de usuario";
        public const string DesactivarUsuario = "Desactivacion de usuario";
        public const string ReactivarUsuario = "Reactivacion de usuario";

        // Categorías
        public const string CrearCategoria = "Creacion de categoria";
        public const string ModificarCategoria = "Modificacion de categoria";
        public const string DesactivarCategoria = "Desactivacion de categoria";
        public const string ReactivarCategoria = "Reactivacion de categoria";

        // Proveedores
        public const string CrearProveedor = "Creacion de proveedor";
        public const string ModificarProveedor = "Modificacion de proveedor";
        public const string DesactivarProveedor = "Desactivacion de proveedor";
        public const string ReactivarProveedor = "Reactivacion de proveedor";

        // Proyectos (eliminar un proyecto = desactivarlo)
        public const string CrearProyecto = "Creacion de proyecto";
        public const string ModificarProyecto = "Modificacion de proyecto";
        public const string DesactivarProyecto = "Desactivacion de proyecto";
        public const string ReactivarProyecto = "Reactivacion de proyecto";
        public const string FinalizarProyecto = "Finalizacion de proyecto";

        // Subproyectos (eliminar un subproyecto = desactivarlo)
        public const string CrearSubproyecto = "Creacion de subproyecto";
        public const string ModificarSubproyecto = "Modificacion de subproyecto";
        public const string DesactivarSubproyecto = "Desactivacion de subproyecto";
        public const string ReactivarSubproyecto = "Reactivacion de subproyecto";
        public const string FinalizarSubproyecto = "Finalizacion de subproyecto";
        public const string AsignarProveedor = "Asignacion de proveedor";
        public const string QuitarProveedor = "Retiro de proveedor";

        // Presupuesto
        public const string FormularPresupuesto = "Formulacion de presupuesto";
        public const string ModificarPresupuesto = "Modificacion de presupuesto";
        public const string DesactivarPresupuesto = "Desactivacion de presupuesto";
        public const string ReactivarPresupuesto = "Reactivacion de presupuesto";
        public const string AsignarPresupuesto = "Asignacion de presupuesto";

        // Ingresos 
        public const string RegistrarIngreso = "Registro de ingreso";
        public const string ModificarIngreso = "Modificacion de ingreso";
        public const string AnularIngreso = "Anulacion de ingreso";
        public const string ReactivarIngreso = "Reactivacion de ingreso";

        // Egresos
        public const string RegistrarEgreso = "Registro de egreso";
        public const string ModificarEgreso = "Modificacion de egreso";
        public const string AnularEgreso = "Anulacion de egreso";
        public const string ReactivarEgreso = "Reactivacion de egreso";

        // Reportes
        public const string GenerarReporte = "Generacion de reporte";

        // Configuracion
        public const string GenerarRespaldo = "Generacion de respaldo";

        // Verificacion en dos pasos
        public const string ActivarDosPasos = "Activacion de verificacion en dos pasos";
        public const string RestablecerDosPasos = "Restablecimiento de dos pasos";
    }

    public static class Modulos
    {
        public const string Acceso = "Acceso";
        public const string Usuarios = "Usuarios";
        public const string Categorias = "Categorias";
        public const string Proveedores = "Proveedores";
        public const string Proyectos = "Proyectos";
        public const string Subproyectos = "Subproyectos";
        public const string Presupuesto = "Presupuesto";
        public const string Ingresos = "Ingresos";
        public const string Egresos = "Egresos";
        public const string Reportes = "Reportes";
        public const string Configuracion = "Configuracion";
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