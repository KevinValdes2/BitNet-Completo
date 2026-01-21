using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;
/// <summary>
/// Descripción breve de Class1
/// </summary>
public class Serial
{

    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long idWl { get; set; }
    public string orden { get; set; }
    public string nparte { get; set; }
    public string serial { get; set; }
    public long idUsuario { get; set; }
    public long idEstacion { get; set; }
    public DateTime fechaCreacion { get; set; }
    public DateTime fechaFin { get; set; }

    public Serial()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar
    public void insertarSerial(long idWl, string orden, string nparte, string serial, int idUsuario, int idEstacion)
    {
        try
        {
            comando = "INSERT INTO logSerial(idWl, orden, nparte, serial, idUsuario, idEstacion, fechaCreacion)";
            comando += " VALUES(@idWl, @orden, @nparte, serial, @idUsuario, @idEstacion, @GETDATE()); SELECT SCOPE_IDENTITY() AS id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idWl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@nparte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@serial", serial));
                    cmd.Parameters.Add(new SqlParameter("@idUsuario", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@idEstacion", idEstacion));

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
            throw (ex);
        }
    }

    //metodo para saber si ya existe el serial generado
    public bool existeSerial(long idWkl, string nparte, string orden, string serial)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Id FROM logSerial WHERE idWl = @Wl AND orden = @orden AND serial = @serial and nparte = @nparte", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@Wl", idWkl));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@nparte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@serial", serial));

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
}