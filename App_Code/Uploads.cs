using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Uploads
/// </summary>
public class Uploads
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public string archivo { get; set; }
    public int linea { get; set; }
    public DateTime fecha { get; set; }

    public Uploads()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Uploads(archivo, linea, fecha) VALUES(@file, @ln, GETDATE())";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@file", archivo));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para mostrar datos
    public DataTable archivosSubidos()
    {
        try
        {
            comando = "SELECT * FROM Uploads ORDER BY id DESC";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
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
            throw(ex);
        }
    }
}