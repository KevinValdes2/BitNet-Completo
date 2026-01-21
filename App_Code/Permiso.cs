using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class Permiso
{
    private readonly string cadenaDeConexion;

    public Permiso()
    {
        cadenaDeConexion = 
            ConfigurationManager
              .ConnectionStrings["conexion"]
              .ConnectionString;
    }

    /// <summary>
    /// Listar todos los permisos
    /// </summary>
    public DataTable getPermissionList()
    {
        string queryCommand = @"
            SELECT id, nombre, descripcion, categoria
            FROM Permisos";

        return ExecuteDataTable(queryCommand, null);
    }

    /// <summary>
    /// Obtener un permiso por su ID
    /// </summary>
    public DataTable getPermissionById(int id)
    {
        string queryCommand = @"
            SELECT id, nombre, descripcion, categoria
            FROM Permisos
            WHERE id = @id";

        var p = new SqlParameter[] {
            new SqlParameter("@id", SqlDbType.Int) { Value = id }
        };
        return ExecuteDataTable(queryCommand, p);
    }

    /// <summary>
    /// Crear un nuevo permiso. Devuelve el nuevo ID.
    /// </summary>
    public int createPermission(string nombre, string descripcion, string categoria)
    {
        string queryCommand = @"
            INSERT INTO Permisos (nombre, descripcion, categoria)
            VALUES (@nombre, @descripcion, @categoria);
            SELECT CAST(SCOPE_IDENTITY() AS int)";

        using (var conn = new SqlConnection(cadenaDeConexion))
        using (var cmd  = new SqlCommand(queryCommand, conn))
        {
            cmd.Parameters.AddWithValue("@nombre",      nombre);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);
            cmd.Parameters.AddWithValue("@categoria",   categoria);

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }

    /// <summary>
    /// Actualizar un permiso existente. Devuelve true si se afectó al menos una fila.
    /// </summary>
    public bool updatePermission(int id, string nombre, string descripcion, string categoria)
    {
        string queryCommand = @"
            UPDATE Permisos
            SET nombre      = @nombre,
                descripcion = @descripcion,
                categoria   = @categoria
            WHERE id = @id";

        using (var conn = new SqlConnection(cadenaDeConexion))
        using (var cmd  = new SqlCommand(queryCommand, conn))
        {
            cmd.Parameters.AddWithValue("@id",          id);
            cmd.Parameters.AddWithValue("@nombre",      nombre);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);
            cmd.Parameters.AddWithValue("@categoria",   categoria);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
    
    public bool ExistsNombre(string nombre, int? excludeId = null)
    {
        string query = @"
            SELECT COUNT(*) FROM Permisos
            WHERE LOWER(nombre) = LOWER(@nombre)";
        if (excludeId.HasValue)
            query += " AND id <> @id";

        using (var conn = new SqlConnection(cadenaDeConexion))
        using (var cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@nombre", nombre);
            if (excludeId.HasValue)
                cmd.Parameters.AddWithValue("@id", excludeId.Value);

            conn.Open();
            int count = (int)cmd.ExecuteScalar();
            return count > 0;
        }
    }

    /// <summary>
    /// Eliminar un permiso. Devuelve true si se afectó al menos una fila.
    /// </summary>
    public bool deletePermission(int id)
    {
        string queryCommand = "DELETE FROM Permisos WHERE id = @id";

        using (var conn = new SqlConnection(cadenaDeConexion))
        using (var cmd = new SqlCommand(queryCommand, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }

    // --- Método auxiliar para SELECTs que devuelven DataTable ---
    private DataTable ExecuteDataTable(string queryCommand, SqlParameter[] parameters)
    {
        var dt = new DataTable();
        using (var conn = new SqlConnection(cadenaDeConexion))
        using (var cmd  = new SqlCommand(queryCommand, conn))
        {
            if (parameters != null)
                cmd.Parameters.AddRange(parameters);

            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }
}
