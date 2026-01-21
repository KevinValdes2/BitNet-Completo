using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

public partial class Aplicacion_Imprimir : System.Web.UI.Page
{
    Cliente clnt;
    Linea ln;
    Producto prd;
    WorkLists wl;
    WorkListDet wlDet;
    Usuario user;
    Sistema config;
    Ordenes ord;

    int total = 0;
    int caja = 0;
    int pieza = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        ord = new Ordenes();
        clnt = new Cliente();
        ln = new Linea();
        prd = new Producto();
        user = new Usuario();
        wl = new WorkLists();
        wlDet = new WorkListDet();
        config = new Sistema();
        //preguntamos si hay un wl activo
        if (Request.QueryString["id"] == "")
        {

            //validamos que tipo de salida es
            if (Request.QueryString["tipo"] == "wl")
            {
                Response.Redirect("EscogerOrdenes.aspx?ln=" + Request.QueryString["ln"]);
            }

            if (Request.QueryString["tipo"] == "salida")
            {
                Response.Cookies["app"].Expires = DateTime.Now.AddDays(-1d);
                Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
            }
        }
        else
        {
            //obtenemos los datos de la worklist
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            wlDet.idWl = wl.id;
            total = wlDet.PiezasBuenas();

            //obtenemos el numero de cajas
            caja = (total / wl.stdPack);

            //obtenemos las piezas llevadas
            pieza = (total % wl.stdPack);

            //validamos que tipo de salida es
            if (Request.QueryString["tipo"] == "wl" && pieza == 0)
            {
                Response.Redirect("EscogerOrdenes.aspx?ln=" + Request.QueryString["ln"]);
            }

            if (Request.QueryString["tipo"] == "salida" && pieza == 0)
            {
                Response.Cookies["app"].Expires = DateTime.Now.AddDays(-1d);
                Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
            }
        }

        if (!IsPostBack)
        {
            //leemos el contenido del archivo de configuracion
            ln.id = int.Parse(Request.QueryString["ln"]);

            //realizamos la busqueda de la linea
            ln.buscar();

            //mostramos el nombre de la estacion en la aplicacion
            lblLinea.Text = ln.linea;
        }
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        Configuracion claseConfiguracion = new Configuracion();
        int ajusteHoras;
        ajusteHoras = claseConfiguracion.obtenerAjusteDeHoras();
        DateTime fechaSistema = DateTime.Now;
        DateTime fechaAjustada = fechaSistema.AddHours(ajusteHoras);
        string stdPack = "";


        //leemos el contenido del archivo de configuracion
        ln.id = int.Parse(Request.QueryString["ln"]);

        //realizamos la busqueda de la linea
        ln.buscar();

        //obtenemos los datos de la worklist
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();
        //obtenemos datos adicionales
        prd.clave = wl.worklist;
        prd.productoCliente();
        clnt.id = prd.idCliente;
        clnt.clientes();

        wlDet.idWl = wl.id;
        total = wlDet.totalPiezaUsuario();

        //obtenemos el numero de cajas
        caja = (int)Math.Ceiling((double)total / wl.stdPack); // Asegura que incluso si el último paquete no está completo, se cuente como una caja nueva

        //obtenemos las piezas llevadas
        pieza = (total % wl.stdPack);

        //obtnemos la etiqueta del stdPack 1
        using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\StdPack1.txt")))
        {
            //obtnemos la info del archivo
            stdPack = reader.ReadToEnd();
        }

        //agregamos los datos a la plantilla
        stdPack = stdPack.Replace("@impresoraNombre", ln.impresoraMaster);//Nombre de impresora 01-04-2024
        stdPack = stdPack.Replace("@nParte", wl.worklist);

        int stdPackOriginal = wl.stdPack;
        int piezasBuenas = wlDet.PiezasBuenas(); // Método para obtener el total acumulado de piezas
        int totalCajas = (int)Math.Ceiling((double)piezasBuenas / stdPackOriginal); // Calculamos las cajas acumulativas basadas en el stdPack original
        int piezasRestantes = piezasBuenas % stdPackOriginal; // Piezas en la última caja

        if (piezasRestantes == 0)
        {
            stdPack = stdPack.Replace("@stdPack", stdPackOriginal.ToString()); // Paquete completo
        }
        else
        {
            stdPack = stdPack.Replace("@stdPack", piezasRestantes.ToString()); // Paquete parcial
        }
        stdPack = stdPack.Replace("@DescripcionProducto", prd.descripcion);
        stdPack = stdPack.Replace("@Clave", wl.worklist);
        stdPack = stdPack.Replace("@fechaImp", fechaAjustada.ToString());
        user.obtenerDatosUsuario(int.Parse(Request.Cookies["app"]["id"]));
        stdPack = stdPack.Replace("@NumeroEmpleado", user.numeroEmpleado);
        stdPack = stdPack.Replace("@ladoProducto", ln.lado == "derecho" ? "RH" : "LH");
        //stdPack = stdPack.Replace("@serialBox", caja.ToString());
        stdPack = stdPack.Replace("@serialBox", fechaAjustada.ToString("MMddyy") + totalCajas.ToString());
        

