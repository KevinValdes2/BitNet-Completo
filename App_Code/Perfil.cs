using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for Perfil
/// </summary>
public class Perfil
{
    //variables
    private readonly string cadenaDeConexion;

    //propiedades
    public int id { get; set; }
    public string descripcion { get; set; }
    public bool activo { get; set; }
    public string acceso { get; set; }

    //Constructor
    public Perfil()
    {
        cadenaDeConexion =
            ConfigurationManager
              .ConnectionStrings["conexion"]
              .ConnectionString;
    }

    //metodo para insertar
    public void insertar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadenaDeConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO seg.Perfil(Descripcion, Activo) VALUES(@descripcion, @activo)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@activo", activo));

                    int filas = cmd.ExecuteNonQuery();
                }
            }

        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para actualizar 
    public void actualizar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadenaDeConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE seg.Perfil SET Descripcion = @descripcion, Activo = @activo WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@activo", activo));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para eliminar
    public void eliminar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadenaDeConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE seg.Perfil WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para el combobox de perfil en el modulo de usuarios
    public DataTable combo()
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadenaDeConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID, nombre FROM Perfiles ORDER BY ID", conn))
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(dt);
                    return dt;
                }
            }

        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public bool existePerfil(int existe)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadenaDeConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM seg.Perfil WHERE Descripcion = @nombre AND ID <> @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nombre", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@id", existe));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public bool existePerfil()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadenaDeConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM seg.Perfil WHERE Descripcion = @nombre", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nombre", descripcion));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para exportar los datos a un txt
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();
            string comando = @"SELECT * FROM seg.Perfil WHERE ID > @id";
            using (SqlConnection conn = new SqlConnection(cadenaDeConexion))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);

                        return dt;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void GetPerfilByIdUsuario()
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadenaDeConexion))
            {
                string query = @"
                SELECT u.idDepartamento, p.Departamento 
                FROM seg.Usuario u 
                JOIN Departamento p ON u.idDepartamento = p.ID 
                WHERE u.ID = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        descripcion = reader["Departamento"] != DBNull.Value ? reader["Departamento"].ToString() : string.Empty;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el perfil por id", ex);
        }
    }

    /// <summary>
    /// Listar todos los perfil
    /// </summary>
    public DataTable getProfilesList()
    {
        string queryCommand = @"
            SELECT id, nombre, descripcion
            FROM Perfiles";

        return ExecuteDataTable(queryCommand, null);
    }

    /// <summary>
    /// Obtener un perfil por su ID
    /// </summary>
    public DataTable getProfileById(int id)
    {
        string queryCommand = @"
            SELECT id, nombre, descripcion
            FROM Perfiles
            WHERE id = @id";

        var p = new SqlParameter[] {
            new SqlParameter("@id", SqlDbType.Int) { Value = id }
        };
        return ExecuteDataTable(queryCommand, p);
    }
    
    /// <summary>
    /// Crear un nuevo perfil. Devuelve el nuevo ID.
    /// </summary>
    public int createProfile(string nombre, string descripcion)
    {
        string queryCommand = @"
            INSERT INTO Perfiles (nombre, descripcion)
            VALUES (@nombre, @descripcion);
            SELECT CAST(SCOPE_IDENTITY() AS int)";

        using (var conn = new SqlConnection(cadenaDeConexion))
        using (var cmd  = new SqlCommand(queryCommand, conn))
        {
            cmd.Parameters.AddWithValue("@nombre",      nombre);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);

            conn.Open();
            return (int)cmd.ExecuteScalar();
        }
    }

    /// <summary>
    /// Actualizar un perfil existente. Devuelve true si se afectó al menos una fila.
    /// </summary>
    public bool updateProfile(int id, string nombre, string descripcion)
    {
        string queryCommand = @"
            UPDATE Perfiles
            SET nombre      = @nombre,
                descripcion = @descripcion
            WHERE id = @id";

        using (var conn = new SqlConnection(cadenaDeConexion))
        using (var cmd = new SqlCommand(queryCommand, conn))
        {
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", nombre);
            cmd.Parameters.AddWithValue("@descripcion", descripcion);

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }

    public bool ExistsNombre(string nombre, int? excludeId = null)
    {
        string query = @"
            SELECT COUNT(*) FROM Perfiles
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
    /// Eliminar un perfil. Devuelve true si se afectó al menos una fila.
    /// </summary>
    public bool deleteProfile(int id)
    {
        string queryCommand = "DELETE FROM Perfiles WHERE id = @id";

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
        using (var cmd = new SqlCommand(queryCommand, conn))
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