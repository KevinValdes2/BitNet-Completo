using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de OrdenParcial
/// </summary>
public class OrdenParcial
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public string workList { get; set; }
    public string orden { get; set; }
    public string rfid { get; set; }
    public int usuarioLinea { get; set; }
    public int usuarioCalidad { get; set; }
    public string continuarOrden { get; set; }
    public DateTime fecha { get; set; }
    public int linea { get; set; }
    public double cantidadDisponible { get; set; }
    public double cantidadLeida { get; set; }

    public OrdenParcial()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO ordenParcial(worklist, orden, rfid, usuarioLinea, fecha, linea, cantidadDisponible, cantidadLeida, continuarOrden) " +
                "VALUES(@wl, @orden, @rfid, @ulinea, GETDATE(), @ln, @disp, @leida, @cont); SELECT SCOPE_IDENTITY() as id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@rfid", rfid));
                    cmd.Parameters.Add(new SqlParameter("@ulinea", usuarioLinea));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    cmd.Parameters.Add(new SqlParameter("@disp", cantidadDisponible));
                    cmd.Parameters.Add(new SqlParameter("@leida", cantidadLeida));
                    cmd.Parameters.Add(new SqlParameter("@cont", continuarOrden));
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

    //metodo para actualizar la ordenParcial en el usuarioCalidad y cantidadDisponible
    public void modificarSI()
    {
        try
        {
            comando = "UPDATE ordenParcial SET usuarioCalidad = @uCalidad WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@uCalidad", usuarioCalidad));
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

    //metodo para mostrar los registros de la tabla
    public DataTable ordenesParciales(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM OrdenParcial WHERE usuarioCalidad IS NOT NULL " + param + "ORDER BY fecha DESC", conn))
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
            throw (ex);
        }

    }
}