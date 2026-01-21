using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;


/// <summary>
/// Descripción breve de CenterBlock
/// </summary>
public class CenterBlock
{
    WorkLists wl;
    LogErrores logE;
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long idNumeroParte { get; set; }
    public string ubicacion { get; set; }
    public int cantidad { get; set; }
    public int cantLeidas { get; set; }


    public CenterBlock()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO CenterBlock(idnumeroparte, ubicacion, cantidad, cantLeidas) VALUES(@idNumeroParte, @ubicacion, @cantidad, 0)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idNumeroParte", idNumeroParte));
                    cmd.Parameters.Add(new SqlParameter("@ubicacion", ubicacion));
                    cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
               

                    int fila = cmd.ExecuteNonQuery();
                }
            }

        }

        catch (Exception ex)
        {
            throw (ex);
        }
    }


    //metodo para mostrar los datos guardados
    public DataTable tablacenterblock()
    {
        try
        {
            DataTable dt = new DataTable();

            comando = "SELECT id, idnumeroparte, ubicacion, cantidad FROM CenterBlock WHERE idnumeroparte = @ip ORDER BY id DESC";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ip", idNumeroParte));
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

    //metodo para validar si ya existe la ubicacion del center block
    public bool existeUbicacion()
    {
        try
        {
            comando = "SELECT ubicacion FROM CenterBlock WHERE ubicacion = @ubicacion and @idNumeroParte = idNumeroParte  ";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ubicacion", ubicacion));
                    cmd.Parameters.Add(new SqlParameter("@idNumeroParte", idNumeroParte));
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

    //metodo para obtener los datos del CB
    public void obtenerCenterBlock()
    {
        try
        {
            comando = "SELECT * FROM centerblock WHERE id = @id";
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
                                idNumeroParte = long.Parse(reader["idNumeroParte"].ToString());
                                ubicacion = reader["ubicacion"].ToString();
                                cantidad = int.Parse(reader["cantidad"].ToString());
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

    //metodo para modificar en la tabla
    public void modificar()
    {
        try
        {
            comando = "UPDATE CenterBlock SET ubicacion = @ubicacion, cantidad = @cant WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ubicacion", ubicacion));
                    cmd.Parameters.Add(new SqlParameter("@cant", cantidad));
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


    //metodo para validar si ya existe la ubicacion del center block al modificar
    public bool existemod()
    {
        try
        {
            comando = "SELECT ubicacion FROM CenterBlock WHERE ubicacion = @ubicacion and id != @id and idnumeroparte = @idnumeroparte";
                      
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ubicacion", ubicacion));
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    cmd.Parameters.Add(new SqlParameter("@idnumeroparte", idNumeroParte));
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

    //metodo para obtener los datos del CB por el id de nparte
    public DataTable obtenerCBPorIdProducto()
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM CenterBlock WHERE idnumeroparte = @idNumeroParte", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idNumeroParte", idNumeroParte));
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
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

    public DataTable obtenerCB(int idNparte)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM CenterBlock WHERE idNumeroParte = @idnumeroparte", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idnumeroparte", idNparte));
                    //cmd.Parameters.Add(new SqlParameter("@ubicacion", ubi));
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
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
    public DataTable obtenerCBPorNPyUbi(int idNparte, string ubi)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT id, ubicacion, ISNULL(cantLeidas, 0) AS cantLeidas, cantidad FROM CenterBlock WHERE idNumeroParte = @idnumeroparte AND ubicacion = @ubicacion", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idnumeroparte", idNparte));
                    cmd.Parameters.Add(new SqlParameter("@ubicacion", ubi));
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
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

    public void modificarCantLeidas()
    {
        try
        {
            comando = "UPDATE CenterBlock SET cantLeidas = @cantLeidas WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@cantLeidas", cantLeidas));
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

    public void ValidarTotalEscaneado()
    {
        try
        {
            comando = "SELECT FROM CenterBlock SET cantLeidas = @cantLeidas AND cantidad = @cantidad WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@cantLeidas", cantLeidas));
                    cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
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

    public void LimpiarCantEscaneados(int idCB)
    {
        try
        {
            comando = "UPDATE CenterBlock SET cantLeidas = 0 WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idCB));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //Metodo para eliminar center block
    public void EliminarCB()
    {
        try
        {
            comando = "DELETE FROM CenterBlock WHERE ubicacion = @ubicacion AND id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ubicacion", ubicacion));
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



}