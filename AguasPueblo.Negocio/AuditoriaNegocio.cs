using AguasPueblo.Datos;

namespace AguasPueblo.Negocio;

/// <summary>
/// Registra en la auditoría las acciones de los usuarios.
/// </summary>
public class AuditoriaNegocio
{
    // Textos fijos de la auditoría: se definen aquí y los demás módulos los reutilizan.
    // Nadie escribe estos textos a mano en otro lugar. Van sin tildes y con un máximo de 50 caracteres.
    /// <summary>
    /// Textos de las acciones que se guardan en la auditoría.
    /// </summary>
    public static class Acciones
    {
        // Acceso
        /// <summary>
        /// Acción de auditoría: «Inicio de sesion».
        /// </summary>
        public const string InicioSesion = "Inicio de sesion";

        // Usuarios
        /// <summary>
        /// Acción de auditoría: «Creacion de usuario».
        /// </summary>
        public const string CrearUsuario = "Creacion de usuario";
        /// <summary>
        /// Acción de auditoría: «Modificacion de usuario».
        /// </summary>
        public const string ModificarUsuario = "Modificacion de usuario";
        /// <summary>
        /// Acción de auditoría: «Desactivacion de usuario».
        /// </summary>
        public const string DesactivarUsuario = "Desactivacion de usuario";
        /// <summary>
        /// Acción de auditoría: «Reactivacion de usuario».
        /// </summary>
        public const string ReactivarUsuario = "Reactivacion de usuario";

        // Categorías
        /// <summary>
        /// Acción de auditoría: «Creacion de categoria».
        /// </summary>
        public const string CrearCategoria = "Creacion de categoria";
        /// <summary>
        /// Acción de auditoría: «Modificacion de categoria».
        /// </summary>
        public const string ModificarCategoria = "Modificacion de categoria";
        /// <summary>
        /// Acción de auditoría: «Desactivacion de categoria».
        /// </summary>
        public const string DesactivarCategoria = "Desactivacion de categoria";
        /// <summary>
        /// Acción de auditoría: «Reactivacion de categoria».
        /// </summary>
        public const string ReactivarCategoria = "Reactivacion de categoria";

        // Proveedores
        /// <summary>
        /// Acción de auditoría: «Creacion de proveedor».
        /// </summary>
        public const string CrearProveedor = "Creacion de proveedor";
        /// <summary>
        /// Acción de auditoría: «Modificacion de proveedor».
        /// </summary>
        public const string ModificarProveedor = "Modificacion de proveedor";
        /// <summary>
        /// Acción de auditoría: «Desactivacion de proveedor».
        /// </summary>
        public const string DesactivarProveedor = "Desactivacion de proveedor";
        /// <summary>
        /// Acción de auditoría: «Reactivacion de proveedor».
        /// </summary>
        public const string ReactivarProveedor = "Reactivacion de proveedor";

        // Proyectos (eliminar un proyecto = desactivarlo)
        /// <summary>
        /// Acción de auditoría: «Creacion de proyecto».
        /// </summary>
        public const string CrearProyecto = "Creacion de proyecto";
        /// <summary>
        /// Acción de auditoría: «Modificacion de proyecto».
        /// </summary>
        public const string ModificarProyecto = "Modificacion de proyecto";
        /// <summary>
        /// Acción de auditoría: «Desactivacion de proyecto».
        /// </summary>
        public const string DesactivarProyecto = "Desactivacion de proyecto";
        /// <summary>
        /// Acción de auditoría: «Reactivacion de proyecto».
        /// </summary>
        public const string ReactivarProyecto = "Reactivacion de proyecto";
        /// <summary>
        /// Acción de auditoría: «Finalizacion de proyecto».
        /// </summary>
        public const string FinalizarProyecto = "Finalizacion de proyecto";

        // Subproyectos (eliminar un subproyecto = desactivarlo)
        /// <summary>
        /// Acción de auditoría: «Creacion de subproyecto».
        /// </summary>
        public const string CrearSubproyecto = "Creacion de subproyecto";
        /// <summary>
        /// Acción de auditoría: «Modificacion de subproyecto».
        /// </summary>
        public const string ModificarSubproyecto = "Modificacion de subproyecto";
        /// <summary>
        /// Acción de auditoría: «Desactivacion de subproyecto».
        /// </summary>
        public const string DesactivarSubproyecto = "Desactivacion de subproyecto";
        /// <summary>
        /// Acción de auditoría: «Reactivacion de subproyecto».
        /// </summary>
        public const string ReactivarSubproyecto = "Reactivacion de subproyecto";
        /// <summary>
        /// Acción de auditoría: «Finalizacion de subproyecto».
        /// </summary>
        public const string FinalizarSubproyecto = "Finalizacion de subproyecto";
        /// <summary>
        /// Acción de auditoría: «Asignacion de proveedor».
        /// </summary>
        public const string AsignarProveedor = "Asignacion de proveedor";
        /// <summary>
        /// Acción de auditoría: «Retiro de proveedor».
        /// </summary>
        public const string QuitarProveedor = "Retiro de proveedor";

