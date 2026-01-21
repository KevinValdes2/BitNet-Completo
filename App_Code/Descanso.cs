using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;


/// <summary>
/// Descripción breve de Descanso
/// </summary>
public class Descanso
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public string descripcion { get; set; }
    public string color { get; set; }
    public bool alarma { get; set; }

    public Descanso()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Descansos(descripcion, color, alarma) VALUES(@descanso, @color, @alarma)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@descanso", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@color", color));
                    cmd.Parameters.Add(new SqlParameter("@alarma", alarma));

                    int filasAfectadas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {

            throw (ex);
        }
    }

    //metodo para modificar en la tabla
    public void modificar()
    {
        try {
            comando = "UPDATE Descansos SET descripcion = @descanso, color = @color, alarma = @alarma WHERE ID = @id";
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@descanso", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@color", color));
                    cmd.Parameters.Add(new SqlParameter("@alarma", alarma));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    //metodo para eliminar de la tabla
    public void eliminar()
    {
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE Descansos WHERE ID = @id", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    //metodo para obtener todos los registros
    public DataTable descansos()
    {
        try {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID, Descripcion, Color, Alarma FROM dbo.Descansos ORDER BY Id DESC", conn)) {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    //metodo para exportar la tabla
    public DataTable exportarTabla(long id)
    {
        try {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Descansos WHERE ID > @id", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Funcion usada en el catalogo, verifica que no exista otro tiempo muerto igual
    public bool ExisteTiempoMuerto(string tiempoMuerto) {
        try {
            using (SqlConnection con = new SqlConnection(cadena)) {
                string query = "SELECT * FROM Descansos WHERE descripcion = @descripcion";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@descripcion", tiempoMuerto);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
            
                if (reader.HasRows) {
                    return true;
                } else { 
                    return false; 
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    // Metodo para obtener la tabla por orden para el catalogo cuando dan click en buscar
    public DataTable GetTableByOrder(string filtro, string ord, string dir) {
        try {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cadena)) {
                string query = "SELECT * FROM dbo.Descansos WHERE id > 0 " + filtro + " ORDER BY " + ord + " " + dir;
                SqlCommand cmd = new SqlCommand(query, con);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                    da.Fill(dt);
                    return dt;
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    // metodo usado para obtener los tiempos muertos y ids para mostrarlos en el dropdownlist del catalogo de notificaciones
    public DataTable GetTableDescanso(string columna, string orden) {
        try {
            DataTable dt = new DataTable();
            comando = "SELECT * FROM Descansos ORDER BY " + columna + " " + orden;
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    // Funcion utilizada para obtener el objeto por el id
    public void GetDescansoByIdLogDescanso()
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"
                SELECT ld.id, ld.idDescanso, d.descripcion, ld.idUsuario, ld.idWl, ld.linea, ld.horaInicio, ld.horaFin, ld.turno, ld.idCodigoDescanso
                FROM LogDescanso ld
                JOIN Descansos d ON ld.idDescanso = d.id
                WHERE ld.id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        descripcion = reader["descripcion"] != DBNull.Value ? reader["descripcion"].ToString() : string.Empty;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el descanso por id", ex);
        }
    }

    // Funcion utilizada para obtener el objeto por el id
    public void GetDescansoByDescanso(string descansoDescripcion)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"
                SELECT id
                FROM Descansos
                WHERE descripcion = @descripcion";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@descripcion", descansoDescripcion);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        id = reader["id"] != DBNull.Value ? int.Parse(reader["id"].ToString()) : 0;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el descanso por id", ex);
        }
    }

    // Funcion utilizada para obtener el objeto por el id
    public void GetDescansoById()
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"
                SELECT descripcion
                FROM Descansos
                WHERE id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        descripcion = reader["descripcion"] != DBNull.Value ? reader["descripcion"].ToString() : string.Empty;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el descanso por id", ex);
        }
    }
}