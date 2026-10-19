using System.Data;
using AguasPueblo.Entidades;
using Microsoft.Data.SqlClient;

namespace AguasPueblo.Datos;

public class ProveedorDatos
{
    // Llama a Proveedores_Insertar. Devuelve el código nuevo.
    public int Insertar(Proveedor proveedor)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proveedores_Insertar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = proveedor.Nombre;
                    comando.Parameters.Add("@RTN", SqlDbType.VarChar, 20).Value = proveedor.RTN;
                    comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = ValorONulo(proveedor.Telefono);
                    comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = ValorONulo(proveedor.Email);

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

    // Llama a Proveedores_Modificar. Devuelve las filas cambiadas (0 = el código no existe).
    public int Modificar(Proveedor proveedor)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proveedores_Modificar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = proveedor.CodigoProveedor;
                    comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = proveedor.Nombre;
                    comando.Parameters.Add("@RTN", SqlDbType.VarChar, 20).Value = proveedor.RTN;
                    comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = ValorONulo(proveedor.Telefono);
                    comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = ValorONulo(proveedor.Email);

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

    // Llama a Proveedores_CambiarEstado. Devuelve las filas cambiadas.
    public int CambiarEstado(int codigoProveedor, string estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proveedores_CambiarEstado", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = codigoProveedor;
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

    // Llama a Proveedores_Listar. Texto y estado son opcionales (null = sin filtro).
    public List<Proveedor> Listar(string? texto, string? estado)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proveedores_Listar", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = ValorONulo(texto);
                    comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = ValorONulo(estado);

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

    // Llama a Proveedores_ObtenerPorCodigo. Devuelve null si no existe.
    public Proveedor? ObtenerPorCodigo(int codigoProveedor)
    {
        try
        {
            using (SqlConnection conexion = Conexion.Crear())
            {
                using (SqlCommand comando = new SqlCommand("Proveedores_ObtenerPorCodigo", conexion))
                {
                    comando.CommandType = CommandType.StoredProcedure;
                    comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = codigoProveedor;

                    conexion.Open();
                    using (SqlDataReader lector = comando.ExecuteReader())
                    {
                        if (!lector.Read())
                        {
                            return null;
                        }

                        Proveedor proveedor = Leer(lector);
                        return proveedor;
                    }
                }
            }
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual del lector en un Proveedor.
    private static Proveedor Leer(SqlDataReader lector)
    {
        int posCodigo = lector.GetOrdinal("CodigoProveedor");
        int posNombre = lector.GetOrdinal("Nombre");
        int posRtn = lector.GetOrdinal("RTN");
        int posTelefono = lector.GetOrdinal("Telefono");
        int posEmail = lector.GetOrdinal("Email");
        int posEstado = lector.GetOrdinal("Estado");

        string? telefono = null;
        if (!lector.IsDBNull(posTelefono))
        {
            telefono = lector.GetString(posTelefono);
        }

        string? email = null;
        if (!lector.IsDBNull(posEmail))
        {
            email = lector.GetString(posEmail);
        }

        Proveedor proveedor = new Proveedor();
        proveedor.CodigoProveedor = lector.GetInt32(posCodigo);
        proveedor.Nombre = lector.GetString(posNombre);
        proveedor.RTN = lector.GetString(posRtn);
        proveedor.Telefono = telefono;
        proveedor.Email = email;
        proveedor.Estado = lector.GetString(posEstado);
        return proveedor;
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