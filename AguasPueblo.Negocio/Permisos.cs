using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

// Qué puede hacer cada perfil.

public static class Permisos
{
    // Qué opciones del menú ve cada perfil.
    public static bool PuedeVer(string perfil, OpcionMenu opcion)
    {
        if (perfil != Perfiles.Gerente && perfil != Perfiles.Contador && perfil != Perfiles.Administrador)
        {
            return false;
        }

        switch (opcion)
        {
            case OpcionMenu.Inicio:
            case OpcionMenu.Reportes:
            case OpcionMenu.Usuarios:
                return true;   // los tres perfiles

            case OpcionMenu.Auditoria:
                return perfil == Perfiles.Gerente || perfil == Perfiles.Administrador;

            case OpcionMenu.Configuracion:
                return perfil == Perfiles.Gerente;   // pendiente de confirmar

            default:
                // Ingresos, Egresos, Proyectos, Presupuestos, Proveedores y Categorias
                return perfil == Perfiles.Gerente || perfil == Perfiles.Contador;
        }
    }

    // CU-02, CU-03 y CU-04: crear, modificar y desactivar usuarios.
    public static bool PuedeGestionarUsuarios(string perfil)
    {
        return perfil == Perfiles.Gerente;
    }

    // CU-23: solo el Gerente elimina (desactiva) proyectos.
    public static bool PuedeEliminarProyectos(string perfil)
    {
        return perfil == Perfiles.Gerente;
    }
}