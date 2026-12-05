using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos para consultar el registro de auditoría.
/// </summary>
public class AuditoriaConsultaDatos
{
    // Llama a Auditoria_Listar. Cada filtro en null significa "sin filtro".
    /// <summary>
    /// Lista los registros de auditoría con los filtros indicados mediante Auditoria_Listar.
    /// </summary>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<RegistroAuditoria> Listar(DateTime? desde, DateTime? hasta, int? codigoUsuario,
        int? codigoProyecto, string? modulo, string? texto)
    {
        List<RegistroAuditoria> lista = new List<RegistroAuditoria>();

        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Auditoria_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@FechaDesde", SqlDbType.Date).Value = FechaONulo(desde);
                    comando.Parameters.Add("@FechaHasta", SqlDbType.Date).Value = FechaONulo(hasta);
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = EnteroONulo(codigoUsuario);
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = EnteroONulo(codigoProyecto);
                    comando.Parameters.Add("@Modulo", SqlDbType.VarChar, 50).Value = TextoONulo(modulo);
                    comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = TextoONulo(texto);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            RegistroAuditoria registro = Leer(lector);
                            lista.Add(registro);
                        }
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }

        return lista;
    }

    // Convierte una fila del lector en un RegistroAuditoria.
    private static RegistroAuditoria Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoAuditoria");
        int posFecha = lector.GetOrdinal("Fecha");
        int posUsuario = lector.GetOrdinal("CodigoUsuario");
        int posNombreUsuario = lector.GetOrdinal("NombreUsuario");
        int posProyecto = lector.GetOrdinal("CodigoProyecto");
        int posNombreProyecto = lector.GetOrdinal("NombreProyecto");
        int posAccion = lector.GetOrdinal("Accion");
        int posModulo = lector.GetOrdinal("Modulo");

        RegistroAuditoria registro = new RegistroAuditoria();
        registro.CodigoAuditoria = lector.GetInt32(posCodigo);
        registro.Fecha = lector.GetDateTime(posFecha);
        registro.CodigoUsuario = lector.GetInt32(posUsuario);
        registro.NombreUsuario = lector.GetString(posNombreUsuario);
        registro.Accion = lector.GetString(posAccion);
        registro.Modulo = lector.GetString(posModulo);

        if (!lector.IsDBNull(posProyecto))
        {
            registro.CodigoProyecto = lector.GetInt32(posProyecto);
        }

        if (!lector.IsDBNull(posNombreProyecto))
        {
            registro.NombreProyecto = lector.GetString(posNombreProyecto);
        }

        return registro;
    }

    private static object FechaONulo(DateTime? valor)
    {
        if (valor == null)
        {
            return DBNull.Value;
        }

        return valor.Value;
    }

    private static object EnteroONulo(int? valor)
    {
        if (valor == null)
        {
            return DBNull.Value;
        }

        return valor.Value;
    }

    private static object TextoONulo(string? valor)
    {
        if (valor == null)
        {
            return DBNull.Value;
        }

        return valor;
    }
}