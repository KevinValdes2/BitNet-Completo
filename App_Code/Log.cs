using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Log
/// </summary>
public class Log
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public string tipo { get; set; }
    public int idUsuario { get; set; }
    public int estacion { get; set; }
    public DateTime fechaInicio { get; set; }
    public DateTime fechaFin { get; set; }
    public string observaciones { get; set; }
    public int turno { get; set; }
    public long idWl { get; set; }
    public string orden { get; set; }
    public int stdPack { get; set; }
    public int stdBolsa { get; set; }
    public int autorizaLectura { get; set; }

    public Log()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Log(tipo, idUsuario, estacion, fechaInicio, observaciones, turno, idWl, orden, stdPack, stdBolsa)";
            comando += " VALUES(@tipo, @user, @estacion, GETDATE(), @obs, @turno, @wl, @orden, @pack, @bolsa); SELECT SCOPE_IDENTITY() AS id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
                    cmd.Parameters.Add(new SqlParameter("@user", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@estacion", estacion));
                    cmd.Parameters.Add(new SqlParameter("@obs", observaciones));
                    cmd.Parameters.Add(new SqlParameter("@turno", turno));
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", stdBolsa));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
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

    public void insertarHU()
    {
        try
        {
            comando = "INSERT INTO Log(tipo, idUsuario, estacion, fechaInicio, observaciones, turno, idWl, orden, stdPack, stdBolsa, autorizaLectura)";
            comando += " VALUES(@tipo, @user, @estacion, GETDATE(), @obs, @turno, @wl, @orden, @pack, @bolsa, @autoriza); SELECT SCOPE_IDENTITY() AS id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
                    cmd.Parameters.Add(new SqlParameter("@user", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@estacion", estacion));
                    cmd.Parameters.Add(new SqlParameter("@obs", observaciones));
                    cmd.Parameters.Add(new SqlParameter("@turno", turno));
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", stdBolsa));
                    cmd.Parameters.Add(new SqlParameter("@autoriza", autorizaLectura));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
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


 
    //metodo para modificar la fechaFin
    public void modificarFechaFin()
    {
        try
        {
            comando = "UPDATE Log SET fechaFin = GETDATE() WHERE idUsuario = @user AND estacion = @estacion AND turno = @turno AND tipo = @tipo";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@estacion", estacion));
                    cmd.Parameters.Add(new SqlParameter("@turno", turno));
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

    //metodo para modificar el usuario que autoriza el error de la etiqueta
    public void modifcarLectura()
    {
        try
        {
            comando = "UPDATE Log SET autorizaLectura = @user WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", autorizaLectura));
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

    //metodo para obtener los tipo scrap
    public DataTable obtenerScrap(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT A.IdUsuario, A.Estacion, CONVERT(varchar, A.fechaInicio, 103) AS fechaInicio, B.id, " +
                    "B.workList, B.orden FROM Log AS A JOIN WorkList AS B ON B.id = A.idWl WHERE A.tipo = 'Scrap' " + param + "ORDER BY fechaInicio DESC", conn))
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
    public DataTable obtenerScrapEstacion(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT A.IdUsuario, A.Estacion, CONVERT(varchar, A.fechaInicio, 103) AS fechaInicio, B.id, " +
                    "B.workList, B.orden FROM Log AS A JOIN WorkList AS B ON B.id = A.idWl WHERE A.tipo = 'Scrap' " + param + "ORDER BY fechaInicio DESC", conn))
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
    public DataTable obtenerScrapUsuario(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT A.IdUsuario, A.Estacion, CONVERT(varchar, A.fechaInicio, 103) AS fechaInicio, B.id, " +
                    "B.workList, B.orden, U.nombre FROM Log AS A JOIN WorkList AS B ON B.id = A.idWl RIGHT JOIN seg.Usuario AS U ON B.idusuario = U.ID WHERE A.tipo = 'Scrap' " + param + "ORDER BY fechaInicio DESC", conn))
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

    public DataTable obtenerScrapNParte(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT DISTINCT A.IdUsuario, A.Estacion, CONVERT(varchar, A.fechaInicio, 103) AS fechaInicio, B.id, " +
                    "B.workList, B.orden FROM Log AS A JOIN WorkList AS B ON B.id = A.idWl WHERE A.tipo = 'Scrap' " + param + "ORDER BY fechaInicio DESC", conn))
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

    //metodo para obtener las etiquetas erroneas
    public DataTable obtenerEtiquetas(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT A.IdUsuario, C.Linea, CONVERT(varchar, A.fechaInicio, 103) AS fechaInicio, B.id, A.autorizaLectura, B.rfid, " +
                    "B.workList, B.orden FROM Log AS A JOIN WorkList AS B ON B.id = A.idWl JOIN Linea AS C ON C.id = B.estacion WHERE A.tipo = 'Error Etiqueta' " + param + "ORDER BY fechaInicio DESC", conn))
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

    //metodo para exportar la tabla PESO TOTAL: 630 KG
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT A.tipo, C.Nombre, A.estacion, A.fechaInicio, A.observaciones, A.turno, (SELECT workList FROM WorkList AS B WHERE B.id = A.idWl) ";
            comando += "AS idWl, A.orden, A.stdPack, A.stdBolsa FROM [Log] AS A JOIN seg.Usuario AS C ON C.ID = A.idUsuario WHERE A.ID > @id";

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

    //metodo para obtener la suma del scrap de una orden y usuario en especifico
    public long sumaScrap()
    {
        try
        {
            long total = 0;
            comando = "SELECT SUM(CAST(observaciones AS int)) AS total FROM Log WHERE tipo = 'Scrap' AND idUsuario = @user AND estacion = @ln " +
                "AND idWl = @wl";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@ln", estacion));
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                total = long.Parse(reader["total"].ToString());
                            }
                        }
                    }
                }
            }
            return total;
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para obtener la suma del scrap de una orden y usuario en especifico
    public long sumaScrap(int ln)
    {
        try
        {
            long total = 0;
            comando = "SELECT SUM(CAST(observaciones AS int)) AS total FROM Log WHERE tipo = 'Scrap' AND estacion = @ln " +
                "AND idWl = @wl";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ln", ln));
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                if (reader["total"].ToString() != "")
                                {
                                    total = long.Parse(reader["total"].ToString());
                                }
                            }
                        }
                    }
                }
            }
            return total;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable sucesosHU(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT worklist.worklist, worklist.orden, rfid, tipo, observaciones, fechaInicio, linea.id, log.idUsuario, autorizaLectura from log, WorkList, linea, seg.Usuario" +
                    " where log.estacion = linea.id and worklist.id = idWl and Usuario.id = log.idUsuario and (tipo = 'Error etiqueta std pack HU' or tipo = 'Error etiqueta pieza HU') " + param, conn))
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

    // Funcion para la reimpresion, para ver si se imprimio el stdpack
    public bool ExisteStdPack(string orden, int etiqueta)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = "SELECT * FROM Log WHERE orden = @orden AND stdPack = @etiqueta";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@orden", orden);
                cmd.Parameters.AddWithValue("@etiqueta", etiqueta);
                con.Open();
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
        }
        catch (Exception ex) { throw ex; }
    }

    // Funcion para obtener la ruta de la etiqueta de stdPack
    public string GetRutastdPack(int idWl, int stdPack)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                // Consulta para obtener la columna Observaciones
                string query = "SELECT Observaciones FROM Log WHERE idWl = @idWl AND stdPack = @stdPack";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idWl", idWl);
                cmd.Parameters.AddWithValue("@stdPack", stdPack);

                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) // Verifica si hay resultados
                    {
                        return reader["Observaciones"] != DBNull.Value ? reader["Observaciones"].ToString() : "ruta no disponible";
                    }
                    else
                    {
                        return "ruta no disponible"; // Si no hay filas
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Manejo de errores
            throw new Exception("Error al obtener la ruta.", ex);
        }
    }

}