using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Lineas : System.Web.UI.Page
{
    private Linea estacion;

    protected void Page_Load(object sender, EventArgs e)
    {
        estacion = new Linea();
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        Limpiar();
    }

protected void guardarLbtn_Click(object sender, EventArgs e)
{
    // Rellenamos la instancia con los datos del formulario
    FillEstacionFromForm(estacion);

    // Valor serializado de "Revisar conexión PLC"
    string revisarConexionTexto = hdfPLCRevisarConexion.Value;

    // Si hdfLinea tiene valor se asume que es una modificación, de lo contrario es inserción
    int id;
    bool isUpdate = int.TryParse(hdfLinea.Value, out id) && id > 0;
    if (isUpdate)
    {
        estacion.id = id;
        estacion.modificar();

        // Guardar tabla hija
        GuardarPLCRevisarConexionEnBD(estacion.id, revisarConexionTexto);

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Modificar", "actualizar()", true);
    }
    else
    {
        // insertar debe dejar estacion.id con el nuevo id
        estacion.insertar();

        GuardarPLCRevisarConexionEnBD(estacion.id, revisarConexionTexto);

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);
    }

    Limpiar();
}

private void GuardarPLCRevisarConexionEnBD(int idLinea, string textoSerializado)
{
    string cs = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

    using (SqlConnection conn = new SqlConnection(cs))
    {
        conn.Open();

        // 1) Eliminar registros previos de esa línea
        using (SqlCommand cmdDel = new SqlCommand(
            "DELETE FROM LineaPLCRevisarConexion WHERE IdLinea = @idLinea", conn))
        {
            cmdDel.Parameters.AddWithValue("@idLinea", idLinea);
            cmdDel.ExecuteNonQuery();
        }

        // 2) Si no hay nada que guardar, terminar
        if (string.IsNullOrWhiteSpace(textoSerializado))
            return;

        // 3) Insertar cada par ip|nombre
        string[] pares = textoSerializado.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string par in pares)
        {
            string[] partes = par.Split('|');
            string ip = partes.Length > 0 ? partes[0] : string.Empty;
            string nombre = partes.Length > 1 ? partes[1] : string.Empty;

            if (string.IsNullOrWhiteSpace(ip) && string.IsNullOrWhiteSpace(nombre))
                continue;

            using (SqlCommand cmdIns = new SqlCommand(
                "INSERT INTO LineaPLCRevisarConexion (IdLinea, Ip, Nombre) VALUES (@idLinea, @ip, @nombre)", conn))
            {
                cmdIns.Parameters.AddWithValue("@idLinea", idLinea);
                cmdIns.Parameters.AddWithValue("@ip", ip);
                cmdIns.Parameters.AddWithValue("@nombre", nombre);
                cmdIns.ExecuteNonQuery();
            }
        }
    }
}



    /// <summary>
    /// Asigna los valores de los controles a la instancia de Linea.
    /// </summary>
    private void FillEstacionFromForm(Linea estacion)
    {
        estacion.linea = txtLinea.Text.Trim();
        estacion.numero = int.Parse(txtNum.Text.Trim());
        estacion.segundos = double.Parse(txtSegundos.Text.Trim());
        estacion.impresoraSingle = txtSingle.Text.Trim();
        estacion.impresoraMaster = txtMaster.Text.Trim();
        estacion.impresora3 = txtImp3.Text.Trim();
        estacion.impresora4 = txtImp4.Text.Trim();

        // Valores tipo "SI"/"NO" a partir de CheckBox
        estacion.huella = chkHuella.Checked ? "SI" : "NO";
        estacion.qr = chkQR.Checked ? "SI" : "NO";
        estacion.stdPack = chkStdp.Checked ? "NO" : "SI"; // Lógica inversas
        estacion.single600 = chkI600.Checked ? "SI" : "NO";
        estacion.master600 = chkM600.Checked ? "SI" : "NO";
        estacion.impresora3600 = chkimp3600.Checked ? "SI" : "NO";
        estacion.impresora4600 = chkimp4600.Checked ? "SI" : "NO";

        // Valores booleanos directos
        estacion.validacionPresencia = chkPresencia.Checked;
        estacion.alerta = chkAlerta.Checked;
        estacion.ftq = chkFtq.Checked;
        estacion.conteoPLC = chkConteoPLC.Checked;
        estacion.autorizacionOP = chkAutorizacionOP.Checked;
        estacion.autorizacionPP = chkAutorizacionPP.Checked;
        estacion.lecturaEscaner = lecturaEscaner.Checked;
        estacion.anotarComponentes = chkComponentes.Checked;
        estacion.anotarUsuarios = chkUsuarios.Checked;
        estacion.incrementarDespues = incrementarDespues.Checked;
        estacion.anotarFixure = chkFixure.Checked;
        estacion.subProceso = chbSubProceso.Checked;
        estacion.noDeclararFG = chbNoDeclararFG.Checked;
        estacion.cantidadPiezasCorrectas = cantidadPiezasCorrectas.Checked;
        estacion.lecturaStdPack = chblecturaStdPack.Checked;

        // Asignaciones de texto y conversión numérica
        estacion.zplSingle600 = txtZplSingle600.Value.Trim();
        estacion.zplMaster600 = txtZplMaster600.Value.Trim();
        estacion.zplImpresora3600 = txtZplImp3600.Value.Trim();
        estacion.zplImpresora4600 = txtZplImp4600.Value.Trim();
        estacion.mensajeAlerta = txtMensaje.Value.Trim();
        estacion.mensajeNoAlerta = txtMensajeNo.Value.Trim();
        estacion.tiempoAlerta = double.Parse(txtTiempo.Text.Trim());
        estacion.zoomAlerta = double.Parse(txtZoom.Text.Trim());
        estacion.impresora200dp = impresora200dp.Text.Trim();
        estacion.impresora600dp = impresora600dp.Text.Trim();
        estacion.ipPLC = txtIpPLC.Text.Trim();
        estacion.puertoPLC = txtPuertoPLC.Text.Trim();
        
        int variablePLC;
        estacion.variablePLC = int.TryParse(txtVariablePLC.Text.Trim(), out variablePLC) ? variablePLC : 0;

        // Sensores
        estacion.sensor1 = chkSensor1.Checked ? "SI" : "NO";
        estacion.sensor2 = chkSensor2.Checked ? "SI" : "NO";
        estacion.apiSensor1 = txtDireccionIp1.Text.Trim();
        estacion.apiSensor2 = txtDireccionIp2.Text.Trim();
        estacion.distanciaSensor1 = string.IsNullOrEmpty(txtDistancia1.Text.Trim()) ? 0f : float.Parse(txtDistancia1.Text.Trim());
        estacion.distanciaSensor2 = string.IsNullOrEmpty(txtDistancia2.Text.Trim()) ? 0f : float.Parse(txtDistancia2.Text.Trim());

        // Tiempo de detección de los sensores
        int tiempo1;
        estacion.tiempoDeteccion1 = int.TryParse(txtSegundosSensor1.Text.Trim(), out tiempo1) ? tiempo1 : 0;
        int tiempo2;
        estacion.tiempoDeteccion2 = int.TryParse(txtSegundosSensor2.Text.Trim(), out tiempo2) ? tiempo2 : 0;

        // Selección del lado
        estacion.lado = txtlado.SelectedValue;
    }

    /// <summary>
    /// Limpia los controles del formulario.
    /// </summary>
    internal void Limpiar()
    {
        txtLinea.Text = string.Empty;
        txtNum.Text = string.Empty;
        txtSegundos.Text = string.Empty;
        txtSingle.Text = string.Empty;
        txtMaster.Text = string.Empty;
        txtImp3.Text = string.Empty;
        txtImp4.Text = string.Empty;
        chkHuella.Checked = false;
        chkQR.Checked = false;
        chkStdp.Checked = false;
        chkI600.Checked = false;
        chkM600.Checked = false;
        chkimp3600.Checked = false;
        chkimp4600.Checked = false;
        txtZplSingle600.Value = string.Empty;
        txtZplMaster600.Value = string.Empty;
        txtZplImp3600.Value = string.Empty;
        txtZplImp4600.Value = string.Empty;
        hdfLinea.Value = string.Empty;
        impresora200dp.Text = string.Empty;
        impresora600dp.Text = string.Empty;
        txtIpPLC.Text = string.Empty;
        txtPuertoPLC.Text = string.Empty;
        txtVariablePLC.Text = string.Empty;
        chkPresencia.Checked = false;
        chkAutorizacionOP.Checked = false;
        chkAutorizacionPP.Checked = false;
        chkConteoPLC.Checked = false;
        chkSensor1.Checked = false;
        chkSensor2.Checked = false;
        txtDireccionIp1.Text = string.Empty;
        txtDireccionIp2.Text = string.Empty;
        txtDistancia1.Text = string.Empty;
        txtDistancia2.Text = string.Empty;
        txtSegundosSensor1.Text = string.Empty;
        txtSegundosSensor2.Text = string.Empty;
        chkComponentes.Checked = false;
        chkUsuarios.Checked = false;
        lecturaEscaner.Checked = false;
        incrementarDespues.Checked = false;
        chkFixure.Checked = false;
        txtlado.Text = string.Empty;
        cantidadPiezasCorrectas.Checked = false;
        chblecturaStdPack.Checked = false;
        chbSubProceso.Checked = false;
        chbNoDeclararFG.Checked = false;
        hdfPLCRevisarConexion.Value = string.Empty;
    }

    //----------- WebMethod para la búsqueda con JQuery ------------//
