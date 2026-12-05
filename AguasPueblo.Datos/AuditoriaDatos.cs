using System.Data;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos para registrar acciones en la auditoría.
/// </summary>
public class AuditoriaDatos
{
    // Llama a Auditoria_Insertar. La fecha la pone la base de datos.
    /// <summary>
    /// Guarda un registro de auditoría mediante Auditoria_Insertar.
    /// </summary>
    /// <param name="codigoUsuario">Código del usuario.</param>
    /// <param name="accion">Texto de la acción.</param>
    /// <param name="modulo">Nombre del módulo.</param>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    public void Insertar(int codigoUsuario, string accion, string modulo, int? codigoProyecto = null)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Auditoria_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = codigoUsuario;
                    comando.Parameters.Add("@Accion", SqlDbType.VarChar, 50).Value = accion;
                    comando.Parameters.Add("@Modulo", SqlDbType.VarChar, 50).Value = modulo;

                    SqlParameter parametroProyecto = comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int);
                    if (codigoProyecto == null)
                    {
                        parametroProyecto.Value = DBNull.Value;
                    }
                    else
                    {
                        parametroProyecto.Value = codigoProyecto.Value;
                    }

                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }
}