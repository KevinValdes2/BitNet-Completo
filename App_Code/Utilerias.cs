using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
//using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Utilerias
/// </summary>
public static class Utilerias
{
    //objetos
    static Log lg;

    public static int id = 0;
    public static long idLog { get; set; }

    //metodo para guardar los sucesos
    public static void insertarSuceso(string tipo, int usuario, int linea, string obs, int turno, long wl, string orden, int pack)
    {
        //instanciamos
        lg = new Log();

        //obtenemos datos
        lg.tipo = tipo;
        lg.idUsuario = usuario;
        lg.estacion = linea;
        lg.observaciones = obs;
        lg.turno = turno;
        lg.idWl = wl;
        lg.orden = orden;
        lg.stdPack = pack;

        //insertamos
        lg.insertar();

        idLog = lg.id;

    }
    public static void insertarSucesoHU(string tipo, int usuario, int linea, string obs, int turno, long wl, string orden, int pack, int autoriza)
    {
        //instanciamos
        lg = new Log();

        //obtenemos datos
        lg.tipo = tipo;
        lg.idUsuario = usuario;
        lg.estacion = linea;
        lg.observaciones = obs;
        lg.turno = turno;
        lg.idWl = wl;
        lg.orden = orden;
        lg.stdPack = pack;
        lg.autorizaLectura = autoriza;

        //insertamos
        lg.insertarHU();

        idLog = lg.id;

    }


    //metodo para calcular el turno
    public static int turno()
    {
        int dato = 0;
        DateTime horaActual = DateTime.Now;


        //validamos en que turno está
        if (horaActual.Hour > 7 && horaActual.Hour <= 15)
        {
            //turno 1
            dato = 1;
        }

        if (horaActual.Hour > 15 && horaActual.Hour <= 22)
        {
            //turno 2
            dato = 2;
        }

        if ((horaActual.Hour > 22 && horaActual.Minute > 30) && horaActual.Hour <= 7)
        {
            //turno 3
            dato = 3;
        }

        return dato;
    }

