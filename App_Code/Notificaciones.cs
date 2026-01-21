using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Notificaciones
/// </summary>
public class Notificaciones {
    //variables
    private string cadena;

    // Propiedades
    public int Id { get; set; }
    public int TipoNotificacion { get; set; }
    public string MedioNotificacion { get; set; }
    public string NombreReceptor { get; set; }
    public TimeSpan TiempoRetraso { get; set; }
    public string Departamento { get; set; }
    public int IdTMuerto { get; set; }
    public Notificaciones() {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    // Método para insertar un nuevo registro
    public void Insert() {
        using (SqlConnection con = new SqlConnection(cadena)) {
            string query = "INSERT INTO Notificaciones (tipoNotificacion, medioNotificacion, nombreReceptor, tiempoRetraso, departamento, idTMuerto) " +
                           "VALUES (@tipoNotificacion, @medioNotificacion, @nombreReceptor, @tiempoRetraso, @departamento, @idTMuerto)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@tipoNotificacion", TipoNotificacion);
            cmd.Parameters.AddWithValue("@medioNotificacion", MedioNotificacion);
            cmd.Parameters.AddWithValue("@nombreReceptor", NombreReceptor);
            cmd.Parameters.AddWithValue("@tiempoRetraso", TiempoRetraso);
            cmd.Parameters.AddWithValue("@departamento", Departamento);
            cmd.Parameters.AddWithValue("@idTMuerto", IdTMuerto);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // Método para actualizar un registro existente
    public void Update() {
        using (SqlConnection con = new SqlConnection(cadena)) {
            string query = "UPDATE Notificaciones SET tipoNotificacion = @tipoNotificacion, medioNotificacion = @medioNotificacion, " +
                           "nombreReceptor = @nombreReceptor, tiempoRetraso = @tiempoRetraso, departamento = @departamento, idTMuerto = @idTMuerto " +
                           "WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@tipoNotificacion", TipoNotificacion);
            cmd.Parameters.AddWithValue("@medioNotificacion", MedioNotificacion);
            cmd.Parameters.AddWithValue("@nombreReceptor", NombreReceptor);
            cmd.Parameters.AddWithValue("@tiempoRetraso", TiempoRetraso);
            cmd.Parameters.AddWithValue("@departamento", Departamento);
            cmd.Parameters.AddWithValue("@idTMuerto", IdTMuerto);
            cmd.Parameters.AddWithValue("@id", Id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // Método para eliminar un registro
    public void Delete() {
        using (SqlConnection con = new SqlConnection(cadena)) {
            string query = "DELETE FROM Notificaciones WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", Id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // Método para obtener una lista de notificaciones basadas en idTMuerto
    public List<Notificaciones> GetByTMuerto() {
        List<Notificaciones> notificacionesList = new List<Notificaciones>();

        using (SqlConnection con = new SqlConnection(cadena)) {
            string query = "SELECT id, tipoNotificacion, medioNotificacion, nombreReceptor, tiempoRetraso, departamento, idTMuerto " +
                           "FROM Notificaciones WHERE idTMuerto = @idTMuerto";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@idTMuerto", IdTMuerto);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) {
                Notificaciones notificacion = new Notificaciones {
                    Id = Convert.ToInt32(reader["id"]),
                    TipoNotificacion = Convert.ToInt32(reader["tipoNotificacion"]),
                    MedioNotificacion = reader["medioNotificacion"].ToString(),
                    NombreReceptor = reader["nombreReceptor"].ToString(),
                    TiempoRetraso = (TimeSpan)reader["tiempoRetraso"],
                    Departamento = reader["departamento"].ToString(),
                    IdTMuerto = Convert.ToInt32(reader["idTMuerto"])
                };
                notificacionesList.Add(notificacion);
            }
        }

        return notificacionesList;
    }

    //Método para obtener la información de una notificación basado en el id
    public void GetById() {

        using (SqlConnection con = new SqlConnection(cadena)) {
            string query = "SELECT id, tipoNotificacion, medioNotificacion, nombreReceptor, tiempoRetraso, departamento, idTMuerto " +
                           "FROM Notificaciones WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", Id);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) {
                Id = Convert.ToInt32(reader["id"]);
                TipoNotificacion = Convert.ToInt32(reader["tipoNotificacion"]);
                MedioNotificacion = reader["medioNotificacion"].ToString();
                NombreReceptor = reader["nombreReceptor"].ToString();
                TiempoRetraso = (TimeSpan)reader["tiempoRetraso"];
                Departamento = reader["departamento"].ToString();
                IdTMuerto = Convert.ToInt32(reader["idTMuerto"]);
            }
        }
    }

    // Método para obtener los atributos de notificaciones basadas en idTMuerto
    public void GetByTiempoMuerto() {

        using (SqlConnection con = new SqlConnection(cadena)) {
            string query = "SELECT id, tipoNotificacion, medioNotificacion, nombreReceptor, tiempoRetraso, departamento, idTMuerto " +
                           "FROM Notificaciones WHERE idTMuerto = @idTMuerto";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@idTMuerto", IdTMuerto);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) {
                Id = Convert.ToInt32(reader["id"]);
                TipoNotificacion = Convert.ToInt32(reader["tipoNotificacion"]);
                MedioNotificacion = reader["medioNotificacion"].ToString();
                NombreReceptor = reader["nombreReceptor"].ToString();
                TiempoRetraso = (TimeSpan)reader["tiempoRetraso"];
                Departamento = reader["departamento"].ToString();
                IdTMuerto = Convert.ToInt32(reader["idTMuerto"]);
            }
        }
    }

    // Método para obtener una lista de arrays de resultados basados en idTMuerto
    public List<string[]> GetCorreosYTiempos(int idTMuerto) {
        List<string[]> resultadosList = new List<string[]>();

        using (SqlConnection con = new SqlConnection(cadena)) {
            string query = "SELECT medioNotificacion, tiempoRetraso, id " +
                           "FROM Notificaciones WHERE idTMuerto = @idTMuerto";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@idTMuerto", idTMuerto);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read()) {
                string medioNotificacion = reader["medioNotificacion"].ToString();
                string tiempoRetraso = reader["tiempoRetraso"].ToString();
                string id = reader["id"].ToString();
                resultadosList.Add(new string[] { medioNotificacion, tiempoRetraso, id });
            }
        }

        return resultadosList;
    }

    // Metodo para obtener la tabla por orden para el catalogo cuando dan click en buscar
    public DataTable GetTableByOrder(string filtro, string ord, string dir)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"
                SELECT 
                    N.id,
                    N.tipoNotificacion,
                    N.medioNotificacion,
                    N.nombreReceptor,
                    N.tiempoRetraso,
                    ISNULL(D.Departamento, NULL) AS Departamento,
                    N.idTMuerto
                FROM 
                    dbo.Notificaciones N
                LEFT JOIN 
                    dbo.Departamento D ON TRY_CAST(N.departamento AS INT) = D.ID
                WHERE 
                    N.id > 0 " + filtro + @"
                ORDER BY 
                    " + ord + " " + dir;

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
        } catch (Exception ex) { throw ex; }
    }


    public List<Notificaciones> GetByTMuertoAndNombreReceptor()
    {
        List<Notificaciones> notificacionesList = new List<Notificaciones>();

        using (SqlConnection con = new SqlConnection(cadena))
        {
            // Consulta con LIKE para buscar por nombreReceptor y filtro por idTMuerto
            string query = "SELECT id, tipoNotificacion, medioNotificacion, nombreReceptor, tiempoRetraso, departamento, idTMuerto " +
                           "FROM Notificaciones " +
                           "WHERE idTMuerto = @idTMuerto AND nombreReceptor LIKE '%' + @nombreReceptor + '%'";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@idTMuerto", IdTMuerto);
            cmd.Parameters.AddWithValue("@nombreReceptor", NombreReceptor);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Notificaciones notificacion = new Notificaciones
                {
                    Id = Convert.ToInt32(reader["id"]),
                    TipoNotificacion = Convert.ToInt32(reader["tipoNotificacion"]),
                    MedioNotificacion = reader["medioNotificacion"].ToString(),
                    NombreReceptor = reader["nombreReceptor"].ToString(),
                    TiempoRetraso = (TimeSpan)reader["tiempoRetraso"],
                    Departamento = reader["departamento"].ToString(),
                    IdTMuerto = Convert.ToInt32(reader["idTMuerto"])
                };
                notificacionesList.Add(notificacion);
            }
        }
        return notificacionesList;
    }
}