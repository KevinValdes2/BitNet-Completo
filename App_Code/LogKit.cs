using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de LogKit
/// </summary>
public class LogKit
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long workList { get; set; }
    public string nparte { get; set; }
    public string claveCliente { get; set; }
    public DateTime fecha { get; set; }
    public int usuario { get; set; }
    public string nombreUsuario { get; set; }
    public int linea { get; set; }
    public string tipo { get; set; }
    public double stdPack { get; set; }
    public double stdBolsa { get; set; }
    public int serie { get; set; }
    public string imprimir { get; set; }
    public int impresas { get; set; }
    public int cantImpresa { get; set; }
    

    public LogKit()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO LogKit(workList, nparte, claveCliente, fecha, usuario, nombreUsuario, linea, tipo, stdPack, stdBolsa, serie, imprimir, impresas, cantImpresa) ";
            comando += "VALUES(@wl, @parte, @ccliente, GETDATE(), @user, @nombre, @ln, @tipo, @pack, @bolsa, @serie, @imp, @impresas, @cantImpresa)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombreUsuario));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", stdBolsa));
                    cmd.Parameters.Add(new SqlParameter("@serie", serie));
                    cmd.Parameters.Add(new SqlParameter("@imp", imprimir));
                    cmd.Parameters.Add(new SqlParameter("@impresas", impresas));
                    cmd.Parameters.Add(new SqlParameter("@cantImpresa", cantImpresa));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para actualizar la cantidad impresa de etiquetas por WL y nparte en la tabla
    public void actualizarImpresas()
    {
        try
        {
            comando = "UPDATE LogKit SET impresas = @impresas ";
            comando += "WHERE  workList = @wl AND nparte = @nparte AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@impresas", impresas));
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para saber si ya se imprimió el kit
    public bool kitImpreso()
    {
        try
        {
            comando = "SELECT ID FROM LogKit WHERE workList = @wl AND nparte = @parte AND claveCliente = @ccliente AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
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

    //metodo para saber cuantos productos impresos ya se hicieron
    public int kitCantidadImpreso()
    {
        try
        {
            int cuantos = 0;

            comando = "SELECT COUNT(ID) AS cuantos FROM LogKit WHERE workList = @wl AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                cuantos = int.Parse(reader["cuantos"].ToString());
                            }
                        }

                        return cuantos;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }


    //metodo para saber cuantos productos impresos ya se hicieron por worklist y nParte
    public int kitCantidadImpresoNParte(long wl, string npart)
    {
        try
        {
            int cuantos = 0;
            comando = "SELECT COUNT(ID) AS cuantos FROM LogKit WHERE workList = @wl AND nparte = @nparte AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", wl));
                    cmd.Parameters.Add(new SqlParameter("@nparte", npart));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                cuantos = int.Parse(reader["cuantos"].ToString());
                            }
                        }

                        return cuantos;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para saber el total de piezas leidas de la worklist
    public int totalPiezaUsuario()
    {
        try
        {
            int numero = 0;
            comando = "SELECT COUNT(id) AS cuantos FROM LogKit WHERE worklist = @id ";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["cuantos"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para saber el total de piezas leidas en la worklist
    public int totalKitWorkList()
    {
        try
        {
            int numero = 0;
            comando = "SELECT COUNT(id) AS cuantos FROM LogKit WHERE worklist = @id AND nparte = @ccliente AND tipo = 'Lectura'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nparte));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["cuantos"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para saber la cantidad de etiquetas impresas del paquete en el logKit
    public int totalImpresionesKitWorkList()
    {
        try
        {
            int numero = 0;
            comando = "SELECT ISNULL(SUM(cant),0) AS impresiones FROM LogKit WHERE worklist = @id AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nparte));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["impresiones"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }


    //metodo para saber la cantidad de etiquetas impresas del paquete en el logKit
    public int totalCantImpresionesKitWorkList()
    {
        try
        {
            int numero = 0;
            comando = "SELECT ISNULL(COUNT(cantImpresa),0) AS impresiones FROM LogKit WHERE worklist = @id AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["impresiones"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para saber la cantidad de etiquetas impresas del paquete en el logKit
    public int totalImpresionesKitWorkListAndNParte()
    {
        try
        {
            int numero = 0;
            comando = "SELECT ISNULL(COUNT(id),0) AS impresiones FROM LogKit WHERE worklist = @id AND nparte = @ccliente AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nparte));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["impresiones"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }


    //metodo para saber la cantidad de etiquetas impresas del paquete en el logKit
    public int totalCantImpresionesKitWorkListAndNParte()
    {
        try
        {
            int numero = 0;
            comando = "SELECT ISNULL(COUNT(cantImpresa),0) AS impresiones FROM LogKit WHERE worklist = @id AND nparte = @ccliente AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nparte));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["impresiones"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para saber la cantidad de etiquetas impresas leídas del paquete en el logKit
    public int totalImpresionesLeidasKitWorkListAndNParte()
    {
        try
        {
            int numero = 0;
            comando = "SELECT ISNULL(COUNT(serie),0) AS impresiones FROM LogKit WHERE worklist = @id AND nparte = @ccliente AND tipo = 'Lectura'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nparte));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["impresiones"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para saber la cantidad de etiquetas impresas leídas del paquete en el logKit
    public int totalLeidasKitWorkList()
    {
        try
        {
            int numero = 0;
            comando = "SELECT ISNULL(COUNT(serie),0) AS Leidas FROM LogKit WHERE worklist = @id AND tipo = 'Lectura'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["Leidas"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para saber la cantidad de etiquetas impresas leídas del paquete en el logKit
    public int vcsImpresaKitWorkList()
    {
        try
        {
            int numero = 0;
            comando = "SELECT ISNULL(MAX(impresas),0) AS Leidas FROM LogKit WHERE worklist = @id AND tipo = 'Impresion'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["Leidas"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para obtener los registros con la cantidad de etiquetas impresas del paquete en el logKit
    public int totalLecturasKitWorkList(int cant)
    {
        try
        {
            int numero = 0;
            comando = "SELECT COUNT(serie) as lecturas FROM LogKit WHERE worklist = @id AND serie = @serie AND tipo = 'Lectura'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@serie", cant));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["lecturas"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para sumar el total de productos leidos
    public int sumaLogKit()
    {
        try
        {
            int numero = 0;
            comando = "SELECT COUNT(id) AS cuantos FROM LogKit WHERE worklist = @id AND tipo = 'Lectura'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["cuantos"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para saber si existe el kit en el log
    public bool existe()
    {
        try
        {
            comando = "SELECT id FROM LogKit WHERE workList = @wl AND nparte = @ccliente AND tipo = 'Impresion' ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nparte));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                serie = int.Parse(reader["serie"].ToString());
                            }
                            return true;
                        }
                        else
                        {
                            serie = 1;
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

    //metodo para saber si existe el kit en el log
    public bool existeSinSerie()
    {
        try
        {
            comando = "SELECT TOP(1) serie FROM LogKit WHERE workList = @wl AND nparte = @ccliente AND tipo = 'Lectura' ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nparte));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                serie = int.Parse(reader["serie"].ToString());
                            }
                            return true;
                        }
                        else
                        {
                            serie = 1;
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

    //metodo para saber si existe el kit en el log con serie
    public int existeConSerie()
    {
        try
        {
            int cuantos = 0;
            comando = "SELECT COUNT(ID) AS cuantos FROM LogKit WHERE workList = @wl AND nparte = @ccliente AND serie = @serie AND tipo = 'Lectura'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", nparte));
                    cmd.Parameters.Add(new SqlParameter("@serie", serie));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                cuantos = int.Parse(reader["cuantos"].ToString());
                            }
                            return cuantos;
                        }
                        else
                        {
                            return cuantos;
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

    //metodo para saber si es el ultimo kit del producto
    public int ultimoKit()
    {
        try
        {
            int cuantos = 0;
            comando = "SELECT COUNT(ID) AS cuantos FROM LogKit WHERE workList = @wl AND serie = @serie AND imprimir = 'SI' AND tipo = 'Lectura'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@serie", serie));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                cuantos = int.Parse(reader["cuantos"].ToString());
                            }
                            return cuantos;
                        }
                        else
                        {
                            return cuantos;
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

    //metodo para actualizar a no la impresion del kit
    public void noImprimir()
    {
        try
        {
            comando = "UPDATE LogKit SET imprimir = 'NO' WHERE workList = @wl AND serie = @serie AND tipo = 'Lectura' AND imprimir = 'SI'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@serie", serie));
                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para obtener los kit guardados
    public DataTable kitLeidos()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT DISTINCT(nparte), claveCliente FROM LogKit WHERE worklist = @id AND tipo = 'Lectura'";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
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

    //metodo para saber el ultimo usuario que realizó la lectura del kit
    public string usuarioKitLeido()
    {
        try
        {
            string nombre = "";

            comando = "SELECT TOP(1) A.Nombre FROM seg.Usuario AS A JOIN LogKit AS B ON A.id = B.usuario WHERE B.workList = @id AND nparte = @parte ORDER BY B.id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                nombre = reader["Nombre"].ToString();
                            }
                        }
                    }
                }
            }
            return nombre;
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para saber cuantos kits han sido leidos en la wl
    public int cuantosKitCapturados()
    {
        try
        {
            int cuantos = 0;
            comando = "SELECT COUNT(ID) AS cuantos FROM LogKit WHERE tipo = 'Lectura' AND workList = @id AND nparte = @parte AND claveCliente = @ccliente";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                cuantos = int.Parse(reader["cuantos"].ToString());
                            }
                        }
                    }
                }
            }
            return cuantos;
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para saber el ultimo registro de lectura del kit
    public string ultimaFechaLeido()
    {
        try
        {
            string fecha = "";
            comando = "SELECT TOP(1) fecha FROM LogKit WHERE workList = @id AND nparte = @clave AND claveCliente = @ccliente ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", workList));
                    cmd.Parameters.Add(new SqlParameter("@clave", nparte));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                fecha = reader["fecha"].ToString();
                            }
                        }
                    }
                }
            }
            return fecha;
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    public void obtenerUsuario()
    {
        try
        {
            // Busca el nombre del usuario basado en el ID guardado en LogKit
            // Se une con la tabla seg.Usuario para obtener el nombre real
            comando = "SELECT TOP(1) U.Nombre FROM LogKit K " +
                      "JOIN seg.Usuario U ON U.ID = K.usuario " +
                      "WHERE K.workList = @wl AND K.nparte = @parte " +
                      "ORDER BY K.id DESC";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@parte", nparte));
                    
                    object result = cmd.ExecuteScalar();
                    
                    if (result != null)
                    {
                        nombreUsuario = result.ToString();
                    }
                    else
                    {
                        nombreUsuario = "Sin Asignar";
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