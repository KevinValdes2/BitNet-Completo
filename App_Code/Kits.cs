using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Kits
/// </summary>
public class Kits
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long idProducto { get; set; }
    public string nParte { get; set; }
    public string parteCliente { get; set; }
    public int cantidad { get; set; }
    public string activo { get; set; }
    public string zpl { get; set; }

    public Kits()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Kit(idProducto, parteVoss, parteCliente, cantidad, activo, zpl) VALUES(@prod, @voss, @clnt, @cant, @act, @zpl)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@prod", idProducto));
                    cmd.Parameters.Add(new SqlParameter("@voss", nParte));
                    cmd.Parameters.Add(new SqlParameter("@clnt", parteCliente));
                    cmd.Parameters.Add(new SqlParameter("@cant", cantidad));
                    cmd.Parameters.Add(new SqlParameter("@act", activo));
                    cmd.Parameters.Add(new SqlParameter("@zpl", zpl));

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
            comando = "UPDATE Kit SET parteVoss = @nparte, parteCliente = @clnte, cantidad = @cant, activo = @act, zpl = @zpl WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nparte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@clnte", parteCliente));
                    cmd.Parameters.Add(new SqlParameter("@cant", cantidad));
                    cmd.Parameters.Add(new SqlParameter("@act", activo));
                    cmd.Parameters.Add(new SqlParameter("@zpl", zpl));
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

    //metodo para obtener los datos del kit
    public void obtenerKit()
    {
        try
        {
            comando = "SELECT * FROM Kit WHERE id = @id";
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
                                idProducto = long.Parse(reader["idProducto"].ToString());
                                nParte = reader["parteVoss"].ToString();
                                parteCliente = reader["parteCliente"].ToString();
                                cantidad = int.Parse(reader["cantidad"].ToString());
                                activo = reader["activo"].ToString();
                                zpl = reader["zpl"].ToString();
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

    //metodo para obtener los datos del kit
    public void obtenerKitByParteCliente()
    {
        try
        {
            comando = "SELECT * FROM Kit WHERE parteCliente = @parteCliente";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@parteCliente", parteCliente));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                idProducto = long.Parse(reader["idProducto"].ToString());
                                nParte = reader["parteVoss"].ToString();
                                cantidad = int.Parse(reader["cantidad"].ToString());
                                activo = reader["activo"].ToString();
                                zpl = reader["zpl"].ToString();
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

    //metodo para eliminar de la tabla
    public void eliminar()
    {
        try
        {
            comando = "DELETE FROM Kit WHERE id = @id";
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

    //metodo para mostrar los datos guardados
    public DataTable kit()
    {
        try
        {
            DataTable dt = new DataTable();

            comando = "SELECT id, parteVoss, parteCliente, cantidad, activo FROM Kit WHERE idProducto = @ip AND activo = 'SI' ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ip", idProducto));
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

    //metodo para validar si ya existe un producto dentro del kit
    public bool existeNParte()
    {
        try
        {
            comando = "SELECT ID FROM Kit WHERE parteVoss = @nparte AND parteCliente = @clnte AND idProducto = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nparte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@clnte", parteCliente));
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                long.Parse(reader["ID"].ToString());
                            }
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

    //metodo para saber cuantos kit pertenecen a un paquete
    public int cuantosKit()
    {
        try
        {
            int cuanto = 0;
            comando = "SELECT COUNT(ID) AS cuantos FROM Kit WHERE idProducto = @id AND activo = 'SI'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                cuanto = int.Parse(reader["cuantos"].ToString());
                            }
                        }

                        return cuanto;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }



    //metodo para saber cuantass etiquetas pertenecen a un paquete
    public int etiquetasKit()
    {
        // Consulta segura que devuelve el SUM o null/DBNull
        string sql = 
            "SELECT SUM(cantidad) AS cuantos " +
            "FROM Kit WHERE idProducto = @id AND activo = 'SI'";

        int cuanto = 0;
        using (SqlConnection conn = new SqlConnection(cadena))
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                // Parámetro tal cual lo hacías antes
                cmd.Parameters.Add(new SqlParameter("@id", idProducto));
                conn.Open();

                // ExecuteScalar devuelve el SUM o DBNull
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    // Intentamos parsear; si falla, queda cuanto=0
                    int.TryParse(result.ToString(), out cuanto);
                }
            }
        }
        return cuanto;
    }

    //metodo para saber si el kit leido pertenece al paquete
    public bool existeKit()
    {
        try
        {
            comando = "SELECT ID FROM Kit WHERE parteVoss = @clnte AND idProducto = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clnte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));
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

    //metodo para saber la cantidad de un producto
    public void cantidadKit()
    {
        try
        {
            comando = "SELECT cantidad FROM Kit WHERE idProducto = @id AND parteVoss = @ccliente";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nParte));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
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

    //metodo para saber la cantidad total de los kit
    public int totalPiezas()
    {
        try
        {
            int cuanto = 0;
            comando = "SELECT SUM(cantidad) AS cuantos FROM Kit WHERE idProducto = @id AND activo = 'SI'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                cuanto = int.Parse(reader["cuantos"].ToString());
                            }
                        }

                        return cuanto;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para obtener el nparte del kit
    public void nparteKit()
    {
        try
        {
            comando = "SELECT parteCliente FROM Kit WHERE parteVoss = @ccliente AND idProducto = @id";
            //comando = "SELECT  p.ClaveCliente FROM Kit INNER JOIN Producto AS p ON Kit.idProducto = p.ID WHERE Kit.partecliente = @ccliente AND Kit.idProducto = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nParte));
                    cmd.Parameters.Add(new SqlParameter("@id", idProducto));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                parteCliente = reader["parteCliente"].ToString();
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

}