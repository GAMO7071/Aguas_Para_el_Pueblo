using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

// Qué opciones del menú puede ver cada perfil (tabla de la sección 5 de CONTEXTO.md).
// La tarjeta 22 reutilizará esta clase para el resto de los permisos.
public static class Permisos
{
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
}