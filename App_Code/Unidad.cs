using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Unidad
/// </summary>
public class Unidad
{
    //variables
    private string cadena;

    //propiedades
    public int id { get; set; }
    public string unidad { get; set; }

    //Constructor
    public Unidad()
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
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Unidad(unidad) VALUES(@unidad)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@unidad", unidad));
                    int filasAfectadas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {

            throw (ex);
        }
    }
        
    //metodo para modificar el registro
    public void modificar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Unidad SET unidad = @unidad, WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@unidad", unidad));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {

            throw (ex);
        }
    }

    //metodo para eliminar el registro
    public void eliminar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE Unidad WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {

            throw (ex);
        }
    }

    //metodo para llenar el combo de unidades
    public DataTable unidades()
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT id, unidad FROM Unidad ORDER BY unidad", conn))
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

    //metodo para obtener todas las unidades
    public DataTable unidades(string filtro, string ord, string dir)
    {
        try
        {
            string param = filtro;
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Unidad WHERE ID > 0 " + param + " ORDER BY " + ord + " " + dir, conn))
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

    //metodo para exportar los datos de la tabla unidad
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Unidad WHERE ID > @id", conn))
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