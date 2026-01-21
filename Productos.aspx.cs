using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Productos : Page
{
    //variables para la pagina
    Producto prdct;
    Cliente clnt;
    Unidad unity;

    //variables
    string hoja;

    private void limpiar()
    {
        claveTxt.Value = "";
        descTxt.Value = "";
        clienteSlct.SelectedIndex = 0;
        claveCTxt.Value = "";
        stdPackTxt.Value = "";
        campo1Txt.Value = "";
        campo2Txt.Value = "";
        campo3Txt.Value = "";
        pesoTxt.Value = "0";
        claveC2Txt.Value = "";
        taraTxt.Value = "0";
        npTxt.Value = "";
        idProducto.Value = "";
        matH.Value = "";
        codigoLectura.Value = "";
        metaPiezaTxt.Text = "";
        moldeTxt.Text = "";
        machineNameTxt.Text = "";
        //activoChk.Checked = false;
        paqueteChk.Checked = false;
        gageChk.Checked = false;
        //validacionHUChk.Checked = false;
        individualX2Chk.Checked = false;
        presenciaChk.Checked = false;
        LeercodigoChk.Checked = false;
        impresionCavidadChk.Checked = false;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //creamos los objetos de la clase
        prdct = new Producto();
        clnt = new Cliente();
        unity = new Unidad();

        //activoChk.Checked = true;
        //validacionHUChk.Checked = true;

        if (!IsPostBack)
        {
            //llenamos el combo de clientes
            clienteSlct.DataSource = clnt.combo();
            clienteSlct.DataValueField = "descrip";
            clienteSlct.DataTextField = "descrip";
            clienteSlct.DataBind();
            clienteSlct.Items.Insert(0, new ListItem("Seleccionar", ""));

            //llenamos el combo de unidades
            unidadSlct.DataSource = unity.unidades();
            unidadSlct.DataValueField = "unidad";
            unidadSlct.DataTextField = "unidad";
            unidadSlct.DataBind();
            unidadSlct.Items.Insert(0, new ListItem("Seleccionar", ""));

            string fullPath = Server.MapPath("~/Aplicacion/Archivos/");
            string[] files = Directory.GetFiles(fullPath, "*.xls*");

            // Filtra los archivos para asegurarte de que solo se incluyan los que terminan con ".xls"
            var xlsFiles = files.Where(f =>
                Path.GetExtension(f).Equals(".xls", StringComparison.OrdinalIgnoreCase) ||
                Path.GetExtension(f).Equals(".xlsx", StringComparison.OrdinalIgnoreCase)
            ).ToArray();

            // Agrega los archivos filtrados a la lista
            foreach (string s in xlsFiles)
            {
                rdbList1.Items.Add(Path.GetFileName(s)); // Usamos Path.GetFileName para mostrar solo el nombre del archivo
            }

            // Agregar la parte de metaPieza
            if (Request.QueryString["id"] != null)
            {
                long idProducto = long.Parse(Request.QueryString["id"]);
                prdct.id = idProducto;
                prdct.SearchById();
                metaPiezaTxt.Text = prdct.metaPieza; // Aquí se agrega la línea de metaPieza
            }
            // Agregar la parte de molde
            if (Request.QueryString["id"] != null)
            {
                long idProducto = long.Parse(Request.QueryString["id"]);
                prdct.id = idProducto;
                prdct.SearchById();
                moldeTxt.Text = prdct.molde; // Aquí se agrega la línea de Molde
            }
            // Agregar la parte de MachineName
            if (Request.QueryString["id"] != null)
            {
                long idProducto = long.Parse(Request.QueryString["id"]);
                prdct.id = idProducto;
                prdct.SearchById();
                machineNameTxt.Text = prdct.machineName; // Aquí se agrega la línea de MachineName
            }
            if (Request.QueryString["id"] != null)
            {
                long idProducto = long.Parse(Request.QueryString["id"]);
                prdct.id = idProducto;
                prdct.SearchById();
                metaPiezaTxt.Text = prdct.metaPieza;
                moldeTxt.Text = prdct.molde;
                machineNameTxt.Text = prdct.machineName;
                ScriptManager.RegisterStartupScript(this, GetType(), "CargarDetallesJS", "registroP(" + idProducto + ");", true);
            }
        }
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        limpiar();
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos los datos de los controles html
        prdct.clave = claveTxt.Value;
        prdct.descripcion = descTxt.Value;
        prdct.idCliente = clnt.buscaId(clienteSlct.SelectedValue);
        prdct.claveCliente = claveCTxt.Value.Trim();
        prdct.claveCliente2 = claveC2Txt.Value.Trim();
        prdct.stdPack = int.Parse(stdPackTxt.Value);
        prdct.campo1 = campo1Txt.Value;
        prdct.campo2 = campo2Txt.Value;
        prdct.campo3 = campo3Txt.Value;
        prdct.peso = double.Parse(pesoTxt.Value.Trim());
        prdct.unidad = unidadSlct.SelectedValue;
        prdct.taraContenedor = double.Parse(taraTxt.Value.Trim());
        prdct.npContenedor = npTxt.Value.Trim();
        prdct.materialHandlingCode = matH.Value.Trim();

        prdct.metaPieza = metaPiezaTxt.Text;
        prdct.molde = moldeTxt.Text;
        prdct.machineName = machineNameTxt.Text;
        prdct.CodigoPLectura = codigoLectura.Value;

        if (stdBolsa.Value != "")
        {
            prdct.bolsa = int.Parse(stdBolsa.Value);
        }
        else
        {
            prdct.bolsa = 0;
        }
        if (activoChk.Checked == true)
        {
            prdct.activo = true;
        }
        else
        {
            prdct.activo = false;
        }
        if (bolsaChk.Checked == true)
        {
            prdct.impBolsa = "SI";
        }
        else
        {
            prdct.impBolsa = "NO";
        }
        if (altChk.Checked == true)
        {
            prdct.alt = "SI";
        }
        else
        {
            prdct.alt = "NO";
        }
        if (paqueteChk.Checked == true)
        {
            prdct.paquete = "SI";
        }
        else
        {
            prdct.paquete = "NO";
        }
        if (gageChk.Checked == true)
        {
            prdct.noGage = "SI";
        }
        else
        {
            prdct.noGage = "NO";
        }
        if (lecturaChk.Checked == true)
        {
            prdct.lectura = "SI";
        }
        else
        {
            prdct.lectura = "NO";
        }
        if (individualX2Chk.Checked == true)
        {
            prdct.individualX2 = true;
        }
        else
        {
            prdct.individualX2 = false;
        }
        if (validacionHUChk.Checked == true)
        {
            prdct.validacionHU = "SI";
        }
        else
        {
            prdct.validacionHU = "NO";
        }
        prdct.zpl = zplTxt.Value.Trim();
        prdct.zplBolsa = "";
        if (presenciaChk.Checked == true)
        {
            prdct.validarPresencia = "SI";
        }
        else
        {
            prdct.validarPresencia="NO";
        }
        //Leer Codigo
        if (LeercodigoChk.Checked == true)
        {
            prdct.leerCodigo = "SI";
        }
        else
        {
            prdct.leerCodigo = "NO";
        }
        if (impresionCavidadChk.Checked == true)
        {
            prdct.impresionPorCavidad = true;
        }
        else
        {
            prdct.impresionPorCavidad = false;
        }

        //validamos si es una actualizacion o una insercion
        if (idProducto.Value == "")
        {
            //insertamos en la bd
            prdct.insertar("Catalogo");

            //mostramos mensaje
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);

            //limpiamos
            limpiar();
        }
        else
        {
            //si es false obtenemos el idProducto
            prdct.id = int.Parse(idProducto.Value);

            //modificamos el producto
            prdct.modificar("Catalogo");

            //mostramos mensaje
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Modificar", "actualizar()", true);

            //limpiamos
            limpiar();
        }

        //validamos si el producto forma parte de un paquete
        if (prdct.paquete == "SI")
        {
            //vamos a la siguiente pantalla
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "prdo", "buscar('Paquete.aspx?idP=" + prdct.id + "');", true);
        }
    }

    protected void eliminarLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos el idProducto
        prdct.id = int.Parse(idProducto.Value);

        //eliminamos
        prdct.eliminar();

        //mandamos mensaje
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);

        //limpiamos
        limpiar();
    }

    protected void subirBtn_Click(object sender, EventArgs e)
    {
        if (rdbList1.SelectedValue != "")
        {
            string cadena = "";
            DataTable dtHoja = new DataTable();
            DataTable dt;

            //cadena de conexion al archivo de excel seleccionado
            cadena = @"Provider=Microsoft.JET.OLEDB.4.0;Data Source='" +
                Server.MapPath("~/Aplicacion/Archivos/") + rdbList1.SelectedValue +
                "';Extended Properties='Excel 8.0; HDR=NO; IMEX=1'";

            try
            {
                OleDbConnection conn = new OleDbConnection(cadena);
                conn.Open();

                //obtenemos el nombre de la primer hoja del archivo de excel
                dtHoja = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                foreach (DataRow row in dtHoja.Rows)
                {
                    hoja = row["TABLE_NAME"].ToString();
                    break;
                }

                //generamos el DataTable para leer el archivo
                dt = new DataTable();

                //hacemos la consulta a la hoja
                using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + hoja + "]", conn))
                {
                    using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }

                InsertarUsuarioExcel(dt, rdbList1.SelectedValue);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "falla", "fallaExcel('" + ex.Message.Replace("'", "\\'") + "');", true);
            }
        }
    }

    protected void subirExcelProductos(object sender, EventArgs e)
    {
        if (!FileUploadProductos.HasFile)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showProductosModalError", 
                "showModalError('productosModalAlert', 'Por favor, seleccione un archivo CSV para importar.', 'warning');", true);
            return;
        }

        string fileName = FileUploadProductos.FileName;
        string fileExtension = Path.GetExtension(fileName).ToLower();

        if (fileExtension != ".csv")
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showProductosModalError", 
                "showModalError('productosModalAlert', 'Formato de archivo no válido. Solo se permiten archivos .csv.', 'error');", true);
            return;
        }

        string uploadFolder = Server.MapPath("~/Uploads/");
        string filePath = Path.Combine(uploadFolder, fileName);

        try
        {
            CrearDirectorioSiNoExiste(uploadFolder);
            FileUploadProductos.SaveAs(filePath);

            ProcesarCsvProducto(filePath);
            ScriptManager.RegisterStartupScript(this, GetType(), "showSuccessToast", 
                "showToast('Archivo de productos procesado correctamente.', 'success');", true);
        }
        catch (Exception ex)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showProductosModalError", 
                 "showModalError('productosModalAlert', 'Error al procesar el archivo de productos: {ex.Message}', 'error');", true);
        }
    }

    private void CrearDirectorioSiNoExiste(string carpeta)
    {
        if (!Directory.Exists(carpeta))
        {
            Directory.CreateDirectory(carpeta);
        }
    }

    private void ProcesarCsvProducto(string filePath)
    {
        using (StreamReader reader = new StreamReader(filePath))
        {
            string headerLine = reader.ReadLine();
            if (string.IsNullOrEmpty(headerLine))
            {
                throw new Exception("El archivo CSV de productos no contiene información.");
            }

            char delimiter = headerLine.Contains(";") ? ';' : 
                            headerLine.Contains("\t") ? '\t' : ',';

            string[] headers = headerLine.Split(delimiter);

            // Normalizar nombres de columnas
            for (int i = 0; i < headers.Length; i++)
            {
                headers[i] = headers[i].Trim().ToLower()
                                     .Replace("\"", "")
                                     .Replace(" ", "")
                                     .Replace("_", "");
            }

            int manufacturedItemIndex = -1;
            int descriptionIndex = -1;
            int stdPackIndex = -1;
            int customerIndex = -1;

            // Buscar índices de columnas
            for (int i = 0; i < headers.Length; i++)
            {
                string header = headers[i];
                if (manufacturedItemIndex == -1 &&
                    (header.Contains("manufactureditem") ||
                     header.Contains("item") ||
                     header.Contains("product") ||
                     header.Contains("part") ||
                     header.Contains("clave")))
                {
                    manufacturedItemIndex = i;
                }
                if (descriptionIndex == -1 &&
                    (header.Contains("descripcion") ||
                     header.Contains("description") ||
                     header.Contains("nombre")))
                {
                    descriptionIndex = i;
                }
                if (stdPackIndex == -1 &&
                    (header.Contains("stdpack") ||
                     header.Contains("pack") ||
                     header.Contains("quantity") ||
                     header.Contains("cantidad")))
                {
                    stdPackIndex = i;
                }
                if (customerIndex == -1 &&
                    (header.Contains("customer") ||
                     header.Contains("cliente") ||
                     header.Contains("account")))
                {
                    customerIndex = i;
                }
            }

            if (manufacturedItemIndex == -1 || stdPackIndex == -1)
            {
                throw new Exception("El archivo CSV no contiene las columnas requeridas");
            }

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] values = line.Split(delimiter);
                int maxRequiredIndex = Math.Max(manufacturedItemIndex, Math.Max(descriptionIndex, stdPackIndex));
                if (values.Length <= maxRequiredIndex)
                    continue;

                string manufacturedItem = values[manufacturedItemIndex].Trim(new char[] { '"', ' ', '\t' });
                string description = (descriptionIndex != -1 && descriptionIndex < values.Length) ?
                                     values[descriptionIndex].Trim(new char[] { '"', ' ', '\t' }) : "";
                string stdPackStr = values[stdPackIndex].Trim(new char[] { '"', ' ', '\t' });
                string customer = (customerIndex != -1 && customerIndex < values.Length) ?
                                  values[customerIndex].Trim(new char[] { '"', ' ', '\t' }) : "";

                int stdPack;
                if (!int.TryParse(stdPackStr, out stdPack))
                {
                    stdPack = 0;
                }

                if (!string.IsNullOrWhiteSpace(manufacturedItem))
                {
                    InsertarProductoEnBaseDeDatos(manufacturedItem, description, stdPack, customer);
                }
            }
        }
    }

    private void InsertarProductoEnBaseDeDatos(string clave, string descripcion, int stdPack, string customer)
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            string queryVerificar = "SELECT COUNT(*) FROM Producto WHERE Clave = @Clave";
            
            string queryActualizar = @"UPDATE Producto SET 
    Descripcion = ISNULL(Descripcion, @Descripcion), 
    StdPack = ISNULL(StdPack, @StdPack),
    IDCliente = ISNULL(IDCliente, (SELECT TOP 1 ID FROM Cliente WHERE 
                                  Clave = @Customer OR 
                                  ClaveCliente = @Customer OR 
                                  ClaveCliente2 = @Customer OR
                                  Descripcion = @Customer))
