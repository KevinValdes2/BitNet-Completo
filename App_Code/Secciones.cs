using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
/// <summary>
/// Descripción breve de Secciones
/// </summary>
public class Secciones
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public int id { get; set; }
    public long idProducto { get; set; }
    public string seccion { get; set; }
    public DateTime fechaAlta { get; set; }
    public int usuario { get; set; }
    public string dato { get; set; }

    public Secciones()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Secciones(idProducto, seccion, fechaAlta, usuario) VALUES(@prod, @sec, GETDATE(), @user)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@prod", idProducto));
                    cmd.Parameters.Add(new SqlParameter("@sec", seccion));
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para obtener todos los datos de la tabla
    public DataTable secciones()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT clave, ClaveCliente, seccion, secciones.id FROM Secciones JOIN Producto ON Producto.ID = idProducto " +
                "WHERE idProducto = @id ORDER BY secciones.id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));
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

    //metodo para eliminar de la tabla
    public void eliminar()
    {
        try
        {
            comando = "DELETE FROM Secciones WHERE id = @id";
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
            throw(ex);
        }
    }

    //metodo para la etiqueta
    public void etiqueta()
    {
        try
        {
            comando = "SELECT clave, seccion FROM Secciones AS A JOIN Producto AS B ON B.ID = A.idProducto WHERE A.ID = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                dato = reader["clave"].ToString();
                                seccion = reader["seccion"].ToString();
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

    //metodo para saber si ya existe la seccion en el producto
    public bool existeSeccion()
    {
        try
        {
            comando = "SELECT ID FROM Secciones WHERE idProducto = @id AND seccion = @sec";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));
                    cmd.Parameters.Add(new SqlParameter("@sec", seccion));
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

    //metodo para saber si hay alguna seccion con el numero de parte
    public bool tieneSeccion()
    {
        try
        {
            int cuantos = 0;
            comando = "SELECT COUNT(id) AS cuantos FROM Secciones WHERE idProducto = @prod";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@prod", idProducto));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                if (reader["cuantos"].ToString() != "" && reader["cuantos"].ToString() != "0")
                                {
                                    cuantos = int.Parse(reader["cuantos"].ToString());
                                }
                            }
                        }

                        if (cuantos > 0)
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