using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class Departamento
{
    public int ID { get; set; }
    public string DepartamentoNombre { get; set; }

    private string cadenaConexion;

    public Departamento()
    {
        cadenaConexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    // Método para insertar un nuevo departamento
    public void Insertar()
    {
        string query = "INSERT INTO Departamento VALUES (@Departamento)";

        using (SqlConnection conn = new SqlConnection(cadenaConexion))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Departamento", DepartamentoNombre);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Método para actualizar un departamento existente
    public void Actualizar()
    {
        string query = "UPDATE Departamento SET Departamento = @Departamento WHERE ID = @ID";

        using (SqlConnection conn = new SqlConnection(cadenaConexion))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Departamento", DepartamentoNombre);
                cmd.Parameters.AddWithValue("@ID", ID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    // Método para eliminar un departamento
    public void Eliminar()
    {
        string query = "DELETE FROM Departamento WHERE ID = @ID";

        using (SqlConnection conn = new SqlConnection(cadenaConexion))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", ID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

    // metodo usado para obtener los departamentos y ids para mostrarlos en el dropdownlist del catalogo de notificaciones
    public DataTable GetTableDepartamento(string columna, string orden)
    {
        try
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Departamento ORDER BY " + columna + " " + orden;
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                    
                da.Fill(dt);
                return dt;
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // metodo usado para obtener el departamento por id usado en el cuando se va a ingresar cuando paren la linea
    public string GetDepartamentobyId(int idDepartamento)
    {
        try
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Departamento WHERE id = @id;";
            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", idDepartamento);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows && reader.Read())
                {
                    return reader["Departamento"].ToString();
                } else
                {
                    return "";
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }
}