        if (fechaAjustada.Day < 10)
        {
            stdPack = stdPack.Replace("@DD", "0" + fechaAjustada.Day.ToString());
        }
        else
        {
            stdPack = stdPack.Replace("@DD", fechaAjustada.Day.ToString());
        }
        if (fechaAjustada.Month < 10)
        {
            stdPack = stdPack.Replace("@MM", "0" + fechaAjustada.Month.ToString());
        }
        else
        {
            stdPack = stdPack.Replace("@MM", fechaAjustada.Month.ToString());
        }

        stdPack = stdPack.Replace("@YY", fechaAjustada.Year.ToString());
        stdPack = stdPack.Replace("@Hora", fechaAjustada.ToShortTimeString());




        //string nombreArchivo = "s" + wl.worklist + "-" + wl.orden + "-" + DateTime.Now.ToString("ddMMyy") + lblTotal.Text; //Asginamos nombre al archivo de impresion en caso de ocuparse
        string nombreArchivo = "s" + wl.worklist + "-" + wl.orden + "-" + fechaAjustada.ToString("ddMMyy") + totalCajas.ToString(); //Asginamos nombre al archivo de impresion en caso de ocuparse
        nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");


        guardarDocumentoParaImpresionStdPack(stdPack, nombreArchivo + ".DD");
        string ordenActualizar = wl.orden;
        wl.SetPartialWorkListById(wl.id);
        ord.SetPartialOrderByOrder(ordenActualizar);
        // Crear el nombre del archivo usando la orden
        string nombreArchivoP = NombreOrdenesTerminadas(wl.orden);

        // Obtener el contenido de las órdenes terminadas
        string contenidoArchivo = wl.orden;

        // Guardar el archivo con el contenido generado
        GuardarArchivo(nombreArchivoP, contenidoArchivo);

        //imprimimos la etiqueta del stdpack
        RawPrinterHelper.SendStringToPrinter(ln.impresoraMaster, stdPack);

        //obtenemos la plantilla del stdpack2
        using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\StdPack2.txt")))
        {
            //obtnemos la info del archivo
            stdPack = reader.ReadToEnd();
        }

        //agregamos los datos a la plantilla
        stdPack = stdPack.Replace("@Cantidad", pieza.ToString());
        stdPack = stdPack.Replace("@CCliente", wl.rfid);

        stdPack = stdPack.Replace("@Cliente", clnt.descripcion);
        stdPack = stdPack.Replace("@Clave", wl.worklist);
        stdPack = stdPack.Replace("@Usuario", Request.Cookies["app"]["usuario"]);
        if (fechaAjustada.Day < 10)
        {
            stdPack = stdPack.Replace("@DD", "0" + fechaAjustada.Day.ToString());
        }
        else
        {
            stdPack = stdPack.Replace("@DD", fechaAjustada.Day.ToString());
        }
        if (fechaAjustada.Month < 10)
        {
            stdPack = stdPack.Replace("@MM", "0" + fechaAjustada.Month.ToString());
        }
        else
        {
            stdPack = stdPack.Replace("@MM", fechaAjustada.Month.ToString());
        }

        stdPack = stdPack.Replace("@YY", fechaAjustada.Year.ToString());
        stdPack = stdPack.Replace("@Hora", fechaAjustada.ToShortTimeString());

        //imprimimos la etiqueta del stdpack
        RawPrinterHelper.SendStringToPrinter(ln.impresoraMaster, stdPack);

        //validamos que tipo de salida es
        if (Request.QueryString["tipo"] == "wl")
        {
            Response.Redirect("EscogerOrdenes.aspx?ln=" + Request.QueryString["ln"]);

        }

