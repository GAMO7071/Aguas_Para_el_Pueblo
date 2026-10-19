using System.Data;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class AuditoriaDatos
{
    // Llama a Auditoria_Insertar. La fecha la pone la base de datos.
    public void Insertar(int codigoUsuario, string accion, string modulo, int? codigoProyecto = null)
    {
        try
        {
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Auditoria_Insertar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = codigoUsuario;
            comando.Parameters.Add("@Accion", SqlDbType.VarChar, 50).Value = accion;
            comando.Parameters.Add("@Modulo", SqlDbType.VarChar, 50).Value = modulo;
            comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value =
                (object?)codigoProyecto ?? DBNull.Value;

            conexion.Open();
            comando.ExecuteNonQuery();
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }
}