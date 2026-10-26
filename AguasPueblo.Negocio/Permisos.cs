using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

// Qué puede hacer cada perfil (tabla de la sección 5 de CONTEXTO.md).
// Todos los permisos del sistema están aquí; los ...Negocio solo los consultan.
public static class Permisos
{
    // Qué opciones del menú ve (y consulta) cada perfil.
    public static bool PuedeVer(string perfil, OpcionMenu opcion)
    {
        if (perfil != Perfiles.Gerente && perfil != Perfiles.Contador && perfil != Perfiles.Administrador)
        {
            return false;
        }

        switch (opcion)
        {
            case OpcionMenu.Inicio:
            case OpcionMenu.Usuarios:
                return true;   // los tres perfiles

            case OpcionMenu.Reportes:
                return perfil == Perfiles.Gerente || perfil == Perfiles.Contador;

            case OpcionMenu.Auditoria:
            case OpcionMenu.Configuracion:
                return perfil == Perfiles.Gerente || perfil == Perfiles.Administrador;

            default:
                // Ingresos, Egresos, Proyectos, Presupuestos, Proveedores y Categorias
                return perfil == Perfiles.Gerente || perfil == Perfiles.Contador;
        }
    }

    // Quién puede crear, modificar y "eliminar" en cada módulo (gestionar).
    // En Reportes, gestionar es generar un reporte (CU-26).
    public static bool PuedeGestionar(string perfil, OpcionMenu opcion)
    {
        switch (opcion)
        {
            case OpcionMenu.Ingresos:
            case OpcionMenu.Egresos:
            case OpcionMenu.Proyectos:
            case OpcionMenu.Presupuestos:
            case OpcionMenu.Proveedores:
            case OpcionMenu.Categorias:
            case OpcionMenu.Reportes:
                return perfil == Perfiles.Gerente || perfil == Perfiles.Contador;

            case OpcionMenu.Usuarios:
            case OpcionMenu.Configuracion:
                return perfil == Perfiles.Gerente || perfil == Perfiles.Administrador;

            default:
                // Inicio y Auditoria: no se gestiona nada ahí
                return false;
        }
    }

    // CU-02, CU-03 y CU-04: crear, modificar y desactivar usuarios.
    public static bool PuedeGestionarUsuarios(string perfil)
    {
        return PuedeGestionar(perfil, OpcionMenu.Usuarios);
    }

    // CU-23: solo el Gerente elimina (desactiva) proyectos.
    public static bool PuedeEliminarProyectos(string perfil)
    {
        return perfil == Perfiles.Gerente;
    }

    // Revisa que haya una sesión y que su perfil pueda gestionar el módulo.
    // Devuelve el usuario de la sesión o lanza NegocioException con el mensaje indicado.
    public static Usuario ExigirGestion(OpcionMenu opcion, string mensaje)
    {
        Usuario? actual = Sesion.UsuarioActual;

        if (actual == null)
        {
            throw new NegocioException(mensaje);
        }

        bool puede = PuedeGestionar(actual.Perfil, opcion);
        if (!puede)
        {
            throw new NegocioException(mensaje);
        }

        return actual;
    }
}