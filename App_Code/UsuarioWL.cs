using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;

/// <summary>
/// Descripción breve de UsuarioWL
/// </summary>
public class UsuarioWL
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public int idUsuario { get; set; }
    public string nombre { get; set; }
    public long idWl { get; set; }
    public string orden { get; set; }
    public DateTime fechaAlta { get; set; }

    public UsuarioWL()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO UsuariosWL(idUsuario, nombre, idWl, orden, fechaAlta) VALUES(@user, @nombre, @wl, @orden, GETDATE())";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombre));
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));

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
            comando = "DELETE FROM UsuariosWL WHERE id = @id";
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
    public DataTable usuariosWL()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT id, idUsuario, nombre FROM UsuariosWl WHERE idWl = @wl ORDER BY id DESC";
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
            throw (ex);
        }
    }


}