WHERE Clave = @Clave";

            string queryInsertar = @"INSERT INTO Producto 
                                     (Clave, Descripcion, StdPack, IDCliente) 
                                     VALUES (@Clave, @Descripcion, @StdPack, 
                                            (SELECT TOP 1 ID FROM Cliente WHERE 
                                             Clave = @Customer OR 
                                             ClaveCliente = @Customer OR 
                                             ClaveCliente2 = @Customer OR
                                             Descripcion = @Customer))";

            using (SqlCommand cmdVerificar = new SqlCommand(queryVerificar, connection))
            {
                cmdVerificar.Parameters.AddWithValue("@Clave", clave);
                int count = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (count > 0)
                {
                    using (SqlCommand cmdActualizar = new SqlCommand(queryActualizar, connection))
                    {
                        cmdActualizar.Parameters.AddWithValue("@Clave", clave);
                        cmdActualizar.Parameters.AddWithValue("@Descripcion", string.IsNullOrEmpty(descripcion) ? (object)DBNull.Value : descripcion);
                        cmdActualizar.Parameters.AddWithValue("@StdPack", stdPack);
                        cmdActualizar.Parameters.AddWithValue("@Customer", string.IsNullOrEmpty(customer) ? (object)DBNull.Value : customer);
                        cmdActualizar.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (SqlCommand cmdInsertar = new SqlCommand(queryInsertar, connection))
                    {
                        cmdInsertar.Parameters.AddWithValue("@Clave", clave);
                        cmdInsertar.Parameters.AddWithValue("@Descripcion", string.IsNullOrEmpty(descripcion) ? (object)DBNull.Value : descripcion);
                        cmdInsertar.Parameters.AddWithValue("@StdPack", stdPack);
                        cmdInsertar.Parameters.AddWithValue("@Customer", string.IsNullOrEmpty(customer) ? (object)DBNull.Value : customer);
                        cmdInsertar.ExecuteNonQuery();
                    }
                }
            }
        }
    }

    private SqlConnection ObtenerConexion()
    {
        string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    public void InsertarUsuarioExcel(DataTable dt, string nombreExcel) {
        Producto productoExcel = new Producto();
        List<string> noInsertados = new List<string>();
        int idCliente;

        // Recorremos el contenido del DataTable
        for (int i = 1; i < dt.Rows.Count; i++)
        {
            productoExcel.molde = dt.Rows[i][1].ToString();
            productoExcel.tonelaje = dt.Rows[i][2].ToString();
            productoExcel.clave = dt.Rows[i][3].ToString();
            productoExcel.stdPack = int.Parse(dt.Rows[i][4].ToString());
            productoExcel.lado = dt.Rows[i][5].ToString();
            idCliente = IdDelCliente(dt.Rows[i][6].ToString());
            productoExcel.idCliente = idCliente;
            
            if (productoExcel.ExisteProductoPorClave(productoExcel.clave))
            {
                productoExcel.ActualizarProductoExcel(nombreExcel);
            } 
            else
            {
                productoExcel.InsertarExcel(nombreExcel);
            }
        }

        // Concatenamos los nombres en un string separado por comas
        string nombresNoInsertados = string.Join(",", noInsertados);

        // Pasamos el string al script de JavaScript
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Carga", "carga('" + nombresNoInsertados + "');", true);
    }

    public int IdDelCliente(string nombre)
    {
        Cliente buscarIdCliente = new Cliente();
        return buscarIdCliente.ObtenerIdCliente(nombre);
    }

    //-----------Pate para la busqueda con JQuery------------//
    //metodo para obtener los datos del producto
    [WebMethod]
    public static List<Prdcts> produc(long ids)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                List<Prdcts> custom = new List<Prdcts>();
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT *, (SELECT Descripcion FROM Cliente AS B WHERE B.ID = A.idCliente)" +
                    " AS idCliente FROM Producto AS A WHERE A.ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", ids));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                custom.Add(new Prdcts
                                {
                                    id = int.Parse(reader["ID"].ToString()),
                                    idCliente = reader["idCliente"] != DBNull.Value ? reader["idCliente"].ToString() : "",
                                    clave = reader["Clave"] != DBNull.Value ? reader["Clave"].ToString() : "",
                                    descripcion = reader["Descripcion"] != DBNull.Value ? reader["Descripcion"].ToString() : "",
                                    claveCliente = reader["ClaveCliente"] != DBNull.Value ? reader["ClaveCliente"].ToString() : "",
                                    claveCliente2 = reader["claveCliente2"] != DBNull.Value ? reader["claveCliente2"].ToString() : "",
                                    stdPack = reader["stdPack"] != DBNull.Value ? int.Parse(reader["stdPack"].ToString()) : 0,
                                    campo1 = reader["Campo1"] != DBNull.Value ? reader["Campo1"].ToString() : "",
                                    campo2 = reader["Campo2"] != DBNull.Value ? reader["Campo2"].ToString() : "",
                                    campo3 = reader["Campo3"] != DBNull.Value ? reader["Campo3"].ToString() : "",
                                    peso = reader["peso"] != DBNull.Value ? double.Parse(reader["peso"].ToString()) : 0.0,
                                    unidad = reader["unidad"] != DBNull.Value ? reader["unidad"].ToString() : "",
                                    taraContenedor = reader["taraContenedor"] != DBNull.Value ? double.Parse(reader["taraContenedor"].ToString()) : 0.0,
                                    npContenedor = reader["npContenedor"] != DBNull.Value ? reader["npContenedor"].ToString() : "",
                                    materialHandlingCode = reader["materialHandlingCode"] != DBNull.Value ? reader["materialHandlingCode"].ToString() : "",
                                    rfid = reader["rfid"] != DBNull.Value ? reader["rfid"].ToString() : "",
                                    imagen = reader["imagen"] != DBNull.Value ? reader["imagen"].ToString() : "",
                                    bin = reader["bin"] != DBNull.Value ? reader["bin"].ToString() : "",
                                    alt = reader["alt"] != DBNull.Value ? reader["alt"].ToString() : "",
                                    activo = reader["Activo"] != DBNull.Value ? reader["Activo"].ToString() : "",
                                    bolsa = reader["bolsa"] != DBNull.Value ? int.Parse(reader["bolsa"].ToString()) : 0,
                                    impBolsa = reader["impBolsa"] != DBNull.Value ? reader["impBolsa"].ToString() : "",
                                    zpl = reader["zpl"] != DBNull.Value ? reader["zpl"].ToString() : "",
                                    zplBolsa = reader["zplBolsa"] != DBNull.Value ? reader["zplBolsa"].ToString() : "",
                                    paquete = reader["paquete"] != DBNull.Value ? reader["paquete"].ToString() : "",
                                    noGage = reader["noGage"] != DBNull.Value ? reader["noGage"].ToString() : "",
                                    lectura = reader["lectura"] != DBNull.Value ? reader["lectura"].ToString() : "",
                                    validacionHU = reader["validacionHU"] != DBNull.Value ? reader["validacionHU"].ToString() : "",
                                    individualX2 = reader["individualX2"] != DBNull.Value ? reader["individualX2"].ToString() : "",
                                    validarPresencia = reader["validarPresencia"] != DBNull.Value ? reader["validarPresencia"].ToString() : "",
                                    CodigoPLectura = reader["codigoPLectura"] != DBNull.Value ? reader["codigoPLectura"].ToString() : "",
                                    leerCodigo = reader["leerCodigo"] != DBNull.Value ? reader["leerCodigo"].ToString() : "",
                                    metaPieza = reader["metaPieza"] != DBNull.Value ? reader["metaPieza"].ToString() : "",
                                    molde = reader["molde"] != DBNull.Value ? reader["molde"].ToString() : "",
                                    machineName = reader["machineName"] != DBNull.Value ? reader["machineName"].ToString() : "",
                                    impresionPorCavidad = reader["impresionPorCavidad"] != DBNull.Value ? reader["impresionPorCavidad"].ToString() : ""
                                });
                            }
                        }
                    }
                    return custom;
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

        [WebMethod]
    public static List<ProductoMolde> GetMoldes(string prefix)
    {
        List<ProductoMolde> moldes = new List<ProductoMolde>();
        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            string query = @"SELECT DISTINCT tool as molde, 
                                    machine as machineName, 
                                    piecesHr as metaPieza 
                            FROM Moldes 
                            WHERE tool LIKE @prefix + '%' AND tool IS NOT NULL";
            
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@prefix", prefix);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            
            while (reader.Read())
            {
                moldes.Add(new ProductoMolde
                {
                    molde = reader["molde"].ToString(),
                    machineName = reader["machineName"] != DBNull.Value ? reader["machineName"].ToString() : "",
                    metaPieza = reader["metaPieza"] != DBNull.Value ? reader["metaPieza"].ToString() : ""
                });
            }
        }
        return moldes;
    }

    // Clase auxiliar simplificada
    public class ProductoMolde
    {
        public string molde { get; set; }
        public string machineName { get; set; }
        public string metaPieza { get; set; }
    }

    // Clase auxiliar
    public class Molde
    {
        public string ID { get; set; }
        public string Nombre { get; set; }
    }

    public class Prdcts
    {
        public long id { get; set; }
        public string idCliente { get; set; }
        public string clave { get; set; }
        public string claveCliente { get; set; }
        public string claveCliente2 { get; set; }
        public string descripcion { get; set; }
        public int stdPack { get; set; }
        public string campo1 { get; set; }
        public string campo2 { get; set; }
        public string campo3 { get; set; }
        public string activo { get; set; }
        public double peso { get; set; }
        public string unidad { get; set; }
        public double taraContenedor { get; set; }
        public string npContenedor { get; set; }
        public DateTime fechaAlta { get; set; }
        public DateTime fechaMod { get; set; }
        public string materialHandlingCode { get; set; }
        public string rfid { get; set; }
        public string imagen { get; set; }
        public string bin { get; set; }
        public int bolsa { get; set; }
        public string impBolsa { get; set; }
        public string alt { get; set; }
        public string zpl { get; set; }
        public string zplBolsa { get; set; }
        public string paquete { get; set; }
        public string noGage { get; set; }
        public string lectura { get; set; }
        public string metaPieza { get; set; }
        public string molde { get; set; }
        public string machineName { get; set; }
        public string individualX2 { get; set; }
        public string validacionHU { get; set; }
        public string validarPresencia { get; set; }
        public string CodigoPLectura { get; set; }
        public string leerCodigo { get; set; }
        public string impresionPorCavidad { get; set; }
    }

    protected void clienteSlct_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (clienteSlct.SelectedValue == "Polaris")
        {
            StreamReader reader = new StreamReader(Server.MapPath(@"Aplicacion\zpl\polarisCliente.txt"));
            string zplClientePolaris = reader.ReadToEnd();
            zplTxt.Value = zplClientePolaris;
        }
    }
}