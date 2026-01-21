using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de LogSecciones
/// </summary>
public class LogSecciones
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long worklist { get; set; }
    public string nparte { get; set; }
    public string seccion { get; set; }
    public DateTime fecha { get; set; }
    public int usuario { get; set; }
    public string nombreUsuario { get; set; }
    public int linea { get; set; }
    public double stdPack { get; set; }
    public double stdBolsa { get; set; }
    public long idDetalle { get; set; }

    public LogSecciones()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO LogSeccion(worklist, nparte, seccion, fecha, usuario, nombreUsuario, linea, stdPack, stdBolsa) " +
                "VALUES(@wl, @parte, @sec, GETDATE(), @user, @nombreU, @ln, @pack, @bolsa); SELECT SCOPE_IDENTITY() AS id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", worklist));
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@sec", seccion));
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@nombreU", nombreUsuario));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", stdBolsa));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para saber si el ultimo registro está lleno
    public bool ultimoLleno()
    {
        try
        {
            comando = "SELECT TOP(1) id FROM LogSeccion WHERE worklist = @wl AND idDetalles IS NOT NULL";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", worklist));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
                            }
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

    //metodo para actualizar el idDetalle
    public void actualizarDetalle()
    {
        try
        {
            comando = "UPDATE LogSeccion SET idDetalle = @det WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@det", idDetalle));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }
}