[WebMethod]
public static List<Lns> lineaDatos(int id)
{
    List<Lns> lineas = new List<Lns>();

    try
    {
        string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Linea WHERE id = @id", conn))
            {
                cmd.Parameters.Add(new SqlParameter("@id", id));
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Lns linea = ParseLns(reader);

                        // Cargar la cadena serializada de la tabla hija LineaPLCRevisarConexion
                        linea.revisarConexionPLC = CargarPLCRevisarConexionComoTexto(linea.id);

                        lineas.Add(linea);
                    }
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw ex;
    }

    return lineas;
}

    /// <summary>
    /// Convierte un registro del SqlDataReader en un objeto Lns.
    /// </summary>
private static Lns ParseLns(SqlDataReader reader)
{
    return new Lns
    {
        id = Convert.ToInt32(reader["id"]),
        linea = reader["linea"].ToString(),
        numero = reader["numero"].ToString(),
        huella = reader["huella"].ToString(),
        segundos = float.Parse(reader["segundos"].ToString()),
        impresoraSingle = reader["impresoraSingle"].ToString(),
        impresoraMaster = reader["impresoraMaster"].ToString(),
        impresora3 = reader["impresora3"].ToString(),
        impresora4 = reader["impresora4"].ToString(),
        stdPack = reader["stdPack"].ToString(),
        single600 = reader["single600"].ToString(),
        master600 = reader["master600"].ToString(),
        impresora3600 = reader["impresora3600"].ToString(),
        impresora4600 = reader["impresora4600"].ToString(),
        zplSingle600 = reader["zplSingle600"].ToString(),
        zplMaster600 = reader["zplMaster600"].ToString(),
        zplImpresora3600 = reader["zplImpresora3600"].ToString(),
        zplImpresora4600 = reader["zplImpresora4600"].ToString(),
        alerta = bool.Parse(reader["alerta"].ToString()),
        mensajeAlerta = reader["mensajeAlerta"].ToString(),
        mensajeNoAlerta = reader["mensajeNoAlerta"].ToString(),
        tiempoAlerta = double.Parse(reader["tiempoAlerta"].ToString()),
        ftq = bool.Parse(reader["ftq"].ToString()),
        zoomAlerta = double.Parse(reader["zoomAlerta"].ToString()),
        qr = reader["qr"].ToString(),
        impresora200dp = reader["impresora200dp"].ToString(),
        impresora600dp = reader["impresora600dp"].ToString(),
        autorizacionPP = ParseBoolOrDefault(reader["autorizacionPP"], false),
        autorizacionOP = ParseBoolOrDefault(reader["autorizacionOP"], false),
        validacionPresencia = ParseBoolOrDefault(reader["validacionPresencia"], false),
        conteoPLC = ParseBoolOrDefault(reader["conteoPLC"], false),
        IpPLC = reader["IPPlc"].ToString(),
        PuertoPLC = reader["puertoPLC"].ToString(),
        VariablePLC = reader["variablePLC"] is DBNull ? 0 : (int)reader["variablePLC"],
        sensor1 = reader["sensor1"].ToString(),
        distanciaSensor1 = reader["distanciaSensor1"] == DBNull.Value ? 0 : float.Parse(reader["distanciaSensor1"].ToString()),
        tiempoDeteccion1 = reader["tiempoDeteccion1"] == DBNull.Value ? 0 : int.Parse(reader["tiempoDeteccion1"].ToString()),
        IPSensor1 = reader["IPSensor1"].ToString(),
        sensor2 = reader["sensor2"].ToString(),
        distanciaSensor2 = reader["distanciaSensor2"] == DBNull.Value ? 0 : float.Parse(reader["distanciaSensor2"].ToString()),
        tiempoDeteccion2 = reader["tiempoDeteccion2"] == DBNull.Value ? 0 : int.Parse(reader["tiempoDeteccion2"].ToString()),
        IPSensor2 = reader["IPSensor2"].ToString(),
        anotarComponentes = reader["anotarComponentes"] != DBNull.Value ? bool.Parse(reader["anotarComponentes"].ToString()) : false,
        anotarUsuarios = reader["anotarUsuarios"] != DBNull.Value ? bool.Parse(reader["anotarUsuarios"].ToString()) : false,
        lecturaEscaner = reader["lecturaEscaner"] != DBNull.Value ? bool.Parse(reader["lecturaEscaner"].ToString()) : false,
        incrementarDespues = reader["incrementarDespues"] != DBNull.Value ? bool.Parse(reader["incrementarDespues"].ToString()) : false,
        anotarFixure = reader["anotarFixure"] != DBNull.Value ? bool.Parse(reader["anotarFixure"].ToString()) : false,
        lado = reader["lado"].ToString(),
        lecturaStdPack = reader["lecturaStdPack"] != DBNull.Value ? bool.Parse(reader["lecturaStdPack"].ToString()) : false,
        cantidadPiezasCorrectas = reader["cantidadPiezasCorrectas"] != DBNull.Value ? bool.Parse(reader["cantidadPiezasCorrectas"].ToString()) : true,
        subProceso = reader["subProceso"] != DBNull.Value ? bool.Parse(reader["subProceso"].ToString()) : false,
        noDeclararFG = reader["noDeclararFG"] != DBNull.Value ? bool.Parse(reader["noDeclararFG"].ToString()) : false,
        // revisarConexionPLC se llenará aparte en el WebMethod
        revisarConexionPLC = string.Empty
    };
}

