using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Web.UI.WebControls.WebParts;
using System.Net.NetworkInformation;

/// <summary>
/// Descripción breve de Linea
/// </summary>
public class Linea
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public int id { get; set; }
    public string linea { get; set; }
    public int numero { get; set; }
    public string huella { get; set; }
    public double segundos { get; set; }
    public string impresoraSingle { get; set; }
    public string impresoraMaster { get; set; }
    public string impresora3 { get; set; }
    public string impresora4 { get; set; }
    public string stdPack { get; set; }
    public string single600 { get; set; }
    public string master600 { get; set; }
    public string impresora3600 { get; set; }
    public string impresora4600 { get; set; }
    public string zplSingle600 { get; set; }
    public string zplMaster600 { get; set; }
    public string zplImpresora3600 { get; set; }
    public string zplImpresora4600 { get; set; }
    public bool alerta { get; set; }
    public string mensajeAlerta { get; set; }
    public string mensajeNoAlerta { get; set; }
    public double tiempoAlerta { get; set; }
    public bool ftq { get; set; }
    public string qr { get; set; }
    public double zoomAlerta { get; set; }

    public string impresora200dp { get; set; }
    public string impresora600dp { get; set; }
    public bool autorizacionOP { get; set; }
    public bool autorizacionPP { get; set; }
    public bool validacionPresencia { get; set; }
    public string ipPLC { get; set; }
    public string puertoPLC { get; set; }
    public int variablePLC { get; set; }
    public bool conteoPLC { get; set; }
    public string apiSensor1 { get; set; }
    public string apiSensor2 { get; set; }
    public string sensor1 { get; set; }
    public string sensor2 { get; set; }
    public float distanciaSensor1 { get; set; }
    public float distanciaSensor2 { get; set; }
    public int tiempoDeteccion1 { get; set; }
    public int tiempoDeteccion2 { get; set; }
    public bool anotarComponentes { get; set; }
    public bool anotarUsuarios { get; set; }
    public bool cantidadPiezasCorrectas { get; set; }
    public bool lecturaEscaner { get; set; }
    public bool incrementarDespues { get; set; }
    public bool anotarFixure { get; set; }
    public string lado { get; set; }
    public bool lecturaStdPack { get; set; }
    public bool subProceso { get; set; }
    public bool noDeclararFG { get; set; }
    public Linea()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