    //metodo para leer el archivo de config
    public static int leerConfig()
    {
        //leemos el contenido del archivo de configuracion
        using (StreamReader reader = new StreamReader(HttpContext.Current.Server.MapPath(@"configuracion/config.txt")))
        {
            try
            {
                string linea = "";

                while ((linea = reader.ReadLine()) != null)
                {
                    id = int.Parse(linea);
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        return id;
    }

    //metodo para quitar caracteres raros
    public static string limpiarCadena(string valor)
    {
        string texto = "";  

        texto = texto.Replace(",", "-");
        texto = texto.Replace(".", "-");
        texto = texto.Replace("*", "-");
        texto = texto.Replace("¿", "-");
        texto = texto.Replace("?", "-");
        texto = texto.Replace("¡", "-");
        texto = texto.Replace("!", "-");
        texto = texto.Replace("|", "-");
        texto = texto.Replace("°", "-");
        texto = texto.Replace("¬", "-");
        texto = texto.Replace("(", "-");
        texto = texto.Replace(")", "-");
        texto = texto.Replace("[", "-");
        texto = texto.Replace("]", "-");
        texto = texto.Replace("'", "-");
        texto = texto.Replace(" ", "-");
        
        return texto;
    }

    //metodo para el login de calidad con la huella
    public static void accesoCalidad(int linea, string tipo)
    {
        try
        {
            //insertamos en la tabla del loginHuella la estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO LoginHuella(estacion, fechaAlta, tipo) VALUES(@linea, GETDATE(), @tipo)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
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

    //metodo para el login de administracion con la huella
    public static void accesoAdmin(int linea, string tipo)
    {
        try
        {
            //insertamos en la tabla del loginHuella la estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO LoginHuella(estacion, fechaAlta, tipo) VALUES(@linea, GETDATE(), @tipo)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));

                    int fila = cmd.ExecuteNonQuery();
                }
            }

        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para obtener el usuario que accesó con huella
    public static int obtenerUsuarioHuella(int linea, string tipo)
    {
        try
        {
            int id = 0;
            //insertamos en la tabla del loginHuella la estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT idUsuario FROM LoginHuella WHERE estacion = @linea AND idUsuario IS NOT NULL AND tipo = @tipo AND activo = 'SI'", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["idUsuario"].ToString());
                            }
                        }
                    }
                }
            }

            return id;

        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para obtener el usuario que accesó con QR
    public static int obtenerUsuarioQR(int linea, string tipo)
    {
        try
        {
            int id = 0;
            //insertamos en la tabla Usuario la estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT idUsuario FROM LoginHuella WHERE estacion = @linea AND idUsuario IS NOT NULL AND tipo = @tipo AND activo = 'SI'", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["idUsuario"].ToString());
                            }
                        }
                    }
                }
            }

            return id;

        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para desactivar el login con huella
    public static void desactivarLoginHuella(int linea, string tipo)
    {
        try
        {
            //insertamos en la tabla del loginHuella la estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE LoginHuella SET activo = 'NO' WHERE estacion = @linea AND tipo = @tipo AND activo = 'SI'", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));

                    int fila = cmd.ExecuteNonQuery();
                }
            }

        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para descargar archivos
    public static void Download(string patch)
    {
        FileInfo toDownload = new FileInfo(HttpContext.Current.Server.MapPath(patch));

        HttpContext.Current.Response.Clear();
        HttpContext.Current.Response.AddHeader("Content-Disposition",
                   "attachment; filename=" + toDownload.Name);
        HttpContext.Current.Response.AddHeader("Content-Length",
                   toDownload.Length.ToString());
        HttpContext.Current.Response.ContentType = "application/octet-stream";
        HttpContext.Current.Response.WriteFile(patch);
        HttpContext.Current.Response.End();
    }

    //metodo para exportar la tabla de log
    public static DataTable exportarTabla()
    {
        try
        {
            DataTable dt = new DataTable();
            string comando = "SELECT A.tipo, C.Nombre, A.estacion, A.fechaInicio, A.observaciones, A.turno, (SELECT workList FROM WorkList AS B WHERE B.id = A.idWl) ";
            comando += "AS idWl, A.orden, A.stdPack FROM [Log] AS A JOIN seg.Usuario AS C ON C.ID = A.idUsuario";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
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

    //metodo para obtener el ultimo id de cada tabla
    public static long ultimoIdTabla(string campoId, string tabla)
    {
        try
        {
            long id = 0;
            string comando = "SELECT TOP(1) " + campoId + " FROM " + tabla + " ORDER BY " + campoId + " DESC";
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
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
                                id = long.Parse(reader[campoId].ToString());
                            }
                        }

                        return id;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para exportar la tabla de loginHuella
    public static DataTable exportarTablaLoginHuella(long id)
    {
        try
        {
            DataTable dt = new DataTable();
            string comando = "SELECT A.estacion, C.Nombre, A.estacion, A.fechaAlta, A.activo, A.tipo ";
            comando += "FROM LoginHuella AS A JOIN seg.Usuario AS C ON C.ID = A.idUsuario WHERE A.ID > @id";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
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

    //Insertar log de imrpesiones 31-03-2024
    public static void insertarLogImpresiones(long idWl, string nParte, string orden, string tipo, string archivo64, string zpl, int idUsuario, int idEstacion)
    {
        try
        {
            //insertamos en la tabla del loginHuella la estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO logImpresiones(idWorklist, nparte, orden, tipo, archivo64, zpl, idUsuario, fecha, idEstacion) VALUES(@idWl, @nparte, @orden, @tipo, @archivo64, @zpl, @idUsuario, GETDATE(), @idEstacion)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idWl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@nParte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
                    cmd.Parameters.Add(new SqlParameter("@archivo64", archivo64));
                    cmd.Parameters.Add(new SqlParameter("@zpl", zpl));
                    cmd.Parameters.Add(new SqlParameter("@idUsuario", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@idEstacion", idEstacion));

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