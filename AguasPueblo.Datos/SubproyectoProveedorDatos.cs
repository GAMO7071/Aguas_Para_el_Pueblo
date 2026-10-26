using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class SubproyectoProveedorDatos
{
    // Llama a Subproyecto_Proveedor_Agregar. Si ya estaba asignado, no hace nada.
    public void Agregar(int codigoSubproyecto, int codigoProveedor)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Proveedor_Agregar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = codigoProveedor;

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

    // Llama a Subproyecto_Proveedor_Quitar. Devuelve las filas borradas (0 = no estaba asignado).
    public int Quitar(int codigoSubproyecto, int codigoProveedor)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Proveedor_Quitar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = codigoProveedor;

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

    // Llama a Subproyecto_Proveedor_Listar. Devuelve los proveedores asignados al subproyecto.
    public List<Proveedor> Listar(int codigoSubproyecto)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Proveedor_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        List<Proveedor> lista = new List<Proveedor>();
                        while (lector.Read())
                        {
                            Proveedor proveedor = Leer(lector);
                            lista.Add(proveedor);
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

    // Llama a Subproyecto_Proveedor_Existe. True si el proveedor ya está asignado.
    public bool Existe(int codigoSubproyecto, int codigoProveedor)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Proveedor_Existe", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = codigoProveedor;

                    conexion.Open();
                    object? resultado = comando.ExecuteScalar();
                    int cantidad = Convert.ToInt32(resultado);
                    return cantidad > 0;
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Llama a Subproyecto_Proveedor_ContarEgresos: egresos Activos del proveedor en ese subproyecto.
    public int ContarEgresos(int codigoSubproyecto, int codigoProveedor)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Subproyecto_Proveedor_ContarEgresos", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoSubproyecto", SqlDbType.Int).Value = codigoSubproyecto;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = codigoProveedor;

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

    // Convierte la fila actual en un Proveedor.
    private static Proveedor Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoProveedor");
        int posNombre = lector.GetOrdinal("Nombre");
        int posRtn = lector.GetOrdinal("RTN");
        int posTelefono = lector.GetOrdinal("Telefono");
        int posEmail = lector.GetOrdinal("Email");
        int posEstado = lector.GetOrdinal("Estado");

        Proveedor proveedor = new Proveedor();
        proveedor.CodigoProveedor = lector.GetInt32(posCodigo);
        proveedor.Nombre = lector.GetString(posNombre);
        proveedor.RTN = lector.GetString(posRtn);

        if (!lector.IsDBNull(posTelefono))
        {
            proveedor.Telefono = lector.GetString(posTelefono);
        }
        if (!lector.IsDBNull(posEmail))
        {
            proveedor.Email = lector.GetString(posEmail);
        }

        proveedor.Estado = lector.GetString(posEstado);
        return proveedor;
    }
}