using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de PurchaseOrder
/// </summary>
public class PurchaseOrder
{
    //variables
    private string cadena;

    //propiedades
    public int id { get; set; }
    public string nParte { get; set; }
    public string destino { get; set; }
    public string po { get; set; }

    public PurchaseOrder()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO PurchaseOrder(nParte, destino, po) VALUES(@parte, @des, @po)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@parte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@des", destino));
                    cmd.Parameters.Add(new SqlParameter("@po", po));
                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para modificar en la tabla
    public void modificar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE PurchaseOrder SET nParte = @parte, destino = @des, po = @po WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@parte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@des", destino));
                    cmd.Parameters.Add(new SqlParameter("@po", po));
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    int filas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para eliminar de la tabla
    public void eliminar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM PurchaseOrder WHERE id = @id", conn))
                {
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

    //metodo para obtener los datos de la tabla
    public DataTable purchases(string filtro, string ord, string dir)
    {
        try
        {
            DataTable dt = new DataTable();
            string comando = "SELECT A.ID, B.Clave, B.Descripcion, B.Direccion1, A.po, A.nParte, C.ClaveCliente, C.Descripcion, " +
                "A.destino FROM PurchaseOrder AS A JOIN Cliente AS B ON B.Clave = A.destino JOIN Producto AS C ON C.Clave = A.nParte " +
                "WHERE A.id > 0" + filtro + " ORDER BY " + ord + " " + dir;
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

    //metodo para saber si ya existe el registro en la tabla
    public bool existePO()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM PurchaseOrder WHERE nparte = @parte AND destino = @des " +
                    "AND po = @po", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@parte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@des", destino));
                    cmd.Parameters.Add(new SqlParameter("@po", po));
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
            throw(ex);
        }
    }
}