        if (Request.QueryString["tipo"] == "salida")
        {
            Response.Cookies["app"].Expires = fechaAjustada.AddDays(-1d);
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        if (Request.QueryString["tipo"] == "salida")
        {
            string parte = wl.worklist; // o txtParte.Text, según de dónde venga realmente el dato
            string idUsuario = Request.Cookies["app"]["id"] ?? "SinID";
            string nombreUsuario = Request.Cookies["app"]["usuario"] ?? "SinNombre";

            string rutaArchivo = Server.MapPath(string.Format("~/Linea/Archivos/Impresion/{0}.txt", parte));
            string contenido = string.Format("{0}|{1}|{2}", parte, idUsuario, nombreUsuario);
            File.WriteAllText(rutaArchivo, contenido);

            Response.Cookies["app"].Expires = fechaAjustada.AddDays(-1d);
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

    }


    //Metodo para guardar documento para impresion por servidor
    internal void guardarDocumentoParaImpresionStdPack(string contenido, string nombreArchivo)
    {
        config.buscarConfiguracionesImpresión();
        //string rutaCarpeta = Server.MapPath("~/impresiones"); // Especifica la ruta de la carpeta deseada
        string rutaCarpeta = config.pathCarpetaImpresiones;
        // Ruta completa del archivo
        string rutaArchivo = Path.Combine(rutaCarpeta, nombreArchivo);
        try
        {
            // Guardar el string en el archivo
            File.WriteAllText(rutaArchivo, contenido);

            //guardamos logImpresiones
            //guardarLogImpresiones(rutaArchivo, "ARCHIVO", "NA");

            // Mostrar un mensaje de éxito
            Response.Write("El archivo se ha guardado correctamente.");

            // Tener el registro de que se imprimio la etiqueta de stdpack
            string tipo = "STDPACK";
            int idUsuario = int.Parse(Request.Cookies["app"]["id"]);
            int idLinea = int.Parse(Request.QueryString["ln"]);
            //int stdPack = int.Parse(lblCaja.Text) - 1;
            long idWorklist = long.Parse(Request.QueryString["id"]);
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            //Utilerias.insertarSuceso(tipo, idUsuario, idLinea, nombreArchivo, Utilerias.turno(), idWorklist, wl.orden, stdPack);
            Utilerias.insertarSuceso(tipo, idUsuario, idLinea, nombreArchivo, Utilerias.turno(), idWorklist, wl.orden, wl.stdPack);

            Linea linea = new Linea();
            linea.id = int.Parse(Request.QueryString["ln"]);
            linea.buscar();

            if (linea.lecturaStdPack)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('show');", true);
            }

        }
        catch (Exception ex)
        {
            // Mostrar un mensaje de error en caso de que falle la escritura en el archivo
            Response.Write("Error al guardar el archivo: " + ex.Message);
        }
    }
    protected void btnSalir_Click(object sender, EventArgs e)
    {
        Configuracion claseConfiguracion = new Configuracion();
        int ajusteHoras;
        ajusteHoras = claseConfiguracion.obtenerAjusteDeHoras();
        DateTime fechaSistema = DateTime.Now;
        DateTime fechaAjustada = fechaSistema.AddHours(ajusteHoras);
        //validamos que tipo de salida es
        if (Request.QueryString["tipo"] == "wl")
        {
            Response.Redirect("EscogerOrdenes.aspx?ln=" + Request.QueryString["ln"]);

        }

        if (Request.QueryString["tipo"] == "salida")
        {
            Response.Cookies["app"].Expires = fechaAjustada.AddDays(-1d);
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

    }

    // Método estático para generar el nombre del archivo
    internal static string NombreOrdenesTerminadas(string orden)
    {
        Configuracion claseConfiguracion = new Configuracion();
        int ajusteHoras;
        ajusteHoras = claseConfiguracion.obtenerAjusteDeHoras();
        DateTime fechaSistema = DateTime.Now;
        DateTime fechaAjustada = fechaSistema.AddHours(ajusteHoras);
        string fechaActual = fechaAjustada.ToString("yyyyMMdd");
        string nombre = "BNPartial_" + orden + "_" + fechaActual;

        return nombre;
    }

    // Método para guardar el contenido en un archivo con datos de cookies
    internal static void GuardarArchivo(string nombreArchivo, string contenidoArchivo)
    {
        // Ruta para guardar el archivo
        Sistema config = new Sistema();
        config.buscarConfiguracionesERP();
        string rutaCarpeta = config.pathERPTemporal;

        // Obtener datos del usuario desde cookies
        string idUsuario = HttpContext.Current.Request.Cookies["app"]["id"] ?? "SinID";
        string nombreUsuario = HttpContext.Current.Request.Cookies["app"]["usuario"] ?? "SinNombre";

        // Concatenar la información adicional (contenido + id y nombre de usuario)
        string nuevoContenido = contenidoArchivo + "|" + idUsuario + "|" + nombreUsuario;

        string filePath = Path.Combine(rutaCarpeta, nombreArchivo + ".txt");

        // Verificar si el archivo ya existe y manejarlo
        if (File.Exists(filePath))
        {
            // Agregar contenido al archivo existente
            using (StreamWriter sw = File.AppendText(filePath))
            {
                sw.WriteLine(nuevoContenido);
            }
        }
        else
        {
            // Crear un archivo nuevo
            using (StreamWriter sw = File.CreateText(filePath))
            {
                sw.WriteLine(nuevoContenido);
            }
        }
    }


    // Método para obtener el contenido de las órdenes terminadas
    internal static string OrdenesTerminadas(int id)
    {
        string resultado = "";
        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            conn.Open();

            // Consultar las órdenes terminadas por ID
            string query = "SELECT orden FROM Ordenes WHERE id = @id";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id); // Agregar parámetro
            SqlDataReader reader = cmd.ExecuteReader();

            // Concatenar las órdenes en una cadena
            while (reader.Read())
            {
                resultado += reader["orden"].ToString() + Environment.NewLine;
            }
        }
        return resultado.Trim();
    }
   

}