        // Presupuesto
        /// <summary>
        /// Acción de auditoría: «Formulacion de presupuesto».
        /// </summary>
        public const string FormularPresupuesto = "Formulacion de presupuesto";
        /// <summary>
        /// Acción de auditoría: «Modificacion de presupuesto».
        /// </summary>
        public const string ModificarPresupuesto = "Modificacion de presupuesto";
        /// <summary>
        /// Acción de auditoría: «Desactivacion de presupuesto».
        /// </summary>
        public const string DesactivarPresupuesto = "Desactivacion de presupuesto";
        /// <summary>
        /// Acción de auditoría: «Reactivacion de presupuesto».
        /// </summary>
        public const string ReactivarPresupuesto = "Reactivacion de presupuesto";
        /// <summary>
        /// Acción de auditoría: «Asignacion de presupuesto».
        /// </summary>
        public const string AsignarPresupuesto = "Asignacion de presupuesto";

        // Ingresos 
        /// <summary>
        /// Acción de auditoría: «Registro de ingreso».
        /// </summary>
        public const string RegistrarIngreso = "Registro de ingreso";
        /// <summary>
        /// Acción de auditoría: «Modificacion de ingreso».
        /// </summary>
        public const string ModificarIngreso = "Modificacion de ingreso";
        /// <summary>
        /// Acción de auditoría: «Anulacion de ingreso».
        /// </summary>
        public const string AnularIngreso = "Anulacion de ingreso";
        /// <summary>
        /// Acción de auditoría: «Reactivacion de ingreso».
        /// </summary>
        public const string ReactivarIngreso = "Reactivacion de ingreso";

        // Egresos
        /// <summary>
        /// Acción de auditoría: «Registro de egreso».
        /// </summary>
        public const string RegistrarEgreso = "Registro de egreso";
        /// <summary>
        /// Acción de auditoría: «Modificacion de egreso».
        /// </summary>
        public const string ModificarEgreso = "Modificacion de egreso";
        /// <summary>
        /// Acción de auditoría: «Anulacion de egreso».
        /// </summary>
        public const string AnularEgreso = "Anulacion de egreso";
        /// <summary>
        /// Acción de auditoría: «Reactivacion de egreso».
        /// </summary>
        public const string ReactivarEgreso = "Reactivacion de egreso";

        // Reportes
        /// <summary>
        /// Acción de auditoría: «Generacion de reporte».
        /// </summary>
        public const string GenerarReporte = "Generacion de reporte";

        // Configuracion
        /// <summary>
        /// Acción de auditoría: «Generacion de respaldo».
        /// </summary>
        public const string GenerarRespaldo = "Generacion de respaldo";
    }

    /// <summary>
    /// Nombres de los módulos que se guardan en la auditoría.
    /// </summary>
    public static class Modulos
    {
        /// <summary>
        /// Módulo de auditoría: «Acceso».
        /// </summary>
        public const string Acceso = "Acceso";
        /// <summary>
        /// Módulo de auditoría: «Usuarios».
        /// </summary>
        public const string Usuarios = "Usuarios";
        /// <summary>
        /// Módulo de auditoría: «Categorias».
        /// </summary>
        public const string Categorias = "Categorias";
        /// <summary>
        /// Módulo de auditoría: «Proveedores».
        /// </summary>
        public const string Proveedores = "Proveedores";
        /// <summary>
        /// Módulo de auditoría: «Proyectos».
        /// </summary>
        public const string Proyectos = "Proyectos";
        /// <summary>
        /// Módulo de auditoría: «Subproyectos».
        /// </summary>
        public const string Subproyectos = "Subproyectos";
        /// <summary>
        /// Módulo de auditoría: «Presupuesto».
        /// </summary>
        public const string Presupuesto = "Presupuesto";
        /// <summary>
        /// Módulo de auditoría: «Ingresos».
        /// </summary>
        public const string Ingresos = "Ingresos";
        /// <summary>
        /// Módulo de auditoría: «Egresos».
        /// </summary>
        public const string Egresos = "Egresos";
        /// <summary>
        /// Módulo de auditoría: «Reportes».
        /// </summary>
        public const string Reportes = "Reportes";
        /// <summary>
        /// Módulo de auditoría: «Configuracion».
        /// </summary>
        public const string Configuracion = "Configuracion";
    }

    private readonly AuditoriaDatos _auditoriaDatos = new AuditoriaDatos();

    /// <summary>
    /// Guarda en la auditoría la acción de un usuario; el texto no lleva tildes y mide máximo 50 caracteres.
    /// </summary>
    /// <param name="codigoUsuario">Código del usuario.</param>
    /// <param name="accion">Texto de la acción.</param>
    /// <param name="modulo">Nombre del módulo.</param>
    /// <param name="codigoProyecto">Código del proyecto.</param>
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