public void insertar()
{
    try
    {
        comando = "INSERT INTO Linea(lecturaStdPack, linea, numero, huella, segundos, impresoraSingle, impresoraMaster, impresora3, impresora4, stdPack, single600, master600, " +
            "impresora3600, impresora4600, zplSingle600, zplMaster600, zplImpresora3600, zplImpresora4600, alerta, mensajeAlerta, mensajeNoAlerta, tiempoAlerta, ftq, zoomAlerta, " +
            "qr, impresora200dp, impresora600dp, autorizacionOP, autorizacionPP, validacionPResencia, ipPLC, puertoPLC, variablePLC, conteoPLC, anotarComponentes, anotarUsuarios, " +
            "IPSensor1, IPSensor2, sensor1, distanciaSensor1, sensor2, distanciaSensor2, tiempoDeteccion1, tiempoDeteccion2, lecturaEscaner, incrementarDespues, anotarFixure, lado, cantidadPiezasCorrectas, subProceso, noDeclararFG) " +
            "VALUES(@lecturaStdPack, @ln, @num, @hll, @sec, @single, @master, @imp3, @imp4, @pack, @s600, @m600, @imp3600, @imp4600, @zplS600, @zplM600, @zplI3600, @zplI4600, " +
            "@alerta, @mnsjAlerta, @mnsjNoA, @tiempo, @ftq, @zoom, @qr, @impresora200dp, @impresora600dp, @autorizacionOP, @autorizacionPP, @validacionPresencia, @ipPLC, @puertoPLC, @variablePLC, @conteoPLC, @anotarComponentes, @anotarUsuarios, " +
            "@IPSensor1, @IPSensor2, @sensor1, @distanciaSensor1, @sensor2, @distanciaSensor2, @tiempoDeteccion1, @tiempoDeteccion2, @lecturaEscaner, @incrementarDespues, @anotarFixure, @lado, @cantidadPiezasCorrectas, @subProceso, @noDeclararFG); " +
            "SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@ln", linea));
                cmd.Parameters.Add(new SqlParameter("@num", numero));
                cmd.Parameters.Add(new SqlParameter("@hll", huella));
                cmd.Parameters.Add(new SqlParameter("@sec", segundos));
                cmd.Parameters.Add(new SqlParameter("@single", impresoraSingle));
                cmd.Parameters.Add(new SqlParameter("@master", impresoraMaster));
                cmd.Parameters.Add(new SqlParameter("@imp3", impresora3));
                cmd.Parameters.Add(new SqlParameter("@imp4", impresora4));
                cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                cmd.Parameters.Add(new SqlParameter("@s600", single600));
                cmd.Parameters.Add(new SqlParameter("@m600", master600));
                cmd.Parameters.Add(new SqlParameter("@imp3600", impresora3600));
                cmd.Parameters.Add(new SqlParameter("@imp4600", impresora4600));
                cmd.Parameters.Add(new SqlParameter("@zplS600", zplSingle600));
                cmd.Parameters.Add(new SqlParameter("@zplM600", zplMaster600));
                cmd.Parameters.Add(new SqlParameter("@zplI3600", zplImpresora3600));
                cmd.Parameters.Add(new SqlParameter("@zplI4600", zplImpresora4600));
                cmd.Parameters.Add(new SqlParameter("@alerta", alerta));
                cmd.Parameters.Add(new SqlParameter("@mnsjAlerta", mensajeAlerta));
                cmd.Parameters.Add(new SqlParameter("@mnsjNoA", mensajeNoAlerta));
                cmd.Parameters.Add(new SqlParameter("@tiempo", tiempoAlerta));
                cmd.Parameters.Add(new SqlParameter("@ftq", ftq));
                cmd.Parameters.Add(new SqlParameter("@zoom", zoomAlerta));
                cmd.Parameters.Add(new SqlParameter("@qr", qr));
                cmd.Parameters.Add(new SqlParameter("@impresora200dp", impresora200dp));
                cmd.Parameters.Add(new SqlParameter("@impresora600dp", impresora600dp));
                cmd.Parameters.Add(new SqlParameter("@autorizacionOP", autorizacionOP));
                cmd.Parameters.Add(new SqlParameter("@autorizacionPP", autorizacionPP));
                cmd.Parameters.Add(new SqlParameter("@validacionPresencia", validacionPresencia));
                cmd.Parameters.Add(new SqlParameter("@ipPLC", ipPLC));
                cmd.Parameters.Add(new SqlParameter("@puertoPLC", puertoPLC));
                cmd.Parameters.Add(new SqlParameter("@variablePLC", variablePLC));
                cmd.Parameters.Add(new SqlParameter("@conteoPLC", conteoPLC));
                cmd.Parameters.Add(new SqlParameter("@anotarComponentes", anotarComponentes));
                cmd.Parameters.Add(new SqlParameter("@anotarUsuarios", anotarUsuarios));

                // Codigo para los sensores
                cmd.Parameters.Add(new SqlParameter("@IPSensor1", apiSensor1));
                cmd.Parameters.Add(new SqlParameter("@IPSensor2", apiSensor2));

                cmd.Parameters.Add(new SqlParameter("@sensor1", sensor1));
                cmd.Parameters.Add(new SqlParameter("@sensor2", sensor2));

                cmd.Parameters.Add(new SqlParameter("@distanciaSensor1", distanciaSensor1));
                cmd.Parameters.Add(new SqlParameter("@distanciaSensor2", distanciaSensor2));

                cmd.Parameters.Add(new SqlParameter("@tiempoDeteccion1", tiempoDeteccion1));
                cmd.Parameters.Add(new SqlParameter("@tiempoDeteccion2", tiempoDeteccion2));

                // Habilitar lectura para escaner
                cmd.Parameters.Add(new SqlParameter("@lecturaEscaner", lecturaEscaner));

                // Incrementar +1 antes o despues de lectura por escaner
                cmd.Parameters.Add(new SqlParameter("@incrementarDespues", incrementarDespues));

                // Omitir la fixure
                cmd.Parameters.Add(new SqlParameter("@anotarFixure", anotarFixure));

                cmd.Parameters.Add(new SqlParameter("@subProceso", subProceso));

                cmd.Parameters.Add(new SqlParameter("@noDeclararFG", noDeclararFG));

                // Lado
                cmd.Parameters.Add(new SqlParameter("@lado", lado));

                // Habilitar que cuando una orden ya esta iniciada con piezas, que pregunte si las piezas son correctas o no
                cmd.Parameters.Add(new SqlParameter("@cantidadPiezasCorrectas", cantidadPiezasCorrectas));
                cmd.Parameters.Add(new SqlParameter("@lecturaStdPack", lecturaStdPack));

                // Aquí obtenemos el nuevo ID de la línea
                id = Convert.ToInt32(cmd.ExecuteScalar());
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
            comando = "UPDATE Linea SET linea = @ln, lecturaStdPack = @lecturaStdPack, numero = @num, huella = @hll, segundos = @sec, impresoraSingle = @single, impresoraMaster = @master, " +
                "impresora3 = @imp3, impresora4 = @imp4, stdPack = @pack, single600 = @s600, master600 = @m600, impresora3600 = @imp3600, " +
                "impresora4600 = @imp4600, zplSingle600 = @zplS600, zplMaster600 = @zplM600, zplImpresora3600 = @zplI3600, zplImpresora4600 = @zplI4600, IPSensor1 = @IPSensor1, IPSensor2 = @IPSensor2, sensor1 = @sensor1, sensor2 = @sensor2, distanciaSensor1 = @distanciaSensor1, distanciaSensor2 = @distanciaSensor2, tiempoDeteccion1 = @tiempoDeteccion1, tiempoDeteccion2 = @tiempoDeteccion2," +
                "alerta = @alerta, cantidadPiezasCorrectas = @cantidadPiezasCorrectas, mensajeAlerta = @mnsjAlerta, lado = @lado, lecturaEscaner = @lecturaEscaner, mensajeNoAlerta = @mnsjNoA, tiempoAlerta = @tiempo, ftq = @ftq, zoomAlerta = @zoom, qr = @qr, impresora200dp = @impresora200dp, impresora600dp = @impresora600dp,  autorizacionOP = @autorizacionOP, autorizacionPP = @autorizacionPP, validacionPresencia = @validacionPresencia, ipPLC = @ipPLC, puertoPLC = @puertoPLC, anotarComponentes = @anotarComponentes, anotarUsuarios = @anotarUsuarios, variablePLC = @variablePLC, anotarFixure = @anotarFixure, subProceso = @subProceso, noDeclararFG = @noDeclararFG, conteoPLC = @conteoPLC, incrementarDespues = @incrementarDespues " +
                "WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    cmd.Parameters.Add(new SqlParameter("@num", numero));
                    cmd.Parameters.Add(new SqlParameter("@hll", huella));
                    cmd.Parameters.Add(new SqlParameter("@sec", segundos));
                    cmd.Parameters.Add(new SqlParameter("@single", impresoraSingle));
                    cmd.Parameters.Add(new SqlParameter("@master", impresoraMaster));
                    cmd.Parameters.Add(new SqlParameter("@imp3", impresora3));
                    cmd.Parameters.Add(new SqlParameter("@imp4", impresora4));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@s600", single600));
                    cmd.Parameters.Add(new SqlParameter("@m600", master600));
                    cmd.Parameters.Add(new SqlParameter("@imp3600", impresora3600));
                    cmd.Parameters.Add(new SqlParameter("@imp4600", impresora4600));
                    cmd.Parameters.Add(new SqlParameter("@zplS600", zplSingle600));
                    cmd.Parameters.Add(new SqlParameter("@zplM600", zplMaster600));
                    cmd.Parameters.Add(new SqlParameter("@zplI3600", zplImpresora3600));
                    cmd.Parameters.Add(new SqlParameter("@zplI4600", zplImpresora4600));

                    // Codigo para los sensores
                    cmd.Parameters.Add(new SqlParameter("@IPSensor1", apiSensor1));
                    cmd.Parameters.Add(new SqlParameter("@IPSensor2", apiSensor2));

                    cmd.Parameters.Add(new SqlParameter("@sensor1", sensor1));
                    cmd.Parameters.Add(new SqlParameter("@sensor2", sensor2));

                    cmd.Parameters.Add(new SqlParameter("@distanciaSensor1", distanciaSensor1));
                    cmd.Parameters.Add(new SqlParameter("@distanciaSensor2", distanciaSensor2));

                    cmd.Parameters.Add(new SqlParameter("@tiempoDeteccion1", tiempoDeteccion1));
                    cmd.Parameters.Add(new SqlParameter("@tiempoDeteccion2", tiempoDeteccion2));

                    cmd.Parameters.Add(new SqlParameter("@alerta", alerta));
                    cmd.Parameters.Add(new SqlParameter("@mnsjAlerta", mensajeAlerta));

                    // Habilitar lectura por escaner
                    cmd.Parameters.Add(new SqlParameter("@lecturaEscaner", lecturaEscaner));

                    cmd.Parameters.Add(new SqlParameter("@mnsjNoA", mensajeNoAlerta));
                    cmd.Parameters.Add(new SqlParameter("@tiempo", tiempoAlerta));
                    cmd.Parameters.Add(new SqlParameter("@ftq", ftq));
                    cmd.Parameters.Add(new SqlParameter("@zoom", zoomAlerta));
                    cmd.Parameters.Add(new SqlParameter("@qr", qr));
                    cmd.Parameters.Add(new SqlParameter("@impresora200dp", impresora200dp));
                    cmd.Parameters.Add(new SqlParameter("@impresora600dp", impresora600dp));
                    cmd.Parameters.Add(new SqlParameter("@autorizacionOP", autorizacionOP));
                    cmd.Parameters.Add(new SqlParameter("@autorizacionPP", autorizacionPP));
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    cmd.Parameters.Add(new SqlParameter("@validacionPresencia", validacionPresencia));
                    cmd.Parameters.Add(new SqlParameter("@ipPLC", ipPLC));
                    cmd.Parameters.Add(new SqlParameter("@puertoPLC", puertoPLC));
                    cmd.Parameters.Add(new SqlParameter("@variablePLC", variablePLC));
                    cmd.Parameters.Add(new SqlParameter("@conteoPLC", conteoPLC));
                    // Acomodar los dos parametros de anotarcomponentes y usuarios, ret parece ser si no es reavierta, y no sale cuando es reabierta
                    cmd.Parameters.Add(new SqlParameter("@anotarComponentes", anotarComponentes));
                    cmd.Parameters.Add(new SqlParameter("@anotarUsuarios", anotarUsuarios));

                    // Incrementar +1 antes o despues de lectura por escaner
                    cmd.Parameters.Add(new SqlParameter("@incrementarDespues", incrementarDespues));

                    // Omitir la fixure
                    cmd.Parameters.Add(new SqlParameter("@anotarFixure", anotarFixure));

                    cmd.Parameters.Add(new SqlParameter("@subProceso", subProceso));

                    cmd.Parameters.Add(new SqlParameter("@noDeclararFG", noDeclararFG));

                    // Lado
                    cmd.Parameters.Add(new SqlParameter("@lado", lado));

                    // Habilitar que cuando una orden ya esta iniciada con piezas, que pregunte si las piezas son correctas o no
                    cmd.Parameters.Add(new SqlParameter("@cantidadPiezasCorrectas", cantidadPiezasCorrectas));
                    cmd.Parameters.Add(new SqlParameter("@lecturaStdPack", lecturaStdPack));


                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // Método refactorizado para buscar los datos de una línea
    public void buscar()
    {
        try
        {
            string query = "SELECT * FROM Linea WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@id", id));
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    // Se asume que se retorna una única fila, de lo contrario se puede usar while(reader.Read())
                    if (reader.Read())
                    {
                        // Asignaciones directas sin validación adicional
                        linea = reader["linea"].ToString();
                        numero = int.Parse(reader["numero"].ToString());
                        huella = reader["huella"].ToString();
                        segundos = float.Parse(reader["segundos"].ToString());
                        impresoraSingle = reader["impresoraSingle"].ToString();
                        impresoraMaster = reader["impresoraMaster"].ToString();
                        impresora3 = reader["impresora3"].ToString();
                        impresora4 = reader["impresora4"].ToString();
                        stdPack = reader["stdPack"].ToString();
                        single600 = reader["single600"].ToString();
                        master600 = reader["master600"].ToString();
                        impresora3600 = reader["impresora3600"].ToString();
                        impresora4600 = reader["impresora4600"].ToString();
                        zplSingle600 = reader["zplSingle600"].ToString();
                        zplMaster600 = reader["zplMaster600"].ToString();
                        zplImpresora3600 = reader["zplImpresora3600"].ToString();
                        zplImpresora4600 = reader["zplImpresora4600"].ToString();
                        alerta = bool.Parse(reader["alerta"].ToString());
                        mensajeAlerta = reader["mensajeAlerta"].ToString();
                        mensajeNoAlerta = reader["mensajeNoAlerta"].ToString();
                        tiempoAlerta = double.Parse(reader["tiempoAlerta"].ToString());
                        ftq = bool.Parse(reader["ftq"].ToString());
                        zoomAlerta = double.Parse(reader["zoomAlerta"].ToString());
                        qr = reader["qr"].ToString();
                        impresora200dp = reader["impresora200dp"].ToString();
                        impresora600dp = reader["impresora600dp"].ToString();

                        // Validación de cadenas vacías para valores booleanos
                        autorizacionOP = ParseBoolOrDefault(reader["autorizacionOP"], false);
                        autorizacionPP = ParseBoolOrDefault(reader["autorizacionPP"], false);
                        validacionPresencia = ParseBoolOrDefault(reader["validacionPresencia"], false);
                        conteoPLC = ParseBoolOrDefault(reader["conteoPLC"], false);

                        // Asignaciones con validación de DBNull
                        ipPLC = reader.IsDBNull(reader.GetOrdinal("ipPLC")) ? "0" : reader["ipPLC"].ToString();
                        puertoPLC = reader.IsDBNull(reader.GetOrdinal("puertoPLC")) ? "0" : reader["puertoPLC"].ToString();
                        variablePLC = reader.IsDBNull(reader.GetOrdinal("variablePLC")) ? 0 : int.Parse(reader["variablePLC"].ToString());

                        apiSensor1 = reader.IsDBNull(reader.GetOrdinal("IPSensor1")) ? "0" : reader["IPSensor1"].ToString();
                        apiSensor2 = reader.IsDBNull(reader.GetOrdinal("IPSensor2")) ? "0" : reader["IPSensor2"].ToString();
                        sensor1 = reader.IsDBNull(reader.GetOrdinal("sensor1")) ? "NO" : reader["sensor1"].ToString();
                        distanciaSensor1 = reader.IsDBNull(reader.GetOrdinal("distanciaSensor1")) ? 1 : float.Parse(reader["distanciaSensor1"].ToString());
                        tiempoDeteccion1 = reader.IsDBNull(reader.GetOrdinal("tiempoDeteccion1")) ? 1 : int.Parse(reader["tiempoDeteccion1"].ToString());
                        sensor2 = reader.IsDBNull(reader.GetOrdinal("sensor2")) ? "NO" : reader["sensor2"].ToString();
                        distanciaSensor2 = reader.IsDBNull(reader.GetOrdinal("distanciaSensor2")) ? 1 : float.Parse(reader["distanciaSensor2"].ToString());
                        tiempoDeteccion2 = reader.IsDBNull(reader.GetOrdinal("tiempoDeteccion2")) ? 1 : int.Parse(reader["tiempoDeteccion2"].ToString());

                        // Lectura directa para columnas de tipo booleano
                        anotarComponentes = reader.IsDBNull(reader.GetOrdinal("anotarComponentes"))
                            ? false
                            : reader.GetBoolean(reader.GetOrdinal("anotarComponentes"));
                        anotarUsuarios = reader.IsDBNull(reader.GetOrdinal("anotarUsuarios"))
                            ? false
                            : reader.GetBoolean(reader.GetOrdinal("anotarUsuarios"));
                        lecturaEscaner = reader.IsDBNull(reader.GetOrdinal("lecturaEscaner"))
                            ? true
                            : reader.GetBoolean(reader.GetOrdinal("lecturaEscaner"));
                        incrementarDespues = reader.IsDBNull(reader.GetOrdinal("incrementarDespues"))
                            ? true
                            : reader.GetBoolean(reader.GetOrdinal("incrementarDespues"));
                        anotarFixure = reader.IsDBNull(reader.GetOrdinal("anotarFixure"))
                            ? false
                            : reader.GetBoolean(reader.GetOrdinal("anotarFixure"));
                        subProceso = reader.IsDBNull(reader.GetOrdinal("subProceso"))
                            ? false
                            : reader.GetBoolean(reader.GetOrdinal("subProceso"));
                        noDeclararFG = reader.IsDBNull(reader.GetOrdinal("noDeclararFG"))
                            ? false
                            : reader.GetBoolean(reader.GetOrdinal("noDeclararFG"));
                        lado = reader.IsDBNull(reader.GetOrdinal("lado"))
                            ? "derecho"
                            : reader["lado"].ToString();
                        cantidadPiezasCorrectas = reader.IsDBNull(reader.GetOrdinal("cantidadPiezasCorrectas"))
                            ? true
                            : reader.GetBoolean(reader.GetOrdinal("cantidadPiezasCorrectas"));
                        lecturaStdPack = reader.IsDBNull(reader.GetOrdinal("lecturaStdPack"))
                            ? false
                            : reader.GetBoolean(reader.GetOrdinal("lecturaStdPack"));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    /// <summary>
    /// Método auxiliar para convertir a booleano, retornando un valor predeterminado si la cadena está vacía.
    /// </summary>
    private bool ParseBoolOrDefault(object value, bool defaultValue)
    {
        string str = value.ToString();
        return string.IsNullOrEmpty(str) ? defaultValue : bool.Parse(str);
    }


    public DataTable lineas2()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "Exec ConsultaLineas";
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
            throw (ex);
        }
    }

    //metodo para obtener los datos de la tabla
    public DataTable lineas(string filtro, string ord, string dir)
    {
        try
        {
            string param = filtro;
            DataTable dt = new DataTable();
            comando = "SELECT * FROM Linea WHERE id > 0 " + param + " ORDER BY " + ord + " " + dir;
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
            throw (ex);
        }
    }

    //metodo para obtener los datos de la tabla
    public DataTable numeroLineas(string columna, string orden)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT numero, linea, lado FROM Linea ORDER BY " + columna + " " + orden;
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
            throw (ex);
        }
    }

    //metodo para exportar la tabla
    public DataTable exportarTabla()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT * FROM Linea";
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
        catch (Exception)
        {

            throw;
        }
    }

    //metodo para obtener las impresoras singles
    public DataTable impresorasSingles()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT impresoraSingle FROM Linea WHERE impresoraSingle <> '' AND impresoraSingle IS NOT NULL";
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
        catch (Exception)
        {

            throw;
        }
    }

    //metodo para cambiar de impresora
    public void modificarImpresora()
    {
        try
        {
            comando = "UPDATE Linea SET  impresoraSingle = @single, single600 = @s600  WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@single", impresoraSingle));
                    cmd.Parameters.Add(new SqlParameter("@s600", single600));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    // METODOS PARA LA TABLA DE REPORTESLINEAS.ASPX
    // Metodo para ver cuantas piezas hizo cada linea por cada hora filtrando por dias y por lineas
    public DataTable FilaPiezasLinea(int lineaBuscar, DateTime fechaBuscar, string orden)
    {
        try
        {
            string comando = "SELECT ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 7 THEN wld.id END) AS primera, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 8 THEN wld.id END) AS segunda, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 9 THEN wld.id END) AS tercera, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 10 THEN wld.id END) AS cuarta, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 11 THEN wld.id END) AS quinta, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 12 THEN wld.id END) AS sexta, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 13 THEN wld.id END) AS septima, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 14 THEN wld.id END) AS octava, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 15 THEN wld.id END) AS novena, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 16 THEN wld.id END) AS decima, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 17 THEN wld.id END) AS onceava, ";
            comando += "COUNT(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 18 THEN wld.id END) AS doceava ";
            comando += "FROM WorkListDet AS wld ";
            comando += "JOIN WorkList AS wl ON wld.idWl = wl.id ";
            comando += "JOIN Linea AS ln ON wl.estacion = ln.id ";
            comando += "WHERE (wld.tipo IS NULL OR wld.tipo = 'IMPRESION') ";
            comando += "AND CAST(wld.fechaAlta AS DATE) = @fechaBuscar ";
            comando += "AND wl.estacion = @lineaBuscar ";

            // Agregar condición para orden si está definido
            if (orden != "Seleccionar")
            {
                comando += "AND wl.orden = @orden ";
            }

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@fechaBuscar", fechaBuscar);
                    cmd.Parameters.AddWithValue("@lineaBuscar", lineaBuscar);

                    if (orden != "Seleccionar")
                    {
                        cmd.Parameters.AddWithValue("@orden", orden);
                    }

                    // Usar SqlDataAdapter para llenar el DataTable
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Ocurrió un error al obtener los datos de producción por hora.", ex);
        }
    }

    public DataTable PiezasPorHora(int lineaBuscar, DateTime fechaBuscar, string orden)
    {
        try
        {
            string comando = "SELECT ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 7 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS primera, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 8 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS segunda, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 9 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS tercera, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 10 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS cuarta, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 11 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS quinta, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 12 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS sexta, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 13 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS septima, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 14 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS octava, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 15 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS novena, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 16 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS decima, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 17 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS onceava, ";
            comando += "AVG(CASE WHEN DATEPART(HOUR, wld.fechaAlta) = 18 THEN CAST(p.RealCycle AS DECIMAL(10, 2)) END) AS doceava ";
            comando += "FROM WorkListDet AS wld ";
            comando += "JOIN WorkList AS wl ON wld.idWl = wl.id ";
            comando += "JOIN Linea AS ln ON wl.estacion = ln.id ";
            comando += "JOIN Producto AS p ON p.Clave = wl.worklist ";
            comando += "WHERE (wld.tipo IS NULL OR wld.tipo = 'IMPRESION') ";
            comando += "AND CAST(wld.fechaAlta AS DATE) = @fechaBuscar ";
            comando += "AND wl.estacion = @lineaBuscar ";

            // Agregar condición para orden si está definido
            if (orden != "Seleccionar")
            {
                comando += "AND wl.orden = @orden ";
            }

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@fechaBuscar", fechaBuscar);
                    cmd.Parameters.AddWithValue("@lineaBuscar", lineaBuscar);

                    if (orden != "Seleccionar")
                    {
                        cmd.Parameters.AddWithValue("@orden", orden);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataColumn column in dt.Columns)
                    {
                        if (column.DataType == typeof(decimal))
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                if (row.IsNull(column))
                                {
                                    row[column] = 0;
                                }
                            }
                        }
                    }

                    return dt;
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Ocurrió un error al obtener los datos de producción por hora.", ex);
        }
    }

    public DataTable TiempoCicloPieza(string orden, int lineaBuscar, DateTime fechaBuscar)
    {
        try
        {
            string comando = @"
            SELECT 
                AVG(CASE 
                        WHEN CAST(wld.fechaAlta AS DATE) = @fechaBuscar 
                        THEN CAST(p.metaPieza AS DECIMAL(10, 2)) 
                        ELSE 0 
                    END
                ) AS tiempoCicloProducto
            FROM 
                WorkListDet AS wld 
            JOIN 
                WorkList AS wl ON wld.idWl = wl.id 
            JOIN 
                Linea AS ln ON wl.estacion = ln.id 
            JOIN 
                Producto AS p ON p.Clave = wl.worklist 
            WHERE 
                (wld.tipo IS NULL OR wld.tipo = 'IMPRESION') 
                AND CAST(wld.fechaAlta AS DATE) = @fechaBuscar 
                AND wl.estacion = @lineaBuscar";

            // Agregar condición para orden si está definido
            if (orden != "Seleccionar")
            {
                comando += " AND wl.orden = @orden";
            }

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@lineaBuscar", lineaBuscar);
                    cmd.Parameters.AddWithValue("@fechaBuscar", fechaBuscar);

                    if (orden != "Seleccionar")
                    {
                        cmd.Parameters.AddWithValue("@orden", orden);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Asegurarse de que los valores NULL se conviertan a 0 en las columnas decimales
                    foreach (DataColumn column in dt.Columns)
                    {
                        if (column.DataType == typeof(decimal))
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                if (row.IsNull(column))
                                {
                                    row[column] = 0;
                                }
                            }
                        }
                    }

                    return dt;
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Ocurrió un error al obtener los datos de producción por hora.", ex);
        }


    }

    // Obtiene nada mas los nombres de todas las lineas
    public DataTable GetAtributesLines()
    {
        DataTable dataTable = new DataTable();
        try
        {
            string comando = "SELECT * FROM Linea;";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                dataTable.Load(reader);
            }
        }
        catch (Exception ex) { throw ex; }

        return dataTable;
    }

    //metodo para cambiar de impresora
    public void SetWorkListWorking(int idWorklistWorking, int idEstacion)
    {
        try
        {
            comando = "UPDATE Linea SET idWLWorking = @idWorklistWorking WHERE id = @idEstacion";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idWorklistWorking", idWorklistWorking));
                    cmd.Parameters.Add(new SqlParameter("@idEstacion", idEstacion));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    public void GetNumeroByLineaAndLado(string ladoTraducir)
    {
        string ladoTraducido = ladoTraducir == "RH" ? "derecho" : "izquierdo";
        try
        {
            comando = "SELECT TOP 1 numero FROM Linea WHERE linea = @linea AND lado = @lado";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);

                cmd.Parameters.Add(new SqlParameter("@linea", linea));
                cmd.Parameters.Add(new SqlParameter("@lado", ladoTraducido));
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        numero = int.Parse(reader["numero"].ToString());
                    }
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    public bool ExisteLinea()
    {
        bool existe = false;

        try
        {
            string comando = "SELECT COUNT(1) FROM Linea WHERE linea = @linea";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);
                cmd.Parameters.Add(new SqlParameter("@linea", linea));

                int count = (int)cmd.ExecuteScalar();
                if (count > 0)
                {
                    existe = true;
                }
            }
        }
        catch (Exception ex) { throw ex; }

        return existe;
    }

    public bool NoDeclararFGByLineaId(int idLinea)
    {
        bool result = false;
        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            conn.Open();
            string query = "SELECT noDeclararFG FROM Linea WHERE id = @idLinea"; // Asegúrate que el nombre de columna sea correcto
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@idLinea", idLinea);
                object dbResult = cmd.ExecuteScalar();
                if (dbResult != null && dbResult != DBNull.Value)
                {
                    result = Convert.ToBoolean(dbResult);
                }
            }
        }
        return result;
    }

    public string ObtenerImpresoraMasterByIdLinea(int idLina)
    {
        try
        {
            string comando = "SELECT impresoraMaster FROM Linea WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@id", idLina);
                    object result = cmd.ExecuteScalar();
                    string impresoraMaster = (result != null && result != DBNull.Value) ? result.ToString() : string.Empty;
                    return impresoraMaster;
                }
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public bool ConteoPLCActivo(int pIdLinea)
    {
        const string sql = "SELECT conteoPLC FROM dbo.Linea WHERE id = @id;";

        using (var conn = new SqlConnection(cadena))
        using (var cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = pIdLinea;
            conn.Open();

            object result = cmd.ExecuteScalar();
            return result != null && result != DBNull.Value && (bool)result;
        }
    }

    public bool AlternarConteoPLC(int idLinea)
    {
        const string sql = @"
                            UPDATE dbo.Linea
                            SET conteoPLC = CASE WHEN conteoPLC = 1 THEN 0 ELSE 1 END
                            OUTPUT inserted.conteoPLC
                            WHERE id = @id;";

        using (var conn = new SqlConnection(cadena))
        using (var cmd = new SqlCommand(sql, conn))
        {
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = idLinea;
            conn.Open();
            return (bool)cmd.ExecuteScalar();  // Confiamos en que la fila existe
        }
    }

        /// <summary>
    /// Obtiene las conexiones PLC configuradas para una línea
    /// y hace ping a cada IP, regresando Nombre + Exito.
    /// </summary>
    public DataTable CargarConexionesPLC(int idLinea)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Nombre", typeof(string));
        dt.Columns.Add("Exito", typeof(bool));

        try
        {
            comando = "SELECT Ip, Nombre FROM LineaPLCRevisarConexion WHERE IdLinea = @idLinea";

            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.Add("@idLinea", SqlDbType.Int).Value = idLinea;
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ip = reader["Ip"].ToString();
                        string nombre = reader["Nombre"].ToString();

                        bool exito = HacerPing(ip);

                        DataRow row = dt.NewRow();
                        row["Nombre"] = nombre;
                        row["Exito"] = exito;
                        dt.Rows.Add(row);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return dt;
    }

    /// <summary>
    /// Realiza un ping simple a la IP indicada. true = responde, false = error.
    /// </summary>
    private bool HacerPing(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
            return false;

        try
        {
            using (var ping = new Ping())
            {
                // timeout 2000 ms para no bloquear demasiado
                PingReply reply = ping.Send(ip, 2000);
                return reply != null && reply.Status == IPStatus.Success;
            }
        }
        catch
        {
            // Cualquier error se considera como fallo en la conexión
            return false;
        }
    }



}