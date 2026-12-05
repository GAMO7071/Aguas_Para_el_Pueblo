using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

/// <summary>
/// Acceso a datos de los proyectos mediante procedimientos almacenados.
/// </summary>
public class ProyectoDatos
{
    // Llama a Proyecto_Insertar. Devuelve el código nuevo.
    /// <summary>
    /// Inserta un proyecto en la base de datos mediante el procedimiento Proyecto_Insertar.
    /// </summary>
    /// <param name="proyecto">Proyecto.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Proyecto proyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proyecto_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = proyecto.Nombre;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = proyecto.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(proyecto.Descripcion);
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = proyecto.CodigoUsuario;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = proyecto.CodigoCategoria;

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

    // Llama a Proyecto_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    /// <summary>
    /// Modifica los datos del proyecto mediante el procedimiento Proyecto_Modificar.
    /// </summary>
    /// <param name="proyecto">Proyecto.</param>
    /// <returns>Número de filas afectadas.</returns>
    public int Modificar(Proyecto proyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proyecto_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = proyecto.CodigoProyecto;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = proyecto.Nombre;
                    comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = proyecto.Fecha;
                    comando.Parameters.Add("@Descripcion", SqlDbType.VarChar, 255).Value = ValorONulo(proyecto.Descripcion);
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = proyecto.CodigoUsuario;
                    comando.Parameters.Add("@CodigoCategoria", SqlDbType.Int).Value = proyecto.CodigoCategoria;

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

    // Llama a Proyecto_CambiarEstado (desactivar, reactivar o finalizar). Devuelve las filas cambiadas.
    /// <summary>
    /// Cambia el estado del proyecto mediante el procedimiento Proyecto_CambiarEstado.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Número de filas afectadas.</returns>
    public int CambiarEstado(int codigoProyecto, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proyecto_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = codigoProyecto;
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

    // Llama a Proyecto_Listar. Los dos filtros son opcionales (null = sin filtro).
    /// <summary>
    /// Lista los proyectos con los filtros indicados mediante el procedimiento Proyecto_Listar.
    /// </summary>
    /// <param name="texto">Texto a buscar en los campos principales; null para no filtrar.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Proyecto> Listar(string? texto, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proyecto_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = ValorONulo(texto);
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = ValorONulo(estado);

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        List<Proyecto> lista = new List<Proyecto>();
                        while (lector.Read())
                        {
                            Proyecto proyecto = Leer(lector);
                            lista.Add(proyecto);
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

    // Llama a Proyecto_ObtenerPorCodigo. Devuelve null si no existe.
    /// <summary>
    /// Busca el proyecto por su código mediante el procedimiento Proyecto_ObtenerPorCodigo.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Proyecto? ObtenerPorCodigo(int codigoProyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proyecto_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = codigoProyecto;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Proyecto proyecto = Leer(lector);
                        return proyecto;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Detalle_Proyecto_Agregar: asigna un usuario al proyecto.
    // Si ya estaba asignado, no hace nada.
    /// <summary>
    /// Agrega al usuario responsable al detalle del proyecto (Detalle_Proyecto).
    /// </summary>
    /// <param name="codigoUsuario">Código del usuario.</param>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    public void AgregarUsuario(int codigoUsuario, int codigoProyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Detalle_Proyecto_Agregar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoUsuario", SqlDbType.Int).Value = codigoUsuario;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = codigoProyecto;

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

    // Llama a Proyecto_ContarSubproyectosActivos. Devuelve cuántos subproyectos Activos tiene el proyecto.
    /// <summary>
    /// Cuenta los subproyectos activos de un proyecto.
    /// </summary>
    /// <param name="codigoProyecto">Código del proyecto.</param>
    /// <returns>Valor entero resultante.</returns>
    public int ContarSubproyectosActivos(int codigoProyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proyecto_ContarSubproyectosActivos", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProyecto", SqlDbType.Int).Value = codigoProyecto;

                    conexion.Open();
                    object? resultado = comando.ExecuteScalar();
                    int cantidad = Convert.ToInt32(resultado);
                    return cantidad;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual en un Proyecto.
    private static Proyecto Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoProyecto");
        int posNombre = lector.GetOrdinal("Nombre");
        int posFecha = lector.GetOrdinal("Fecha");
        int posDescripcion = lector.GetOrdinal("Descripcion");
        int posEstado = lector.GetOrdinal("Estado");
        int posCodigoUsuario = lector.GetOrdinal("CodigoUsuario");
        int posResponsable = lector.GetOrdinal("NombreResponsable");
        int posCodigoCategoria = lector.GetOrdinal("CodigoCategoria");
        int posCategoria = lector.GetOrdinal("NombreCategoria");

        Proyecto proyecto = new Proyecto();
        proyecto.CodigoProyecto = lector.GetInt32(posCodigo);
        proyecto.Nombre = lector.GetString(posNombre);
        proyecto.Fecha = lector.GetDateTime(posFecha);

        if (!lector.IsDBNull(posDescripcion))
        {
            proyecto.Descripcion = lector.GetString(posDescripcion);
        }

        proyecto.Estado = lector.GetString(posEstado);
        proyecto.CodigoUsuario = lector.GetInt32(posCodigoUsuario);
        proyecto.NombreResponsable = lector.GetString(posResponsable);
        proyecto.CodigoCategoria = lector.GetInt32(posCodigoCategoria);
        proyecto.NombreCategoria = lector.GetString(posCategoria);
        return proyecto;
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