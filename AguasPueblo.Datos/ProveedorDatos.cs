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
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Proveedores_Insertar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = proveedor.Nombre;
            comando.Parameters.Add("@RTN", SqlDbType.VarChar, 20).Value = proveedor.RTN;
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = (object?)proveedor.Telefono ?? DBNull.Value;
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = (object?)proveedor.Email ?? DBNull.Value;

            conexion.Open();
            return Convert.ToInt32(comando.ExecuteScalar());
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
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Proveedores_Modificar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = proveedor.CodigoProveedor;
            comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = proveedor.Nombre;
            comando.Parameters.Add("@RTN", SqlDbType.VarChar, 20).Value = proveedor.RTN;
            comando.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = (object?)proveedor.Telefono ?? DBNull.Value;
            comando.Parameters.Add("@Email", SqlDbType.VarChar, 100).Value = (object?)proveedor.Email ?? DBNull.Value;

            conexion.Open();
            return comando.ExecuteNonQuery();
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
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Proveedores_CambiarEstado", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = codigoProveedor;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = estado;

            conexion.Open();
            return comando.ExecuteNonQuery();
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
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Proveedores_Listar", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@Texto", SqlDbType.VarChar, 100).Value = (object?)texto ?? DBNull.Value;
            comando.Parameters.Add("@Estado", SqlDbType.VarChar, 10).Value = (object?)estado ?? DBNull.Value;

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            List<Proveedor> lista = new List<Proveedor>();
            while (lector.Read())
            {
                lista.Add(Leer(lector));
            }
            return lista;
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
            using SqlConnection conexion = Conexion.Crear();
            using SqlCommand comando = new SqlCommand("Proveedores_ObtenerPorCodigo", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add("@CodigoProveedor", SqlDbType.Int).Value = codigoProveedor;

            conexion.Open();
            using SqlDataReader lector = comando.ExecuteReader();

            if (!lector.Read())
            {
                return null;
            }
            return Leer(lector);
        }
        catch (SqlException ex)
        {
            throw ManejadorErrores.Convertir(ex);
        }
    }

    // Convierte la fila actual del lector en un Proveedor.
    private static Proveedor Leer(SqlDataReader lector)
    {
        int posTelefono = lector.GetOrdinal("Telefono");
        int posEmail = lector.GetOrdinal("Email");

        return new Proveedor
        {
            CodigoProveedor = lector.GetInt32(lector.GetOrdinal("CodigoProveedor")),
            Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
            RTN = lector.GetString(lector.GetOrdinal("RTN")),
            Telefono = lector.IsDBNull(posTelefono) ? null : lector.GetString(posTelefono),
            Email = lector.IsDBNull(posEmail) ? null : lector.GetString(posEmail),
            Estado = lector.GetString(lector.GetOrdinal("Estado"))
        };
    }
}