using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

/// <summary>
/// Descripción breve de ComponenteWL
/// </summary>
public class ComponenteWL
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long idWl { get; set; }
    public string orden { get; set; }
    public string componente { get; set; }
    public DateTime fechaAlta { get; set; }

    public ComponenteWL()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO ComponenteWl(idWl, orden, componente, fechaAlta) VALUES(@wl, @orden, @comp, GETDATE())";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@comp", componente));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para modificar en la tabla
    public void eliminar()
    {
        try
        {
            comando = "DELETE FROM ComponenteWL WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para mostrar los datos registrados de una WL
    public DataTable componentesWL()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT id, componente FROM ComponenteWl WHERE idWl = @wl ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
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

    //metodo para exportar la tabla
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT B.workList, A.Orden, A.componente, A.fechaAlta FROM ComponenteWl AS A JOIN WorkList AS B ON B.id = A.idWl WHERE A.ID > @id";
            using (SqlConnection conn = new SqlConnection(cadena))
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

}