using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de LogErrores
/// </summary>
public class LogErrores
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public string nparte { get; set; }
    public string orden { get; set; }
    public string claveCliente { get; set; }
    public int estacion { get; set; }
    public string usuario { get; set; }
    public string observacion { get; set; }
    public DateTime fecha { get; set; }
    public string envioCorreo { get; set; }
    public string tipo { get; set; }

    public LogErrores()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO LogErrores(nparte, orden, claveCliente, estacion, usuario, observacion, fecha, tipo)" +
                " VALUES(@parte, @orden, @ccliente, @estacion, @user, @obs, @fecha, @tipo)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@estacion", estacion));
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@obs", observacion));
                    cmd.Parameters.Add(new SqlParameter("@fecha", fecha));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));

                    int filas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            //throw(ex);
        }
    }

    //metodo para buscar el registro recien insertado
    public long ultimoID()
    {
        long dato = 0;

        try
        {
            comando = "SELECT id FROM LogErrores WHERE nparte = @parte AND orden = @orden AND claveCliente = @ccliente " +
                "AND estacion = @linea AND usuario = @user AND fecha = @fecha AND tipo = @tipo AND observacion = @obs";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@linea", estacion));
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));                    
                    cmd.Parameters.Add(new SqlParameter("@fecha", fecha));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
                    cmd.Parameters.Add(new SqlParameter("@obs", observacion));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                dato = long.Parse(reader["id"].ToString());
                            }
                        }
                    }
                }
            }
            
        }
        catch (Exception ex)
        {
            //throw(ex);
        }

        return dato;
    }

    //metodo para actualizar el estatus del envío de correo
    public void actualizarCorreo()
    {
        try
        {
            comando = "UPDATE LogErrores SET envioCorreo = @correo WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@correo", envioCorreo));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            //throw(ex);
        }
    }
}