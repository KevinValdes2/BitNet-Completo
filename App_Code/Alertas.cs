using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Alertas
/// </summary>
public class Alertas
{
    internal string cadena;
    internal string comando;

    //propiedades
    public long id { get; set; }
    public string parteVoss { get; set; }
    public string tipo { get; set; }

    public Alertas()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Alertas(parteVoss, tipo) VALUES(@nparte, @tipo)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nparte", parteVoss));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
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
            comando = "UPDATE Alertas SET parteVoss = @nparte, tipo = @tipo WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nparte", parteVoss));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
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

    //metodo para eliminar de la tabla
    public void eliminar()
    {
        try
        {
            comando = "DELETE Alertas WHERE id = @id";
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

    //metodo para buscar una alerta
    public void buscarAlerta()
    {
        try
        {
            comando = "SELECT * FROM Alertas WHERE id = @id";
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
                                parteVoss = reader["parteVoss"].ToString();
                                tipo = reader["tipo"].ToString();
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

    //metodo para obtener los datos de la talba
    public DataTable alertas(string filtro, string ord, string dir)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT * FROM Alertas WHERE id > 0 " + filtro + " ORDER BY " + ord + " " + dir;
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

    //metodo para obtener las alertas de un numero de parte
    public DataTable alertasParte()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT * FROM Alertas WHERE parteVoss = @nparte ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nparte", parteVoss));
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