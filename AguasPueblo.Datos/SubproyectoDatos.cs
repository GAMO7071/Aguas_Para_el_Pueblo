using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos de los subproyectos mediante procedimientos almacenados.
/// </summary>
public class SubproyectoDatos
{
    // Llama a Subproyecto_Insertar. Nace con el monto indicado, tomado del presupuesto activo del
    // proyecto (todo o nada). Devuelve el código nuevo.
    /// <summary>
    /// Inserta un subproyecto en la base de datos mediante el procedimiento Subproyecto_Insertar.
    /// </summary>
    /// <param name="subproyecto">Subproyecto.</param>
    /// <param name="monto">Monto a asignar.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Subproyecto subproyecto, decimal monto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = subproyecto.CodigoProyecto;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = subproyecto.Nombre;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = subproyecto.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(subproyecto.Descripcion);

                    SqlParameter parametroMonto = comando.Parameters.Add("@Monto", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = monto;

                    conexion.Open();
                    object? resultado = comando.ExecuteScalar();
                    int codigo = Convert.ToInt32(resultado);
                    return codigo;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Subproyecto_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    /// <summary>
    /// Modifica los datos del subproyecto mediante el procedimiento Subproyecto_Modificar.
    /// </summary>
    /// <param name="subproyecto">Subproyecto.</param>
    /// <returns>Número de filas afectadas.</returns>
    public int Modificar(Subproyecto subproyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = subproyecto.CodigoSubproyecto;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = subproyecto.Nombre;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = subproyecto.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(subproyecto.Descripcion);

                    conexion.Open();
                    int filas = comando.ExecuteNonQuery();
                    return filas;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Subproyecto_CambiarEstado (desactivar, reactivar o finalizar). Devuelve las filas cambiadas.
    /// <summary>
    /// Cambia el estado del subproyecto mediante el procedimiento Subproyecto_CambiarEstado.
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Número de filas afectadas.</returns>
    public int CambiarEstado(int codigoSubproyecto, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;

                    conexion.Open();
                    int filas = comando.ExecuteNonQuery();
                    return filas;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Subproyecto_Listar. Los tres filtros son opcionales (null = sin filtro).
    /// <summary>
    /// Lista los subproyectos con los filtros indicados mediante el procedimiento Subproyecto_Listar.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <param name="texto">Texto a buscar en los campos principales; null para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Subproyecto> Listar(int? codigoProyecto, string? texto, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Listar", conexion))
                {
                    object valorProyecto = DBNull.Value;
                    if (codigoProyecto != null)
                    {
                        valorProyecto = codigoProyecto.Value;
                    }

                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = valorProyecto;
                    comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = ValorONulo(texto);
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = ValorONulo(estado);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        List<Subproyecto> lista = new List<Subproyecto>();
                        while (lector.Read())
                        {
                            Subproyecto subproyecto = Leer(lector);
                            lista.Add(subproyecto);
                        }
                        return lista;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Subproyecto_ObtenerPorCodigo. Devuelve null si no existe.
    /// <summary>
    /// Busca el subproyecto por su código mediante el procedimiento Subproyecto_ObtenerPorCodigo.
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Subproyecto? ObtenerPorCodigo(int codigoSubproyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Subproyecto subproyecto = Leer(lector);
                        return subproyecto;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Subproyecto_AsignarPresupuesto. El monto sale del presupuesto del proyecto.
    // Devuelve las filas cambiadas (0 = el subproyecto no existe).
    /// <summary>
    /// Cambia el monto asignado al subproyecto (Subproyecto_AsignarPresupuesto).
    /// </summary>
    /// <param name="codigoSubproyecto">Código del subproyecto.</param>
    /// <param name="monto">Monto a asignar.</param>
    /// <returns>Número de filas afectadas.</returns>
    public int AsignarPresupuesto(int codigoSubproyecto, decimal monto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_AsignarPresupuesto", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;

                    SqlParameter parametroMonto = comando.Parameters.Add("@Monto", SqlDbType.Decimal);
                    parametroMonto.Precision = 12;
                    parametroMonto.Scale = 2;
                    parametroMonto.Value = monto;

                    conexion.Open();
                    object? resultado = comando.ExecuteScalar();
                    int filas = Convert.ToInt32(resultado);
                    return filas;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Subproyecto.
    private static Subproyecto Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoSubproyecto");
        int posCodigoProyecto = lector.GetOrdinal("CodigoProyecto");
        int posProyecto = lector.GetOrdinal("NombreProyecto");
        int posNombre = lector.GetOrdinal("Nombre");
        int posFecha = lector.GetOrdinal("Fecha");
        int posDescripcion = lector.GetOrdinal("Descripcion");
        int posEstado = lector.GetOrdinal("Estado");
        int posAsignado = lector.GetOrdinal("PresupuestoAsignado");

        Subproyecto subproyecto = new Subproyecto();
        subproyecto.CodigoSubproyecto = lector.GetInt32(posCodigo);
        subproyecto.CodigoProyecto = lector.GetInt32(posCodigoProyecto);
        subproyecto.NombreProyecto = lector.GetString(posProyecto);

        subproyecto.Nombre = lector.GetString(posNombre);
        subproyecto.Fecha = lector.GetDateTime(posFecha);

        if (!lector.IsDBNull(posDescripcion))
        {
            subproyecto.Descripcion = lector.GetString(posDescripcion);
        }

        subproyecto.Estado = lector.GetString(posEstado);
        subproyecto.PresupuestoAsignado = lector.GetDecimal(posAsignado);
        return subproyecto;
    }

    // Si el texto es null devuelve DBNull.Value (lo que SQL Server entiende como "sin valor").
    private static object ValorONulo(string? texto)
    {
        if (texto == null)
        {
            return DBNull.Value;
        }

        return texto;
    }
}