private static string CargarPLCRevisarConexionComoTexto(int idLinea)
{
    List<string> lista = new List<string>();
    string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

    using (SqlConnection conn = new SqlConnection(connectionString))
    using (SqlCommand cmd = new SqlCommand(
        "SELECT Ip, Nombre FROM LineaPLCRevisarConexion WHERE IdLinea = @idLinea",
        conn))
    {
        cmd.Parameters.AddWithValue("@idLinea", idLinea);
        conn.Open();

        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                string ip = reader["Ip"].ToString();
                string nombre = reader["Nombre"].ToString();
                lista.Add(ip + "|" + nombre);
            }
        }
    }

    return string.Join(";", lista.ToArray());
}


    /// <summary>
    /// Convierte el valor del objeto a booleano, retornando un valor predeterminado si la cadena está vacía.
    /// </summary>
    private static bool ParseBoolOrDefault(object value, bool defaultValue)
    {
        string str = value.ToString();
        return string.IsNullOrEmpty(str) ? defaultValue : bool.Parse(str);
    }

    //----- Eventos de cambio de estado en CheckBox -----

    protected void chkHuella_CheckedChanged(object sender, EventArgs e)
    {
        if (chkHuella.Checked)
        {
            chkQR.Checked = false;
        }
        upCheck.Update();
    }

    protected void chkQR_CheckedChanged(object sender, EventArgs e)
    {
        if (chkQR.Checked)
        {
            chkHuella.Checked = false;
        }
        upCheck.Update();
    }

    protected void chkAutorizacionPP_CheckedChanged(object sender, EventArgs e)
    {
        upCheck.Update();
    }

    protected void chkAutorizacionOP_CheckedChanged(object sender, EventArgs e)
    {
        upCheck.Update();
    }

    protected void chkConteoPLC_CheckedChanged(object sender, EventArgs e)
    {
        upCheck.Update();
    }
}

