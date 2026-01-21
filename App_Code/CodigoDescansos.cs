using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de CodigoDescansos
/// </summary>
public class CodigoDescansos
{
    // Variables
    private string Cadena;
    private string Comando;

    public int Id;
    public int IdTiempoMuerto;
    public string Codigo;
    public string Descripcion;

    public CodigoDescansos()
    {
        Cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    public void Insertar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(Cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO CodigosDescansos(idTiempoMuerto, codigo, descripcion) VALUES (@idTiempoMuerto, @codigo, @descripcion)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idTiempoMuerto", IdTiempoMuerto));
                    cmd.Parameters.Add(new SqlParameter("@codigo", Codigo));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", Descripcion));
                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Funcion usada en el catalogo, verifica que no exista otro tiempo muerto igual
    public bool ExisteCodigoDescanso(string codigo)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(Cadena))
            {
                string query = "SELECT * FROM CodigosDescansos WHERE codigo = @codigo";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@codigo", codigo);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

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
        catch (Exception ex) { throw ex; }
    }

    // Método para actualizar un registro existente
    public void Update()
    {
        using (SqlConnection con = new SqlConnection(Cadena))
        {
            string query = "UPDATE CodigosDescansos SET idTiempoMuerto = @idTiempoMuerto, codigo = @codigo, " +
                           "descripcion = @descripcion " +
                           "WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@idTiempoMuerto", IdTiempoMuerto);
            cmd.Parameters.AddWithValue("@codigo", Codigo);
            cmd.Parameters.AddWithValue("@descripcion", Descripcion);
            cmd.Parameters.AddWithValue("@id", Id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }

    // Metodo para obtener la tabla por orden para el catalogo cuando dan click en buscar
    public DataTable GetTableByOrder(string filtro, string ord, string dir)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Cadena))
            {
                string query = "SELECT * FROM dbo.CodigosDescansos WHERE id > 0 " + filtro + " ORDER BY " + ord + " " + dir;
                SqlCommand cmd = new SqlCommand(query, con);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Metodo para eliminar de la tabla
    public void Eliminar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(Cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE CodigosDescansos WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", Id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Metodo para obtener la tabla y llenar los radiolist de los codigos de tiempos muertos cuando detienen la linea
    public DataTable GetTableByIdDescanso(int idDescanso)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(Cadena))
            {
                string query = "SELECT * FROM CodigosDescansos WHERE idTiempoMuerto = @idDescanso;";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.Add(new SqlParameter("@idDescanso", idDescanso));

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Funcion usada en el catalogo, verifica que no exista otro tiempo muerto igual
    public bool ExisteCodigoDescansoByTiempoMuerto(int tiempoMuerto)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(Cadena))
            {
                string query = "SELECT * FROM CodigosDescansos WHERE idTiempoMuerto = @idTiempoMuerto";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idTiempoMuerto", tiempoMuerto);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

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
        catch (Exception ex) { throw ex; }
    }

    //Método para obtener la información de codigo de descanso basado en el id
    public void GetById()
    {
        using (SqlConnection con = new SqlConnection(Cadena))
        {
            string query = "SELECT * FROM CodigosDescansos WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", Id);
            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Id = Convert.ToInt32(reader["id"]);
                IdTiempoMuerto = Convert.ToInt32(reader["idTiempoMuerto"]);
                Codigo = reader["codigo"].ToString();
                Descripcion = reader["descripcion"].ToString();
            }
        }
    }

    public DataTable GetByTMuertoAndCodigo()
    {
        DataTable codigoDescansosTable = new DataTable();

        using (SqlConnection con = new SqlConnection(Cadena))
        {
            // Consulta con LIKE para buscar por nombreReceptor y filtro por idTiempoMuerto
            string query = "SELECT * FROM CodigosDescansos " +
                           "WHERE idTiempoMuerto = @idTiempoMuerto AND codigo LIKE '%' + @codigo + '%'";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@idTiempoMuerto", IdTiempoMuerto);
                cmd.Parameters.AddWithValue("@codigo", Codigo);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    // Llena el DataTable con los resultados de la consulta
                    da.Fill(codigoDescansosTable);
                }
            }
        }

        return codigoDescansosTable;
    }

}