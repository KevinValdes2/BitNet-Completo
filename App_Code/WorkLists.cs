using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

/// <summary>
/// Descripción breve de WorkLists
/// </summary>
public class WorkLists
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public string worklist { get; set; }
    public string orden { get; set; }
    public string rfid { get; set; }
    public int cantidad { get; set; }
    public string estado { get; set; }
    public int estacion { get; set; }
    public DateTime fechaAlta { get; set; }
    public int idusuario { get; set; }
    public string usuario { get; set; }
    public int stdPack { get; set; }
    public string lote { get; set; }
    public int autoriza { get; set; }
    public int stdBolsa { get; set; }
    public int lectura { get; set; }

    public WorkLists()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla desde la aplicacion
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO WorkList(worklist, estado, estacion, fechaAlta, idusuario, usuario, stdPack, stdBolsa) " +
                "VALUES(@wl, 'RELEASED', @est, GETDATE(), @idus, @user, @pack, @bolsa)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", worklist));
                    //cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@est", estacion));
                    cmd.Parameters.Add(new SqlParameter("@idus", idusuario));
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", stdBolsa));

                    int filas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para obtener los datos del worklist
    public void obtenerWl()
    {
        try
        {
            comando = "SELECT * FROM WorkList WHERE id = @id";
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
                                this.worklist = reader["workList"].ToString();
                                orden = reader["orden"].ToString();
                                rfid = reader["rfid"].ToString();
                                if (reader["cantidad"].ToString() != "")
                                {
                                    cantidad = int.Parse(reader["cantidad"].ToString());
                                }
                                stdPack = int.Parse(reader["stdPack"].ToString());
                                stdBolsa = int.Parse(reader["stdBolsa"].ToString());
                                lote = reader["lote"].ToString();
                                if (reader["autoriza"].ToString() != "")
                                {
                                    autoriza = int.Parse(reader["autoriza"].ToString());
                                }
                                fechaAlta = DateTime.Parse(reader["fechaAlta"].ToString());
                                estacion = int.Parse(reader["estacion"].ToString());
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

    //metodo para obtener el ultimo id generado en la tabla
    public string ultimoId()
    {
        try
        {
            comando = "SELECT TOP(1) id FROM WorkList ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
                            }
                        }
                        return id.ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para actualizar el wl con la orden
    public void modificarOrden()
    {
        try
        {
            comando = "UPDATE WorkList SET orden = @orden WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para actualizar el rfid con la orden
    public void modificarRfid()
    {
        try
        {
            comando = "UPDATE WorkList SET rfid = @rfid WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@rfid", rfid));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para actualizar la cantidad de la orden
    public void modificarCantidad()
    {
        try
        {
            comando = "UPDATE WorkList SET cantidad = @cantidad WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void SetPartialWorkListById(long pId)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"
                UPDATE WorkList 
                SET estado = 'PARTIAL' 
                WHERE id = @id;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                   cmd.Parameters.AddWithValue("@id", pId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al actualizar el estado del WorkList por id", ex);
        }
    }

    //metodo para actualizar el lote y el stdpack
    public void modificarLoteStdpack()
    {
        try
        {
            comando = "UPDATE WorkList SET lote = @lote, stdPack = @pack, stdBolsa = @bolsa WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@lote", lote));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", stdBolsa));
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

    //metodo para actualizar el usuario que autoriza
    public void modificarAutoriza()
    {
        try
        {
            comando = "UPDATE WorkList SET autoriza = @calidad WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@calidad", autoriza));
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

    //metodo para actualizar el usuario que aprueba la lectura de etiquetas
    public void modificarLectura()
    {
        try
        {
            comando = "UPDATE WorkList SET lectura = @calidad WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@calidad", lectura));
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

    //metodo para modificar el usuario que continua con la wl
    public void modificarUsuarioWl()
    {
        try
        {
            comando = "UPDATE WorkList SET idUsuario = @user, usuario = @us, fechaAlta = GETDATE() WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", idusuario));
                    cmd.Parameters.Add(new SqlParameter("@us", usuario));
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

    //metodo para saber si ya se utilizó la orden
    public bool existeOrden()
    {
        try
        {
            comando = "SELECT Id, cantidad FROM WorkList WHERE orden = @orden";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
                                if (reader["cantidad"].ToString() != "" && reader["cantidad"].ToString() != null)
                                {
                                    cantidad = int.Parse(reader["cantidad"].ToString());
                                }
                                else
                                {
                                    cantidad = 0;
                                }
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

    // Método para saber si existe un WorkList RELEASED', 'ACTIVE
    public bool existeWlReleasedOrActive()
    {
        try
        {
            comando = "SELECT TOP(1) Id FROM WorkList WHERE workList = @wl AND estado IN ('RELEASED', 'ACTIVE') ORDER BY Id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", worklist));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["Id"].ToString());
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
            throw ex;
        }
    }

    // Método para saber si la orden y el workList están RELEASED', 'ACTIVE
    public bool wlOrden()
    {
        try
        {
            comando = "SELECT ID FROM WorkList WHERE workList = @wl AND orden = @or AND estado IN ('RELEASED', 'ACTIVE') AND (rfid IS NOT NULL AND rfid <> '')";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", worklist));
                    cmd.Parameters.Add(new SqlParameter("@or", orden));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["ID"].ToString());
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
            throw ex;
        }
    }

    //metodo para exportar la tabla
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT A.workList, A.orden, A.rfid, A.cantidad, A.estado, A.estacion, A.fechaalta, B.Nombre, A.usuario, A.stdPack, A.lote, ";
            comando += "(SELECT Nombre FROM seg.Usuario AS C WHERE C.ID = A.autoriza) AS autoriza, A.stdBolsa FROM WorkList AS A ";
            comando += "JOIN seg.Usuario AS B ON B.ID = A.idusuario WHERE A.ID > @id";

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

    public int GetIdByWl()
    {
        try
        {
            string comando = "SELECT id FROM Worklist WHERE orden = @orden";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));

                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null)
                    {
                        return Convert.ToInt32(resultado);
                    }
                    else
                    {
                        return -1; // O un valor que indique que no se encontró el id
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }


    //metodo para modificar el usuario que continua con la wl
    public void ModificarStdPack()
    {
        try
        {
            comando = "UPDATE WorkList SET stdpack = @stdpack WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@stdpack", stdPack));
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

    public int BuscarStdPackPorOrden()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                // Consulta con el JOIN entre Ordenes y Productos
                string query = @"SELECT id FROM WorkList WHERE orden = @orden";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));

                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null)
                    {
                        return Convert.ToInt32(resultado);
                    }
                    else
                    {
                        return -1;
                    }
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    public int GetIdByOrden()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string query = @"SELECT id 
                             FROM WorkList 
                             WHERE orden = @orden";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));

                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null)
                    {
                        return Convert.ToInt32(resultado);
                    }
                    else
                    {
                        return -1; // Valor indicativo si no se encuentra el StdPack
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Obtiene las worklists que se estan trabajando ahora
    public DataTable GetWorkListsPerLines()
    {
        DataTable dataTable = new DataTable();
        try
        {
            string comando = @"
			SELECT 
                l.id,
                CASE 
                    WHEN l.idWLWorking IS NULL OR l.idWLWorking = 0 THEN NULL
                    ELSE wl.orden 
                END AS orden,
                CASE 
                    WHEN l.idWLWorking IS NULL OR l.idWLWorking = 0 THEN NULL
                    ELSE wl.cantidad 
                END AS cantidad,
                wl.WorkList
            FROM 
                Linea l
            LEFT JOIN 
                WorkList wl ON l.idWLWorking = wl.id;
        ";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                dataTable.Load(reader);
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dataTable;
    }

    // metodo para modificar el registro
    public void ModificarStdPack(int newStdpack)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE WorkList SET stdPack = @stdpack WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@stdpack", newStdpack));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Metodo usado en el catalogo para ver si existe la orden
    public bool ExisteWorkList(string orden)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM WorkList WHERE orden = @orden", conn);
                cmd.Parameters.Add(new SqlParameter("@orden", orden));
                SqlDataReader reader = cmd.ExecuteReader();
                    
                if (reader.HasRows)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    // metodo para modificar el registro
    public void ModificarEstacion(int newEstacion)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE WorkList SET estacion = @estacion WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@estacion", newEstacion));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // metodo para modificar la cantidad, usado en el catalogo de ordenes
    public void ModificarCantidad(int cantidad)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE WorkList SET cantidad = @cantidad WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }
}