public class Lns
{
    public int id { get; set; }
    public string linea { get; set; }
    public string numero { get; set; }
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
    public double zoomAlerta { get; set; }
    public string qr { get; set; }
    public string impresora200dp { get; set; }
    public string impresora600dp { get; set; }
    public bool autorizacionPP { get; set; }
    public bool autorizacionOP { get; set; }
    public bool validacionPresencia { get; set; }
    public string IpPLC { get; set; }
    public string PuertoPLC { get; set; }
    public int VariablePLC { get; set; }
    public bool conteoPLC { get; set; }
    public string sensor1 { get; set; }
    public float distanciaSensor1 { get; set; }
    public int tiempoDeteccion1 { get; set; }
    public string IPSensor1 { get; set; }
    public string sensor2 { get; set; }
    public float distanciaSensor2 { get; set; }
    public int tiempoDeteccion2 { get; set; }
    public string IPSensor2 { get; set; }
    public bool anotarComponentes { get; set; }
    public bool anotarUsuarios { get; set; }
    public bool lecturaEscaner { get; set; }
    public bool incrementarDespues { get; set; }
    public bool anotarFixure { get; set; }
    public string lado { get; set; }
    public bool cantidadPiezasCorrectas { get; set; }
    public bool lecturaStdPack { get; set; }
    public bool subProceso { get; set; }
    public bool noDeclararFG { get; set; }
    public string revisarConexionPLC { get; set; }
}
