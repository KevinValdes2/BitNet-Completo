using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Componente
/// </summary>
public class Componente
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long idProducto { get; set; }
    public string descripcion { get; set; }
    public string componente { get; set; }
    public DateTime fechaAlta { get; set; }

    public string imagenComponente { get; set; }

    public Componente()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Componentes(idProducto, descripcion, componente, imagenComponente, fechaAlta) VALUES(@id, @desc, @comp, @imagenComponente, @fechaAlta)";
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));
                    cmd.Parameters.Add(new SqlParameter("@desc", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@comp", componente));
                    cmd.Parameters.Add(new SqlParameter("@imagenComponente", imagenComponente));
                    cmd.Parameters.Add(new SqlParameter("@fechaAlta", DateTime.Now));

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
    public void modificarImagen() {
        try {
            comando = "UPDATE Componentes SET imagenComponente = @imagenComponente WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@imagenComponente", imagenComponente));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex) {
            throw (ex);
        }
    }

    //metodo para modificar en la tabla
    public void modificar()
    {
        try
        {
            comando = "UPDATE Componentes SET componente = @comp, idProducto = @prod, descripcion = @desc WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@comp", componente));
                    cmd.Parameters.Add(new SqlParameter("@prod", idProducto));
                    cmd.Parameters.Add(new SqlParameter("@desc", descripcion));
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
            comando = "DELETE FROM Componentes WHERE id = @id";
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

    //metodo para buscar en la tabla
    public void buscar()
    {
        try
        {
            comando = "SELECT * FROM Componentes WHERE id = @id";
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
                                componente = reader["componente"].ToString();
                                idProducto = long.Parse(reader["idProducto"].ToString());
                                descripcion = reader["descripcion"].ToString();
                                fechaAlta = DateTime.Parse(reader["fechaAlta"].ToString());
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

    //metodo para saber si existe el componente
    public bool existeComponente()
    {
        try
        {
            comando = "SELECT id FROM Componentes WHERE idProducto = @prod AND componente = @comp";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@prod", idProducto));
                    cmd.Parameters.Add(new SqlParameter("@comp", componente));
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

    //metodo para exportar la tabla
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT A.componente, B.Clave, A.descripcion FROM Componentes AS A JOIN Producto AS B ON A.idProducto = B.ID WHERE A.ID > @id";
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
    //Metodo para obtener los datos del componente asignado a un producto
    public DataTable ObtenerComponentesPorIdProducto(int idProd)
    {
        try
        {
            DataTable dtComponente = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM componentes WHERE idProducto = @idProd", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idProd", idProd));
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))

                    {
                        sda.Fill(dtComponente);

                        return dtComponente;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //insertar log de componentes en produccion
    public void insertarLogComponentes(int idwl, string nparte, string orden, string componente, int linea, string usuario, string observaciones)
    {
        try
        {
            comando = "INSERT INTO logComponentes(idworklist, nparte, orden, componente, linea, usuario, fecha, observaciones) " +
                "VALUES(@idworklist, @numeroParte, @orden, @comp, @ln, @usr, @fecha, @desc)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idworklist", idwl));
                    cmd.Parameters.Add(new SqlParameter("@numeroParte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@comp", componente));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    cmd.Parameters.Add(new SqlParameter("@usr", usuario));
                    cmd.Parameters.Add(new SqlParameter("@fecha", DateTime.Now));
                    cmd.Parameters.Add(new SqlParameter("@desc", observaciones));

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