using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Timers;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Globalization;


public partial class Aplicacion_Principal : System.Web.UI.Page
{
    Cliente clnt;
    Kits kit;
    Linea estacion;
    Label linea;
    Log registro;
    LogKit lKit;
    LogSecciones lSec;
    Producto prd;
    Secciones sec;
    Usuario user, userC;
    WorkLists wl;
    WorkListDet wlDet;
    HiddenField impresoraInd;
    HiddenField impresoraStP;
    HiddenField impresora3;
    HiddenField impresora4;
    HiddenField hdScrap;
    HiddenField hdAlerta;
    Literal divAlerta;
    Presencia presencia;
    Componente comp;
    LogErrores logE;
    LogNotificaciones logN;
    Sistema config;
    Serial serial;
    Plc cPlc;
    int usuario = 0;
    int cont = 0;
    protected bool banderaPLC = false;
    int banderaPresencia = 0;
    static long etiquetaActualizar;
    static bool opLucidStatic = false;
    static bool soloStatic = false;
    bool pruebas = false; // TRUE = PRUEBAS ; FALSE = PRODUCCION

    static Usuario usuarioDescanso = new Usuario();
    Configuracion claseConfiguracion = new Configuracion();
    int ajusteHoras;

    // Variables para reimprimir
    static string tipoEtiquetaStatic = "individual";
    static int cantidadStatic = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        //ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#myPresencia').modal('show');", true);
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        clnt = new Cliente();
        kit = new Kits();
        estacion = new Linea();
        registro = new Log();
        lKit = new LogKit();
        lSec = new LogSecciones();
        prd = new Producto();
        sec = new Secciones();
        wl = new WorkLists();
        user = new Usuario();
        userC = new Usuario();
        wlDet = new WorkListDet();
        comp = new Componente();
        logE = new LogErrores();
        logN = new LogNotificaciones();
        config = new Sistema();
        serial = new Serial();
        cPlc = new Plc();
        linea = (Label)this.Master.FindControl("lblLinea");
        impresoraInd = (HiddenField)Master.FindControl("hdImpresora1");
        impresoraStP = (HiddenField)Master.FindControl("hdImpresora2");
        impresora3 = (HiddenField)Master.FindControl("hdImpresora3");
        impresora4 = (HiddenField)Master.FindControl("hdImpresora4");
        hdScrap = (HiddenField)Master.FindControl("hdScrap");
        hdAlerta = (HiddenField)Master.FindControl("hdAlarma");
        divAlerta = (Literal)Master.FindControl("ltHTML");

        //mostramos la impresora activa
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();
        if (estacion.single600 == "SI")
        {
            tipoImpresora.Text = "600dp";
        }
        else
        {
            tipoImpresora.Text = "200dp";
        }

        lblPiezasBuenasPrincipal.ForeColor = System.Drawing.Color.Green;
        lblScrap.ForeColor = System.Drawing.Color.Red;

        if (!IsPostBack)
        {

            //obtenemos datos de la estacion
            //Sistema conf = new Sistema();
            //conf.buscar();
            //string datos = "";
            estacion.id = int.Parse(Request.QueryString["ln"]);
            estacion.buscar();

            // Se manda al front el si esta habilitado o no el sensor 1 o 2
            hdSensor1Activo.Value = estacion.sensor1;
            hdSensor2Activo.Value = estacion.sensor2;

            // Se manda al front las direcciones ip de ambos sensores
            hdSensor1.Value = estacion.apiSensor1;
            hdSensor2.Value = estacion.apiSensor2;

            // Se manda al front la distancia de ambos sensores
            distanciaSensor1.Value = estacion.distanciaSensor1.ToString();
            distanciaSensor2.Value = estacion.distanciaSensor2.ToString();

            // Se manda el tiempo de deteccion de ambos sensores al front
            tiempoDeteccion1.Value = estacion.tiempoDeteccion1.ToString();
            tiempoDeteccion2.Value = estacion.tiempoDeteccion2.ToString();

            // Presencia de los sensores
            bool VP = false;
            if (estacion.validacionPresencia == true)
            {
                VP = true;
            }

            // Presencia de los sensores
            hdPresencia.Value = VP.ToString();

            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");

            //Vemos si hay un error por mostrar
            if (Request.QueryString["msg"] != null)
            {
                lblError.CssClass = "";
                lblError.CssClass = "label label-danger fa-2x";
                if (Request.QueryString["msg"].Equals("1"))
                {
                    lblError.Text = "Ya no se permiten más de ese subensamble";
                }
                if (Request.QueryString["msg"].Equals("2"))
                {
                    lblError.Text = "Ya no se permite más piezas en este paquete";
                }
                if (Request.QueryString["msg"].Equals("3"))
                {
                    lblError.Text = "La pieza no corresponde a la Orden";
                }
            }

            //validamos si hay wl Activa
            if (Request.QueryString["id"] != null)
            {
                //cambiamos el texto del boton de worklist
                lkbWL.Text = "<i class='fas fa-clipboard-list'></i> Cambio Work List";

                //buscamos los datos del worklist
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                estacion.SetWorkListWorking(int.Parse(Request.QueryString["id"]), int.Parse(Request.QueryString["ln"]));

                //buscamos el standarpack del producto
                prd.clave = wl.worklist;
                prd.existeProducto();
prd.validarImpresionPorCavidad(); 

        string statusCavidad = "FALSE";
        int cantidadCavidad = 1;

        if (prd.impresionPorCavidad)
        {
            statusCavidad = "TRUE";
            // Usamos tu función existente para obtener el número real (ej. 4)
            cantidadCavidad = CalcularCantidadEtiquetasPorMolde(wl.worklist);
        }

        // Cookie 1: Bandera Activa/Inactiva
        HttpCookie cookieImpCavidad = new HttpCookie("ImpresionPorCavidad", statusCavidad);
        cookieImpCavidad.Expires = DateTime.Now.AddDays(1);
        Response.Cookies.Add(cookieImpCavidad);

        // Cookie 2: Cantidad de etiquetas por golpe
        HttpCookie cookieCantCavidad = new HttpCookie("CantidadCavidad", cantidadCavidad.ToString());
        cookieCantCavidad.Expires = DateTime.Now.AddDays(1);
        Response.Cookies.Add(cookieCantCavidad);
                //mostramos los datos del producto
                lblSp.Text = wl.stdPack.ToString();
                lblBolsa.Text = wl.stdBolsa.ToString();

                //if (lblBolsa.Text != "0")
                //{
                //    hdBolsa.Value = "SI";
                //}
                /*Impresión de bolsa Luis Moctezuma 06-05-2023*/
                hdBolsa.Value = prd.impBolsa;

                hdCCliente.Value = wl.rfid.ToUpper();
                hdCliente.Value = prd.descripcion;
                hdPaquete.Value = prd.paquete;
                hdLectura.Value = prd.lectura;
                hdOprimioCalidad.Value = "NO";
                auxftq.Value = estacion.ftq ? true.ToString() : false.ToString();

                // MODAL DE REIMPRESION
                //agregamos el stdpack y lote al txt del modal
                txtPack.Text = lblSp.Text;
                txtBolsa.Text = lblBolsa.Text;
                //txtLote.Text = wl.lote;

                // MODAL DE REIMPRESION

                //mostramos los datos del worklist
                lblWL.Text = wl.orden + " / " + wl.worklist;
                Producto prdMolde = new Producto();
                prdMolde.id = prd.id;
                prdMolde.ObtenerMolde();
                //lblGage.Text = prdMolde.molde;
                lblMoldePRD.Text = string.IsNullOrEmpty(prdMolde.molde) ? "S/N" : prdMolde.molde;
                lblGage.Text = wl.worklist;
                hdfLote.Value = wl.lote;
                hdfCalidad.Value = wl.autoriza.ToString();

                lblTotalOrden.Text = wl.cantidad.ToString();
                //lblTotalOrden.Text = "/ " + wl.cantidad.ToString();

                //mostramos los totales
                wlDet.idWl = long.Parse(Request.QueryString["id"]);
                //wlDet.stdPack = int.Parse(lblSp.Text);
                lblTotal.Text = wlDet.PiezasBuenas().ToString();
                lblPiezasBuenasPrincipal.Text = wlDet.PiezasBuenas().ToString();

                Response.Cookies["lblTotal1"].Value = lblTotal.Text;
                Response.Cookies["lblPiezasBuenasPrincipal1"].Value = lblPiezasBuenasPrincipal.Text;

                // Label del scrap
                LogScrap lgScrap = new LogScrap();
                lblScrap.Text = lgScrap.ScrapPorOrden(Request.QueryString["id"]).ToString();

                // Label del total
                lblTodasLasPiezas.Text = (int.Parse(lblPiezasBuenasPrincipal.Text) + int.Parse(lblScrap.Text)).ToString();

                /******************************************
                 * 
                 * PROCESO DE IMPRESION
                 * 
                 * ****************************************/

                // 1. PRIMERO VALIDAMOS SI HAY UN SCRAP PENDIENTE (PRIORIDAD ALTA)
                if (wlDet.EsEtiquetaPendienteScrap(int.Parse(Request.QueryString["id"])))
                {
                    btnMostrarPLC.Visible = true;
                    
                    // Recuperamos el código "BR" de la BD para llenar el HiddenField
                    codigoScrapEscaneado.Value = wlDet.SeleccionarScrapWld(long.Parse(Request.QueryString["id"]));
                    
                    modalMostrado.Value = "modalEtiquetaScrap";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalImprimir').modal('hide');", true);
                    
                    // Mostramos el modal rojo
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "incrementarDespues", "$('#modalEtiquetaScrap').modal('show');", true);
                    
                    // Enfocamos el campo de texto
                    txtEtiquetaAScrap.Text = "";
                    txtEtiquetaAScrap.Focus();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "darFocus", "lecturaComienzoScrap();", true);
                }
                // 2. SI NO HAY SCRAP, VALIDAMOS SI HAY ETIQUETAS NORMALES PENDIENTES
                else if (wlDet.EsEtiquetaPendiente(int.Parse(Request.QueryString["id"])))
                {
                    btnMostrarPLC.Visible = true;
                    modalMostrado.Value = "modallLecturaEtiqueta";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalImprimir').modal('hide');", true);
                    
                    // Mostramos el modal normal
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "incrementarDespues", "$('#modallLecturaEtiqueta').modal('show');", true);
                    
                    // Enfocamos el campo de texto
                    txtimpresoEscaneado.Text = "";
                    txtimpresoEscaneado.Focus();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "darFocus", "lecturaComienzo();", true);
                }
                else
                {
                    if (wlDet.EsEtiquetaPendienteStdPack(int.Parse(Request.QueryString["id"])))
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalImprimir').modal('hide');", true);
                        //mostramos el modal
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('show');", true);
                        //enfocamos el campo de texto
                        txtEscanearStdPack.Text = "";
                        txtEscanearStdPack.Focus();
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "darFocus", "lecturaStdPackFront();", true);
                    }
                    else
                    {
                        if (estacion.validacionPresencia)
                        {
                            banderaPresencia = 1;
                        }
                        // Validamos si se ha terminado la worklist
                        if (int.Parse(lblPiezasBuenasPrincipal.Text) == wl.cantidad)
                        {
                            // Ya se acabó la worklist
                            lblError.CssClass = "label label-danger fa-2x";
                            lblError.Text = "Work List Terminada";
                            txtParte.Visible = false;
                            btnMostrarPLC.Visible = false;
                            estacion.SetWorkListWorking(0, int.Parse(Request.QueryString["ln"]));
                            Ordenes ordensitos = new Ordenes();
                            Linea Linea = new Linea();
                            int idLinea = int.Parse(Request.QueryString["ln"]);
                            bool NoDeclararFG = Linea.NoDeclararFGByLineaId(idLinea);
                            if (NoDeclararFG)
                            {
                                ordensitos.setCompletedStatus(wl.orden);
                            }
                            else
                            {
                                ordensitos.setCompletedStatus(wl.orden);
                                
                                if (EsStdPackCompletaOFinal())
                                {
                                    // 1. Recalcular datos para el nombre del archivo
                                    // Usamos la misma lógica de fecha y ajuste que en imprimirStdPack
                                    int ajuste = claseConfiguracion.obtenerAjusteDeHoras();
                                    DateTime fechaAjustada = DateTime.Now.AddHours(ajuste);
                                    string diaStr = fechaAjustada.ToString("ddMMyy");
                                    
                                    // Calcular número de caja
                                    // Nota: Si ya se completó la orden, el número de caja es Total / StdPack
                                    int totalPiezas = int.Parse(lblPiezasBuenasPrincipal.Text);
                                    int packSize = int.Parse(lblSp.Text);
                                    int numCaja = (packSize > 0) ? (totalPiezas / packSize) : 1;
                                    // Si hay residuo, es una caja parcial, sumamos 1 (aunque en tu caso 12/4 es exacto)
                                    if (packSize > 0 && totalPiezas % packSize != 0) numCaja++;

                                    // 2. Construir nombre esperado: s + Parte + - + Orden + - + Fecha + Caja + .DD
                                    // Ejemplo del log: s5457222-070-592379-1912253.DD
                                    string serialNumber = diaStr + numCaja.ToString();
                                    string nombreArchivoEsperado = "s" + wl.worklist + "-" + wl.orden + "-" + serialNumber + ".DD";
                                    
                                    // Limpieza estándar
                                    nombreArchivoEsperado = nombreArchivoEsperado.Replace(":", "--").Replace("/", "--");

                                    // 3. Verificar si existe
                                    ArchivosZPL zplValidador = new ArchivosZPL();
                                    bool yaExiste = zplValidador.ExisteArchivoPorNombre(nombreArchivoEsperado);

                                    if (!yaExiste)
                                    {
                                        // Solo imprimimos si NO existe
                                        imprimirStdPack(1, "Page_Load");
                                    }
                                    else
                                    {
                                        // Ya existe, ignoramos (evita el duplicado del log 581658)
                                    }
                                }
                                // -----------------------------------------------------------
                            }
                            Response.Cookies["imrpimrsdp1"].Value = "true";
                            // Mostrar modal de reporteo a ERP y enviar archivo con información para el ERP
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#modalReporteoERP').modal('show');", true);
                            Timer6.Enabled = true;
                        }
                        else
                        { 

                            string modoOperacion = "MANUAL"; // Valor por defecto

    if (estacion.conteoPLC)
    {
        modoOperacion = "PLC";
    }
    else if (estacion.validacionPresencia)
    {
        modoOperacion = "SENSOR";
    }
    else if (estacion.lecturaEscaner)
    {
        modoOperacion = "ESCANER";
    }
                            HttpCookie cookieModo = new HttpCookie("ModoLinea", modoOperacion);
    cookieModo.Expires = DateTime.Now.AddDays(1); // O el tiempo que consideres necesario
    Response.Cookies.Add(cookieModo);

                            // Aún no se acaba la worklist
                            if (estacion.conteoPLC || estacion.validacionPresencia || estacion.lecturaEscaner)
                            {
                                btnMostrarPLC.Visible = true;
                            }
                            // VALIDACION DE PLC
                            if (estacion.conteoPLC)
                            {
                                // Mostramos modal de PLC
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#modalPLC').modal('show');", true);
                                Timer5.Enabled = true;
                                modalMostrado.Value = "modalPLC";
                                btnMostrarPLC.Visible = true;
                                // FIN DE VALIDACION DE PLC
                            }
                            else
                            {
                                if (estacion.validacionPresencia)
                                {
                                    btnMostrarPLC.Visible = true;
                                    modalMostrado.Value = "modalSensor2";
                                    SensoresActivos(banderaPresencia);
                                }
                                else
                                {
                                    if (estacion.lecturaEscaner)
                                    {
                                        if(estacion.conteoPLC)
                                        {
                                            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                                        }
                                        btnMostrarPLC.Visible = true;
                                        modalMostrado.Value = "myLeerCodigo";
                                        /*VALIDACION DE ESCANER */
                                        //Mostrar modal solo si el checkbox(Leer codigo) Tiene el valor de "SI" y tambien ya no volver a mostrar si cuando el valor de leido en la URL tambien sea diferente a vacio
                                        if (Request.QueryString["leido"] == null)
                                        {
                                            //Modal codigo antes de fixure
                                            ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#myLeerCodigo').modal('show');", true);
                                            txtLeerCodigo.Text = "";
                                            txtLeerCodigo.Focus();
                                        }
                                        /*VALIDACION DE ESCANER */
                                    }
                                    else
                                    {
                                        modalMostrado.Value = "modallLecturaEtiqueta";
                                        wl.id = long.Parse(Request.QueryString["id"]);
                                        wl.obtenerWl();

                                        int cantidadAImprimir = 1;
                                        // 1. Revisamos si el producto tiene activa la bandera 'impresionPorCavidad'
                                        prd.clave = wl.worklist;
                                        prd.validarImpresionPorCavidad();

                                        if (prd.impresionPorCavidad)
                                        {
                                            // 2. Si está activa, calculamos la cantidad real del molde (Ej: "2+2" = 2, o "4" = 4)
                                            cantidadAImprimir = CalcularCantidadEtiquetasPorMolde(wl.worklist);
                                        }

                                        ProcesarImpresionEtiquetas(false, wl.estacion, wl.orden, cantidadAImprimir);
                                    }
                                }
                            }
                        }
                    }
                }
                
                /******************************************
                 * 
                 * PROCESO DE IMPRESION
                 * 
                 * ****************************************/

                if (lblBolsa.Text != "0")
                {
                    lblPiezaBolsa.Text = (int.Parse(lblTotal.Text) / int.Parse(lblBolsa.Text)).ToString();
                }
                else
                {
                    vistaBolsa.Visible = false;
                }
                //obtenemos el numero de cajas
                lblCaja.Text = (int.Parse(lblTotal.Text) / int.Parse(lblSp.Text)).ToString();
                lblStdPack.Text = (int.Parse(lblTotalOrden.Text) / int.Parse(lblSp.Text)).ToString();

                //mostramos la impresora activa
                if (estacion.single600 == "SI")
                {
                    tipoImpresora.Text = "600dp";
                }
                else
                {
                    tipoImpresora.Text = "200dp";
                }
                //obtenemos las piezas llevadas
                lblPieza.Text = (int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).ToString();
                Response.Cookies["lblTotal"].Value = int.Parse(lblTotal.Text).ToString();
                Response.Cookies["lblSp"].Value = int.Parse(lblSp.Text).ToString();
                Response.Cookies["lblpieza"].Value = (int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).ToString();


                //validamos si la cantidad es igual al standarPack
                if (lblPieza.Text == lblSp.Text)
                {
                    //aumentamos en 1 la parte de cajas
                    lblCaja.Text = (int.Parse(lblCaja.Text) + 1).ToString();
                }

                //validamos si ya se completó la wl
                if (int.Parse(lblPiezasBuenasPrincipal.Text) == wl.cantidad)
                {
                    //mostramos mensaje de que ya se terminó la wl
                    lblError.CssClass = "";
                    lblError.CssClass = "label label-danger fa-2x";
                    lblError.Text = "Work List Terminada";
                    txtParte.Visible = false;
                }
                else
                {
                    //focus al texto
                    txtParte.Focus();

                    //mostramos el boton de terminar
                    lkbTerminar.Visible = true;
                }

                //mostramos el botón de calidad
                btnCalidad.Visible = true;

                ////verificamos si el numero de parte es un paquete
                if (hdPaquete.Value == "SI")
                {
                    //validamos si todas las etiquetas ya se imprimieron
                    kit.idProducto = prd.id;
                    lKit.workList = wl.id;

                    //Mostramos ventana modal del paquete
                    showModalKit();

                    //llenamos el listview con los kit del numero de parte para la reimpresion
                    ddlKit.DataSource = kit.kit();
                    ddlKit.DataTextField = "parteVoss";
                    ddlKit.DataValueField = "id";
                    ddlKit.DataBind();
                    ddlKit.Items.Insert(0, new ListItem("Seleccionar", ""));
                }
                //llenamos la lista de los archivos de alertas
                divAlerta.Text = listaAlertas(wl.worklist);
                //obtenemos el total de scrap
                registro.idWl = wl.id;
                lblTotalScrap.Text = "Total piezas Scrap: " + registro.sumaScrap(int.Parse(Request.QueryString["ln"])).ToString();
                //validamos si el numero de parte tiene alguna seccion
                sec.idProducto = prd.id;
                if (sec.tieneSeccion())
                {
                    //validamos si 
                    //mostramos el modal de la lectura de la seccio
                    ScriptManager.RegisterStartupScript(Page, GetType(), "seccion", "$('#mySeccion').modal('show');", true);
                    txtSeccion.Focus();
                }
            }

            setTextoBtnSwichModoLectura(int.Parse(Request.QueryString["ln"]));
        
        }
    }

    private void IniciarCronometro()
    {
        // Script para iniciar el cronómetro
        string script = "iniciarCronometro();";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "IniciarCronometro", script, true);
    }


    protected void lecturaPresencia_TextChanged(object sender, EventArgs e)
    {


    }
    internal void validacionRFIDSensor()
    {
        int MPres;
        //MPres = presencia.Tpresencia(int.Parse(TextPresencia.Text));
        MPres = 1;
        //validamos si el txt no está vacio
        if (MPres == 1)
        {
            /****Obtenemos los datos del worklist****/
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            if (hdPaquete.Value == "SI")
            {
                int qtyImpresiones = 0;
                int qtyImpresionesWL = 0;
                int qtyLeidos = 0;
                int qtyLeidosWL = 0;
                int cantTotalProdOnKit = 0;
                int total = 0;
                int bolsas = 0;
                int onBolsas = 0;
                int currentBag = 0;
                //primero valida si el numero leido es parte del paquete
                //buscamos el id del producto
                prd.clave = wl.worklist;
                prd.claveCliente = wl.rfid;
                prd.claveProducto();
                //buscamos si el numero leido corresponde al kit
                kit.idProducto = prd.id;
                kit.nParte = wl.rfid;
                if (kit.existeKit())
                {
                    //si existe, validamos si no ha superado el limite del kit
                    lKit.workList = wl.id;
                    lKit.nparte = kit.nParte;
                    //buscamos la cantidad de piezas del componente en el kit
                    kit.cantidadKit();
                    //Cantidad de piezas del kit
                    cantTotalProdOnKit = kit.totalPiezas();
                    total = cantTotalProdOnKit * wl.cantidad;
                    bolsas = total / cantTotalProdOnKit;

                    qtyImpresionesWL = lKit.totalCantImpresionesKitWorkList();
                    qtyLeidosWL = lKit.totalLeidasKitWorkList();

                    //obtener la bolsa en la que vamos
                    currentBag = (qtyLeidosWL / cantTotalProdOnKit) + 1;

                    //Checamos si es menor a la cantidad de los demás productos del paquete, si es mayor no permita agregarlo
                    qtyImpresiones = lKit.totalCantImpresionesKitWorkListAndNParte();
                    qtyLeidos = lKit.totalImpresionesLeidasKitWorkListAndNParte();
                    onBolsas = kit.cantidad * currentBag;
                    //onBolsas = cantTotalProdOnKit * currentBag;

                    if (qtyLeidos < onBolsas)
                    {
                        //realizamos el insert en las tablas
                        agregarTiger();
                    }
                    else
                    {
                        //Recargamos página y mostramos error
                        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&msg=2");
                    }
                }
                else
                {
                    //Recargamos página y mostramos error
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&msg=1");
                }
            }
            else
            {

                //prd.rfid = txtParte.Text.Trim();
                ////verificamos si el texto introducido es del rfid
                //if (prd.rfidProducto())
                //{
                //insertamos en la tabla
                if (prd.clienteClave.ToUpper().Contains("LUCID"))
                    agregarAWl(true, wl.estacion, wl.orden);
                else
                    agregarAWl(false, wl.estacion, wl.orden);

                //}
                //else
                //{
                //    //si no preguntamos si el texto es igual al gage
                //    string inicio = txtParte.Text.Substring(0, 1).Trim();
                //    if (inicio == "G" || inicio == "g")
                //    {
                //        txtParte.Text = txtParte.Text.Substring(1, txtParte.Text.Length - 1).Trim();
                //    }
                //    if (txtParte.Text.ToUpper() == lblGage.Text.ToUpper())
                //    {
                //        prd.clienteClaveProducto(lblGage.Text);
                //        //insertamos en la tabla
                //        if (prd.clienteClave.ToUpper().Contains("LUCID"))
                //            agregarAWl(true, wl.estacion, wl.orden);
                //        else
                //            agregarAWl(false, wl.estacion, wl.orden);

                //    }
                //    else
                //    {
                //        //Recargamos página y mostramos error
                //        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&msg=3");
                //    }
                //}
            }
        }
        else
        {
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#myPresencia').modal('show');", true);
            Label3.Text = "Validación Incorrecta, ajuste sensor y presione nuevamente";
        }
    }
    protected void presencia_Click(object sender, EventArgs e)
    {
        StartServer();

    }

    protected void cerrarPresencia_Click(object sender, EventArgs e)
    {
        cerrarModalPresencia();

    }
    protected void cerrarModalPLC_Click(object sender, EventArgs e)
    {
        cerrarModalPLC();

    }
    protected void verificarPresencia_Click(object sender, EventArgs e)
    {
        /*codigo de lupita */

    }
    internal void cerrarModalPresencia()
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#myPresencia').modal('hide');", true);
    }
    internal void cerrarModalPLC()
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalPLC').modal('hide');", true);
        Timer5.Enabled = false;
        txtParte.Focus();
    }

    internal void StartServer()
    {


        //Obtener ip, puerto y variable del emisor
        int puertoCom = int.Parse(estacion.puertoPLC.ToString());
        string ipcom = estacion.ipPLC.ToString();
        string valorVaribale = estacion.variablePLC.ToString();
        //int puertoCom = 6060;
        //string ipcom = "192.168.0.2";
        // Inicializa el listener en la dirección y puerto deseado
        //TcpListener listener = new TcpListener(IPAddress.Parse(ipcom), puertoCom);

        // Crear el punto de conexión IP
        IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse(ipcom), puertoCom);

        try
        {

            // Crear y configurar el listener TCP
            TcpListener listener = new TcpListener(endPoint);
            listener.Start();

            //Thread acceptThread = new Thread(AcceptConnections);
            //acceptThread.Start();


            while (true)
            {

                try
                {

                    // Acepta una conexión entrante del cliente
                    TcpClient client = listener.AcceptTcpClient();

                    // Lee los datos del cliente (suponiendo que están en un formato de cadena UTF-8)
                    byte[] buffer = new byte[1024];
                    int bytesRead = client.GetStream().Read(buffer, 0, buffer.Length);
                    string mensajeRecibido = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    mensajeRecibido.ToString();
                    //ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('" + mensajeRecibido + "');", true);
                    string msjRec = mensajeRecibido.ToString();
                    valorVaribale = estacion.variablePLC.ToString();

                    if (msjRec == valorVaribale)
                    {
                        validacionRFIDSensor();
                    }
                    // Cierra la conexión con el cliente
                    client.Close();
                }
                catch (Exception ex)
                {
                    string mensajeAlerta = "Se produjo un error: " + ex.Message;
                    ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('" + mensajeAlerta + "');", true);

                }
            }


        }
        catch (Exception ex)
        {
            Label3.Text = "Error: " + ex.Message;
            string mensajeAlerta = "Se produjo un error: " + ex.Message;
            ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('" + mensajeAlerta + "');", true);
        }
    }

    internal void AcceptConnections()
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('" + "Accept" + "');", true);
        while (true)
        {

            //Obtener ip, puerto y variable del emisor
            int puertoCom = int.Parse(estacion.puertoPLC.ToString());
            string ipcom = estacion.ipPLC.ToString();
            string valorVaribale = estacion.variablePLC.ToString();

            //int puertoCom = 8585;
            //string ipcom = "192.168.0.2";

            // Inicializa el listener en la dirección y puerto deseado
            //TcpListener listener = new TcpListener(IPAddress.Parse(ipcom), puertoCom);

            // Crear el punto de conexión IP
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse(ipcom), puertoCom);
            // Crear un objeto TcpListener
            TcpListener listener = new TcpListener(endPoint);

            try
            {
                // Aceptar una conexión entrante
                TcpClient client = listener.AcceptTcpClient();

                // Crear un lector de texto para recibir datos del cliente
                NetworkStream stream = client.GetStream();
                byte[] buffer = new byte[1024];
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                string mensaje = Encoding.ASCII.GetString(buffer, 0, bytesRead);

                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('" + mensaje.ToString() + "');", true);

                // Actualizar la interfaz de usuario con el mensaje recibido
                //txt_mensaje.Invoke((MethodInvoker)(() => txt_mensaje.Text = mensaje));
                //Label3.Text=mensaje.ToString();

                // Cerrar la conexión con el cliente
                client.Close();
            }
            catch (Exception ex)
            {
                string mensajeAlerta = "Se produjo un error: " + ex.Message;
                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('" + mensajeAlerta + "');", true);
            }
        }
    }


    internal void enviarResp()
    {

        Label3.Text = "entramos";
        //Crear socket
        Socket conexion = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        //Definir ip de destino
        IPAddress ip = IPAddress.Parse("192.168.0.2");
        //Apuntar a donde se enviara el mensaje
        IPEndPoint destino = new IPEndPoint(ip, (int)5353);
        Label4.Text = "se va realizar la conexion";
        //Realizar conexion
        conexion.Connect(destino);

        //Crear mensaje
        byte[] mensaje = Encoding.ASCII.GetBytes("hola");
        Label5.Text = mensaje.ToString();
        //Enviar mensaje
        conexion.Send(mensaje);
        TextPresencia.Text = mensaje.ToString();
        //Cerrar conexion
        conexion.Close();
    }

    protected void txtParte_TextChanged(object sender, EventArgs e)
    {
        //validamos si el txt no está vacio
        if (txtParte.Text != "")
        {
            /****Obtenemos los datos del worklist****/
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            if (hdPaquete.Value == "SI")
            {
                int qtyImpresiones = 0;
                int qtyImpresionesWL = 0;
                int qtyLeidos = 0;
                int qtyLeidosWL = 0;
                int cantTotalProdOnKit = 0;
                int total = 0;
                int bolsas = 0;
                int onBolsas = 0;
                int currentBag = 0;
                //primero valida si el numero leido es parte del paquete
                //buscamos el id del producto
                prd.clave = wl.worklist;
                prd.claveCliente = wl.rfid;
                prd.claveProducto();
                //buscamos si el numero leido corresponde al kit
                kit.idProducto = prd.id;
                kit.nParte = txtParte.Text;
                if (kit.existeKit())
                {
                    //si existe, validamos si no ha superado el limite del kit
                    lKit.workList = wl.id;
                    lKit.nparte = kit.nParte;
                    //buscamos la cantidad de piezas del componente en el kit
                    kit.cantidadKit();
                    //Cantidad de piezas del kit
                    cantTotalProdOnKit = kit.totalPiezas();
                    total = cantTotalProdOnKit * wl.cantidad;
                    bolsas = total / cantTotalProdOnKit;

                    qtyImpresionesWL = lKit.totalCantImpresionesKitWorkList();
                    qtyLeidosWL = lKit.totalLeidasKitWorkList();

                    //obtener la bolsa en la que vamos
                    currentBag = (qtyLeidosWL / cantTotalProdOnKit) + 1;

                    //Checamos si es menor a la cantidad de los demás productos del paquete, si es mayor no permita agregarlo
                    qtyImpresiones = lKit.totalCantImpresionesKitWorkListAndNParte();
                    qtyLeidos = lKit.totalImpresionesLeidasKitWorkListAndNParte();
                    onBolsas = kit.cantidad * currentBag;
                    //onBolsas = cantTotalProdOnKit * currentBag;

                    if (qtyLeidos < onBolsas)
                    {
                        //realizamos el insert en las tablas
                        agregarTiger();
                    }
                    else
                    {
                        //Recargamos página y mostramos error
                        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&msg=2");
                    }
                }
                else
                {
                    //Recargamos página y mostramos error
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&msg=1");
                }
            }
            else
            {

                prd.rfid = txtParte.Text.Trim();
                //verificamos si el texto introducido es del rfid
                if (prd.rfidProducto())
                {
                    //insertamos en la tabla
                    if (prd.clienteClave.ToUpper().Contains("LUCID"))
                        agregarAWl(true, wl.estacion, wl.orden);
                    else
                        agregarAWl(false, wl.estacion, wl.orden);

                }
                else
                {
                    //si no preguntamos si el texto es igual al gage
                    string inicio = txtParte.Text.Substring(0, 1).Trim();
                    if (inicio == "G" || inicio == "g")
                    {
                        txtParte.Text = txtParte.Text.Substring(1, txtParte.Text.Length - 1).Trim();
                    }
                    if (txtParte.Text.ToUpper() == lblGage.Text.ToUpper())
                    {
                        prd.clienteClaveProducto(lblGage.Text);
                        //insertamos en la tabla
                        if (prd.clienteClave.ToUpper().Contains("LUCID"))
                            agregarAWl(true, wl.estacion, wl.orden);
                        else
                            agregarAWl(false, wl.estacion, wl.orden);

                    }
                    else
                    {
                        //Recargamos página y mostramos error
                        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&msg=3");
                    }
                }
            }
            //ponemos el focus en el text
            txtParte.Text = "";
            txtParte.Focus();
        }
    }

    protected void txtHU_TextChanged(object sender, EventArgs e)
    {
        //TOMAMOS LOS DATOS DE LA WORKLIST
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        //CHECAMOS QUE EL TEXTBOX TENGA DATOS
        if (txtHU.Text != "")
        {

            if (wl.worklist == txtHU.Text)
            {
                //if (int.Parse(lblPieza.Text) == wl.stdPack)
                if ((int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).Equals(0)) //se compraran cantidades para ver si ya se logor el std pack - BENJI 14-07-2023
                {
                    standarPackHU();
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
            else
            {
                valueSuceso.Value = "HUpieza";
                //huellaHU();
                muestraErrorHU();
            }
        }
        else
        {
            lblErrorHU.Text = "Falta escribir HU";
            txtHU.Text = "";
            txtHU.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#HU').modal('show');", true);
        }
    }
    //Boton para validar si el codigolectura coincide con el nuestro, y tambien hicimos una variable leido que sera igual a si solamente cuando el numero coincida con el producto
    protected void LeerCodigo(object sender, EventArgs e)
    {
        modalMostrado.Value = "modallLecturaEtiqueta";

        //buscamos los datos del worklist
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        //buscamos el standarpack del producto
        prd.clave = wl.worklist;
        prd.existeProducto();


        if (prd.clave == txtLeerCodigo.Text)
        {
            //Cambios Eli
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();
            agregarAWl(false, wl.estacion, wl.orden);
            //Insertar suceso exitoso
            //insertamos suceso de login
            Utilerias.insertarSuceso("Lectura de codigo", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                "Lectura de codigo antes de Fixure", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text));
            //int retaux = 0;

        }

        else
        {
            //Insertar suceso de error
            //insertamos suceso de login
            Utilerias.insertarSuceso("Lectura de codigo", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                "Lectura de codigo antes de Fixure Erronea", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text));

            //Manejar error lblErrorHU.Text = "Falta escribir HU de standar pack";
            LabelErrorLeerCodigo.Text = "Código incorrecto.";
            modalMostrado.Value = "myLeerCodigo";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#myLeerCodigo').modal('show');", true);
            txtLeerCodigo.Text = "";
            txtLeerCodigo.Focus();
        }
    }
    //---------------------------------------------------------------
    protected void btnHU_Click(object sender, EventArgs e)
    {

        //TOMAMOS LOS DATOS DE LA WORKLIST
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        //CHECAMOS QUE EL TEXTBOX TENGA DATOS
        if (txtHU.Text != "")
        {

            if (wl.worklist == txtHU.Text)
            {
                if (int.Parse(lblPieza.Text) == wl.stdPack)
                {
                    standarPackHU();
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
            else
            {
                valueSuceso.Value = "HUpieza";
                huellaHU();
                muestraErrorHU();
            }
        }
        else
        {
            lblErrorHU.Text = "Falta escribir HU";
            txtHU.Text = "";
            txtHU.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#HU').modal('show');", true);
        }
    }

    protected void txtStandarPack_TextChanged(object sender, EventArgs e)
    {
        //TOMAMOS LOS DATOS DE LA WORKLIST
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();
        string stdpack;
        stdpack = Convert.ToString(wl.stdPack);
        //CHECAMOS QUE EL TEXTBOX TENGA DATOS
        if (txtStandarPack.Text != "")
        {

            if (stdpack == txtStandarPack.Text)
            {
                imprimirStdPack(int.Parse(txtCantidad.Text),"txtStandarPack_TextChanged");
                // finalizarHU();
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                valueSuceso.Value = "HUstdPack";
                //huellaHUStdPack();
                muestraErrorHUStdPack();
            }
        }
        else
        {
            lblErrorHU.Text = "Falta escribir HU de standar pack";
            txtStandarPack.Text = "";
            txtStandarPack.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#standarPack').modal('show');", true);
        }
    }

    protected void btnStandarPack_Click(object sender, EventArgs e)
    {
        //TOMAMOS LOS DATOS DE LA WORKLIST
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();
        string stdpack;
        stdpack = Convert.ToString(wl.stdPack);

        //CHECAMOS QUE EL TEXTBOX TENGA DATOS
        if (txtStandarPack.Text != "")
        {

            if (stdpack == txtStandarPack.Text)
            {
                //finalizarHU();
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                valueSuceso.Value = "HUstdPack";
                huellaHUStdPack();
                muestraErrorHUStdPack();
            }
        }
        else
        {
            lblErrorHU.Text = "Falta escribir HU de standar pack";
            txtStandarPack.Text = "";
            txtStandarPack.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#standarPack').modal('show');", true);
        }
    }

    protected void txtFinHU_TextChanged(object sender, EventArgs e)
    {
        //TOMAMOS LOS DATOS DE LA WORKLIST
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        //CHECAMOS QUE EL TEXTBOX TENGA DATOS
        if (txtFinHU.Text != "")
        {

            if (wl.worklist == txtFinHU.Text)
            {
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                valueSuceso.Value = "HUpiezaFin";
                huellaHUStdPack();
                muestraErrorHUFin();

            }
        }
        else
        {
            lblErrorFinHU.Text = "Falta escribir HU";
            txtFinHU.Text = "";
            txtFinHU.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#finalHU').modal('show');", true);
        }
    }

    protected void btnFinHU_Click(object sender, EventArgs e)
    {
        //TOMAMOS LOS DATOS DE LA WORKLIST
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();


        //CHECAMOS QUE EL TEXTBOX TENGA DATOS
        if (txtFinHU.Text != "")
        {

            if (wl.worklist == txtFinHU.Text)
            {
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                valueSuceso.Value = "HUpiezaFin";
                huellaHUStdPack();
                muestraErrorHUFin();
            }
        }
        else
        {
            lblErrorHU.Text = "Falta escanear HU";
            txtHU.Text = "";
            txtHU.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#finHU').modal('show');", true);
        }
    }

    protected void btnAceptarHU_Click(object sender, EventArgs e)
    {


        if (attempt.Value != null)
        {
            if (attempt.Value == "1" || attempt.Value == "2")
            {

                usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                user.usuario = txtUsuarioHU.Text.Trim();
                user.contrasena = txtPassHU.Text.Trim();

                string usersuceso;
                usersuceso = Request.Cookies["app"]["id"];

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarAutoriza();

                if (valueSuceso.Value == "HUpieza")
                {

                    wl.id = long.Parse(Request.QueryString["id"]);
                    wl.obtenerWl();

                    string esperaba;
                    esperaba = wl.worklist;

                    Utilerias.insertarSucesoHU("Error etiqueta pieza HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                    "Se escaneo: " + txtHU.Text + ". Se esperaba: " + esperaba + ". Intento: " + attempt.Value, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);

                    wl.id = long.Parse(Request.QueryString["id"]);
                    wl.obtenerWl();

                    //desactivamos el login de huella
                    Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                    //cerramos el modal 
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myHuellaHU').modal('hide');", true);
                }


                lblAttemptsQty.Text = "Lleva " + attempt.Value + " de 3 permitidos";
                txtHU.Text = "";
                txtHU.Focus();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#HU').modal('show');", true);
            }
            else if (attempt.Value == "3")
            {
                huellaHU();
            }
            //if (int.Parse(lblTotal.Text) == wl.cantidad)
            // {
            //   standarPackHU();
            //}
            //else
            //{
            //    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            //}
        }
    }
    protected void btnAceptarHUStdPack_Click(object sender, EventArgs e)
    {
        if (attemptStdPack.Value != null)
        {
            if (attemptStdPack.Value == "1" || attemptStdPack.Value == "2")
            {
                usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                user.usuario = txtUsuarioHU.Text.Trim();
                user.contrasena = txtPassHU.Text.Trim();

                string usersuceso;
                usersuceso = Request.Cookies["app"]["id"];

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarAutoriza();

                Utilerias.insertarSucesoHU("Error etiqueta std pack HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                "Se escaneo: " + txtStandarPack.Text + ". Se esperaba: " + wl.stdPack + ". Intento: " + attemptStdPack.Value, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);


                lblAttemptStdPack.Text = "Lleva " + attemptStdPack.Value + " de 3 permitidos";
                txtStandarPack.Text = "";
                txtStandarPack.Focus();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#standarPack').modal('show');", true);
            }
            if (attemptStdPack.Value == "3")
            {
                huellaHUStdPack();
            }
        }

        //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
    }

    protected void btnAceptarFinHU_Click(object sender, EventArgs e)
    {
        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
    }

    protected void btnContinuarNo_Click(object sender, EventArgs e)
    {
        consultarHU();
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "$('#loginErrorHU').modal('hide');", true);
    }

    protected void btnLoginHU_Click(object sender, EventArgs e)
    {
        //hacemos el login del usuario de calidad
        user.usuario = txtUsuarioHU.Text.Trim();
        user.contrasena = txtPassHU.Text.Trim();
        string usersuceso;
        usersuceso = Request.Cookies["app"]["id"];
        if (user.loginCalidad() == true)
        {
            //si es por calidad hacemos lo siguiente
            //actualizamos el campo del usuario de calidad
            wl.autoriza = user.id;
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.modificarAutoriza();

            //agregamos un evento
            //insertamos en la tabla de sucesos
            if (valueSuceso.Value == "HUpieza")
            {
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                Utilerias.insertarSucesoHU("Error etiqueta pieza HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                "Se escaneo: " + txtHU.Text + ". Se esperaba: " + wl.worklist + ". Intento: " + attempt.Value, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#loginErrorHU').modal('hide');", true);

                if (int.Parse(lblTotal.Text) == wl.cantidad)
                {
                    standarPackHU();
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }

            }
            else if (valueSuceso.Value == "HUstdPack")
            {
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                Utilerias.insertarSucesoHU("Error etiqueta std pack HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                "Se escaneo: " + txtStandarPack.Text + ". Se esperaba: " + wl.stdPack, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);


                //cerramos el modal y abrimos el modal para pedir la información
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#loginErrorHU').modal('hide');", true);
                //finalizarHU();
                muestraErrorHUStdPack();
            }

        }
        else
        {
            lblErrorUserHU.Text = "Usuario no Encontrado !";
        }
    }

    protected void btnLoginHUStdPack_Click(object sender, EventArgs e)
    {
        //hacemos el login del usuario de calidad
        user.usuario = txtUsuarioHUStdPack.Text.Trim();
        user.contrasena = txtPassHUStdPack.Text.Trim();
        string usersuceso;
        usersuceso = Request.Cookies["app"]["id"];
        if (user.loginCalidad() == true)
        {
            //si es por calidad hacemos lo siguiente
            //actualizamos el campo del usuario de calidad
            wl.autoriza = user.id;
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.modificarAutoriza();

            //agregamos un evento
            //insertamos en la tabla de sucesos
            if (valueSuceso.Value == "HUpiezaFin")
            {
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                Utilerias.insertarSucesoHU("Error etiqueta pieza HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                "Se escaneo: " + txtFinHU.Text + ". Se esperaba: " + wl.worklist, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#loginErrorHUStdPack').modal('hide');", true);

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                muestraErrorHUFin();

            }
            else if (valueSuceso.Value == "HUstdPack")
            {
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                Utilerias.insertarSucesoHU("Error etiqueta std pack HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                "Se escaneo: " + txtStandarPack.Text + ". Se esperaba: " + wl.stdPack + ". Intento: " + attemptStdPack.Value, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);


                //cerramos el modal y abrimos el modal para pedir la información
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#loginErrorHUStdPack').modal('hide');", true);
                //finalizarHU();
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }

        }
        else
        {
            lblErrorHUStdPack.Text = "Usuario no Encontrado !";
        }
    }

    protected void lkbWL_Click(object sender, EventArgs e)
    {
        //insertamos suceso
        //Utilerias.insertarSuceso("Cambio WorkList", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]), "Cambio de WorkList", Utilerias.turno(), id, lblWL.Text, int.Parse(lblSp.Text));

        //validamos si hay una orden activa
        if (Request.QueryString["id"] != null && lblTotal.Text != "0")
        {
            //validamos si la opcion de scrap está activa
            if (hdScrap.Value == "True")
            {
                //indicamos que direccion es
                hdDireccion.Value = "wl";
                estacion.SetWorkListWorking(0, int.Parse(Request.QueryString["ln"]));
                //mostramos el modal para la captura del scrap
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "scrap", "$('#myScrap').modal('show');", true);
            }
            else
            {
                estacion.SetWorkListWorking(0, int.Parse(Request.QueryString["ln"]));
                //vamos a la pagina donde se pide el worklist
                Response.Redirect("Imprimir.aspx?id=" + Request.QueryString["id"] + "&tipo=wl&ln=" + Request.QueryString["ln"]);
            }
        }
        else
        {
            estacion.SetWorkListWorking(0, int.Parse(Request.QueryString["ln"]));
            //vamos a la pagina donde se pide el worklist
            Response.Redirect("EscogerOrdenes.aspx?ln=" + Request.QueryString["ln"]);
        }
    }

    //Método para cambiar impresora 200/600
    protected void cambiarImpresora_Click(object sender, EventArgs e)
    {

        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        if (estacion.single600 == "NO")
        {
            estacion.impresoraSingle = estacion.impresora600dp;
            estacion.single600 = "SI";
            estacion.modificarImpresora();
            tipoImpresora.Text = "600dp";
            //focus al texto
            txtParte.Focus();
        }
        else
        {
            estacion.impresoraSingle = estacion.impresora200dp;
            estacion.single600 = "NO";
            estacion.modificarImpresora();
            tipoImpresora.Text = "200dp";
            //focus al texto
            txtParte.Focus();
        }
    }

    //Método para abrir modal de escanear componentes
    protected void mostrarPLC_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#" + modalMostrado.Value + "').modal('show');", true);
        if (modalMostrado.Value == "modalPLC")
        {
            Timer5.Enabled = true;
        }
        else if (modalMostrado.Value == "modallLecturaEtiqueta")
        {
            txtimpresoEscaneado.Focus();
        }
        else if (modalMostrado.Value == "modalEtiquetaScrap")
        {
            txtEtiquetaAScrap.Focus();
        }
        //string currentUrl = Request.Url.AbsoluteUri;
        //Response.Redirect(currentUrl);
    }

private void IrLoginLiberando(int idLinea)
{
    estacion.SetWorkListWorking(0, idLinea);
    Response.Redirect("Login.aspx?ln=" + idLinea);
}

protected void lkbTerminar_Click(object sender, EventArgs e)
{
    string idOrden = Request.QueryString["id"];
    string lnParam = Request.QueryString["ln"];

    int idLinea;
    if (!int.TryParse(lnParam, out idLinea))
    {
        estacion.SetWorkListWorking(0, 0);
        Response.Redirect("Login.aspx");
        return;
    }

    long worklistId;
    if (string.IsNullOrWhiteSpace(idOrden) || !long.TryParse(idOrden, out worklistId))
    {
        IrLoginLiberando(idLinea);
        return;
    }

    if (string.IsNullOrWhiteSpace(lblTotal.Text) || lblTotal.Text.Trim() == "0")
    {
        estacion.SetWorkListWorking(0, idLinea);
        Response.Redirect("EscogerOrdenes.aspx?ln=" + idLinea);
        return;
    }

    // Liberar una sola vez antes de los siguientes flujos
    estacion.SetWorkListWorking(0, idLinea);

    // Carga WL y compara piezas (si quieres priorizar esto sobre scrap, deja esto antes)
    wl.id = worklistId;
    wl.obtenerWl();

    int piezasBuenas;
    int.TryParse(lblPiezasBuenasPrincipal.Text, out piezasBuenas);
    if (piezasBuenas == wl.cantidad)
    {
        IrLoginLiberando(idLinea);
        return;
    }

    // Scrap (si prefieres que el modal tenga prioridad, mueve este bloque antes del check de "orden completa")
    bool esScrap = string.Equals(hdScrap.Value, "True", StringComparison.OrdinalIgnoreCase);
    if (esScrap)
    {
        hdDireccion.Value = "salida";
        ScriptManager.RegisterStartupScript(Page, GetType(), "scrap",
            "$('#myScrap').modal('show');", true);
        return;
    }

    bool noDeclararFG = new Linea().NoDeclararFGByLineaId(idLinea);
    Response.Redirect(noDeclararFG
        ? "Login.aspx?ln=" + idLinea
        : "Imprimir.aspx?id=" + worklistId + "&tipo=salida&ln=" + idLinea);
}




    internal void enviarCorreo(string seleccionado, string ids)
    {
        // Construir el mensaje
        Notificaciones ntf = new Notificaciones();
        ntf.Id = int.Parse(ids);
        ntf.GetById();

        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        prd.clave = wl.worklist;
        prd.claveCliente = wl.rfid;
        prd.productoCliente();

        prd.ObtenerMoldeClave();

        // Construir el cuerpo del mensaje usando concatenación
        string cuerpo = "<html><body>" +
                        "<h2>Notificación de Detención de Línea para " + ntf.NombreReceptor + "</h2>" +
                        "<p>Se pausó la línea " + Request.QueryString["ln"] + " (" + estacion.linea + ") debido al siguiente motivo:</p>" +
                        "<p><strong>Orden:</strong> " + wl.orden + "</p>" +
                        "<p><strong>Número de Parte:</strong> " + prd.clave + "</p>" +
                        "<p><strong>Molde:</strong> " + prd.molde + "</p>" +
                        "<p><strong>Motivo:</strong> " + seleccionado + "</p>" +
                        "<p><strong>Fecha y Hora:</strong> " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "</p>" +
                        "<p><strong>Operador:</strong> " + Request.Cookies["app"]["usuario"] + "</p>" +
                        "<p><strong>Departamento:</strong> " + ntf.Departamento + "</p>" +
                        "<p>Por favor, revise los detalles y tome las acciones necesarias.</p>" +
                        "</body></html>";

        // Construir el mensaje a enviar
        Sistema conf = new Sistema();
        conf.buscar();

        // Variables de la configuración
        string credencialsmtp = conf.smtp;
        string credencialcorreo = conf.correoSmtp;
        string credencialpassword = conf.passSmtp;
        SmtpClient smtp = new SmtpClient();

        // Lista de a quienes les llegará
        string medioNotificacion = ntf.MedioNotificacion;

        // Proceso de envío de correos
        try
        {
            MailMessage correo = new MailMessage();
            correo.From = new MailAddress(credencialcorreo);
            correo.To.Clear();
            correo.To.Add(medioNotificacion);
            correo.Subject = "Pausa en la línea " + Request.QueryString["ln"];
            correo.Body = cuerpo;
            correo.IsBodyHtml = true;
            correo.Priority = MailPriority.Normal;

            smtp.Host = credencialsmtp;
            smtp.Port = conf.puerto;
            smtp.Credentials = new NetworkCredential(credencialcorreo, credencialpassword);
            smtp.EnableSsl = false;
            smtp.Send(correo);

            logN.MensajeError = "SI";
        }
        catch (Exception ex)
        {
            logN.MensajeError = ex.Message;
        }
    }

    protected void btnCalidad_Click(object sender, EventArgs e)
    {
        hdOprimioCalidad.Value = "SI";
        //leemos el contenido del archivo de configuracion
        estacion.id = int.Parse(Request.QueryString["ln"]);

        //realizamos la busqueda de la linea
        estacion.buscar();

        //validamos si la linea tiene activado la huella o no
        if (estacion.huella == "SI")
        {
            //activamos el timer de calidad
            Timer2.Enabled = true;

            //realizamos el insert en la tabla de logHuella
            Utilerias.accesoCalidad(estacion.id, "Calidad");

            //mostramos el modal de huella
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadHuella();", true);
        }
        else if (estacion.qr == "SI")
        {
            //mostramos el modal de qr
            TextQR.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadQR();", true);
        }
        else
        {
            //mostramos el modal de login
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "$('#myLogin').modal('show');", true);
        }
    }

    protected void btnCalidad1_Click(object sender, EventArgs e)
    {

        //leemos el contenido del archivo de configuracion
        estacion.id = int.Parse(Request.QueryString["ln"]);

        //realizamos la busqueda de la linea
        estacion.buscar();

        //validamos si la linea tiene activado la huella o no
        if (estacion.huella == "SI")
        {
            //activamos el timer de calidad
            Timer2.Enabled = true;

            //realizamos el insert en la tabla de logHuella
            Utilerias.accesoCalidad(estacion.id, "Calidad");

            //mostramos el modal de huella
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadHuella1();", true);
        }
        else if (estacion.qr == "SI")
        {
            //mostramos el modal de qr
            TextQR1.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadQR1();", true);
        }
        else
        {
            //mostramos el modal de login
            txtUsuario1.Focus();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "$('#myLogin1').modal('show');", true);
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        //hacemos el login del usuario de calidad
        user.usuario = txtUsuario.Text.Trim();
        user.contrasena = txtPass.Text.Trim();
        //Agregar que tambien acepte el perfil de reimpresion
        if (user.loginCalidad() == true || user.isReprintUser() == true)
        {
            //validamos si es por huella o calidad
            int temp = 0;
            if (int.TryParse(hdLectura.Value, out temp))
            {
                //si es por etiqueta
                //actualizamos el campo del usuario que aprueba
                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarLectura();

                //insertamos suceso de login
                Utilerias.insertarSuceso("Acceso Calidad Normal", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                    "Aprobacion de Continuar la WorkList con etiqueta erronea", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //actualizamos el log de error de etiqueta
                registro.id = long.Parse(hdLectura.Value);
                registro.autorizaLectura = wl.autoriza;
                registro.modifcarLectura();

                //validamos si ya fue autorizada la wl
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                //reimprimimos la etiqueta
                imprimirIndividual(1, false, false);

                //quitamos el modal del login
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myLogin').modal('hide');", true);
                //limpiamos los campos del modal
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css00", "limpiarLectura();", true);
                //recargamos la pagina
                //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //si es por calidad hacemos lo siguiente
                //actualizamos el campo del usuario de calidad
                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarAutoriza();

                //agregamos un evento
                //insertamos en la tabla de sucesos
                Utilerias.insertarSuceso("Acceso Calidad Normal", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                    "Modificación de StdPack y Lote de la WorkList", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //cerramos el modal y abrimos el modal para pedir la información
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLogin').modal('hide');", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "lote", "$('#myLote').modal('show');", true);
            }
        }
        else
        {
            //enviamos mensaje de error
            lblErrorLogin.Text = "Usuario no Encontrado !";
        }
    }

    protected void btnLogin1_Click(object sender, EventArgs e)
    {
        //hacemos el login del usuario de calidad
        lblErrorLogin1.Text = "";
        user.usuario = txtUsuario1.Text.Trim();
        user.contrasena = txtPass1.Text.Trim();
        if (user.loginCalidad() == true || user.isReprintUser() == true)
        {
            //validamos si es por huella o calidad
            int temp = 0;
            if (int.TryParse(hdLectura.Value, out temp))
            {
                //si es por etiqueta
                //actualizamos el campo del usuario que aprueba
                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarLectura();

                //insertamos suceso de login
                Utilerias.insertarSuceso("Acceso Calidad Normal", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                    "Aprobacion de Continuar la WorkList con etiqueta erronea", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //actualizamos el log de error de etiqueta
                registro.id = long.Parse(hdLectura.Value);
                registro.autorizaLectura = wl.autoriza;
                registro.modifcarLectura();

                //validamos si ya fue autorizada la wl
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                //reimprimimos la etiqueta
                imprimirIndividual(1, false, false);

                //quitamos el modal del login
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myLogin1').modal('hide');", true);

                //limpiamos los campos del modal
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css00", "limpiarLectura();", true);
                //recargamos la pagina
                //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //si es por calidad hacemos lo siguiente
                //actualizamos el campo del usuario de calidad
                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarAutoriza();

                //agregamos un evento
                //insertamos en la tabla de sucesos
                Utilerias.insertarSuceso("Acceso Calidad Normal", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                    "Modificación de StdPack y Lote de la WorkList", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //cerramos el modal y abrimos el modal para pedir la información
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLogin1').modal('hide');", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "lote", "$('#myReImp').modal('show');", true);
            }
        }
        else
        {
            //enviamos mensaje de error
            lblErrorLogin1.Text = "Usuario no Encontrado !";
        }
    }


    protected void btnLote_Click(object sender, EventArgs e)
    {
        //obtenemos los datos de la wl con el usuario autoriza ya modificado
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        //wl.lote = txtLote.Text.Trim();
        wl.lote = "";
        wl.stdPack = int.Parse(txtPack.Text);
        wl.stdBolsa = int.Parse(txtBolsa.Text);
        //hdfLote.Value = txtLote.Text.Trim();
        hdfLote.Value = "";
        //actualizamos el stdPack de la worklist
        wl.modificarLoteStdpack();
        // actualizamos el stdpack de la orden
        Ordenes ordenestdpack = new Ordenes();
        ordenestdpack.orden = wl.orden;
        ordenestdpack.stdpack = wl.stdPack;
        ordenestdpack.ModificarStdPack();

        //actualizamos en los detalles que falten de lote y autorizar
        wlDet.lote = wl.lote;
        wlDet.autoriza = wl.autoriza;
        wlDet.stdPack = wl.stdPack;
        wlDet.stdBolsa = wl.stdBolsa;
        wlDet.actualizarLoteAutoriza();

        //desactivamos el login de la huella
        //Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

        //agregamos un evento
        //insertamos en la tabla de sucesos
        Utilerias.insertarSuceso("Calidad", wl.autoriza, int.Parse(Request.QueryString["ln"]), "Cambio de StdPack y Bolsa", Utilerias.turno(), long.Parse(Request.QueryString["id"]), lblWL.Text, wl.stdPack);

        //validamos si hay que leer la etiqueta que se imprimió
        //if (hdLectura.Value == "SI")
        //{
        //    //mostramos el modal
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLectura').modal('show');", true);
        //    //enfocamos el campo de texto
        //    lecturaTxt.Focus();
        //}
        //else
        //{
        if (Request.QueryString["ret"] != null) //si es la primera lectura
        {
            //wl.id = long.Parse(Request.QueryString["id"]);
            //wl.obtenerWl();

            //prd.clave = wl.worklist;
            //prd.productoValidacionHU();
            //Validar si es por lectura de etiqueta o por boton de calidad, poner aqui
            if (hdOprimioCalidad.Value == "NO")
            {
                if (hdLectura.Value == "SI")
                {
                    //mostramos el modal
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLectura').modal('show');", true);
                    //enfocamos el campo de texto
                    lecturaTxt.Focus();
                }
                else
                {
                    //recargamos la pagina
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
            else
            {
                //recargamos la pagina
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
        }
        else
        {
            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
        }

        //}
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        RedireccionarModales();
    }

    internal void RedireccionarModales()
    {
        //validamos si el request está vacio
        if (Request.QueryString["id"] != null)
        {
            //desactivamos el timer de impresion
            Timer1.Enabled = false;

            //validamos si ya fue autorizada la wl
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            if ((Request.QueryString["ret"] != null) && hdPaquete.Value != "SI")
            {
                //tiempo para el pegado de etiquetas
                estacion.id = int.Parse(Request.QueryString["ln"]);
                estacion.buscar();

                //si es la primera mandamos a llamar el login de calidad

                //preguntamos si el modal es de login normal o login huella
                if (estacion.autorizacionPP)
                {
                    if (estacion.huella == "SI")
                    {
                        //realizamos el insert en la tabla de logHuella
                        Utilerias.accesoCalidad(int.Parse(Request.QueryString["ln"]), "Calidad");

                        //activamos el timer para buscar los datos
                        Timer2.Enabled = true;

                        //mostramos el modal de huella
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "CalidadHuella();", true);
                    }
                    else if (estacion.qr == "SI")
                    {
                        //mostramos el modal de qr
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginQR", "$('#myQR2').modal('show');", true);

                        //focus en el campo de usuarios
                        TextBox1.Focus();

                    }
                    else
                    {
                        //mostramos el modal de login
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLogin').modal('show');", true);

                        //focus en el campo de usuarios
                        txtUsuario.Focus();
                    }
                }
                else
                {
                    /*COLOCAR QUE SI ES LA PRIMERA VERIFICAR SI SE TIENE LA LECTURA DE ETIQUETA Y MANDAR A LLAMARLA LM-18-07-2023*/

                    if (hdLectura.Value == "SI")
                    {
                        //mostramos el modal
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLectura').modal('show');", true);
                        //enfocamos el campo de texto
                        lecturaTxt.Focus();
                    }
                    else
                    {
                        // Si incrementar de imprimir
                        if (estacion.incrementarDespues)
                        {
                            btnMostrarPLC.Visible = true;
                            modalMostrado.Value = "modallLecturaEtiqueta";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalImprimir').modal('hide');", true);
                            //mostramos el modal
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "incrementarDespues", "$('#modallLecturaEtiqueta').modal('show');", true);
                            //enfocamos el campo de texto
                            txtimpresoEscaneado.Text = "";
                            txtimpresoEscaneado.Focus();
                        }
                        else
                        {
                            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                        }
                    }
                }
            }
            else
            {
                //validamos si hay que leer la etiqueta que se imprimió
                if (hdLectura.Value == "SI")
                {
                    //mostramos el modal
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLectura').modal('show');", true);
                    //enfocamos el campo de texto
                    lecturaTxt.Focus();
                }
                else
                {
                    //if (int.Parse(lblTotal.Text) == wl.cantidad)
                    //if (int.Parse(lblPieza.Text) == wl.stdPack)
                    if ((int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).Equals(0)) //se compraran cantidades para ver si ya se logor el std pack - BENJI 14-07-2023
                    {
                        //if(lblBolsa.Text != "0") {
                        //    lblPieza.Text = "0";
                        //}
                        wl.id = long.Parse(Request.QueryString["id"]);
                        wl.obtenerWl();

                        prd.clave = wl.worklist;
                        prd.productoValidacionHU();

                        if (prd.validacionHU == "SI")
                        {
                            consultarHU();
                            //standarPackHU();
                        }
                        else
                        {
                            if (estacion.incrementarDespues)
                            {
                                btnMostrarPLC.Visible = true;
                                modalMostrado.Value = "modallLecturaEtiqueta";
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalImprimir').modal('hide');", true);
                                //mostramos el modal
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "incrementarDespues", "$('#modallLecturaEtiqueta').modal('show');", true);
                                //enfocamos el campo de texto
                                txtimpresoEscaneado.Text = "";
                                txtimpresoEscaneado.Focus();
                            }
                            else
                            {
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&variable=ENTRAMOS1");
                            }
                        }
                    }
                    else
                    {
                        cont++;
                        hdStdPack.Value = cont.ToString();
                        if (estacion.incrementarDespues)
                        {
                            btnMostrarPLC.Visible = true;
                            modalMostrado.Value = "modallLecturaEtiqueta";
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalImprimir').modal('hide');", true);
                            //mostramos el modal
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "incrementarDespues", "$('#modallLecturaEtiqueta').modal('show');", true);
                            //enfocamos el campo de texto
                            txtimpresoEscaneado.Text = "";
                            txtimpresoEscaneado.Focus();
                        }
                        else
                        {
                            //recargamos la pagina
                            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&variable=ENTRAMOS2");
                        }
                    }
                }
            }
        }
    }

    protected void Timer2_Tick(object sender, EventArgs e)
    {
        //buscamos si el login se realizó
        usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

        //buscamos si el login de reimpresion se realizó
        int userReprint = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Reimpresion");

        //validamos que el usuario no sea vacio
        if (usuario > 0 || userReprint > 0)
        {
            //desactivamos el timer de la huella
            Timer2.Enabled = false;

            //validamos si la llamada es por lo de lectura de etiqueta o por aprobacion de calidad
            int temp = 0;
            if (int.TryParse(hdLectura.Value, out temp))
            {
                //si es por etiqueta

                //obtenemos el id del usuario que aprobó
                wl.lectura = usuario;
                wl.modificarLectura();

                //insertamos el login
                Utilerias.insertarSuceso("Acceso Calidad Huella", usuario, int.Parse(Request.QueryString["ln"]),
                    "Aprobacion de Continuar la WorkList con etiqueta erronea", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //actualizamos el log de error de etiqueta
                registro.id = long.Parse(hdLectura.Value);
                registro.autorizaLectura = wl.lectura;
                registro.modifcarLectura();

                //asignamos los datos necesarios
                //validamos si ya fue autorizada la wl
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                //reimprimimos la etiqueta
                imprimirIndividual(1, false, false);

                //desactivamos el login de huella
                Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                //quitamos el modal del la huella
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myHuella').modal('hide');", true);
                //limpiamos los campos del modal
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css00", "limpiarLectura();", true);

                //recargamos la pagina
                //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //si es por aprobacion de calidad hacemos lo siguiente
                //obtenemos los datos de la wl con el usuario autoriza ya modificado
                wl.id = long.Parse(Request.QueryString["id"]);

                //tomamos los datos
                wl.autoriza = usuario;
                wl.modificarAutoriza();

                //insertamos el suceso
                Utilerias.insertarSuceso("Acceso Calidad Huella", usuario, int.Parse(Request.QueryString["ln"]), "Modificacion de StdPack y Lote de la WorkList",
                    Utilerias.turno(), long.Parse(Request.QueryString["id"]), lblWL.Text, int.Parse(lblSp.Text));

                //desactivamos el login de huella
                Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                //cerramos el modal y abrimos el modal para pedir la información
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myHuella').modal('hide');", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "lote", "$('#myLote').modal('show');", true);
            }

        }
    }

    protected void Timer2_Tick1(object sender, EventArgs e)
    {
        //buscamos si el login se realizó
        usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

        //buscamos si el login de reimpresion se realizó
        int userReprint = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Reimpresion");

        //validamos que el usuario no sea vacio
        if (usuario > 0 || userReprint > 0)
        {
            //desactivamos el timer de la huella
            Timer4.Enabled = false;

            //validamos si la llamada es por lo de lectura de etiqueta o por aprobacion de calidad
            int temp = 0;
            if (int.TryParse(hdLectura.Value, out temp))
            {
                //si es por etiqueta

                //obtenemos el id del usuario que aprobó
                wl.lectura = usuario;
                wl.modificarLectura();

                //insertamos el login
                Utilerias.insertarSuceso("Acceso Calidad Huella", usuario, int.Parse(Request.QueryString["ln"]),
                    "Aprobacion de Continuar la WorkList con etiqueta erronea", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //actualizamos el log de error de etiqueta
                registro.id = long.Parse(hdLectura.Value);
                registro.autorizaLectura = wl.lectura;
                registro.modifcarLectura();

                //asignamos los datos necesarios
                //validamos si ya fue autorizada la wl
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                //reimprimimos la etiqueta
                imprimirIndividual(1, false, false);

                //desactivamos el login de huella
                Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                //quitamos el modal del la huella
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myHuella1').modal('hide');", true);
                //limpiamos los campos del modal
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css00", "limpiarLectura();", true);

                //recargamos la pagina
                //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //si es por aprobacion de calidad hacemos lo siguiente
                //obtenemos los datos de la wl con el usuario autoriza ya modificado
                wl.id = long.Parse(Request.QueryString["id"]);

                //tomamos los datos
                wl.autoriza = usuario;
                wl.modificarAutoriza();

                //insertamos el suceso
                Utilerias.insertarSuceso("Acceso Calidad Huella", usuario, int.Parse(Request.QueryString["ln"]), "Modificacion de StdPack y Lote de la WorkList",
                    Utilerias.turno(), long.Parse(Request.QueryString["id"]), lblWL.Text, int.Parse(lblSp.Text));

                //desactivamos el login de huella
                Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                //cerramos el modal y abrimos el modal para pedir la información
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myHuella').modal('hide');", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "lote", "$('#myReImp').modal('show');", true);
            }

        }
    }

    private void showModalKit()
    {
        lKit.workList = wl.id;

        // 1) Validar lblTotal.Text antes de convertir
        string txt = lblTotal.Text != null ? lblTotal.Text.Trim() : "";
        int bolsas;
        if (!int.TryParse(txt, out bolsas))
        {
            // Mostrar alert() con valor inválido
            string script = "alert('Cantidad inválida: " 
                + txt.Replace("'", "\\'") + "');";
            ScriptManager.RegisterStartupScript(
                Page,
                this.GetType(),
                "invalidCount",
                script,
                true
            );
            return;
        }

        // 2) Suma tu lógica de bolsas
        bolsas = bolsas + 1;

        // 3) El resto de tu cálculo
        int qtyOnKit     = kit.etiquetasKit();
        int qtyWImpresos = lKit.totalCantImpresionesKitWorkList();
        int qtyWLeidos   = lKit.totalLeidasKitWorkList();
        int qtyTotalOnKit = qtyOnKit * wl.cantidad;

        // 4) Mostrar modal si corresponde
        if (qtyTotalOnKit >= qtyWLeidos && qtyTotalOnKit != qtyWImpresos)
        {
            ScriptManager.RegisterStartupScript(
                Page,
                this.GetType(),
                "paquete",
                "$('#myTiger').modal('show');",
                true
            );
        }

        //if (bolsas.Equals(1) && qtyWImpresos.Equals(0))
        //{ 
        //    //abrimos el modal para los paquetes // comentado para imprimir etiq caja y bolsa tempora
        //    ScriptManager.RegisterStartupScript(Page, GetType(), "paquete", "$('#myTiger').modal('show');", true);
        //}
        //else
        //{
        //    if (!qtyTotalOnKit.Equals(qtyWLeidos))
        //    {
        //        if (qtyWImpresos <= qtyWLeidos)
        //            //abrimos el modal para los paquetes // comentado para imprimir etiq caja y bolsa tempora
        //            ScriptManager.RegisterStartupScript(Page, GetType(), "paquete", "$('#myTiger').modal('show');", true);
        //        else
        //        {
        //            //Esto es cuando no hay ninguna impresión
        //            if (qtyWImpresos < (qtyOnKit * bolsas))
        //                //abrimos el modal para los paquetes // comentado para imprimir etiq caja y bolsa tempora
        //                ScriptManager.RegisterStartupScript(Page, GetType(), "paquete", "$('#myTiger').modal('show');", true);
        //        }
        //    }
        //}
    }

    protected void Timer3_Tick(object sender, EventArgs e)
    {
        //buscamos si el login se realizó
        usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

        user.usuario = txtUsuarioHU.Text.Trim();
        user.contrasena = txtPassHU.Text.Trim();

        string usersuceso;
        usersuceso = Request.Cookies["app"]["id"];
        //validamos que el usuario no sea vacio
        if (usuario > 0)
        {

            //desactivamos el timer de la huella
            Timer3.Enabled = false;

            //si es por aprobacion de calidad hacemos lo siguiente
            //obtenemos los datos de la wl con el usuario autoriza ya modificado
            wl.id = long.Parse(Request.QueryString["id"]);

            //tomamos los datos
            wl.autoriza = usuario;
            wl.modificarAutoriza();

            if (valueSuceso.Value == "HUpieza")
            {

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                string esperaba;
                esperaba = wl.worklist;

                Utilerias.insertarSucesoHU("Error etiqueta pieza HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                "Se escaneo: " + txtHU.Text + ". Se esperaba: " + esperaba + ". Intento: " + attempt.Value, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                //desactivamos el login de huella
                Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                //cerramos el modal 
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myHuellaHU').modal('hide');", true);

                if (int.Parse(lblTotal.Text) == wl.cantidad)
                {
                    standarPackHU();
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }
            }

            else if (valueSuceso.Value == "HUpiezaFin")
            {

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                string esperaba;
                esperaba = wl.worklist;

                Utilerias.insertarSucesoHU("Error etiqueta pieza HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                "Se escaneo: " + txtFinHU.Text + ". Se esperaba: " + esperaba, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                //desactivamos el login de huella
                Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                //cerramos el modal 
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myHuellaHU').modal('hide');", true);
            }

            else if (valueSuceso.Value == "HUstdPack")
            {
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();


                Utilerias.insertarSucesoHU("Error etiqueta std pack HU", int.Parse(usersuceso), int.Parse(Request.QueryString["ln"]),
                "Se escaneo: " + txtStandarPack.Text + ". Se esperaba: " + wl.stdPack + ". Intento: " + attemptStdPack.Value, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text), wl.autoriza);

                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();


                //desactivamos el login de huella
                Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

                //cerramos el modal 
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myHuellaHU').modal('hide');", true);
                //muestraErrorHU();
                //finalizarHU();


                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }

        }

    }

    private List<string> ObtenerNumerosValidos(string tipoEtiqueta)
    {
        // Obtener la ruta de la carpeta
        string folderPath = config.pathCarpetaImpresiones;
        string[] files = Directory.GetFiles(folderPath);

        List<string> numerosValidos = new List<string>();

        foreach (string file in files)
        {
            string fileName = Path.GetFileName(file);
            string[] parts = fileName.Split('-');

            if (parts.Length >= 3)
            {
                string middleNumber = parts[1];
                string endNumber = parts[2].TrimEnd(".DD".ToCharArray());

                if (middleNumber == wl.orden)
                {
                    // Comprobar el prefijo
                    if ((tipoEtiqueta == "individual" && fileName.StartsWith("i")) ||
                        (tipoEtiqueta == "stdPack" && fileName.StartsWith("s")))
                    {
                        if (endNumber.Length >= 7)
                        {
                            // Extraer el número de interés
                            string numero = endNumber.Length == 7 ? endNumber.Substring(6) : endNumber.Substring(endNumber.Length - 2);
                            numerosValidos.Add(numero);
                        }
                    }
                }
            }
        }
        return numerosValidos;
    }

    internal void RepetirModalReimpresion(string msgError)
    {
        txtEtiquetaReimprimir.Text = "";
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#myReImp').modal('show');", true);
        lblErrorMotivo.Text = msgError;
    }

protected void btnImp_Click(object sender, EventArgs e)
{
    ArchivosZPL cArchivosZPL = new ArchivosZPL();
    TextQR.Text = string.Empty;
    
    // 1. Validaciones básicas (Esto ya te funciona bien con la "r")
    tipoEtiquetaStatic = ddlEtiqueta.SelectedValue;
    string etiquetaReimprimirInput = txtEtiquetaReimprimir.Text;

    if (string.IsNullOrEmpty(tipoEtiquetaStatic)) { RepetirModalReimpresion("Ingrese un tipo."); return; }

    int etiquetaNumero;
    if (!int.TryParse(etiquetaReimprimirInput, out etiquetaNumero) || etiquetaNumero <= 0)
    {
        RepetirModalReimpresion("Ingrese cantidad válida.");
        return;
    }

    wl.id = long.Parse(Request.QueryString["id"]);
    wl.obtenerWl();

    if (tipoEtiquetaStatic == "individual")
    {
        WorkListDet wldValidacion = new WorkListDet();
        
        // Consultamos el estatus. Si devuelve vacío, la etiqueta NO EXISTE.
        string estatusReal = wldValidacion.ObtenerEstatusPorConsecutivo(wl.id, etiquetaNumero);
        
        if (string.IsNullOrEmpty(estatusReal))
        {
            RepetirModalReimpresion("La etiqueta #" + etiquetaNumero + " no existe.");
            return;
        }

        // Lógica de Scrap (Tu código existente)
        if (estatusReal == "INVALIDA" || estatusReal == "SCRAP" || estatusReal == "WAITSCRAP")
        {
            tipoEtiquetaStatic = "SCRAP";
        }
    }
    // ==============================================================

    // 3. Verificar si existe el archivo ZPL (Tu código existente)
    bool etiquetaExiste = cArchivosZPL.ExisteRegistroZPL(wl.orden, tipoEtiquetaStatic, etiquetaNumero.ToString());

    if (etiquetaExiste)
    {
        Timer7.Enabled = true;
        ScriptManager.RegisterStartupScript(this, this.GetType(), "loadingModal", "$('#modalReimprimir').modal('show');", true);
    }
    else
    {
        string mensaje = "No se encontró el archivo de la etiqueta.";
        if (tipoEtiquetaStatic == "SCRAP")
        {
            mensaje = "La pieza " + etiquetaNumero + " es SCRAP, pero no se generó su etiqueta de rechazo.";
        }
        RepetirModalReimpresion(mensaje);
    }
}
    // Función para comparar dos archivos por el número al final del nombre del archivo
    private int CompararPorNumeroDelNombre(string[] archivo1, string[] archivo2)
    {
        int numero1 = ExtraerNumeroDelNombre(archivo1[0]);
        int numero2 = ExtraerNumeroDelNombre(archivo2[0]);

        return numero1.CompareTo(numero2);
    }

    // Función para extraer el número del final del nombre del archivo
    private int ExtraerNumeroDelNombre(string fileName)
    {
        // Busca la última secuencia de dígitos en el nombre del archivo
        var match = Regex.Match(fileName, @"(\d+)(?!.*\d)");

        // Devuelve el número si se encuentra, de lo contrario, devuelve 0
        return match.Success ? int.Parse(match.Value) : 0;
    }

    private string QuitarSignos(string input)
    {
        char[] arr = input.ToCharArray();
        string result = string.Empty;
        foreach (char c in arr)
        {
            if (!char.IsPunctuation(c))
            {
                result += c;
            }
        }
        return result;
    }


    protected void txtSeccion_TextChanged(object sender, EventArgs e)
    {
        //buscamos los datos del worklist
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        //buscamos el standarpack del producto
        prd.clave = wl.worklist;
        prd.existeProducto();

        //obtenemos los datos de la seccion
        sec.seccion = txtSeccion.Text.Trim();
        sec.idProducto = prd.id;

        //validamos si la seccion leida es correcta
        if (!sec.existeSeccion())
        {
            //si no existe mandamos error
            //mostramos error 
            lblErrorSec.CssClass = "label label-danger fa-2x";
            lblErrorSec.Text = "La Seccion le&iacuteda no es correcta";

            //limpiamos el campo
            txtSeccion.Text = string.Empty;

            //ponemos el focus en el txt
            ScriptManager.RegisterStartupScript(Page, GetType(), "seccion", "$('#mySeccion').modal('show');", true);
            txtSeccion.Focus();
        }
        else
        {
            //insertamos en el log
            lSec.worklist = long.Parse(Request.QueryString["id"]);
            lSec.nparte = lblGage.Text;
            lSec.seccion = txtSeccion.Text.Trim();
            lSec.usuario = int.Parse(Request.Cookies["app"]["id"]);
            lSec.nombreUsuario = Request.Cookies["app"]["usuario"];
            lSec.linea = int.Parse(Request.QueryString["ln"]);
            lSec.stdPack = double.Parse(lblSp.Text);
            lSec.stdBolsa = double.Parse(lblBolsa.Text);
            lSec.insertar();

            //obtenemos el id de la seccion
            hdfidSeccion.Value = lSec.id.ToString();

            //ponemos el focus en el txt del numero de parte
            txtParte.Focus();

            //quitamos el modal
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#mySeccion').modal('hide');", true);

        }
    }

    protected void btnSinScrap_Click(object sender, EventArgs e)
    {
        //decimos que no hay scrap en la orden
        insertarScrap(0);
    }

    protected void btnScrap_Click(object sender, EventArgs e)
    {
        if (IsValid)
        {
            //decimos cuantos scraps hay
            insertarScrap(long.Parse(txtScrap.Text));
        }
        else
        {
            //mostramos modal de scrap
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "algodon", "$('#myScrap').modal('show');", true);

        }
    }

    protected void btnCerrarScrap_Click(object sender, EventArgs e)
    {
        //recargamos la pagina
        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
    }

    protected void cvScrap_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //comparamos que la cantidad no sea mayor al de la orden
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();
        registro.idWl = wl.id;
        long scrap = registro.sumaScrap(int.Parse(Request.QueryString["ln"]));

        //obtenemos la suma de lo ya scrapeado
        if ((int.Parse(txtScrap.Text) + int.Parse(lblTotal.Text) + scrap) > wl.cantidad)
        {
            args.IsValid = false;
        }
        else
        {
            args.IsValid = true;
        }
    }

    protected void lecturaTxt_TextChanged(object sender, EventArgs e)
    {
        //validamos si el txt no está vacio
        if (lecturaTxt.Text != "")
        {
            prd.rfid = lecturaTxt.Text.Trim();
            //verificamos si el texto introducido es del rfid
            if (prd.rfidProducto())
            {

                /*Si ya se llego al STDPACK PReguntamos si se tiene activada la validación de HU para mostrar valdiacion - LM 17-07-2023*/
                if (((int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).Equals(0)) && (int.Parse(lblTotal.Text) != 0))
                {
                    //buscamos los datos del worklist
                    wl.id = long.Parse(Request.QueryString["id"]);
                    wl.obtenerWl();

                    //buscamos el standarpack del producto
                    prd.clave = wl.worklist;
                    prd.productoValidacionHU();
                    if (prd.validacionHU == "SI") //Si tiene hu activado, mandamos llamar a la modal de HU
                    {
                        consultarHU();
                    }
                    else
                    {
                        //actualizamos la página
                        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                    }

                }
                else
                {
                    //actualizamos la página
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }

            }
            else
            {
                //si no preguntamos si el texto es igual al gage WHERE (ClaveCliente LIKE '%M50-6039-3232800%')
                //buscamos a que cliente pertenece el numero de parte
                prd.claveCliente = lecturaTxt.Text.Trim();
                if (prd.nombreCliente().ToLower() == "paccar")
                {
                    //if (lecturaTxt.Text.Replace("/A", "").Replace("/B", "").Replace("/C", "") == lblGage.Text.Replace("/A", "").Replace("/B", "").Replace("/C", "").ToUpper())
                    if (lecturaTxt.Text.Replace("/A", "").Replace("/B", "").Replace("/C", "").Replace("_A", "").Replace("_B", "").Replace("_C", "") == lblGage.Text.Replace("/A", "").Replace("/B", "").Replace("/C", "").Replace("_A", "").Replace("_B", "").Replace("_C", "").ToUpper())
                    {
                        //actualizamos la página
                        //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                        /*Si ya se llego al STDPACK PReguntamos si se tiene activada la validación de HU para mostrar valdiacion - M 17-07-2023*/
                        if ((int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).Equals(0))
                        {
                            //buscamos los datos del worklist
                            wl.id = long.Parse(Request.QueryString["id"]);
                            wl.obtenerWl();

                            //buscamos el standarpack del producto
                            prd.clave = wl.worklist;
                            prd.productoValidacionHU();
                            if (prd.validacionHU == "SI") //Si tiene hu activado, mandamos llamar a la modal de HU
                            {
                                consultarHU();
                            }
                            else
                            {
                                //actualizamos la página
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                            }

                        }
                        else
                        {
                            //actualizamos la página
                            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                        }




                    }
                    else
                    {
                        //mostramos error 
                        ErrorLecturaLbl.Text = "El código de la etiqueta no corresponde";
                        //quitamos el mensaje de continuar 
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "x12x", "$('#lblLectura').css('display', 'none');", true);
                        //mostramos los botones
                        botonesLectura.Visible = true;
                        //insertamos el suceso de error
                        Utilerias.insertarSuceso("Error Etiqueta", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                            "La etiqueta impresa no corresponde al Número de Parte", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                            lblWL.Text, int.Parse(lblSp.Text));
                        //asignamos el valor de error del hidden
                        hdLectura.Value = Utilerias.idLog.ToString();
                    }
                }
                else
                {
                    if (lecturaTxt.Text.Trim().ToUpper() == lblGage.Text.Trim().ToUpper())
                    {
                        //actualizamos la página
                        //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                        /*Si ya se llego al STDPACK PReguntamos si se tiene activada la validación de HU para mostrar valdiacion - M 17-07-2023*/
                        if ((int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).Equals(0) && (int.Parse(lblTotal.Text) != 0))
                        {
                            //buscamos los datos del worklist
                            wl.id = long.Parse(Request.QueryString["id"]);
                            wl.obtenerWl();

                            //buscamos el standarpack del producto
                            prd.clave = wl.worklist;
                            prd.productoValidacionHU();
                            if (prd.validacionHU == "SI") //Si tiene hu activado, mandamos llamar a la modal de HU
                            {
                                consultarHU();
                            }
                            else
                            {
                                //actualizamos la página
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                            }

                        }
                        else
                        {
                            //actualizamos la página
                            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                        }
                    }
                    else
                    {
                        //mostramos error 
                        ErrorLecturaLbl.Text = "El código de la etiqueta no corresponde";
                        //quitamos el mensaje de continuar 
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "x12x", "$('#lblLectura').css('display', 'none');", true);
                        //mostramos los botones
                        botonesLectura.Visible = true;
                        //insertamos el suceso de error
                        Utilerias.insertarSuceso("Error Etiqueta", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                            "La etiqueta impresa no corresponde al Número de Parte", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                            lblWL.Text, int.Parse(lblSp.Text));
                        //asignamos el valor de error del hidden
                        hdLectura.Value = Utilerias.idLog.ToString();
                    }
                }
            }
        }
    }

    protected void btnLecturaContinuar_Click(object sender, EventArgs e)
    {
        //cerramos el modal de la lectura
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login1", "$('#myLectura').modal('hide');", true);

        //realizamos el insert en la tabla de logHuella
        Utilerias.accesoCalidad(int.Parse(Request.QueryString["ln"]), "Calidad");

        //tiempo para el pegado de etiquetas
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        //validamos si la estacion es por huella
        if (estacion.huella == "SI")
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css", "$('#Button4').css('display', 'none');", true);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css", "$('#Button4-4').css('display', 'none');", true);

            //activamos el timer para buscar los datos
            Timer2.Enabled = true;

            //mostramos el modal de huella
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "CalidadHuella();", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css", "$('#" + Button3.ClientID + "').css('display', 'none');", true);

            //si no mostramos el modal para login normal
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login2", "$('#myLogin').modal('show');", true);
        }
    }

    #region Insertar en BD

    internal void agregarAWl(bool opLucid, int linea, string orden)
    {
        //insertamos en la tabla
        int consecutivo;
        string dia = "";
        DateTime anioCompleto = DateTime.Now;
        string anio = "";

        dia = DateTime.Now.DayOfYear.ToString();
        anio = anioCompleto.ToString("yy");
        //quitamos el error si es que está activo
        lblError.Text = "";

        //obtenemos los datos necesarios
        wlDet.idWl = long.Parse(Request.QueryString["id"]);
        wlDet.nParte = lblGage.Text.ToUpper();
        wlDet.lote = hdfLote.Value;
        wlDet.userMesa = int.Parse(Request.Cookies["app"]["id"]);
        wlDet.autoriza = int.Parse(hdfCalidad.Value);
        wlDet.stdPack = int.Parse(lblSp.Text);
        wlDet.stdBolsa = int.Parse(lblBolsa.Text);

        if (opLucid)
        {
            consecutivo = wlDet.obtenerConsecutivo(linea, orden);
            wlDet.consecutivo = consecutivo;
            wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio, linea);
        }
        else
        {
            consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
            wlDet.consecutivo = consecutivo + 1;
            wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio);
        }

        if (!estacion.incrementarDespues)
        {
            wlDet.tipo = "IMPRESION";
        }
        else
        {
            wlDet.tipo = "PENDIENTE";
            if (!estacion.ftq)
            {
                lblTotal.ForeColor = System.Drawing.Color.Orange;
            }
        }

        wlDet.insert();
        etiquetaActualizar = wlDet.id;

        //validamos si el nparte tiene seccion
        sec.idProducto = prd.id;
        if (sec.tieneSeccion())
        {
            //enviamos a actualizar la seccion
            actualizaSeccion(wlDet.id);
        }

        //actualizamos el usuario de la wl
        wl.idusuario = int.Parse(Request.Cookies["app"]["id"]);
        wl.usuario = Request.Cookies["app"]["usuario"];
        wl.modificarUsuarioWl();
        wl.id = wlDet.idWl;
        wl.obtenerWl();

        //mostramos los totales
        wlDet.idWl = long.Parse(Request.QueryString["id"]);
        //wlDet.stdPack = int.Parse(lblSp.Text);
        lblTotal.Text = wlDet.totalPiezaUsuario().ToString();
        if (estacion.incrementarDespues == false)
        {
            lblPieza.Text = (int.Parse(lblPieza.Text) + 1).ToString();
        }

        //mostramos el avance en la tabla
        wl.estacion = int.Parse(Request.QueryString["ln"]);

        //enviamos a imprimir
        //prd.id = 1513506055;
        prd.idworklist = int.Parse(Request.QueryString["id"]);
        prd.buscarIndividual();
        if (prd.individualX2 == true)
        {
            imprimirIndividual(1, false, opLucid);
            imprimirIndividual(1, false, opLucid);
        }
        else
        {
            imprimirIndividual(1, false, opLucid);
        }




        //tiempo para el pegado de etiquetas
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        Timer1.Interval = (int)estacion.segundos * 1000;
        lblTiempo.Text = estacion.segundos.ToString() + " segundos";

        //mostramos modal de tiempo
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "algodon", "$('#modalImprimir').modal('show');", true);

        //activamos el timer de las impresiones
        Timer1.Enabled = true;
    }

    internal void ImprimirEtiquetaExcedente(int consecutivo)
    {
        try
        {
            // 1. RUTA DE LA PLANTILLA
            string rutaPlantilla = Server.MapPath(@"zpl\Individual.txt");
            // string rutaPlantilla = Server.MapPath(@"zpl\IndividualNumeroDeParte.txt");
            string contenido = "";

            if (File.Exists(rutaPlantilla))
            {
                // 2. LEER Y REEMPLAZAR DATOS
                using (StreamReader sr = new StreamReader(rutaPlantilla))
                {
                    contenido = sr.ReadToEnd();
                }

                if (string.IsNullOrEmpty(prd.descripcion))
                {
                    prd.clave = wl.worklist;
                    prd.productoCliente();
                }

                contenido = contenido.Replace("@nParte", wl.worklist);
                contenido = contenido.Replace("@descripcionProducto", prd.descripcion);
                
                string nombreImpresora = estacion.impresoraSingle; 
                contenido = contenido.Replace("@impresoraNombre", nombreImpresora);

                // 3. CONSTRUCCIÓN DEL NOMBRE (Formato solicitado)
                int ajuste = claseConfiguracion.obtenerAjusteDeHoras(); 
                DateTime fecha = DateTime.Now.AddHours(ajuste);
                string fechaStr = fecha.ToString("ddMMyy");

                string nombreArchivo = "e" + wl.worklist + "-" + wl.orden + "-" + fechaStr + consecutivo.ToString() + ".DD";

                // 4. GUARDAR EN CARPETA DE IMPRESIONES (DISCO)
                config.buscarConfiguracionesImpresión();
                string rutaCarpetaSalida = config.pathCarpetaImpresiones;
                string rutaCompleta = Path.Combine(rutaCarpetaSalida, nombreArchivo);

                File.WriteAllText(rutaCompleta, contenido);

                // 5. REGISTRAR EN LOGS (BASE DE DATOS)
                
                // A) Log de Impresiones (El que ya tenías)
                guardarLogImpresiones(rutaCompleta, "ARCHIVO_EXCEDENTE", "NA");

                // B) [NUEVO] Registrar en tabla archivosZPL para trazabilidad completa
                registrarEtiquetaImpresa(
                    Convert.ToInt32(wl.id),         // ID del WorkList
                    "EXCEDENTE",                    // Tipo de etiqueta
                    nombreArchivo,                  // Nombre del archivo
                    contenido,                      // Contenido ZPL
                    fecha,                          // Fecha de creación
                    wl.worklist,                    // Número de parte
                    wl.orden,                       // Orden de producción
                    consecutivo.ToString(),         // Consecutivo (global)
                    "",                             // Serial (no aplica o vacío)
                    "ImprimirEtiquetaExcedente"     // Método de origen
                );
            }
            else
            {
                lblError.Text = "No se encontró la plantilla de excedente en: " + rutaPlantilla;
                lblError.CssClass = "label label-warning fa-2x";
            }
        }
        catch (Exception ex)
        {
            lblError.Text = "Error al generar excedente: " + ex.Message;
            lblError.CssClass = "label label-danger fa-2x";
        }
    }

    // Método renombrado (antes agregarAWl) para procesar un lote de etiquetas
internal void ProcesarImpresionEtiquetas(bool opLucid, int linea, string orden, int cantidadImpresiones = 1)
{
    // ... (Configuración inicial) ...
    string dia = DateTime.Now.DayOfYear.ToString();
    string anio = DateTime.Now.ToString("yy");
    lblError.Text = "";

    wl.id = long.Parse(Request.QueryString["id"]);
    wl.obtenerWl(); 

    prd.idworklist = int.Parse(Request.QueryString["id"]);
    prd.buscarIndividual();

    bool imprimirDoble = prd.individualX2;
    prd.validarImpresionPorCavidad(); 
    if (prd.impresionPorCavidad == false) cantidadImpresiones = 1;

    // --- Conteos y Metas ---

    int cantidadMeta = wl.cantidad;
    int piezasBuenasAcumuladas = wlDet.ContarPiezasBuenas(wl.id);

    int packSize = 0;
    int.TryParse(lblSp.Text, out packSize);
    int bolsaSize = 0;
    int.TryParse(lblBolsa.Text, out bolsaSize);

    // NUEVO: Obtenemos el ÚLTIMO consecutivo real usado en la BD para llevar la cuenta local
    int contadorConsecutivoLocal = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);

    // --- BUCLE BATCH ---
    for (int i = 0; i < cantidadImpresiones; i++)
    {
        // Incrementamos nuestro contador local para este golpe (sea bueno o excedente)
        contadorConsecutivoLocal++;

        // Calculamos meta global para decidir A o B
        int piezaNumeroGlobal = piezasBuenasAcumuladas + (i + 1);

        if (piezaNumeroGlobal <= cantidadMeta)
        {
            // ==============================================================
            // RAMA A: PIEZA BUENA
            // ==============================================================
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            wlDet.nParte = lblGage.Text.ToUpper();
            wlDet.lote = hdfLote.Value;
            wlDet.userMesa = int.Parse(Request.Cookies["app"]["id"]);
            wlDet.autoriza = int.Parse(hdfCalidad.Value);
            wlDet.stdPack = packSize;
            wlDet.stdBolsa = bolsaSize;

            // Usamos el contador local que ya incrementamos
            if (opLucid)
            {
                // Para Lucid mantenemos su lógica original por si difiere
                int consLucid = wlDet.obtenerConsecutivo(linea, orden);
                wlDet.consecutivo = consLucid; 
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio, linea);
                // Sincronizamos nuestro local por si acaso
                contadorConsecutivoLocal = consLucid; 
            }
            else
            {
                // Lógica estándar: Usamos el consecutivo secuencial
                wlDet.consecutivo = contadorConsecutivoLocal; 
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio);
            }

            if (!estacion.incrementarDespues) wlDet.tipo = "IMPRESION";
            else
            {
                wlDet.tipo = "PENDIENTE";
                if (!estacion.ftq) lblTotal.ForeColor = System.Drawing.Color.Orange;
            }

            wlDet.insert(); 
            etiquetaActualizar = wlDet.id; 

            sec.idProducto = prd.id;
            if (sec.tieneSeccion()) actualizaSeccion(wlDet.id);

            if (imprimirDoble)
            {
                imprimirIndividual(1, false, opLucid);
                System.Threading.Thread.Sleep(50);
                imprimirIndividual(1, false, opLucid);
            }
            else
            {
                imprimirIndividual(1, false, opLucid);
            }

            // Validación StdPack (Código existente anti-duplicados)
            int totalAlMomento = wlDet.ContarPiezasBuenas(wl.id); 
            if (packSize > 0 && (totalAlMomento % packSize) == 0 && totalAlMomento > 0)
            {
                estacion.id = int.Parse(Request.QueryString["ln"]);
                estacion.buscar();
                if (estacion.stdPack == "SI")
                {
                    prd.clave = wl.worklist;
                    prd.productoValidacionHU();
                    if (prd.validacionHU == "NO")
                    {
                        int ajuste = claseConfiguracion.obtenerAjusteDeHoras();
                        DateTime fechaAjustada = DateTime.Now.AddHours(ajuste);
                        int numCaja = totalAlMomento / packSize;
                        string serialNumber = fechaAjustada.ToString("ddMMyy") + numCaja.ToString();
                        string nombreArchivoEsperado = "s" + wl.worklist + "-" + wl.orden + "-" + serialNumber + ".DD";
                        nombreArchivoEsperado = nombreArchivoEsperado.Replace(":", "--").Replace("/", "--");

                        ArchivosZPL zplValidador = new ArchivosZPL();
                        if (!zplValidador.ExisteArchivoPorNombre(nombreArchivoEsperado))
                        {
                            lblTotal.Text = totalAlMomento.ToString();
                            lblCaja.Text = numCaja.ToString();
                            imprimirStdPack(1, "ProcesarImpresionEtiquetas_PLC");
                        }
                    }
                }
            }
        }
        else
        {
            // ==============================================================
            // RAMA B: PIEZA EXCEDENTE
            // ==============================================================
            // CORRECCIÓN: Usamos 'contadorConsecutivoLocal' en lugar de 'piezaNumeroGlobal'.
            // Ejemplo: Si la última buena fue la 14, esto valdrá 15, luego 16.
            // Como 15 y 16 NO existen en BD, la validación pasará y se imprimirán.
            
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            bool yaEsValida = wlDet.ExisteConsecutivo(wlDet.idWl, contadorConsecutivoLocal);

            if (!yaEsValida)
            {
                ImprimirEtiquetaExcedente(contadorConsecutivoLocal);
            }
        }

        System.Threading.Thread.Sleep(100); 
    }

    // --- FIN DEL CICLO (Resto del código de UI igual) ---
    wl.idusuario = int.Parse(Request.Cookies["app"]["id"]);
    wl.usuario = Request.Cookies["app"]["usuario"];
    wl.modificarUsuarioWl();
    wl.id = wlDet.idWl;
    wl.obtenerWl();

    wlDet.idWl = long.Parse(Request.QueryString["id"]);
    int totalFinal = wlDet.ContarPiezasBuenas(wlDet.idWl);
    lblTotal.Text = totalFinal.ToString();
    
    if (estacion.incrementarDespues == false)
    {
        int piezasEnCaja = (packSize > 0) ? totalFinal % packSize : 0;
        if (piezasEnCaja == 0 && totalFinal > 0) piezasEnCaja = packSize;
        lblPieza.Text = piezasEnCaja.ToString();
        lblCaja.Text = (packSize > 0) ? (totalFinal / packSize).ToString() : "0";
    }

    wl.estacion = int.Parse(Request.QueryString["ln"]);

    estacion.id = int.Parse(Request.QueryString["ln"]);
    estacion.buscar();

    int tiempoBase = (int)estacion.segundos > 0 ? (int)estacion.segundos : 2;
    int tiempoTotal = (tiempoBase * cantidadImpresiones) * 1000;
    if(tiempoTotal > 6000) tiempoTotal = 6000; 

    Timer1.Interval = tiempoTotal;
    lblTiempo.Text = (Timer1.Interval / 1000).ToString() + " segundos";
    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "algodon", "$('#modalImprimir').modal('show');", true);
    Timer1.Enabled = true;
}
    // Esta funcion se ejecuta para guardar el archivo si no es scrap
    public void GuardarERPDespues(int aux)
    {
        wlDet.idWl = int.Parse(Request.QueryString["id"]);
        lblTotal.Text = wlDet.totalPiezaUsuario().ToString();
        if (!estacion.conteoPLC && !estacion.validacionPresencia && !estacion.lecturaEscaner)
        {
            lblPieza.Text = (int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).ToString();
        }
        else
        {
            lblPieza.Text = (int.Parse(lblPieza.Text) + 1).ToString();
        }

        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();
        //buscamos con el numero de parte el cliente al que pertenece
        prd.clave = wl.worklist;
        prd.claveCliente = wl.rfid;
        prd.productoCliente();

        bool reimpresion = false;
        string individual = "";
        string cons = "";

        int consecutivo;

        // Obtiene la fecha y hora actual y le aplica el ajuste (positivo o negativo)
        ajusteHoras = claseConfiguracion.obtenerAjusteDeHoras();
        DateTime fechaSistema = DateTime.Now;
        DateTime fechaAjustada = fechaSistema.AddHours(ajusteHoras);

        // Variables derivadas de la fecha ajustada
        string dia = fechaAjustada.DayOfYear.ToString();
        string anio = fechaAjustada.ToString("yy");

        if (reimpresion)
        {
            //quitamos el error si es que está activo
            lblError.Text = "";

            //obtenemos los datos necesarios
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            wlDet.nParte = lblGage.Text.ToUpper();
            wlDet.lote = hdfLote.Value;
            wlDet.userMesa = int.Parse(Request.Cookies["app"]["id"]);
            wlDet.autoriza = int.Parse(hdfCalidad.Value);
            wlDet.stdPack = int.Parse(lblSp.Text);
            wlDet.stdBolsa = int.Parse(lblBolsa.Text);

            wl.id = wlDet.idWl;
            wl.obtenerWl();
            if (opLucidStatic)
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio, wl.estacion);
            }
            else
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo + 1;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio);
            }
            wlDet.tipo = "REIMPRESION";

            //insertamos en la tabla
            wlDet.insert();

            //Consecutivo para etiqueta Lucid
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            //cons = wlDet.consecutivo.ToString();
            cons = wlDet.serieConsecutivo;
        }
        else
        {
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            if (opLucidStatic)
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio, wl.estacion);
            }
            else
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo + 1;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio);
            }
            cons = wlDet.serieConsecutivo.ToString();
        }

        //buscamos con el numero de parte el cliente al que pertenece
        prd.clave = wl.worklist;
        prd.claveCliente = wl.rfid;
        prd.productoCliente();
        clnt.id = prd.idCliente;
        clnt.clientes();

        //buscamos los datos de la linea
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        /*****aqui va lo de excepciones***/
        Excepciones excep = new Excepciones();
        //buscamos los datos que se van a consultar
        excep.clave = wl.worklist;
        excep.claveCliente = hdCCliente.Value;
        excep.linea = int.Parse(Request.QueryString["ln"]);
        excep.obtenerExcepcion();

        //validamos que el producto tenga datos en las excepciones
        //validamos si el producto tiene una etiqueta alterna
        if (prd.zpl != "" && prd.zpl != null)
        {
            individual = prd.zpl;
        }
        else
        {
            //validamos si se escogió la impresion de 600
            if (estacion.single600 == "SI")
            {
                //validamos si el zpl no está vacío
                if (estacion.zplSingle600 != "")
                {
                    individual = estacion.zplSingle600;
                }
                else
                {
                    using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\individual.txt")))
                    {
                        //obtnemos la info del archivo
                        individual = reader.ReadToEnd();
                    }
                }
            }
            else
            {
                //obtenemos el zpl de la etiqueta individual
                using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\individual.txt")))
                {
                    //obtnemos la info del archivo
                    individual = reader.ReadToEnd();
                }
            }
        }

        //validamos si la impresora es otra
        if (excep.impresoraSingle != "" && excep.impresoraSingle != null)
        {
            impresoraInd.Value = excep.impresoraSingle;
        }
        /********************************/

        // Fecha en formato juliano (dos dígitos de año + día del año)
        int diasTotales = fechaAjustada.DayOfYear;
        string fechaJuliana = fechaAjustada.ToString("yy") + diasTotales.ToString();

        /********************************/

        //agregamos los datos a la plantilla
        individual = individual.Replace("@Parte", wl.worklist);
        individual = individual.Replace("@NParte", hdCCliente.Value.ToUpper());
        individual = individual.Replace("@CCliente", hdCCliente.Value.ToUpper());
        individual = individual.Replace("@Cliente", hdCliente.Value);
        individual = individual.Replace("@descripcionProducto", prd.descripcion);
        individual = individual.Replace("@fechaJuliana", fechaJuliana);
        //individual = individual.Replace("@Clave2", prd.claveCliente2);

        // Reemplazo en la plantilla para la fecha
        // Día con cero a la izquierda si es necesario
        if (fechaAjustada.Day < 10)
        {
            individual = individual.Replace("@DD", "0" + fechaAjustada.Day.ToString());
        }
        else
        {
            individual = individual.Replace("@DD", fechaAjustada.Day.ToString());
        }

        // Mes con cero a la izquierda si es necesario
        if (fechaAjustada.Month < 10)
        {
            individual = individual.Replace("@MM", "0" + fechaAjustada.Month.ToString());
        }
        else
        {
            individual = individual.Replace("@MM", fechaAjustada.Month.ToString());
        }

        individual = individual.Replace("@YY", fechaAjustada.Year.ToString());
        individual = individual.Replace("@yeartwo", fechaAjustada.ToString("yy"));
        anio = fechaAjustada.Year.ToString("YY");

        // Formateo de la hora (HH:mm:ss) con ceros a la izquierda
        string tiempo = "";
        string hora = "";
        if (fechaAjustada.Hour < 10)
        {
            tiempo = "0" + fechaAjustada.Hour.ToString();
            hora = "0" + fechaAjustada.Hour.ToString() + ":";
        }
        else
        {
            tiempo = fechaAjustada.Hour.ToString();
            hora = fechaAjustada.Hour.ToString() + ":";
        }
        if (fechaAjustada.Minute < 10)
        {
            tiempo += "0" + fechaAjustada.Minute.ToString();
            hora += "0" + fechaAjustada.Minute.ToString() + ":";
        }
        else
        {
            tiempo += fechaAjustada.Minute.ToString();
            hora += fechaAjustada.Minute.ToString() + ":";
        }
        if (fechaAjustada.Second < 10)
        {
            tiempo += "0" + fechaAjustada.Second.ToString();
            hora += "0" + fechaAjustada.Second.ToString();
        }
        else
        {
            tiempo += fechaAjustada.Second.ToString();
            hora += fechaAjustada.Second.ToString();
        }


        individual = individual.Replace("@Consecutivo", cons);
        individual = individual.Replace("@Hora", hora);
        individual = individual.Replace("@Tiempo", tiempo);
        //individual = individual.Replace("@ID", int.Parse(Request.QueryString["ln"]).ToString());
        individual = individual.Replace("@ID", estacion.numero.ToString());
        individual = individual.Replace("@AY", fechaAjustada.Year.ToString().Substring(2));
        //para etiqueta paccar
        individual = individual.Replace("@Barra", hdCCliente.Value.ToUpper().Replace("/A", "").Replace("/B", "").Replace("/C", "").Trim());
        //////////////////////
        individual = individual.Replace("^PQ1,0,1,Y", "^PQ" + 1 + ",0,1,Y");
        //RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual);

        /*Agregamos datos de etiqueta solicitados en PLantilla de CVG 02-04-2024*/
        if (impresoraInd.Value != null && impresoraInd.Value != "")
        {
            individual = individual.Replace("@impresoraNombre", impresoraInd.Value);//Nombre de impresora 01-04-2024
        }
        else
        {
            Linea nombreImpresora = new Linea();
            nombreImpresora.id = int.Parse(Request.QueryString["ln"]);
            nombreImpresora.buscar();
            individual = individual.Replace("@impresoraNombre", nombreImpresora.impresoraSingle);//Nombre de impresora 01-04-2024
        }

        individual = individual.Replace("@OrdenProduccion", wl.orden);
        individual = individual.Replace("@nParte", wl.worklist);
        individual = individual.Replace("@fechaImp", fechaAjustada.ToString());

        string numeroPiezaFormateado = wlDet.contarTodas().ToString("D4");
        individual = individual.Replace("@noPiezaFormateado", numeroPiezaFormateado);

        individual = individual.Replace("@descripcionProducto", prd.descripcion);
        string numeroPieza = wlDet.contarTodas().ToString();
        individual = individual.Replace("@numeroPieza", numeroPieza);

        /*Se agregar nueva validación para tipos de impresion 23-03-2024*/
        string nombreArchivo = "i" + wl.worklist + "-" + wl.orden + "-" + fechaAjustada.ToString("ddMMyy") + wlDet.contarTodas().ToString(); //Asginamos nombre al archivo de impresion en caso de ocuparse

        // NOMBRE PARA ARCHIVO ERP
        Ordenes ordenesParaNombre = new Ordenes();
        DataTable ordenesNombre = ordenesParaNombre.BuscarOrdenes(wl.orden);

        string fecha = fechaAjustada.ToString("yyyyMMdd");
        string nombreArchivoERP = "BNScan_" + wl.orden + "_" + fecha + ".txt";


        nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");

        /*Agregamos datos para archivo de ERP 09-05-2024*/
        //obtenemos template de reporteo ERP
        string templateERP = obtenerTemplateERP();
        // ingresamos datos al template del reporteoERP
        templateERP = templateERP.Replace("@ProdOrderNumber", wl.orden);
        templateERP = templateERP.Replace("@PartNumber", wl.worklist);
        templateERP = templateERP.Replace("@PartDescription", prd.descripcion);
        templateERP = templateERP.Replace("@Quantity", "1");
        templateERP = templateERP.Replace("@ConsecutivePiece", wlDet.contarTodas().ToString());
        templateERP = templateERP.Replace("@IsScrap", "0");


        //Comprobamos el tipo de impresión que se tiene activado
        config.getImpresionPorZPL();
        if (config.impresionZPL)
        {
            RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual); //mandamos a imprimir el ZPL a la impresora
        }
        else
        {
            guardarDocumentoParaImpresion(individual, nombreArchivo + ".DD");
                registrarEtiquetaImpresa(
                Convert.ToInt32(wlDet.idWl),
                "INDIVIDUAL", 
                nombreArchivo + ".DD", 
                individual, 
                fechaAjustada, 
                wlDet.nParte, 
                wl.orden, 
                numeroPieza,
                "",
                "GuardarERPDespues"
                );
            if (estacion.incrementarDespues)
            {
                /*bloque para reporteo al ERP*/
                //Si es la primera pieza creamos el archivo y lo guardamos
                if (aux == 1)
                {
                    if (estacion.ftq)
                    {
                        guardarDocumentoParaERP(templateERP, nombreArchivoERP);
                    }
                }
                else
                {
                    if (estacion.ftq)
                    {
                        config.buscarConfiguracionesERP();
                        string rutaCarpeta = config.pathERPTemporal;
                        string filePath = Path.Combine(rutaCarpeta, nombreArchivoERP);

                        // string filePath = Server.MapPath("~/reporteoAuxERP/" + nombreArchivo + ".txt");
                        string nuevoContenido = templateERP;

                        if (File.Exists(filePath))
                        {
                            // El archivo existe, ábrelo, escribe nuevo contenido y ciérralo
                            using (StreamWriter sw = File.AppendText(filePath))
                            {
                                sw.WriteLine(nuevoContenido);
                            }
                        }
                        else
                        {
                            // El archivo no existe, créalo y escribe contenido
                            using (StreamWriter sw = File.CreateText(filePath))
                            {
                                sw.WriteLine(nuevoContenido);
                            }
                        }

                        //validamos si solo se va a imprimir las etiquetas individuales
                        if (soloStatic == false)
                        {
                            //validamos si la cantidad es igual a la bolsa y es mayor a 0
                            if (lblBolsa.Text != "0")
                            {
                                if ((int.Parse(lblTotal.Text) % int.Parse(lblBolsa.Text)) == 0)
                                {
                                    //validamos si la opcion para imprimir el stdPack está activada
                                    //if (hdBolsa.Value == "SI")
                                    /*Impresión de bolsa Luis Moctezuma 06-05-2023*/
                                    if (hdBolsa.Value.ToUpper() == "SI")
                                    {
                                        //aumenamo en 1 la parte de la bolsa
                                        lblPiezaBolsa.Text = (int.Parse(lblPiezaBolsa.Text) + 1).ToString();

                                        //ponemos la cantidad en el campo hidden
                                        hdCCliente.Value = lblBolsa.Text;

                                        //imprimimos bolsa si no está activo
                                        imprimirBolsa(1);
                                    }

                                }

                                // VAlidamos si el plc, el escaner y los sensores los 3 esten desactivados
                                if (estacion.conteoPLC && estacion.validacionPresencia && estacion.lecturaEscaner)
                                {
                                    //validamos si la cantidad es igual al standarPack
                                    if (lblPieza.Text == "0")
                                    {
                                        //aumentamos en 1 la parte de cajas
                                        lblCaja.Text = (int.Parse(lblCaja.Text) + 1).ToString();

                                        //ponemos la cantidad en el campo hidden
                                        hdCCliente.Value = lblSp.Text;

                                        //validamos si la opcion para imprimir el stdPack está activada
                                        estacion.id = int.Parse(Request.QueryString["ln"]);
                                        estacion.buscar();

                                        if (estacion.stdPack == "SI")
                                        {
                                            //imprimimos
                                            //imprimirPack(cantidad);
                                            prd.clave = wl.worklist;
                                            prd.productoValidacionHU();
                                            if (prd.validacionHU == "NO")
                                            {
                                                imprimirStdPack(1,"GuardarERPDespues_1");
                                                Response.Cookies["imrpimrsdp2"].Value = "true";
                                            }
                                        }

                                        //ponemos en 0 el numero de piezas
                                        //lblPieza.Text = "0";
                                    }
                                }
                                else
                                {
                                    //validamos si la cantidad es igual al standarPack
                                    if (lblPieza.Text == lblSp.Text)
                                    {
                                        //aumentamos en 1 la parte de cajas
                                        lblCaja.Text = (int.Parse(lblCaja.Text) + 1).ToString();

                                        //ponemos la cantidad en el campo hidden
                                        hdCCliente.Value = lblSp.Text;

                                        //validamos si la opcion para imprimir el stdPack está activada
                                        estacion.id = int.Parse(Request.QueryString["ln"]);
                                        estacion.buscar();

                                        if (estacion.stdPack == "SI")
                                        {
                                            //imprimimos
                                            //imprimirPack(cantidad);
                                            prd.clave = wl.worklist;
                                            prd.productoValidacionHU();
                                            if (prd.validacionHU == "NO")
                                            {
                                                imprimirStdPack(1,"GuardarERPDespues_2");
                                                Response.Cookies["imrpimrsdp3"].Value = "true";
                                            }
                                        }

                                        //ponemos en 0 el numero de piezas
                                        //lblPieza.Text = "0";
                                    }
                                }
                            }//fix to print std pack label - by Eli 10-05-2024
                            else
                            {
                                // VAlidamos si el plc, el escaner y los sensores los 3 esten desactivados
                                if (!estacion.conteoPLC && !estacion.validacionPresencia && !estacion.lecturaEscaner)
                                {
                                    if (lblPieza.Text == "0")
                                    {
                                        //aumentamos en 1 la parte de cajas
                                        lblCaja.Text = (int.Parse(lblCaja.Text) + 1).ToString(); //dudoso

                                        //validamos si la opcion para imprimir el stdPack está activada
                                        estacion.id = int.Parse(Request.QueryString["ln"]);
                                        estacion.buscar();

                                        if (estacion.stdPack == "SI")
                                        {
                                            //imprimimos
                                            //imprimirPack(cantidad);
                                            prd.clave = wl.worklist;
                                            prd.productoValidacionHU();
                                            if (prd.validacionHU == "NO")
                                            {
                                                imprimirStdPack(1,"GuardarERPDespues_3");
                                                Response.Cookies["imrpimrsdp4"].Value = "true";
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (lblPieza.Text == lblSp.Text)
                                    {
                                        //aumentamos en 1 la parte de cajas
                                        lblCaja.Text = (int.Parse(lblCaja.Text) + 1).ToString(); //dudoso

                                        //validamos si la opcion para imprimir el stdPack está activada
                                        estacion.id = int.Parse(Request.QueryString["ln"]);
                                        estacion.buscar();

                                        if (estacion.stdPack == "SI")
                                        {
                                            //imprimimos
                                            //imprimirPack(cantidad);
                                            prd.clave = wl.worklist;
                                            prd.productoValidacionHU();
                                            if (prd.validacionHU == "NO")
                                            {
                                                imprimirStdPack(1,"GuardarERPDespues_4");
                                                Response.Cookies["imrpimrsdp5"].Value = "true";
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (!estacion.conteoPLC && !estacion.validacionPresencia && !estacion.lecturaEscaner)
                            {
                                //validamos si la cantidad es igual al standarPack
                                if (lblPieza.Text == lblSp.Text)
                                {
                                    //imprimimos los 2 stdpack
                                    if (estacion.stdPack != "NO")
                                    {
                                        //validar que primero se autorize el hu

                                        //imprimimos
                                        //imprimirStdPack(cantidad);

                                        prd.clave = wl.worklist;
                                        prd.productoValidacionHU();
                                        if (prd.validacionHU == "NO")
                                        {
                                            imprimirStdPack(1,"GuardarERPDespues_5");
                                            Response.Cookies["imrpimrsdp6"].Value = "true";
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        ////if (aux == 1) {
        ////    guardarDocumentoParaERP(templateERP, nombreArchivoERP);
        ////} else {
        ////    config.buscarConfiguracionesERP();
        ////    string rutaCarpeta = config.pathERPTemporal;
        ////    string filePath = Path.Combine(rutaCarpeta, nombreArchivoERP);

        ////    // string filePath = Server.MapPath("~/reporteoAuxERP/" + nombreArchivo + ".txt");
        ////    string nuevoContenido = templateERP;

        ////    if (File.Exists(filePath)) {
        ////        // El archivo existe, ábrelo, escribe nuevo contenido y ciérralo
        ////        using (StreamWriter sw = File.AppendText(filePath)) {
        ////            sw.WriteLine(nuevoContenido);
        ////        }
        ////    }
        ////    else {
        ////        // El archivo no existe, créalo y escribe contenido
        ////        using (StreamWriter sw = File.CreateText(filePath)) {
        ////            sw.WriteLine(nuevoContenido);
        ////        }
        ////    }
        ////}
    }

    // Ejecuta la impresion para el lado del servidor
    protected void imprimirDirectamente()
    {
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();
        agregarAWl(false, wl.estacion, wl.orden);
        Response.Redirect("Login.aspx");
    }

    private string getSerieConsecutiva(string dia, string anio)
    {
        string serieConsecutivo = "";

        if (wlDet.consecutivo >= 1 && wlDet.consecutivo <= 9)
        {
            //condicionales para dar formato a día juliano
            if (int.Parse(dia) >= 1 && int.Parse(dia) <= 9)
            {
                serieConsecutivo = anio + "00" + dia + "0000" + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 10 && int.Parse(dia) <= 99)
            {
                serieConsecutivo = anio + "0" + dia + "0000" + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 100 && int.Parse(dia) <= 365)
            {
                serieConsecutivo = anio + dia + "0000" + wlDet.consecutivo;
            }
        }
        else if (wlDet.consecutivo >= 10 && wlDet.consecutivo <= 99)
        {

            if (wlDet.consecutivo >= 1 && wlDet.consecutivo <= 9)
            {
                serieConsecutivo = anio + "00" + dia + "000" + wlDet.consecutivo;
            }
            else if (wlDet.consecutivo >= 10 && wlDet.consecutivo <= 99)
            {
                serieConsecutivo = anio + "0" + dia + "000" + wlDet.consecutivo;
            }
            else if (wlDet.consecutivo >= 100 && wlDet.consecutivo <= 365)
            {
                serieConsecutivo = anio + dia + "000" + wlDet.consecutivo;
            }
        }
        else if (wlDet.consecutivo >= 100 && wlDet.consecutivo <= 999)
        {
            if (int.Parse(dia) >= 1 && int.Parse(dia) <= 9)
            {
                serieConsecutivo = anio + "00" + dia + "00" + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 10 && int.Parse(dia) <= 99)
            {
                serieConsecutivo = anio + "0" + dia + "00" + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 100 && int.Parse(dia) <= 365)
            {
                serieConsecutivo = anio + dia + "00" + wlDet.consecutivo;
            }
        }
        else if (wlDet.consecutivo >= 1000 && wlDet.consecutivo <= 9999)
        {
            if (int.Parse(dia) >= 1 && int.Parse(dia) <= 9)
            {
                serieConsecutivo = anio + "00" + dia + "0" + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 10 && int.Parse(dia) <= 99)
            {
                serieConsecutivo = anio + "0" + dia + "0" + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 100 && int.Parse(dia) <= 365)
            {
                serieConsecutivo = anio + dia + "0" + wlDet.consecutivo;
            }
        }
        else if (wlDet.consecutivo >= 10000 && wlDet.consecutivo <= 99999)
        {
            if (int.Parse(dia) >= 1 && int.Parse(dia) <= 9)
            {
                serieConsecutivo = anio + "00" + dia + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 10 && int.Parse(dia) <= 99)
            {
                serieConsecutivo = anio + "0" + dia + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 100 && int.Parse(dia) <= 365)
            {
                serieConsecutivo = anio + dia + wlDet.consecutivo;
            }
        }
        else if (wlDet.consecutivo >= 10000 && wlDet.consecutivo <= 99999)
        {
            if (int.Parse(dia) >= 1 && int.Parse(dia) <= 9)
            {
                serieConsecutivo = anio + "00" + dia + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 10 && int.Parse(dia) <= 99)
            {
                serieConsecutivo = anio + "0" + dia + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 100 && int.Parse(dia) <= 365)
            {
                serieConsecutivo = anio + dia + wlDet.consecutivo;
            }

        }

        else if (wlDet.consecutivo >= 100000 && wlDet.consecutivo <= 999999)
        {
            if (int.Parse(dia) >= 1 && int.Parse(dia) <= 9)
            {
                serieConsecutivo = anio + "00" + dia + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 10 && int.Parse(dia) <= 99)
            {
                serieConsecutivo = anio + "0" + dia + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 100 && int.Parse(dia) <= 365)
            {
                serieConsecutivo = anio + dia + wlDet.consecutivo;
            }
        }

        else if (wlDet.consecutivo >= 1000000 && wlDet.consecutivo <= 9999999)
        {
            if (int.Parse(dia) >= 1 && int.Parse(dia) <= 9)
            {
                serieConsecutivo = anio + "00" + dia + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 10 && int.Parse(dia) <= 99)
            {
                serieConsecutivo = anio + "0" + dia + wlDet.consecutivo;
            }
            else if (int.Parse(dia) >= 100 && int.Parse(dia) <= 365)
            {
                serieConsecutivo = anio + dia + wlDet.consecutivo;
            }
        }
        return serieConsecutivo;
    }

    private string getSerieConsecutiva(string dia, string anio, int estacion)
    {
        int iDia = int.Parse(dia), iAnio = int.Parse(anio);
        var cAnio = iAnio.ToString("D2");
        var cDia = iDia.ToString("D3");
        var cLinea = estacion.ToString("D2");
        var cConsecutivo = wlDet.consecutivo.ToString("D3");

        return cAnio + cDia + cLinea + cConsecutivo;
    }

    internal void consultarHU()
    {
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#HU').modal('show');", true);
        txtHU.Focus();
    }

    internal void standarPackHU()
    {
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#standarPack').modal('show');", true);
        txtStandarPack.Focus();
    }

    internal void finalizarHU()
    {
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#finalHU').modal('show');", true);

        txtFinHU.Focus();
    }

    internal void muestraErrorHU()
    {

        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        HUcorrecto.Text = wl.worklist.ToString();
        HUincorrecto.Text = txtHU.Text;

        if (attempt.Value == "0")
        {
            attempt.Value = "1";
        }
        else if (attempt.Value == "1")
        {
            attempt.Value = "2";
        }
        else if (attempt.Value == "2")
        {
            attempt.Value = "3";
        }

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "$('#modalContinuar').modal('show');", true);

    }

    internal void muestraErrorHUStdPack()
    {

        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        HUcorrectoStdPack.Text = wl.stdPack.ToString();
        HUincorrectoStdPack.Text = txtStandarPack.Text;

        if (attemptStdPack.Value == "0")
        {
            attemptStdPack.Value = "1";
        }
        else if (attemptStdPack.Value == "1")
        {
            attemptStdPack.Value = "2";
        }
        else if (attemptStdPack.Value == "2")
        {
            attemptStdPack.Value = "3";
        }

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "$('#modalContinuarStdPack').modal('show');", true);

    }

    internal void muestraErrorHUFin()
    {

        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        HUcorrectoFin.Text = wl.worklist.ToString();
        HUincorrectoFin.Text = txtFinHU.Text;

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "$('#modalContinuarFinHU').modal('show');", true);

    }

    internal void huellaHU()
    {
        //leemos el contenido del archivo de configuracion
        estacion.id = int.Parse(Request.QueryString["ln"]);

        //realizamos la busqueda de la linea
        estacion.buscar();

        //validamos si la linea tiene activado la huella o no
        if (estacion.huella == "SI")
        {

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#HU').modal('hide');", true);
            //activamos el timer de calidad
            Timer3.Enabled = true;
            //realizamos el insert en la tabla de logHuella
            Utilerias.accesoCalidad(estacion.id, "Calidad");

            //mostramos el modal de huella
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadHuellaHU();", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#HU').modal('hide');", true);

            //mostramos el modal de login
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "$('#loginErrorHU').modal('show');", true);
        }
    }

    internal void huellaHUStdPack()
    {
        //leemos el contenido del archivo de configuracion
        estacion.id = int.Parse(Request.QueryString["ln"]);

        //realizamos la busqueda de la linea
        estacion.buscar();

        //validamos si la linea tiene activado la huella o no
        if (estacion.huella == "SI")
        {

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#HU').modal('hide');", true);
            //activamos el timer de calidad
            Timer3.Enabled = true;
            //realizamos el insert en la tabla de logHuella
            Utilerias.accesoCalidad(estacion.id, "Calidad");

            //mostramos el modal de huella
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadHuellaHU();", true);
        }
        else
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "seccion", "$('#HU').modal('hide');", true);

            //mostramos el modal de login
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "$('#loginErrorHUStdPack').modal('show');", true);
        }
    }

    //metodo para agregar a los detalles de una orden de TIGERCAT
    internal void agregarTiger(bool opLucid = false)
    {
        //insertamos en la tabla
    
        //quitamos el error si es que está activo
        lblError.Text = "";

        //obtenemos los datos necesarios para insertar en el logKit
        kit.nparteKit();
        lKit.workList = long.Parse(Request.QueryString["id"]);
        lKit.nparte = txtParte.Text;
        lKit.claveCliente = kit.parteCliente;
        lKit.linea = int.Parse(Request.QueryString["ln"]);
        lKit.tipo = "Lectura";
        lKit.stdPack = double.Parse(lblSp.Text);
        lKit.stdBolsa = double.Parse(lblBolsa.Text);
        lKit.nombreUsuario = Request.Cookies["app"]["usuario"];
        lKit.usuario = int.Parse(Request.Cookies["app"]["id"]);
        lKit.imprimir = "SI";

        /*Verificamos si existe primero el numero de parte en el logKit sin serie */
        if (lKit.existeSinSerie())
        {
            //si existe buscamos que serie tiene el producto
            if (lKit.existeConSerie() == kit.cantidad)
            {
                //aumentamos en 1 la serie
                lKit.serie += 1;
            }
        }
        else
        {
            //insertamos en la tabla
            lKit.serie = 1;
        }

        //insertamos en la tabla
        lKit.insertar();

        //mostramos mensaje de lectura correcta
        lblError.CssClass = "";
        lblError.CssClass = "label label-success fa-2x";
        lblError.Text = "Lectura Correcta";

        //actualizamos el usuario de la wl
        wl.idusuario = int.Parse(Request.Cookies["app"]["id"]);
        wl.usuario = Request.Cookies["app"]["usuario"];
        wl.modificarUsuarioWl();
        wl.id = wlDet.idWl;
        wl.obtenerWl();

        //mostramos los totales
        wlDet.idWl = long.Parse(Request.QueryString["id"]);
        //wlDet.stdPack = int.Parse(lblSp.Text);
        lblTotal.Text = wlDet.totalPiezaUsuario().ToString();
        lblPieza.Text = (int.Parse(lblPieza.Text) + 1).ToString();

        //mostramos el avance en la tabla
        lKit.workList = long.Parse(Request.QueryString["id"]);

        //verificamos si es el ultimo kit del paquete
        int tp = kit.totalPiezas(), uk = lKit.ultimoKit();
        if (tp == uk)
        {
            //modificamos aa no la impresion de la serie 
            lKit.noImprimir();

            //insertamos en la tabla de detalles

            int consecutivo;
            string dia = "";
            DateTime anioCompleto = DateTime.Now;
            string anio = "";

            dia = DateTime.Now.DayOfYear.ToString();
            anio = anioCompleto.ToString("yy");
            //quitamos el error si es que está activo
            lblError.Text = "";

            //obtenemos los datos necesarios
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            wlDet.nParte = lblGage.Text.ToUpper();
            wlDet.lote = hdfLote.Value;
            wlDet.userMesa = int.Parse(Request.Cookies["app"]["id"]);
            wlDet.autoriza = int.Parse(hdfCalidad.Value);
            wlDet.stdPack = int.Parse(lblSp.Text);
            wlDet.stdBolsa = int.Parse(lblBolsa.Text);

            if (opLucid)
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio, wl.estacion);
            }
            else
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo + 1;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio);
            }

            wlDet.tipo = "IMPRESION";

            //insertamos en la tabla
            wlDet.insert();

            //mostramos los totales
            lblTotal.Text = wlDet.totalPiezaUsuario().ToString();
            lblPieza.Text = (int.Parse(lblPieza.Text) + 1).ToString();

            //imprimimos la bolsa
            //imprimirBolsa(1);

            //Luis Moctezuma 04-05-2023 Imprimir bolsa si la opción esta habilitada
            //imprimimos la bolsa
            if (hdBolsa.Value == "SI")
            {
                imprimirBolsa(1);
            }

            //validamos si el total de piezas es igual al stdpack
            if ((int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).Equals(0))
            {
                prd.clave = wl.worklist;
                prd.productoValidacionHU();
                if (prd.validacionHU == "NO") //validamos si no tiene la validación HU para que imprima SP, ya que si la tiene se imprime mediante la modal de HU - LM 14-07-2023
                {
                    //imprimimos la caja
                    imprimirPack(1);
                }

            }

            //tiempo para el pegado de etiquetas
            estacion.id = int.Parse(Request.QueryString["ln"]);
            estacion.buscar();

            Timer1.Interval = (int)estacion.segundos * 1000;
            lblTiempo.Text = estacion.segundos.ToString() + " segundos";

            //mostramos modal de tiempo
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "algodon", "$('#modalImprimir').modal('show');", true);

            //activamos el timer de las impresiones
            Timer1.Enabled = true;
            wl.autoriza = 1;
        }

    }

    //metodo para actualizar el idDetlle de la seccion
    internal void actualizaSeccion(long id)
    {
        //tomamos el parametro para actualizar el detalle
        lSec.idDetalle = id;

        //tomamos el id a actualizar
        lSec.id = long.Parse(hdfidSeccion.Value);

        //actualizamos
        lSec.actualizarDetalle();
    }

    //metodo para insertar en la tabla de log el suceso tipo scrap
    internal void insertarScrap(long cantidad)
    {
        //insertamos la cantidad de scrap en la tabla de log
        Utilerias.insertarSuceso("Scrap", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
            cantidad.ToString(), Utilerias.turno(), long.Parse(Request.QueryString["id"]),
            lblWL.Text, int.Parse(lblSp.Text));

        //vamos a la pagina donde se pide el worklist
        Response.Redirect("Imprimir.aspx?id=" + Request.QueryString["id"] + "&tipo=" + hdDireccion.Value + "&ln=" + Request.QueryString["ln"]);

    }

    #endregion

    #region Impresion de Etiquetas

    //metodo para insertar en la tabla

    internal void imprimirIndividual(int cantidad, bool solo, bool opLucid, bool reimpresion = false)
    {
        string individual = "";
        string cons = "";
        int consecutivo;

        // Obtiene la fecha y hora actual y le aplica el ajuste (positivo o negativo)
        ajusteHoras = claseConfiguracion.obtenerAjusteDeHoras();
        DateTime fechaSistema = DateTime.Now;
        DateTime fechaAjustada = fechaSistema.AddHours(-1);

        // Variables derivadas de la fecha ajustada
        string dia = fechaAjustada.DayOfYear.ToString();
        string anio = fechaAjustada.ToString("yy");

        if (reimpresion)
        {
            //quitamos el error si es que está activo
            lblError.Text = "";

            //obtenemos los datos necesarios
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            wlDet.nParte = lblGage.Text.ToUpper();
            wlDet.lote = hdfLote.Value;
            wlDet.userMesa = int.Parse(Request.Cookies["app"]["id"]);
            wlDet.autoriza = int.Parse(hdfCalidad.Value);
            wlDet.stdPack = int.Parse(lblSp.Text);
            wlDet.stdBolsa = int.Parse(lblBolsa.Text);

            wl.id = wlDet.idWl;
            wl.obtenerWl();
            if (opLucid)
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio, wl.estacion);
            }
            else
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo + 1;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio);
            }
            wlDet.tipo = "REIMPRESION";

            //insertamos en la tabla
            wlDet.insert();

            //Consecutivo para etiqueta Lucid
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            //cons = wlDet.consecutivo.ToString();
            cons = wlDet.serieConsecutivo;
        }
        else
        {
            wlDet.idWl = long.Parse(Request.QueryString["id"]);
            if (opLucid)
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio, wl.estacion);
            }
            else
            {
                consecutivo = wlDet.obtenerConsecutivo(wl.estacion, wl.orden);
                wlDet.consecutivo = consecutivo + 1;
                wlDet.serieConsecutivo = getSerieConsecutiva(dia, anio);
            }
            cons = wlDet.serieConsecutivo.ToString();
        }

        //buscamos con el numero de parte el cliente al que pertenece
        prd.clave = wl.worklist;
        prd.claveCliente = wl.rfid;
        prd.productoCliente();
        clnt.id = prd.idCliente;
        clnt.clientes();

        //buscamos los datos de la linea
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        /*****aqui va lo de excepciones***/
        Excepciones excep = new Excepciones();
        //buscamos los datos que se van a consultar
        excep.clave = wl.worklist;
        excep.claveCliente = hdCCliente.Value;
        excep.linea = int.Parse(Request.QueryString["ln"]);
        excep.obtenerExcepcion();

        //validamos que el producto tenga datos en las excepciones
        //validamos si el producto tiene una etiqueta alterna
        if (prd.zpl != "" && prd.zpl != null)
        {
            individual = prd.zpl;
        }
        else
        {
            //validamos si se escogió la impresion de 600
            if (estacion.single600 == "SI")
            {
                //validamos si el zpl no está vacío
                if (estacion.zplSingle600 != "")
                {
                    individual = estacion.zplSingle600;
                }
                else
                {
                    using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\individual.txt")))
                    {
                        //obtnemos la info del archivo
                        individual = reader.ReadToEnd();
                    }
                }
            }
            else
            {
                //obtenemos el zpl de la etiqueta individual
                using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\individual.txt")))
                {
                    //obtnemos la info del archivo
                    individual = reader.ReadToEnd();
                }
            }
        }

        //validamos si la impresora es otra
        if (excep.impresoraSingle != "" && excep.impresoraSingle != null)
        {
            impresoraInd.Value = excep.impresoraSingle;
        }
        /********************************/

        // Fecha en formato juliano (dos dígitos de año + día del año)
        int diasTotales = fechaAjustada.DayOfYear;
        string fechaJuliana = fechaAjustada.ToString("yy") + diasTotales.ToString();

        /********************************/

        //agregamos los datos a la plantilla
        individual = individual.Replace("@Parte", wl.worklist);
        individual = individual.Replace("@NParte", hdCCliente.Value.ToUpper());
        individual = individual.Replace("@CCliente", hdCCliente.Value.ToUpper());
        individual = individual.Replace("@Cliente", hdCliente.Value);
        individual = individual.Replace("@@descripcionProducto", prd.descripcion);
        individual = individual.Replace("@fechaJuliana", fechaJuliana);
        //individual = individual.Replace("@Clave2", prd.claveCliente2);
        // Reemplazo en la plantilla para la fecha
        // Día con cero a la izquierda si es necesario
        if (fechaAjustada.Day < 10)
        {
            individual = individual.Replace("@DD", "0" + fechaAjustada.Day.ToString());
        }
        else
        {
            individual = individual.Replace("@DD", fechaAjustada.Day.ToString());
        }

        // Mes con cero a la izquierda si es necesario
        if (fechaAjustada.Month < 10)
        {
            individual = individual.Replace("@MM", "0" + fechaAjustada.Month.ToString());
        }
        else
        {
            individual = individual.Replace("@MM", fechaAjustada.Month.ToString());
        }

        individual = individual.Replace("@YY", fechaAjustada.Year.ToString());
        individual = individual.Replace("@yeartwo", fechaAjustada.ToString("yy"));
        anio = fechaAjustada.Year.ToString("YY");

        // Formateo de la hora (HH:mm:ss) con ceros a la izquierda
        string tiempo = "";
        string hora = "";
        if (fechaAjustada.Hour < 10)
        {
            tiempo = "0" + fechaAjustada.Hour.ToString();
            hora = "0" + fechaAjustada.Hour.ToString() + ":";
        }
        else
        {
            tiempo = fechaAjustada.Hour.ToString();
            hora = fechaAjustada.Hour.ToString() + ":";
        }
        if (fechaAjustada.Minute < 10)
        {
            tiempo += "0" + fechaAjustada.Minute.ToString();
            hora += "0" + fechaAjustada.Minute.ToString() + ":";
        }
        else
        {
            tiempo += fechaAjustada.Minute.ToString();
            hora += fechaAjustada.Minute.ToString() + ":";
        }
        if (fechaAjustada.Second < 10)
        {
            tiempo += "0" + fechaAjustada.Second.ToString();
            hora += "0" + fechaAjustada.Second.ToString();
        }
        else
        {
            tiempo += fechaAjustada.Second.ToString();
            hora += fechaAjustada.Second.ToString();
        }


        individual = individual.Replace("@Consecutivo", cons);
        individual = individual.Replace("@Hora", hora);
        individual = individual.Replace("@Tiempo", tiempo);
        //individual = individual.Replace("@ID", int.Parse(Request.QueryString["ln"]).ToString());
        individual = individual.Replace("@ID", estacion.numero.ToString());
        individual = individual.Replace("@AY", fechaAjustada.Year.ToString().Substring(2));
        //para etiqueta paccar
        individual = individual.Replace("@Barra", hdCCliente.Value.ToUpper().Replace("/A", "").Replace("/B", "").Replace("/C", "").Trim());
        //////////////////////
        individual = individual.Replace("^PQ1,0,1,Y", "^PQ" + cantidad + ",0,1,Y");
        //RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual);

        /*Agregamos datos de etiqueta solicitados en PLantilla de CVG 02-04-2024*/
        if (impresoraInd.Value != null && impresoraInd.Value != "")
        {
            individual = individual.Replace("@impresoraNombre", impresoraInd.Value);//Nombre de impresora 01-04-2024
        }
        else
        {
            Linea nombreImpresora = new Linea();
            nombreImpresora.id = int.Parse(Request.QueryString["ln"]);
            nombreImpresora.buscar();
            individual = individual.Replace("@impresoraNombre", nombreImpresora.impresoraSingle);//Nombre de impresora 01-04-2024
        }
        individual = individual.Replace("@OrdenProduccion", wl.orden);
        individual = individual.Replace("@nParte", wl.worklist);
        individual = individual.Replace("@fechaImp", fechaAjustada.ToString());
        individual = individual.Replace("@descripcionProducto", prd.descripcion);
        individual = individual.Replace("@numeroPieza", lblTotal.Text);

        /*Se agregar nueva validación para tipos de impresion 23-03-2024*/
        string nombreArchivo = "i" + wl.worklist + "-" + wl.orden + "-" + fechaAjustada.ToString("ddMMyy") + lblTotal.Text; //Asginamos nombre al archivo de impresion en caso de ocuparse

        // NOMBRE PARA ARCHIVO ERP
        Ordenes ordenesParaNombre = new Ordenes();
        DataTable ordenesNombre = ordenesParaNombre.BuscarOrdenes(wl.orden);

        string fecha = fechaAjustada.ToString("yyyyMMdd");
        string nombreArchivoERP = "BNScan_" + wl.orden + "_" + fecha + ".txt";


        nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");

        /*Agregamos datos para archivo de ERP 09-05-2024*/
        //obtenemos template de reporteo ERP
        string templateERP = obtenerTemplateERP();
        // ingresamos datos al template del reporteoERP
        templateERP = templateERP.Replace("@ProdOrderNumber", wl.orden);
        templateERP = templateERP.Replace("@PartNumber", wl.worklist);
        templateERP = templateERP.Replace("@PartDescription", prd.descripcion);
        templateERP = templateERP.Replace("@Quantity", "1");
        templateERP = templateERP.Replace("@ConsecutivePiece", lblTotal.Text);
        templateERP = templateERP.Replace("@IsScrap", "0"); // Si incrementar despues esta deshabilitado


        //Comprobamos el tipo de impresión que se tiene activado
        config.getImpresionPorZPL();
        if (config.impresionZPL)
        {
            RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual); //mandamos a imprimir el ZPL a la impresora
        }
        else
        {
            lblTotal.Text = wlDet.totalPiezaUsuario().ToString();
            // Agregra
            if (estacion.incrementarDespues)
            {
                int aux = wlDet.contarTodas();
                //// Guardamos en el ERP
                GuardarERPDespues(aux);
            }
            lblTotal.Text = wlDet.PiezasBuenas().ToString();

            if (!estacion.incrementarDespues)
            { // Si incrementar despues de imprimir esta desactivado
                guardarDocumentoParaImpresion(individual, nombreArchivo + ".DD");
                registrarEtiquetaImpresa(
                Convert.ToInt32(wlDet.idWl),
                "INDIVIDUAL", 
                nombreArchivo + ".DD", 
                individual, 
                fechaAjustada, 
                wlDet.nParte, 
                wl.orden, 
                lblTotal.Text,
                "",
                "imprimirIndividual"
                );
                /*bloque para reporteo al ERP*/
                //Si es la primera pieza creamos el archivo y lo guardamos
                if (int.Parse(lblTotal.Text) == 1)
                {
                    guardarDocumentoParaERP(templateERP, nombreArchivoERP);
                }
                else
                {
                    config.buscarConfiguracionesERP();
                    string rutaCarpeta = config.pathERPTemporal;
                    string filePath = Path.Combine(rutaCarpeta, nombreArchivoERP);

                    // string filePath = Server.MapPath("~/reporteoAuxERP/" + nombreArchivo + ".txt");
                    string nuevoContenido = templateERP;

                    if (File.Exists(filePath))
                    {
                        // El archivo existe, ábrelo, escribe nuevo contenido y ciérralo
                        using (StreamWriter sw = File.AppendText(filePath))
                        {
                            sw.WriteLine(nuevoContenido);
                        }
                    }
                    else
                    {
                        // El archivo no existe, créalo y escribe contenido
                        using (StreamWriter sw = File.CreateText(filePath))
                        {
                            sw.WriteLine(nuevoContenido);
                        }
                    }

                    //validamos si solo se va a imprimir las etiquetas individuales
                    if (solo == false)
                    {
                        string variableAComparar;
                        if (!estacion.incrementarDespues && !estacion.lecturaEscaner && !estacion.validacionPresencia && !estacion.conteoPLC)
                        {
                            variableAComparar = "0";
                            lblPieza.Text = (int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).ToString();
                        }
                        else
                        {
                            variableAComparar = lblSp.Text;
                        }
                        //validamos si la cantidad es igual a la bolsa y es mayor a 0
                        if (lblBolsa.Text != "0")
                        {
                            if ((int.Parse(lblTotal.Text) % int.Parse(lblBolsa.Text)) == 0)
                            {
                                //validamos si la opcion para imprimir el stdPack está activada
                                //if (hdBolsa.Value == "SI")
                                /*Impresión de bolsa Luis Moctezuma 06-05-2023*/
                                if (hdBolsa.Value.ToUpper() == "SI")
                                {
                                    //aumenamo en 1 la parte de la bolsa
                                    lblPiezaBolsa.Text = (int.Parse(lblPiezaBolsa.Text) + 1).ToString();

                                    //ponemos la cantidad en el campo hidden
                                    hdCCliente.Value = lblBolsa.Text;

                                    //imprimimos bolsa si no está activo
                                    imprimirBolsa(1);
                                }

                            }

                            //validamos si la cantidad es igual al standarPack
                            if (lblPieza.Text == variableAComparar)
                            {
                                //aumentamos en 1 la parte de cajas
                                lblCaja.Text = (int.Parse(lblCaja.Text) + 1).ToString();

                                //ponemos la cantidad en el campo hidden
                                hdCCliente.Value = lblSp.Text;

                                //validamos si la opcion para imprimir el stdPack está activada
                                estacion.id = int.Parse(Request.QueryString["ln"]);
                                estacion.buscar();

                                if (estacion.stdPack == "SI")
                                {
                                    //imprimimos
                                    //imprimirPack(cantidad);
                                    prd.clave = wl.worklist;
                                    prd.productoValidacionHU();
                                    if (prd.validacionHU == "NO")
                                    {
                                        imprimirStdPack(cantidad,"imprimirIndividual_1");
                                    }
                                }

                                //ponemos en 0 el numero de piezas
                                //lblPieza.Text = "0";
                            }
                        }//fix to print std pack label - by Eli 10-05-2024
                        else
                        {
                            if (lblPieza.Text == variableAComparar)
                            {
                                //aumentamos en 1 la parte de cajas
                                lblCaja.Text = (int.Parse(lblCaja.Text) + 1).ToString(); //dudoso

                                //validamos si la opcion para imprimir el stdPack está activada
                                estacion.id = int.Parse(Request.QueryString["ln"]);
                                estacion.buscar();

                                if (estacion.stdPack == "SI")
                                {
                                    //imprimimos
                                    //imprimirPack(cantidad);
                                    prd.clave = wl.worklist;
                                    prd.productoValidacionHU();
                                    if (prd.validacionHU == "NO")
                                    {
                                        imprimirStdPack(cantidad,"imprimirIndividual_2");
                                    }
                                }
                            }

                        }
                    }
                    else
                    {
                        string variableAComparar;
                        if (!estacion.incrementarDespues && !estacion.lecturaEscaner && !estacion.validacionPresencia && !estacion.conteoPLC)
                        {
                            variableAComparar = "0";
                            lblPieza.Text = (int.Parse(lblTotal.Text) % int.Parse(lblSp.Text)).ToString();
                        }
                        else
                        {
                            variableAComparar = lblSp.Text;
                        }
                        //validamos si la cantidad es igual al standarPack
                        if (lblPieza.Text == variableAComparar)
                        {
                            //imprimimos los 2 stdpack
                            if (estacion.stdPack != "NO")
                            {
                                //validar que primero se autorize el hu

                                //imprimimos
                                //imprimirStdPack(cantidad);

                                prd.clave = wl.worklist;
                                prd.productoValidacionHU();
                                if (prd.validacionHU == "NO")
                                {
                                    imprimirStdPack(cantidad,"imprimirIndividual_3");
                                }
                            }
                        }
                    }
                }
            }
        }


    }

/// <summary>
/// Devuelve true si la caja actual está completa (sin sobrantes)
/// o si es la última necesaria para completar la orden.
/// Obtiene el ID de worklist directamente de Request.QueryString["id"].
/// </summary>
/// <returns>True si cumple alguna de las dos condiciones; false en otro caso.</returns>
internal bool EsStdPackCompletaOFinal()
{
    // 0. Obtener el id de worklist desde la URL
    string idParam = Request.QueryString["id"];
    long idWl;
    if (!long.TryParse(idParam, out idWl))
    {
        return false; // id inválido o ausente
    }

    // 1. Cargar la worklist y validar datos
    wl.id = idWl;
    wl.obtenerWl();
    if (string.IsNullOrEmpty(wl.worklist) || wl.stdPack <= 0)
    {
        return false;
    }

    // 2. Leer configuración y estado actual
    int stdPackOriginal = wl.stdPack;
    int cantidadOrden   = wl.cantidad;
    int piezasBuenas    = wlDet.PiezasBuenas();

    // 3. Si no hay piezas buenas, no imprimir
    if (piezasBuenas == 0)
    {
        return false;
    }

    // 4. Calcular sobrantes
    int piezasRest = piezasBuenas % stdPackOriginal;

    // 5. Determinar cantidadStdPack e impresión
    int cantidadStdPack;

    // a) Paquetes completos: imprimir stdPackOriginal
    if (piezasRest == 0)
    {
        cantidadStdPack = stdPackOriginal;
        return true;
    }

    // b) Última caja al completarse la orden: imprimir restos
    if (piezasBuenas == cantidadOrden)
    {
        cantidadStdPack = piezasRest;
        return true;
    }

    // c) Cajas intermedias incompletas: no imprimir
    cantidadStdPack = 0;
    return false;
}


        //metodo para imprimir la etiqueta stdpack
        internal void imprimirStdPack(int cantidad, string metodoDeOrigen, int consecutivoCierre = 0)
        {
        // Obtiene la fecha y hora actual y le aplica el ajuste (positivo o negativo)
        ajusteHoras = claseConfiguracion.obtenerAjusteDeHoras();
        DateTime fechaSistema = DateTime.Now;
        DateTime fechaAjustada = fechaSistema.AddHours(ajusteHoras);

        // Si no hay cliente, salimos
        string clienteKey = hdCCliente.Value;
        if (string.IsNullOrEmpty(clienteKey))
        {
            return;
        }

        string stdPack = "";

        // Parseo de parámetros id de Worklist y línea
        long idWl;
        if (!long.TryParse(Request.QueryString["id"], out idWl))
        {
            // Parámetro 'id' inválido: abortar
            return;
        }
        int lineaId;
        if (!int.TryParse(Request.QueryString["ln"], out lineaId))
        {
            // Parámetro 'ln' inválido: abortar
            return;
        }

        // Obtenemos los datos de la worklist
        wl.id = idWl;
        wl.obtenerWl();
        int stdPackOriginal = wl.stdPack;

        // Buscamos con el número de parte el cliente al que pertenece
        prd.clave = wl.worklist;
        prd.claveCliente = wl.rfid;
        prd.productoCliente();

        //// imprimimos la etiqueta del stdpack
        RawPrinterHelper.SendStringToPrinter(impresoraStP.Value, stdPack);
        // RawPrinterHelper.SendStringToPrinter(impresoraStP.Value, stdPack);

        // Obtenemos la plantilla del stdpack2
        using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\StdPack2.txt"))) // verificar cómo deberá obtenerse en std pack otro cliente
        {
            // obtenemos la info del archivo
            stdPack = reader.ReadToEnd();
        }

        int piezasBuenas = wlDet.PiezasBuenas(); // Método para obtener el total acumulado de piezas
        int totalCajas   = (int)Math.Ceiling((double)piezasBuenas / stdPackOriginal); // Calculamos las cajas acumulativas basadas en el stdPack original
        int piezasRest   = piezasBuenas % stdPackOriginal; // Piezas en la última caja
        // int piezasParaCompletarCaja = (piezasBuenas % stdPackOriginal) - 1; // Paquete parcial (ajuste scrap)

        // Reemplazo de variables en la plantilla ZPL
        stdPack = stdPack
            .Replace("@Cantidad", lblSp.Text)
            .Replace("@CCliente", wl.rfid)
            .Replace("@Cliente", hdCliente.Value)
            .Replace("@Clave", wl.worklist)
            .Replace("@Usuario", Request.Cookies["app"]["usuario"])
            .Replace("@DD", fechaAjustada.ToString("dd"))
            .Replace("@MM", fechaAjustada.ToString("MM"))
            .Replace("@YY", fechaAjustada.ToString("yyyy"))
            .Replace("@yeartwo", fechaAjustada.ToString("yy"))
            .Replace("@Hora", fechaAjustada.ToShortTimeString())
            .Replace("^PQ1,0,1,Y", "^PQ" + cantidad + ",0,1,Y")
            .Replace("@impresoraNombre", estacion.impresoraMaster)
            .Replace("@nParte", wl.worklist)
            .Replace("@DescripcionProducto", prd.descripcion)
            .Replace("@fechaImp", fechaAjustada.ToString())
            .Replace("@stdPack", (piezasRest == 0) ? stdPackOriginal.ToString() : piezasRest.ToString());

        // Generamos el serialBox en formato MMddyy + número de caja
        string serialBox = fechaAjustada.ToString("MMddyy") + totalCajas.ToString();
        stdPack = stdPack.Replace("@serialBox", serialBox);

        // 'Lado' que se imprime en la etiqueta del standar pack
        Linea linea = new Linea { id = lineaId };
        linea.buscar();
        string lado = (linea.lado == "derecho") ? "RH" : "LH";
        stdPack = stdPack.Replace("@ladoProducto", lado);

        // Obtenemos datos del usuario para número de empleado
        user.obtenerDatosUsuario(Convert.ToInt32(Request.Cookies["app"]["id"]));
        stdPack = stdPack.Replace("@NumeroEmpleado", user.numeroEmpleado);

        /* Se agregar nueva validación para tipos de impresión 23-03-2024 */
        if (linea.lecturaStdPack)
        {
            wlDet.ActualizarPendienteImpresionLeftStdPack(idWl, "WAITSTDPACK");
        }

        string consecutivoParaGuardar;

        if (consecutivoCierre > 0)
        {
            // OPCIÓN A: Se recibió un dato específico (Ej. desde el Escáner)
            // Usamos este valor porque es la "verdad absoluta" de qué pieza cerró la caja.
            consecutivoParaGuardar = consecutivoCierre.ToString();
        }
        else
        {
            // OPCIÓN B: No se recibió dato (Ej. Botón Manual, PLC, o lógica antigua)
            // Buscamos el último consecutivo registrado en la BD.
            // Esto mantiene la compatibilidad con el resto del sistema.
            int ultimoConsecutivoReal = wlDet.obtenerConsecutivo(int.Parse(Request.QueryString["ln"]), wl.orden);
            
            // Si la BD devuelve algo válido lo usamos, si no, usamos el lblTotal como respaldo final
            consecutivoParaGuardar = (ultimoConsecutivoReal > 0) ? ultimoConsecutivoReal.ToString() : lblTotal.Text;
        }

        // Comprobamos el tipo de impresión que se tiene activado
        config.getImpresionPorZPL();
        if (config.impresionZPL)
        {
            // mandamos a imprimir el ZPL a la impresora
            RawPrinterHelper.SendStringToPrinter(impresoraStP.Value, stdPack);
        }
        else
        {
            string serialNumber = fechaAjustada.ToString("ddMMyy") + totalCajas.ToString();
            string nombreArchivo = "s" + wl.worklist + "-" + wl.orden + "-" + serialNumber;
            nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");

            guardarDocumentoParaImpresionStdPack(stdPack, nombreArchivo + ".DD");
            registrarEtiquetaImpresa(
                Convert.ToInt32(wlDet.idWl),
                "STDPACK",
                nombreArchivo + ".DD",
                stdPack,
                fechaAjustada,
                wl.worklist,
                wl.orden,
                consecutivoParaGuardar,
                serialNumber,
                metodoDeOrigen
            );
        }
    }


    //metodo para imprimir solo la etiqueta de bolsa
    internal void imprimirBolsa(int cantidad)
    {
        if (hdCCliente.Value != "")
        {
            string stdPack = "";

            //obtenemos los datos de la worklist
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            //buscamos si hay un zpl de bolsa diferente
            prd.clave = wl.worklist;
            prd.productoCliente();

            //buscamos los datos de la linea
            estacion.id = int.Parse(Request.QueryString["ln"]);
            estacion.buscar();

            //obtnemos la etiqueta del stdPack 1
            if (prd.zplBolsa != "")
            {
                stdPack = prd.zplBolsa;
            }
            else
            {
                //si no, se toma el zpl del archivo
                using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\StdPack1.txt")))
                {
                    //obtnemos la info del archivo
                    stdPack = reader.ReadToEnd();
                }
            }

            /*****aqui va lo de excepciones***/
            Excepciones excep = new Excepciones();
            //buscamos los datos que se van a consultar
            excep.clave = wl.worklist;
            excep.claveCliente = hdCCliente.Value;
            excep.linea = int.Parse(Request.QueryString["ln"]);
            excep.obtenerExcepcion();

            if (excep.impresoraMaster != "" && excep.impresoraMaster != null)
            {
                impresora3.Value = excep.impresoraMaster;
            }

            //agregamos los datos a la plantilla
            stdPack = stdPack.Replace("@Parte", wl.worklist);
            stdPack = stdPack.Replace("@CCliente", wl.rfid);
            stdPack = stdPack.Replace("@Cliente", hdCliente.Value);
            stdPack = stdPack.Replace("@Clave", hdCliente.Value);
            if (DateTime.Now.Day < 10)
            {
                stdPack = stdPack.Replace("@DD", "0" + DateTime.Now.Day.ToString());
            }
            else
            {
                stdPack = stdPack.Replace("@DD", DateTime.Now.Day.ToString());
            }
            if (DateTime.Now.Month < 10)
            {
                stdPack = stdPack.Replace("@MM", "0" + DateTime.Now.Month.ToString());
            }
            else
            {
                stdPack = stdPack.Replace("@MM", DateTime.Now.Month.ToString());
            }

            stdPack = stdPack.Replace("@YY", DateTime.Now.Year.ToString());
            stdPack = stdPack.Replace("@yeartwo", DateTime.Now.ToString("yy"));
            stdPack = stdPack.Replace("@Hora", DateTime.Now.ToShortTimeString());
            if (lblBolsa.Text != "0")
            {
                stdPack = stdPack.Replace("@Cantidad", lblBolsa.Text);
            }
            else
            {
                stdPack = stdPack.Replace("@Cantidad", "1");
            }
            stdPack = stdPack.Replace("^PQ1,0,1,Y", "^PQ" + cantidad + ",0,1,Y");

            //imprimimos la etiqueta del stdpack
            //RawPrinterHelper.SendStringToPrinter(impresora3.Value, stdPack);

            /*Se agregan campos solicitados en plantilla de CVG stdPack*/
            stdPack = stdPack.Replace("@impresoraNombre", impresora3.Value);//Nombre de impresora 01-04-2024

            DateTime fechaNormal = DateTime.Now;
            stdPack = stdPack.Replace("@nParte", wl.worklist);
            stdPack = stdPack.Replace("@DescripcionProducto", prd.descripcion);
            stdPack = stdPack.Replace("@fechaImp", fechaNormal.ToString());
            stdPack = stdPack.Replace("@stdPack", lblSp.Text);
            string serialBox = DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.ToString("yy") + lblCaja.Text;
            stdPack = stdPack.Replace("@serialBox", serialBox);

            // 'Lado' que se imprime en la etiqueta del standar pack
            Linea linea = new Linea();
            linea.id = int.Parse(Request.QueryString["ln"]);
            linea.buscar();
            string lado = linea.lado == "derecho" ? "RH" : "LH";
            stdPack = stdPack.Replace("@ladoProducto", lado);

            user.obtenerDatosUsuario(int.Parse(Request.Cookies["app"]["id"]));
            stdPack = stdPack.Replace("@NumeroEmpleado", user.numeroEmpleado);


            /*Se agregar nueva validación para tipos de impresion 23-03-2024*/
            string nombreArchivo = "s" + wl.worklist + "-" + wl.orden + "-" + DateTime.Now.ToString("ddMMyy") + lblTotal.Text; //Asginamos nombre al archivo de impresion en caso de ocuparse
            nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");
            //Comprobamos el tipo de impresión que se tiene activado
            config.getImpresionPorZPL();
            if (config.impresionZPL)
            {
                RawPrinterHelper.SendStringToPrinter(impresora3.Value, stdPack); //mandamos a imprimir el ZPL a la impresora
            }
            else
            {
                guardarDocumentoParaImpresionStdPack(stdPack, nombreArchivo + ".DD");
            }
        }
    }

    //metodo para imprimir la etiqueta de la caja
    internal void imprimirPack(int cantidad)
    {
        if (hdCCliente.Value != "")
        {
            //obtenemos los datos de la worklist
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            string stdPack = "";

            //obtenemos la plantilla del stdpack2
            using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\StdPack2.txt")))
            {
                //obtnemos la info del archivo
                stdPack = reader.ReadToEnd();
            }

            /*****aqui va lo de excepciones***/
            Excepciones excep = new Excepciones();
            //buscamos los datos que se van a consultar
            excep.clave = wl.worklist;
            excep.claveCliente = hdCCliente.Value;
            excep.linea = int.Parse(Request.QueryString["ln"]);
            excep.obtenerExcepcion();

            if (excep.impresoraMaster != "" && excep.impresoraMaster != null)
            {
                impresoraStP.Value = excep.impresoraMaster;
            }

            //agregamos los datos a la plantilla
            stdPack = stdPack.Replace("@Cantidad", lblSp.Text);
            stdPack = stdPack.Replace("@CCliente", wl.rfid);
            //prd.clave = wl.worklist;
            //prd.productoCliente();
            //clnt.id = prd.idCliente;
            //clnt.clientes();
            stdPack = stdPack.Replace("@Cliente", hdCliente.Value);
            stdPack = stdPack.Replace("@Clave", wl.worklist);
            stdPack = stdPack.Replace("@Usuario", Request.Cookies["app"]["usuario"]);
            if (DateTime.Now.Day < 10)
            {
                stdPack = stdPack.Replace("@DD", "0" + DateTime.Now.Day.ToString());
            }
            else
            {
                stdPack = stdPack.Replace("@DD", DateTime.Now.Day.ToString());
            }
            if (DateTime.Now.Month < 10)
            {
                stdPack = stdPack.Replace("@MM", "0" + DateTime.Now.Month.ToString());
            }
            else
            {
                stdPack = stdPack.Replace("@MM", DateTime.Now.Month.ToString());
            }

            stdPack = stdPack.Replace("@YY", DateTime.Now.Year.ToString());
            stdPack = stdPack.Replace("@yeartwo", DateTime.Now.ToString("yy"));
            stdPack = stdPack.Replace("@Hora", DateTime.Now.ToShortTimeString());
            stdPack = stdPack.Replace("^PQ1,0,1,Y", "^PQ" + cantidad + ",0,1,Y");

            //imprimimos la etiqueta del stdpack
            //RawPrinterHelper.SendStringToPrinter(impresoraStP.Value, stdPack);

            /*Se agregan campos solicitados en plantilla de CVG stdPack*/
            stdPack = stdPack.Replace("@impresoraNombre", impresoraStP.Value);//Nombre de impresora 01-04-2024

            DateTime fechaNormal = DateTime.Now;
            stdPack = stdPack.Replace("@nParte", wl.worklist);
            stdPack = stdPack.Replace("@DescripcionProducto", prd.descripcion);
            stdPack = stdPack.Replace("@fechaImp", fechaNormal.ToString());
            stdPack = stdPack.Replace("@stdPack", lblSp.Text);
            string serialBox = DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + DateTime.Now.ToString("yy") + lblCaja.Text;
            stdPack = stdPack.Replace("@serialBox", serialBox);

            // 'Lado' que se imprime en la etiqueta del standar pack
            Linea linea = new Linea();
            linea.id = int.Parse(Request.QueryString["ln"]);
            linea.buscar();
            string lado = linea.lado == "derecho" ? "RH" : "LH";
            stdPack = stdPack.Replace("@ladoProducto", lado);

            user.obtenerDatosUsuario(int.Parse(Request.Cookies["app"]["id"]));
            stdPack = stdPack.Replace("@NumeroEmpleado", user.numeroEmpleado);

            /*Se agregar nueva validación para tipos de impresion 23-03-2024*/
            string nombreArchivo = "s" + wl.worklist + "-" + wl.orden + "-" + DateTime.Now.ToString("ddMMyy") + lblTotal.Text; //Asginamos nombre al archivo de impresion en caso de ocuparse
            nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");

            if (linea.lecturaStdPack)
            {
                wlDet.ActualizarPendienteImpresionLeftStdPack(int.Parse(Request.QueryString["id"]), "WAITSTDPACK");
            }

            //Comprobamos el tipo de impresión que se tiene activado
            config.getImpresionPorZPL();
            if (config.impresionZPL)
            {
                RawPrinterHelper.SendStringToPrinter(impresoraStP.Value, stdPack); //mandamos a imprimir el ZPL a la impresora
            }
            else
            {
                guardarDocumentoParaImpresionStdPack(stdPack, nombreArchivo + ".DD");
            }
        }
    }

    //metodo para imprimir el Gage
    internal void imprimirGage(int cantidad, string tipo)
    {
        string individual = "";
        //abrimos los archivos del zpl
        if (tipo == "normal")
        {
            using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\Gage.txt")))
            {
                //obtnemos la info del archivo
                individual = reader.ReadToEnd();
            }
        }
        else
        {
            using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\Gage2x.txt")))
            {
                //obtnemos la info del archivo
                individual = reader.ReadToEnd();
            }
        }
        //llenamos los datos necesarios
        individual = individual.Replace("@Gage", wl.rfid);
        individual = individual.Replace("@Clave", wl.worklist);
        individual = individual.Replace("@CCliente", wl.rfid);
        individual = individual.Replace("^PQ1,0,1,Y", "^PQ" + cantidad + ",0,1,Y");

        //imprimimos la etiqueta
        if (tipo == "normal")
        {
            //RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual);

            /*Agregamos datos de etiqueta solicitados en PLantilla de CVG 02-04-2024*/

            DateTime fechaNormal = DateTime.Now;
            if (impresoraInd.Value != null && impresoraInd.Value != "")
            {
                individual = individual.Replace("@impresoraNombre", impresoraInd.Value);//Nombre de impresora 01-04-2024
            }
            else
            {
                Linea nombreImpresora = new Linea();
                nombreImpresora.id = int.Parse(Request.QueryString["ln"]);
                nombreImpresora.buscar();
                individual = individual.Replace("@impresoraNombre", nombreImpresora.impresoraSingle);//Nombre de impresora 01-04-2024
            }

            individual = individual.Replace("@OrdenProduccion", wl.orden);
            individual = individual.Replace("@nParte", wl.worklist);
            individual = individual.Replace("@fechaImp", fechaNormal.ToString());
            individual = individual.Replace("@descripcionProducto", prd.descripcion);
            individual = individual.Replace("@numeroPieza", lblTotal.Text);

            /*Se agregar nueva validación para tipos de impresion 23-03-2024*/
            string nombreArchivo = "i" + wl.worklist + "-" + wl.orden + "-" + DateTime.Now.ToString("ddMMyy") + lblTotal.Text; //Asginamos nombre al archivo de impresion en caso de ocuparse
            nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");
            //Comprobamos el tipo de impresión que se tiene activado
            config.getImpresionPorZPL();
            if (config.impresionZPL)
            {
                RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual); //mandamos a imprimir el ZPL a la impresora
            }
            else
            {
                guardarDocumentoParaImpresion(individual, nombreArchivo + ".DD");
            }
        }
        else
        {
            //RawPrinterHelper.SendStringToPrinter(impresoraStP.Value, individual);
            /*Agregamos datos de etiqueta solicitados en PLantilla de CVG 02-04-2024*/
            DateTime fechaNormal = DateTime.Now;
            if (impresoraInd.Value != null && impresoraInd.Value != "")
            {
                individual = individual.Replace("@impresoraNombre", impresoraInd.Value);//Nombre de impresora 01-04-2024
            }
            else
            {
                Linea nombreImpresora = new Linea();
                nombreImpresora.id = int.Parse(Request.QueryString["ln"]);
                nombreImpresora.buscar();
                individual = individual.Replace("@impresoraNombre", nombreImpresora.impresoraSingle);//Nombre de impresora 01-04-2024
            }

            individual = individual.Replace("@OrdenProduccion", wl.orden);
            individual = individual.Replace("@nParte", wl.worklist);
            individual = individual.Replace("@fechaImp", fechaNormal.ToString());
            individual = individual.Replace("@@descripcionProducto", prd.descripcion);
            individual = individual.Replace("@numeroPieza", lblTotal.Text);

            /*Se agregar nueva validación para tipos de impresion 23-03-2024*/
            string nombreArchivo = "i" + wl.worklist + "-" + wl.orden + "-" + DateTime.Now.ToString("ddMMyy") + lblTotal.Text; //Asginamos nombre al archivo de impresion en caso de ocuparse
            nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");

            //Comprobamos el tipo de impresión que se tiene activado
            config.getImpresionPorZPL();
            if (config.impresionZPL)
            {
                RawPrinterHelper.SendStringToPrinter(impresoraStP.Value, individual); //mandamos a imprimir el ZPL a la impresora
            }
            else
            {
                guardarDocumentoParaImpresion(individual, nombreArchivo + ".DD");
            }
        }
    }

    //metodo para imprimir el Kit
    internal void imprimirKit(int cantidad)
    {
        string individual = string.Empty;

        //obtenemos los datos del kit
        kit.id = long.Parse(ddlKit.SelectedValue);
        kit.obtenerKit();

        //acomodamos el zpl de la etiqueta
        individual = kit.zpl;

        individual = individual.Replace("@Parte", kit.nParte);
        individual = individual.Replace("@CCliente", kit.parteCliente.ToUpper());
        if (DateTime.Now.Day < 10)
        {
            individual = individual.Replace("@DD", "0" + DateTime.Now.Day.ToString());
        }
        else
        {
            individual = individual.Replace("@DD", DateTime.Now.Day.ToString());
        }
        if (DateTime.Now.Month < 10)
        {
            individual = individual.Replace("@MM", "0" + DateTime.Now.Month.ToString());
        }
        else
        {
            individual = individual.Replace("@MM", DateTime.Now.Month.ToString());
        }
        individual = individual.Replace("@YY", DateTime.Now.Year.ToString());
        individual = individual.Replace("@yeartwo", DateTime.Now.ToString("yy"));
        individual = individual.Replace("@AY", DateTime.Now.Year.ToString().Substring(2));
        individual = individual.Replace("^PQ1,0,1,Y", "^PQ" + txtCantidad.Text + ",0,1,Y");

        //imprimimos en la impresora
        //RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual);

        /*Agregamos datos de etiqueta solicitados en PLantilla de CVG 02-04-2024*/
        DateTime fechaNormal = DateTime.Now;
        if (impresoraInd.Value != null && impresoraInd.Value != "")
        {
            individual = individual.Replace("@impresoraNombre", impresoraInd.Value);//Nombre de impresora 01-04-2024
        }
        else
        {
            Linea nombreImpresora = new Linea();
            nombreImpresora.id = int.Parse(Request.QueryString["ln"]);
            nombreImpresora.buscar();
            individual = individual.Replace("@impresoraNombre", nombreImpresora.impresoraSingle);//Nombre de impresora 01-04-2024
        }

        individual = individual.Replace("@OrdenProduccion", wl.orden);
        individual = individual.Replace("@nParte", wl.worklist);
        individual = individual.Replace("@fechaImp", fechaNormal.ToString());
        individual = individual.Replace("@descripcionProducto", prd.descripcion);
        individual = individual.Replace("@numeroPieza", lblTotal.Text);

        /*Se agregar nueva validación para tipos de impresion 23-03-2024*/
        string nombreArchivo = "i" + wl.worklist + "-" + wl.orden + "-" + DateTime.Now.ToString("ddMMyy") + lblTotal.Text; //Asginamos nombre al archivo de impresion en caso de ocuparse
        nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");
        //Comprobamos el tipo de impresión que se tiene activado
        config.getImpresionPorZPL();
        if (config.impresionZPL)
        {
            RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual); //mandamos a imprimir el ZPL a la impresora
        }
        else
        {
            guardarDocumentoParaImpresion(individual, nombreArchivo + ".DD");
        }
    }

    #endregion

    //metodo para mostrar los archivos de la carpeta de 
    internal string listaAlertas(string nparte)
    {
        Sistema conf = new Sistema();
        conf.buscar();
        string datos = "";
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        if (estacion.alerta)
        {
            datos = "<table class='table table-hover table - bordered table - condensed'>";
            //buscamos los archivos del nparte
            string[] datos1 = null;
            string ruta = "";
            List<string> alertas = new List<string>();

            //validamos que exista la carpeta
            if (Directory.Exists(Server.MapPath(conf.alertas) + @"/" + nparte + "/Interna/"))
            {
                //obtenemos los datos de las alertas internas del numero de parte
                datos1 = Directory.GetFiles(Server.MapPath(conf.alertas) + @"/" + nparte + "/Interna/");
                //obtenemos los nombres de los archivos internos
                for (int i = 0; i < datos1.Length; i++)
                {
                    alertas.Add(datos1[i]);
                }
            }
            if (Directory.Exists(Server.MapPath(conf.alertas) + @"/" + nparte + "/Externa/"))
            {
                //obtenemos los datos de las alertas externas del numero de parte
                datos1 = Directory.GetFiles(Server.MapPath(conf.alertas) + @"/" + nparte + "/Externa/");
                //obtenemos los nombres de los archivos internos
                for (int i = 0; i < datos1.Length; i++)
                {
                    alertas.Add(datos1[i]);
                }
            }
            //recorremos la lista
            for (int i = 0; i < alertas.Count; i++)
            {
                ruta = conf.alertas + @"/" + alertas[i].Replace(Server.MapPath(conf.alertas), "");

                datos += @"<tr class='";
                if (alertas[i].Contains("Interna"))
                {
                    datos += @"alert alert-danger";
                }
                else
                {
                    if (alertas[i].Contains("Externa"))
                    {
                        datos += @"alert alert-warning";
                    }
                }
                datos += @"'>";
                datos += @"<td class='text-left'><a href='javascript:mostrarAlerta(""" + ruta + "\")'>";
                datos += @"<i class=' fa fa-exclamation-circle'></i>&nbsp;";
                datos += ruta.Replace(conf.alertas + @"//" + nparte + @"/Interna/", "").Replace(conf.alertas + @"//" + nparte + @"/Externa/", "") + "</td>";
            }
            datos += @"</tr></table>";
        }
        return datos;
    }



    /***************************************
     *        Metodo login calidad por QR
     ***************************************/
    protected void btnQR_Click(object sender, EventArgs e)
    {
        // Obtenemos el usuario mediante el QR
        user.qr = TextQR.Text;
        bool usuarioEncontrado = user.obtenerUsuarioByQR();
        bool usuarioEsOperador = user.ValidarUsuarioEsOperadorByQR(user.qr);

        lblErrorQR.Text = string.Empty;

        if (!usuarioEncontrado)
        {
            // Usuario no encontrado
            lblErrorQR.Text = string.Format("Usuario no encontrado: {0}", TextQR.Text);
            ResetQRInput();
            return;
        }

        if (usuarioEsOperador)
        {
            // Usuario sin permisos
            lblErrorQR.Text = string.Format("Usuario sin permisos: {0}", TextQR.Text);
            ResetQRInput();
            return;
        }

        // Código adicional si el usuario es válido y tiene permisos
        ProcesarUsuarioValido();
    }

    // Se utilizó JavaScript para el enfoque debido a que no se alcanzaba a hacer el enfoque mientras se renderizaba la página.
    // Se aplica el delay con JavaScript porque con C# se duerme toda la página.
    private void ResetQRInput(double delayInSeconds = 0.5)
    {
        if (TextQR == null) return; // Validar el control

        TextQR.Text = string.Empty;

        // Convertir el delay de segundos a milisegundos
        int delayInMilliseconds = (int)(delayInSeconds * 1000);

        // Registrar un script para aplicar el enfoque con un retraso
        string script = string.Format(
            "setTimeout(function() {{ document.getElementById('{0}').focus(); }}, {1});",
            TextQR.ClientID,
            delayInMilliseconds
        );

        ScriptManager.RegisterStartupScript(this, GetType(), "FocusWithDelay", script, true);
    }

    // Fin del Metodo login calidad por QR




    private void ProcesarUsuarioValido()
    {
        //validamos si es por huella o calidad
        int temp = 0;
        if (int.TryParse(hdLectura.Value, out temp))
        {
            //si es por etiqueta
            //actualizamos el campo del usuario que aprueba
            wl.autoriza = user.id;
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.modificarLectura();

            //insertamos suceso de login
            Utilerias.insertarSuceso("Acceso Calidad QR", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                "Aprobacion de Continuar la WorkList con etiqueta erronea", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text));

            //actualizamos el log de error de etiqueta
            registro.id = long.Parse(hdLectura.Value);
            registro.autorizaLectura = wl.autoriza;
            registro.modifcarLectura();

            //validamos si ya fue autorizada la wl
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            //reimprimimos la etiqueta
            imprimirIndividual(1, false, false);

            //quitamos el modal del login
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myQR').modal('hide');", true);
            //limpiamos los campos del modal
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css00", "limpiarLectura();", true);
            //recargamos la pagina
            //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
        }
        else
        {
            //si es por calidad hacemos lo siguiente
            //actualizamos el campo del usuario de calidad
            wl.autoriza = user.id;
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.modificarAutoriza();

            //agregamos un evento
            //insertamos en la tabla de sucesos
            Utilerias.insertarSuceso("Acceso Calidad QR", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                "Modificación de StdPack y Lote de la WorkList", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                lblWL.Text, int.Parse(lblSp.Text));

            //cerramos el modal y abrimos el modal para pedir la información
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myQR').modal('hide');", true);
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "lote", "$('#myLote').modal('show');", true);
        }
    }



    protected void btnQR_Click1(object sender, EventArgs e)
    {

        //Obtenemos el usuario mediante el QR
        user.qr = TextQR1.Text;
        if (user.obtenerUsuarioByQR() == true)
        {
            //validamos si es por huella o calidad
            int temp = 0;
            if (int.TryParse(hdLectura.Value, out temp))
            {
                //si es por etiqueta
                //actualizamos el campo del usuario que aprueba
                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarLectura();

                //insertamos suceso de login
                Utilerias.insertarSuceso("Acceso Calidad QR", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                    "Aprobacion de Continuar la WorkList con etiqueta erronea", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //actualizamos el log de error de etiqueta
                registro.id = long.Parse(hdLectura.Value);
                registro.autorizaLectura = wl.autoriza;
                registro.modifcarLectura();

                //validamos si ya fue autorizada la wl
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                //reimprimimos la etiqueta
                imprimirIndividual(1, false, false);

                //quitamos el modal del login
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myQR1').modal('hide');", true);
                //limpiamos los campos del modal
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css00", "limpiarLectura();", true);
                //recargamos la pagina
                //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //si es por calidad hacemos lo siguiente
                //actualizamos el campo del usuario de calidad
                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarAutoriza();

                //agregamos un evento
                //insertamos en la tabla de sucesos
                Utilerias.insertarSuceso("Acceso Calidad QR", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                    "Modificación de StdPack y Lote de la WorkList", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //cerramos el modal y abrimos el modal para pedir la información
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myQR').modal('hide');", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "lote", "$('#myReImp').modal('show');", true);
            }
        }
        else
        {
            //enviamos mensaje de error
            TextQR1.Text = "";
            TextQR1.Focus();
            lblErrorQR1.Text = "Usuario no encontrado, intenta de nuevo !";
        }
    }

    //Metodo login calidad por QR2
    protected void btnQR_Click2(object sender, EventArgs e)
    {
        //Obtenemos el usuario mediante el QR
        user.qr = TextBox1.Text;
        if (user.obtenerUsuarioByQR() == true)
        {
            //validamos si es por huella o calidad
            int temp = 0;
            if (int.TryParse(hdLectura.Value, out temp))
            {
                //si es por etiqueta
                //actualizamos el campo del usuario que aprueba
                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarLectura();

                //insertamos suceso de login
                Utilerias.insertarSuceso("Acceso Calidad QR", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                    "Aprobacion de Continuar la WorkList con etiqueta erronea", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //actualizamos el log de error de etiqueta
                registro.id = long.Parse(hdLectura.Value);
                registro.autorizaLectura = wl.autoriza;
                registro.modifcarLectura();

                //validamos si ya fue autorizada la wl
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                //reimprimimos la etiqueta
                imprimirIndividual(1, false, false);

                //quitamos el modal del login
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "loginx", "$('#myQR2').modal('hide');", true);
                //limpiamos los campos del modal
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "css00", "limpiarLectura();", true);
                //recargamos la pagina
                //Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //si es por calidad hacemos lo siguiente
                //actualizamos el campo del usuario de calidad
                wl.autoriza = user.id;
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.modificarAutoriza();

                //agregamos un evento
                //insertamos en la tabla de sucesos
                Utilerias.insertarSuceso("Acceso Calidad QR", wl.autoriza, int.Parse(Request.QueryString["ln"]),
                    "Modificación de StdPack y Lote de la WorkList", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    lblWL.Text, int.Parse(lblSp.Text));

                //cerramos el modal y abrimos el modal para pedir la información
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myQR2').modal('hide');", true);
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "lote", "$('#myLote').modal('show');", true);
            }
        }
        else
        {
            //enviamos mensaje de error
            Label1.Text = "Usuario no encontrado, intenta de nuevo !";
            TextBox1.Text = "";
            TextBox1.Focus();
        }
    }

    //Metodo para guardar documento para impresion por servidor
    internal void guardarDocumentoParaImpresion(string contenido, string nombreArchivo)
    {
        config.buscarConfiguracionesImpresión();
        // Ruta de la carpeta donde quieres guardar el archivo
        //string rutaCarpeta = Server.MapPath("~/impresiones"); // Especifica la ruta de la carpeta deseada
        string rutaCarpeta = config.pathCarpetaImpresiones;
        // Ruta completa del archivo
        string rutaArchivo = Path.Combine(rutaCarpeta, nombreArchivo);
        try
        {
            // Guardar el string en el archivo
            File.WriteAllText(rutaArchivo, contenido);
            //guardamos logImpresiones
            guardarLogImpresiones(rutaArchivo, "ARCHIVO", "NA");


            // Mostrar un mensaje de éxito
            Response.Write("El archivo se ha guardado correctamente.");
        }
        catch (Exception ex)
        {
            // Mostrar un mensaje de error en caso de que falle la escritura en el archivo
            Response.Write("Error al guardar el archivo: " + ex.Message);
        }
    }
    //Metodo para guardar el log de imprsiones
    internal void guardarLogImpresiones(string rutaArchivo, string tipoImpresion, string datoZpl)
    {
        // Convertir el archivo a base64
        byte[] archivoBytes = File.ReadAllBytes(rutaArchivo);
        string archivoBase64 = Convert.ToBase64String(archivoBytes);
        Utilerias.insertarLogImpresiones(wl.id, wl.worklist, wl.orden, tipoImpresion, archivoBase64, datoZpl, wl.idusuario, estacion.id);

    }

    //Metodo para guardar el log de reporteo ERP
    internal void guardarLogReporteoERP(string rutaArchivo, string tipoImpresion, string datoZpl)
    {
        // Convertir el archivo a base64
        byte[] archivoBytes = File.ReadAllBytes(rutaArchivo);
        string archivoBase64 = Convert.ToBase64String(archivoBytes);
        //Cambiar por log de tabla log reporte de ERP
        // Utilerias.insertarLogImpresiones(wl.id, wl.worklist, wl.orden, tipoImpresion, archivoBase64, datoZpl, wl.idusuario, estacion.id);

    }

    private void setTextoBtnSwichModoLectura(int idLinea)
    {
        bool esPLC = estacion.ConteoPLCActivo(idLinea);
        btnSwichModoLectura.Text = (esPLC ? "Activar Lectura Manual" : "Activar Lectura PLC");
    }

protected void btnSwichModoLectura_Click(object sender, EventArgs e)
{
    string idWorkList = Request.QueryString["id"];
    string idLineaStr = Request.QueryString["ln"];

    int idLinea = int.Parse(idLineaStr);  // asumes válido
    estacion.AlternarConteoPLC(idLinea);

    // Redirige sin lanzar ThreadAbortException:
    Response.Redirect("Principal.aspx?id=" + idWorkList + "&ln=" + idLineaStr, false);
    Context.ApplicationInstance.CompleteRequest();
}



internal void ConsultarBDPLC()
{
    try
    {
        long idWorkList = long.Parse(Request.QueryString["id"]);
        int idLinea = int.Parse(Request.QueryString["ln"]);
        string machineName = cPlc.ObtenerMachineNamePorIdLinea(idLinea);

        // 🔄 Verificar conexiones PLC configuradas para esta línea en cada ciclo
        try
        {
            DataTable dtConexiones = estacion.CargarConexionesPLC(idLinea);

            if (dtConexiones != null && dtConexiones.Rows.Count > 0)
            {
                rptPLCConexiones.DataSource = dtConexiones;
                rptPLCConexiones.DataBind();

                panelPLCConexiones.Visible = true;
                lblSinConexiones.Visible = false;
            }
            else
            {
                rptPLCConexiones.DataSource = null;
                rptPLCConexiones.DataBind();

                panelPLCConexiones.Visible = true;   // mostramos el panel con mensaje
                lblSinConexiones.Visible = true;
            }
        }
        catch
        {
            // Si algo sale mal al consultar/ping, ocultamos el panel y seguimos normal con el PLC
            panelPLCConexiones.Visible = false;
        }

        if (!estacion.conteoPLC)
        {
            Response.Redirect("Principal.aspx?id=" + idWorkList + "&ln=" + idLinea);
        }

        // ✅ Conteo de “golpes con error” (status = 'FALTA CONFIGURACION' o 'SIN DATOS') para la machineName, variablePLC y la WL actual
        int conteoErrores = cPlc.ContarRegistrosConError(machineName, estacion.variablePLC, idWorkList);
        lblConteoErrores.Text = conteoErrores.ToString();

        // ✅ Mostrar/Ocultar y setear URL del botón "Recuperar Golpes Perdidos"
        if (lnkRecuperarGolpes != null)
        {
            if (conteoErrores > 0)
            {
                // Mostrar y asignar URL
                lnkRecuperarGolpes.Visible = true;
                string destino = string.Format("../Aplicacion/Apendices/RecuperarGolpes.aspx?id={0}&ln={1}&variablePlc={2}", idWorkList, idLinea, estacion.variablePLC);
                lnkRecuperarGolpes.NavigateUrl = destino;

                // Fallback visual por si el control está fuera del UpdatePanel
                ScriptManager.RegisterStartupScript(
                    this, GetType(), "showRecuperarGolpes",
                    "$('#" + lnkRecuperarGolpes.ClientID + "').show();", true);
            }
            else
            {
                // Ocultar y limpiar URL
                lnkRecuperarGolpes.Visible = false;
                lnkRecuperarGolpes.NavigateUrl = string.Empty;

                // Fallback visual por si el control está fuera del UpdatePanel
                ScriptManager.RegisterStartupScript(
                    this, GetType(), "hideRecuperarGolpes",
                    "$('#" + lnkRecuperarGolpes.ClientID + "').hide();", true);
            }
        }

        // ✅ Consulta del registro pendiente en PLC (ya filtra por status = 'CORRECTO')
        DataTable dtRegistroEnPlc = cPlc.GetRegistroPlcPendiente(estacion.variablePLC, idWorkList, machineName);

        if (dtRegistroEnPlc.Rows.Count > 0)
        {
            string statusText = Convert.ToString(dtRegistroEnPlc.Rows[0]["status"] ?? string.Empty).Trim();
            bool esCorrecto = string.Equals(statusText, "CORRECTO", StringComparison.OrdinalIgnoreCase);

            long idRegistroPlc = Convert.ToInt64(dtRegistroEnPlc.Rows[0]["id"]);

            if (esCorrecto)
            {
                // Señal válida → cerrar modal y seguir flujo
                Timer5.Enabled = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalPLC').modal('hide');", true);

                if (!estacion.validacionPresencia && !estacion.lecturaEscaner)
                {
                    modalMostrado.Value = "modallLecturaEtiqueta";
                    wl.id = idWorkList;
                    wl.obtenerWl();
                    // 1. Configuramos la clave del producto para la búsqueda
                    prd.clave = wl.worklist;
                    
                    // 2. Validamos la bandera correctamente (ahora sin depender de WorkListDet)
                    prd.validarImpresionPorCavidad();

                    int cantidadBatch = 1; // Por defecto 1

                    if (prd.impresionPorCavidad)
                    {
                        // Solo si es TRUE calculamos la cavidad (ej. 4)
                        cantidadBatch = CalcularCantidadEtiquetasPorMolde(wl.worklist);
                    }
                    ProcesarImpresionEtiquetas(false, wl.estacion, wl.orden, cantidadBatch);
                }

                if (estacion.validacionPresencia)
                {
                    modalMostrado.Value = "modalSensor2";
                    banderaPresencia = 1;
                    SensoresActivos(banderaPresencia);
                }

                if (estacion.lecturaEscaner)
                {
                    modalMostrado.Value = "myLeerCodigo";

                    if (Request.QueryString["leido"] == null)
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#myLeerCodigo').modal('show');", true);
                        txtLeerCodigo.Text = "";
                        txtLeerCodigo.Focus();
                    }
                }

                cPlc.UpdateEstatusImpresionById("IMPRESO", idRegistroPlc, idWorkList);

                if (EsStdPackCompletaOFinal())
                {
                    // Calcular datos para reconstruir el nombre del archivo
                    wl.id = idWorkList; 
                    wl.obtenerWl(); // Aseguramos tener datos frescos
                    
                    // Usamos la misma lógica de fecha que 'imprimirStdPack'
                    int ajuste = claseConfiguracion.obtenerAjusteDeHoras();
                    DateTime fechaAjustada = DateTime.Now.AddHours(ajuste);
                    
                    // Calcular numero de caja actual
                    int totalPiezas = wlDet.ContarPiezasBuenas(idWorkList); // Usamos el conteo real
                    int stdPack = wl.stdPack > 0 ? wl.stdPack : 1;
                    int numCaja = (int)Math.Ceiling((double)totalPiezas / stdPack);
                    
                    // Generar nombre de archivo esperado: s + Parte + - + Orden + - + Fecha + Caja
                    // Formato fecha: ddMMyy (según tu método imprimirStdPack)
                    string serialNumber = fechaAjustada.ToString("ddMMyy") + numCaja.ToString();
                    string nombreArchivoEsperado = "s" + wl.worklist + "-" + wl.orden + "-" + serialNumber + ".DD";
                    
                    // Limpieza de caracteres prohibidos (igual que en tu metodo original)
                    nombreArchivoEsperado = nombreArchivoEsperado.Replace(":", "--").Replace("/", "--");

                    // Verificar existencia
                    ArchivosZPL zplValidador = new ArchivosZPL();
                    bool yaExiste = zplValidador.ExisteArchivoPorNombre(nombreArchivoEsperado);

                    if (!yaExiste)
                    {
                        // NO existe, entonces imprimimos
                        imprimirStdPack(1, "ConsultarBDPLC");
                    }
                }

                Response.Redirect("Principal.aspx?id=" + idWorkList + "&ln=" + idLinea);
            }
            else
            {
                // No es 'CORRECTO' → mantenemos el modal abierto
                Timer5.Enabled = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#modalPLC').modal('show');", true);
                Timer5.Enabled = true;
            }
        }
        else
        {
            // No hay lectura pendiente → informativo con último suceso validado
            DataRow suceso = cPlc.ObtenerSucesoPorLineaYWL(idLinea, (int)idWorkList);

            if (suceso != null)
            {
                string descripcion = suceso["Descripcion"].ToString();
                infoModalPLC.InnerText = "Último suceso: " + descripcion;
            }
            else
            {
                // Estado inicial (spinner + texto)
                infoModalPLC.InnerText = "Obteniendo datos...";
                spinnerPLC.Style["display"] = "block";
            }

            // Mantener visible el modal
            Timer5.Enabled = false;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#modalPLC').modal('show');", true);
            Timer5.Enabled = true;
        }
    }
    catch (Exception ex)
    {
        string mensajeAlerta = "Se produjo un error: " + ex.Message + " En la función ConsultarBDPLC";
        mensajeAlerta = mensajeAlerta.Replace("'", "\\'");
        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('" + mensajeAlerta + "');", true);
    }
}

private int CalcularCantidadEtiquetasPorMolde(string nParte)
{
    // 1. Obtener el string crudo de la BD (Ej: "2+2" o "4")
    Producto prodTemp = new Producto();
    string cavidadRaw = prodTemp.ObtenerCavidadMolde(nParte);

    // 2. Limpieza y Lógica del "+"
    if (string.IsNullOrEmpty(cavidadRaw)) return 1;
    cavidadRaw = cavidadRaw.Trim();

    if (cavidadRaw.Contains("+"))
    {
        string[] partes = cavidadRaw.Split('+');
        if (partes.Length > 0)
        {
            cavidadRaw = partes[0].Trim(); // Tomamos el primer número (el N de N+N)
        }
    }

    // 3. Convertir a entero
    int cantidadFinal = 1;
    if (!int.TryParse(cavidadRaw, out cantidadFinal))
    {
        cantidadFinal = 1; // Si falla la conversión, default a 1
    }

    return (cantidadFinal > 0) ? cantidadFinal : 1;
}

    protected void Timer5_Tick(object sender, EventArgs e)
    {
        ConsultarBDPLC();
    }

    internal void guardarDocumentoParaERP(string contenido, string nombreArchivo)
    {
        config.buscarConfiguracionesERP();
        // Ruta de la carpeta donde quieres guardar el archivo
        string rutaCarpeta = config.pathERPTemporal;
        //string rutaCarpeta = Server.MapPath("~/reporteoAuxERP/"); ;
        // Ruta completa del archivo
        string rutaArchivo = Path.Combine(rutaCarpeta, nombreArchivo);
        try
        {
            // Guardar el string en el archivo
            File.WriteAllText(rutaArchivo, contenido + Environment.NewLine);
            //guardamos logReporteadorERP
            // guardarLogImpresiones(rutaArchivo, "ARCHIVO", "NA");


            // Mostrar un mensaje de éxito
            Response.Write("El archivo se ha guardado correctamente.");
        }
        catch (Exception ex)
        {
            // Mostrar un mensaje de error en caso de que falle la escritura en el archivo
            Response.Write("Error al guardar el archivo: " + ex.Message);
        }
    }

    internal string obtenerTemplateERP()
    {
        string templateERP = "";
        //obtenemos el zpl de la etiqueta individual
        using (StreamReader reader = new StreamReader(Server.MapPath(@"templates\individualReportERP.txt")))
        {
            //obtnemos la info del archivo
            templateERP = reader.ReadToEnd();
        }

        return templateERP;
    }

    internal void enviarArchivoParaERP()
    {
        Timer6.Enabled = false;
        //buscamos los datos del worklist
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();
        config.buscarConfiguracionesERP();
        // Ruta de la carpeta donde se encuentra el archivo
        string rutaCarpeta = config.pathERPTemporal;

        // NOMBRE PARA ARCHIVO ERP
        Ordenes ordenesParaNombre = new Ordenes();
        DataTable ordenesNombre = ordenesParaNombre.BuscarOrdenes(wl.orden);

        string fecha = DateTime.Now.ToString("yyyyMMdd");
        string nombreArchivoERP = "BNScan_" + wl.orden + "_" + fecha + ".txt";


        //string rutaCarpeta = Server.MapPath("~/reporteoAuxERP/"); ;
        // Ruta completa del archivo
        string rutaArchivo = Path.Combine(rutaCarpeta, nombreArchivoERP);
        // Ruta donde se movera el archivo
        string destinoERP = config.pathERP;
        string nuevoPath = "";
        bool existeArchivo = File.Exists(rutaArchivo);
        try
        {
            nuevoPath = Path.Combine(destinoERP, nombreArchivoERP);

            // Crear la carpeta de destino si no existe
            if (!Directory.Exists(destinoERP))
            {
                Directory.CreateDirectory(destinoERP);
            }

            // Mover el archivo
            File.Move(rutaArchivo, nuevoPath);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalReporteoERP').modal('hide');", true);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalReporteoERP').modal('hide');", true);
        }
        catch (Exception ex)
        {
            // Mostrar un mensaje de error en caso de que falle la escritura en el archivo
            string mensajeAlerta = "Se produjo un error: " + ex.Message + "En el ultimo catch de enviar archivo para erp";
            Response.Write("Error al enviar el archivo: " + ex.Message + rutaArchivo + nuevoPath);
            LabeReporteoERP.Text = ex.Message.ToString() + ex.Message + rutaArchivo + nuevoPath;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalReporteoERP').modal('hide');", true);
        }
    }

    protected void Timer6_Tick(object sender, EventArgs e)
    {
        try
        {
            enviarArchivoParaERP();
        }
        catch (Exception ex)
        {
            // Registrar el error, por ejemplo en un label o log
            LabeReporteoERP.Text = "Error:" + ex.Message;
        }
        finally
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalReporteoERP').modal('hide');", true);
        }
    }

    internal void SensoresActivos(int banderaPresencia)
    {
        // Validamos variable leido, por si tenía validación de lectura de código activada
        if (Request.QueryString["leido"] == "SI" || banderaPresencia == 1)
        {
            // Modal código antes de fixture
            if (estacion.autorizacionPP)
            {
                if (lblTotal.Text != "0")
                {
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#modalSensor2').modal('show');", true);
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#modalSensor2').modal('show');", true);
            }
            // Deshabilitar esta función para que no inicie los servicios de TCPIP cuando se muestre la modal
            // StartServer();

            // lecturaPresencia.Text = "";
            // lecturaPresencia.Focus();
        }
    }


    protected void BtnImprimir_Click(object sender, EventArgs e)
    {
        modalMostrado.Value = "modalSensor2";
        if (estacion.lecturaEscaner)
        {
            modalMostrado.Value = "myLeerCodigo";
            /*VALIDACION DE ESCANER */
            //Mostrar modal solo si el checkbox(Leer codigo) Tiene el valor de "SI" y tambien ya no volver a mostrar si cuando el valor de leido en la URL tambien sea diferente a vacio
            if (Request.QueryString["leido"] == null)
            {
                //Modal codigo antes de fixure
                ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#myLeerCodigo').modal('show');", true);
                txtLeerCodigo.Text = "";
                txtLeerCodigo.Focus();
            }
            /*VALIDACION DE ESCANER */
        }
        else
        {
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();
            agregarAWl(false, wl.estacion, wl.orden);
        }
    }

    public void SepararString(string input, out string worklistEscaneado, out string ordenEscaneado, out string piezaEscaneado)
    {
        if (pruebas)
        {
            // CODIGO PARA HACER PRUEBAS
            string[] partes = input.Split('-');

            if (partes.Length != 3)
            {
                throw new ArgumentException("El formato es incorrecto" + input);
            }

            if (partes[2][0] != 'P')
            {
                throw new ArgumentException("El formato es incorrecto" + input);
            }

            worklistEscaneado = partes[0].Replace("'", "-");
            ordenEscaneado = partes[1];
            piezaEscaneado = partes[2].Substring(1);
            if (piezaEscaneado == null || piezaEscaneado == "")
            {
                piezaEscaneado = "0";
            }
        }
        else
        {
            // CODIGO PARA PRODUCCION
            string[] partes = input.Split('/');

            if (partes.Length != 3)
            {
                throw new ArgumentException("El formato de entrada es incorrecto.");
            }

            worklistEscaneado = partes[0];
            ordenEscaneado = partes[1];
            piezaEscaneado = partes[2].Substring(1);
            if (piezaEscaneado == null || piezaEscaneado == "")
            {
                piezaEscaneado = "0";
            }
        }
    }

    protected void LeerCodigoEscaneado(object sender, EventArgs e)
    {
        // Limpieza inicial de la interfaz
        ScriptManager.RegisterStartupScript(this, this.GetType(), "hideModal", "$('#modalImprimir').modal('hide');", true);
        modalMostrado.Value = "modallLecturaEtiqueta";
        
        // Recargar datos de la WorkList actual
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        // 1. Validar entrada vacía
        if (string.IsNullOrEmpty(txtimpresoEscaneado.Text))
        {
            Utilerias.insertarSuceso("Codigo escaneado", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
            txtimpresoEscaneado.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
            wl.orden, int.Parse(lblSp.Text));
            
            RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", "Escanee un codigo nuevamente.");
            return;
        }

        // 2. RAMIFICACIÓN PRINCIPAL: ¿Es Estación FTQ?
        if (estacion.ftq)
        {
            // ---------------------------------------------------------
            // LÓGICA FTQ (Fast Track Quality)
            // ---------------------------------------------------------
            string worklistEscaneado, ordenEscaneado, piezaEscaneado;
            try
            {
                SepararString(txtimpresoEscaneado.Text, out worklistEscaneado, out ordenEscaneado, out piezaEscaneado);
            }
            catch (ArgumentException ex)
            {
                Utilerias.insertarSuceso("Codigo escaneado", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                txtimpresoEscaneado.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                wl.orden, int.Parse(lblSp.Text));
                RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", ex.Message);
                return;
            }

            // Normalización del número de pieza
            int piezaActual;
            if (string.IsNullOrEmpty(piezaEscaneado) || !int.TryParse(piezaEscaneado, out piezaActual))
            {
                piezaActual = 0;
            }
            piezaEscaneado = piezaActual.ToString();

            // --- VALIDACIÓN DE SECUENCIA (FTQ) ---
            // Verificamos si existe alguna etiqueta ANTERIOR pendiente antes de procesar esta
            int pendienteAnterior = wlDet.ObtenerPendienteAnterior(wl.id, piezaActual);
            if (pendienteAnterior > 0)
            {
                Utilerias.insertarSuceso("Error de Secuencia", int.Parse(Request.Cookies["app"]["id"]), 
                    int.Parse(Request.QueryString["ln"]),
                    "Intento validar " + piezaActual + " pero falta la " + pendienteAnterior, 
                    Utilerias.turno(), wl.id, wl.orden, int.Parse(lblSp.Text));

                RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", 
                    "Validar primero consecutivo #" + pendienteAnterior);
                return; 
            }
            // -------------------------------------

            // Validación de Duplicados (Scrap)
            LogScrap lgs = new LogScrap();
            bool existe = lgs.BuscarConsecutivo(piezaActual, long.Parse(Request.QueryString["id"]), ordenEscaneado);
            
            if (existe)
            {
                // Registrar intento duplicado en LogScrap
                DataTable dtDuplicada = lgs.obtenerEtiquetaDuplicada(piezaActual, ordenEscaneado, wl.id);
                if (dtDuplicada.Rows.Count > 0)
                {
                    DataRow row = dtDuplicada.Rows[0];
                    LogScrap lgScrapDuplicado = new LogScrap();
                    lgScrapDuplicado.idScrap = Convert.ToInt32(row["idScrap"]);
                    lgScrapDuplicado.consecutivo = Convert.ToInt32(row["consecutivo"]);
                    lgScrapDuplicado.tipo = "Duplicado";
                    lgScrapDuplicado.idUsuario = int.Parse(Request.Cookies["app"]["id"]);
                    lgScrapDuplicado.estacion = Convert.ToInt32(row["estacion"]);
                    lgScrapDuplicado.turno = Convert.ToInt32(row["turno"]);
                    lgScrapDuplicado.idWl = Convert.ToInt64(row["idWl"]);
                    lgScrapDuplicado.orden = wl.orden;
                    lgScrapDuplicado.insertar();
                }

                Utilerias.insertarSuceso("Codigo escaneado duplicado", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                txtimpresoEscaneado.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                wl.orden, int.Parse(lblSp.Text));
                
                RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", "El codigo ya esta leido.");
                return;
            }

            // Búsqueda final y validación
            DataTable dt = wlDet.LecturaConsecutiva(ordenEscaneado, estacion.id, worklistEscaneado, piezaActual, wl.id);

            if (dt.Rows.Count > 0)
            {
                EtiquetaImpresa(dt, piezaActual);
            }
            else
            {
                Utilerias.insertarSuceso("Codigo escaneado", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                txtimpresoEscaneado.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                wl.orden, int.Parse(lblSp.Text));
                RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", "Código no encontrado.");
            }
        }
        else
        {
            // ---------------------------------------------------------
            // LÓGICA ESTÁNDAR (NO FTQ) - FLUJO COMÚN
            // ---------------------------------------------------------
            
            // A. DETECCIÓN DE CÓDIGO DE FALLA (SCRAP)
            string etiquetaEscaneada = txtimpresoEscaneado.Text;
            Scrap scrapAux = new Scrap();
            DataTable dtScrap = scrapAux.BuscarScrap(etiquetaEscaneada);

            if (dtScrap.Rows.Count > 0)
            {
                // Buscamos cuál es la siguiente etiqueta disponible (FIFO) que se convertirá en Scrap
                int consecutivoParaScrap = wlDet.ObtenerSiguientePendiente(wl.id);

                // Validación de seguridad: Solo procedemos si encontramos una pieza pendiente
                if (consecutivoParaScrap > 0)
                {
                    // PROCESO DE SCRAP:
                    // 1. Marcamos la SIGUIENTE etiqueta pendiente (FIFO) como 'WAITSCRAP'
                    wlDet.ActualizarSiguientePendienteAScrap(int.Parse(Request.QueryString["id"]), "WAITSCRAP", etiquetaEscaneada);

                    // 2. Preparamos reposición usando el consecutivo que acabamos de obtener (NO wlDet.consecutivo)
                    GuardarScrapNueva(consecutivoParaScrap); 
                    
                    codigoScrapEscaneado.Value = etiquetaEscaneada; 

                    // 3. Abrimos el modal rojo
                    modalMostrado.Value = "modalEtiquetaScrap";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#modalEtiquetaScrap').modal('show');", true);
                    
                    txtEtiquetaAScrap.Text = "";
                    txtEtiquetaAScrap.Focus();
                }
                else
                {
                    // Si devuelve 0, significa que no hay etiquetas PENDIENTES para scrapear (algo raro en el flujo)
                    Utilerias.insertarSuceso("Error Scrap", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                        "Intento de scrap pero no hay etiquetas pendientes.", Utilerias.turno(), wl.id, wl.orden, 0);
                    
                    RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", "No hay etiquetas pendientes para rechazar.");
                }
            }
            else
            {
                // B. PROCESAMIENTO DE ETIQUETA NORMAL
                char signo = pruebas ? '-' : '/';
                string[] partes = txtimpresoEscaneado.Text.Split(signo);

                if (partes.Length != 3)
                {
                    Utilerias.insertarSuceso("Codigo escaneado", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                    txtimpresoEscaneado.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    wl.orden, int.Parse(lblSp.Text));
                    
                    string msgError = "El formato de entrada es incorrecto." + (pruebas ? "Probando" : "");
                    RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", msgError);
                    return;
                }

                string worklistEscaneado = pruebas ? partes[0].Replace("'", "-") : partes[0];
                string ordenEscaneado = partes[1];
                string piezaString = partes[2].Substring(1); // Quitamos la 'P' inicial (ej: P10 -> 10)

                int piezaActual;
                if (string.IsNullOrEmpty(piezaString) || !int.TryParse(piezaString, out piezaActual))
                {
                    piezaActual = 0;
                }

                // --- VALIDACIÓN DE SECUENCIA (ESTÁNDAR) ---
                // Verifica que no se esté saltando etiquetas (ej: escanear la 10 cuando falta la 9)
                int pendienteAnterior = wlDet.ObtenerPendienteAnterior(wl.id, piezaActual);
                if (pendienteAnterior > 0)
                {
                    Utilerias.insertarSuceso("Error de Secuencia", int.Parse(Request.Cookies["app"]["id"]), 
                        int.Parse(Request.QueryString["ln"]),
                        "Intento validar " + piezaActual + " pero falta la " + pendienteAnterior, 
                        Utilerias.turno(), wl.id, wl.orden, int.Parse(lblSp.Text));

                    RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", 
                        "Validar primero consecutivo #" + pendienteAnterior);
                    return; 
                }
                // ------------------------------------------

                // VALIDACIÓN DE DUPLICADOS
                LogScrap lgs = new LogScrap();
                
                // ¿Ya está en scrap?
                bool existeLogScrap = lgs.BuscarConsecutivo(piezaActual, long.Parse(Request.QueryString["id"]), ordenEscaneado);
                
                // ¿Ya fue validada como buena?
                bool existeEtiquetaImpresa = new WorkListDet()
                    .EsEtiquetaImpresaYConsecutiva(int.Parse(Request.QueryString["id"]), piezaActual);

                // CORRECCIÓN: Usar OR (||). Si existe en CUALQUIERA de los dos, es un error.
                if (existeLogScrap || existeEtiquetaImpresa)
                {
                    // Registrar intento duplicado...
                    if (existeLogScrap)
                    {
                        DataTable dtDuplicada = lgs.obtenerEtiquetaDuplicada(piezaActual, ordenEscaneado, long.Parse(Request.QueryString["id"]));
                        if (dtDuplicada.Rows.Count > 0)
                        {
                            DataRow row = dtDuplicada.Rows[0];
                            LogScrap lgScrapDuplicado = new LogScrap();
                            lgScrapDuplicado.idScrap = Convert.ToInt32(row["idScrap"]);
                            lgScrapDuplicado.consecutivo = Convert.ToInt32(row["consecutivo"]);
                            lgScrapDuplicado.tipo = "Duplicado";
                            lgScrapDuplicado.idUsuario = int.Parse(Request.Cookies["app"]["id"]);
                            lgScrapDuplicado.estacion = Convert.ToInt32(row["estacion"]);
                            lgScrapDuplicado.turno = Convert.ToInt32(row["turno"]);
                            lgScrapDuplicado.idWl = Convert.ToInt64(row["idWl"]);
                            lgScrapDuplicado.orden = wl.orden;
                            lgScrapDuplicado.insertar();
                        }
                    }

                    Utilerias.insertarSuceso("Codigo escaneado duplicado", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                    txtimpresoEscaneado.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    wl.orden, int.Parse(lblSp.Text));
                    
                    RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", "La etiqueta ya esta leida.");
                    return;
                }

                // VALIDACIÓN DE ORDEN
                if (ordenEscaneado != wl.orden)
                {
                    Utilerias.insertarSuceso("Orden escaneada incorrecta", int.Parse(Request.Cookies["app"]["id"]),
                        int.Parse(Request.QueryString["ln"]), txtimpresoEscaneado.Text, Utilerias.turno(),
                        long.Parse(Request.QueryString["id"]), wl.orden, int.Parse(lblSp.Text));

                    RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", "Etiqueta incorrecta.");
                    return;
                }

                // BÚSQUEDA FINAL EN BD
                DataTable dt = wlDet.LecturaConsecutiva(ordenEscaneado, int.Parse(Request.QueryString["ln"]), worklistEscaneado, piezaActual, wl.id);

                if (dt.Rows.Count > 0)
                {
                    // Éxito: Procesar la etiqueta
                    EtiquetaImpresa(dt, piezaActual);
                }
                else
                {
                    Utilerias.insertarSuceso("Codigo escaneado", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
                    txtimpresoEscaneado.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
                    wl.orden, int.Parse(lblSp.Text));
                    
                    RepetirModal(lblErrorEscaneado, txtimpresoEscaneado, "modallLecturaEtiqueta", "Código no encontrado.");
                }
            }
        }
    }

    internal void EtiquetaImpresa(DataTable dt, int codigoEscaneado)
    {
        // 1. Configuración inicial y búsqueda de producto
        // Buscamos con el numero de parte el cliente al que pertenece
        prd.clave = wl.worklist;
        prd.claveCliente = wl.rfid;
        prd.productoCliente();
        
        DataRow fila = dt.Rows[0];

        // Validamos que el registro sea correcto y coincida con lo escaneado
        if (fila["piezas"] != null && fila["piezas"] != DBNull.Value && !string.IsNullOrWhiteSpace(fila["piezas"].ToString()) && int.Parse(fila["piezas"].ToString()) == codigoEscaneado)
        {
            // --------------------------------------------------------------------------------
            // PASO 1: ACTUALIZAR ESTATUS EN BASE DE DATOS
            // --------------------------------------------------------------------------------
            long idDetalleEspecifico = long.Parse(fila["IdDetalle"].ToString());
            
            // Marcamos la etiqueta específica como IMPRESION (Validada)
            wlDet.ActualizarEstatusPorID(idDetalleEspecifico, "IMPRESION");

            string dia = DateTime.Now.DayOfYear.ToString();
            string anio = DateTime.Now.ToString("yy");
            
            // Quitamos el error visual si es que está activo
            lblError.Text = "";

            // Cambiar de estado la ORDEN a activa si no lo estaba
            new Ordenes().SetEstadoOrdenActive(wl.orden);

            // --------------------------------------------------------------------------------
            // PASO 2: REGISTRO DE LOGS (Scrap Histórico / Trazabilidad)
            // --------------------------------------------------------------------------------
            LogScrap lgScrap = new LogScrap();
            lgScrap.consecutivo = codigoEscaneado; // El consecutivo real de la pieza

            // Verificamos si ya existía en el log para marcarla como ReLeida o Leida nueva
            bool existeLogScrap = new LogScrap().BuscarConsecutivo(codigoEscaneado, long.Parse(Request.QueryString["id"]), wl.orden);

            lgScrap.idScrap = 0;
            lgScrap.tipo = existeLogScrap ? "ReLeida" : "Leida";
            lgScrap.idUsuario = int.Parse(Request.Cookies["app"]["id"]);
            lgScrap.estacion = int.Parse(Request.QueryString["ln"]);
            lgScrap.turno = Utilerias.turno();
            lgScrap.idWl = long.Parse(Request.QueryString["id"]);
            lgScrap.orden = wl.orden;

            lgScrap.insertar(); // Insertar el registro en LogScrap

            // --------------------------------------------------------------------------------
            // PASO 3: GENERACIÓN DE ARCHIVO ERP (BNScan)
            // --------------------------------------------------------------------------------
            if (!estacion.ftq)
            {
                config.buscarConfiguracionesERP();
                string rutaCarpeta = config.pathERPTemporal;

                // Lógica para determinar el nombre del archivo
                string[] archivosExistentes = Directory.GetFiles(rutaCarpeta, "BNScan_" + wl.orden + "_*.txt");
                string filePath;

                if (archivosExistentes.Length > 0)
                {
                    filePath = archivosExistentes[0];
                }
                else
                {
                    string fecha = DateTime.Now.ToString("yyyyMMdd");
                    string nombreArchivoERP = "BNScan_" + wl.orden + "_" + fecha + ".txt";
                    filePath = Path.Combine(rutaCarpeta, nombreArchivoERP);
                }

                // Obtener y llenar el template
                string templateERP = obtenerTemplateERP();

                templateERP = templateERP.Replace("@ProdOrderNumber", wl.orden);
                templateERP = templateERP.Replace("@PartNumber", wl.worklist);
                
                // Aseguramos datos del producto
                prd.clave = wl.worklist;
                prd.claveCliente = wl.rfid;
                prd.productoCliente();
                
                templateERP = templateERP.Replace("@PartDescription", prd.descripcion);
                templateERP = templateERP.Replace("@Quantity", "1"); // Siempre es 1 por validación individual
                
                // --- CORRECCIÓN SOLICITADA: Usar el consecutivo real, no el total acumulado ---
                templateERP = templateERP.Replace("@ConsecutivePiece", codigoEscaneado.ToString());
                // -----------------------------------------------------------------------------
                
                templateERP = templateERP.Replace("@IsScrap", "0");

                string nuevoContenido = templateERP;

                // Validar si la línea permite declarar FG
                Linea LineaObj = new Linea();
                int idLinea = int.Parse(Request.QueryString["ln"]);
                bool NoDeclararFG = LineaObj.NoDeclararFGByLineaId(idLinea);

                if (!NoDeclararFG)
                {
                    // Escritura del archivo (Append o Create)
                    if (File.Exists(filePath))
                    {
                        using (StreamWriter sw = File.AppendText(filePath))
                        {
                            sw.WriteLine(nuevoContenido);
                        }
                    }
                    else
                    {
                        using (StreamWriter sw = File.CreateText(filePath))
                        {
                            sw.WriteLine(nuevoContenido);
                        }
                    }
                }
            }

            // --------------------------------------------------------------------------------
            // PASO 4: LÓGICA DE STANDAR PACK (Limpiada y Optimizada)
            // --------------------------------------------------------------------------------
            
            // Validamos si estamos en modo producción (no solo impresión estática)
            if (soloStatic == false)
            {
                // A. Recalcular contadores reales desde la Base de Datos
                wlDet.idWl = long.Parse(Request.QueryString["id"]);
                int totalPiezasBuenas = wlDet.ContarPiezasBuenas(wlDet.idWl); // Total acumulado en la orden
                int packSize = 0;
                int.TryParse(lblSp.Text, out packSize); // Tamaño de la caja (StdPack)
                int bolsaSize = 0;
                int.TryParse(lblBolsa.Text, out bolsaSize);

                // B. Actualizar interfaz visual (Labels)
                lblTotal.Text = totalPiezasBuenas.ToString();
                
                // Calculamos visualmente cuántas piezas lleva la caja actual
                int piezasEnCajaActual = (packSize > 0) ? totalPiezasBuenas % packSize : 0;
                // Si el residuo es 0 pero hay piezas, significa que la caja está llena (ej: 10 de 10)
                if (piezasEnCajaActual == 0 && totalPiezasBuenas > 0) piezasEnCajaActual = packSize;
                
                lblPieza.Text = piezasEnCajaActual.ToString();

                // C. LÓGICA DE BOLSA (Si aplica)
                if (hdBolsa.Value.ToUpper() == "SI" && bolsaSize > 0)
                {
                    // Si el total es múltiplo del tamaño de bolsa, se completó una bolsa
                    if ((totalPiezasBuenas % bolsaSize) == 0 && totalPiezasBuenas > 0)
                    {
                        lblPiezaBolsa.Text = (int.Parse(lblPiezaBolsa.Text) + 1).ToString();
                        hdCCliente.Value = lblBolsa.Text;
                        imprimirBolsa(1);
                    }
                }

                // D. LÓGICA DE CAJA (StdPack) - VALIDACIÓN MATEMÁTICA
                // Verificamos:
                // 1. Que haya un tamaño de pack definido (> 0)
                // 2. Que el residuo de la división sea 0 (Ej: 10/10, 20/10, 30/10...)
                // 3. Que llevemos al menos una pieza (> 0)
                if (packSize > 0 && (totalPiezasBuenas % packSize) == 0 && totalPiezasBuenas > 0)
                {
                    // Recargamos configuración de la estación por seguridad
                    estacion.id = int.Parse(Request.QueryString["ln"]);
                    estacion.buscar();

                    // Solo imprimimos si la estación tiene activado StdPack
                    if (estacion.stdPack == "SI")
                    {
                        // Validamos HU (Handling Unit)
                        prd.clave = wl.worklist;
                        prd.productoValidacionHU();

                        if (prd.validacionHU == "NO")
                        {
                            // Actualizamos el contador de Cajas
                            int numeroCajas = totalPiezasBuenas / packSize;
                            lblCaja.Text = numeroCajas.ToString();
                            hdCCliente.Value = lblSp.Text;

                            // ¡IMPRIMIR LA ETIQUETA DE CAJA!
                            imprimirStdPack(1, "EtiquetaImpresa_ValidacionCompleta",codigoEscaneado);
                            
                            // Flags de control (Cookies) para evitar reimpresiones accidentales
                            Response.Cookies["imrpimrsdp_Validacion"].Value = "true";
                            Response.Cookies["lblPiezaValStdpack"].Value = lblPieza.Text;
                            Response.Cookies["lblSpValStdpack"].Value = lblSp.Text;
                        }
                    }
                }
            }

            // --------------------------------------------------------------------------------
            // PASO 5: REDIRECCIONAMIENTO
            // --------------------------------------------------------------------------------
            if (Request.QueryString["leido"] == null)
            {
                if (Request.QueryString["ret"] != null)
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
            else
            {
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
        }
    }

protected void EtiquetaComoScrap(object sender, EventArgs e)
{
    // 1. Configuración para PRODUCCIÓN (Separador '/')
    char signo = '/';
    string[] partes = txtEtiquetaAScrap.Text.Split(signo);

    // Recargar datos de la orden actual
    wl.id = long.Parse(Request.QueryString["id"]);
    wl.obtenerWl();

    // 2. Validaciones de Formato y Nulidad
    if (partes.Length != 3)
    {
        Utilerias.insertarSuceso("Error Formato Scrap", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
        txtEtiquetaAScrap.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
        wl.orden, int.Parse(lblSp.Text));
        
        RepetirModal(lblErrorEtiquetaAScrap, txtEtiquetaAScrap, "modalEtiquetaScrap", "El formato de entrada es incorrecto.");
        return;
    }

    if (string.IsNullOrEmpty(txtEtiquetaAScrap.Text))
    {
        RepetirModal(lblErrorEtiquetaAScrap, txtEtiquetaAScrap, "modalEtiquetaScrap", "Escanee un codigo nuevamente.");
        return;
    }

    // 3. Obtención de datos (Lógica de Producción)
    string worklistEscaneado = partes[0];
    string ordenEscaneado = partes[1];
    string piezaEscaneadoString = partes[2].Substring(1); // Quitamos la 'P' inicial

    int piezaActual; 
    if (string.IsNullOrEmpty(piezaEscaneadoString) || !int.TryParse(piezaEscaneadoString, out piezaActual))
    {
        piezaActual = 0;
    }

    // 4. VALIDACIÓN DE SECUENCIA
    // Verifica si hay alguna etiqueta PENDIENTE o en WAITSCRAP menor a la actual
    int pendienteAnterior = wlDet.ObtenerPendienteAnterior(wl.id, piezaActual);

    if (pendienteAnterior > 0)
    {
        Utilerias.insertarSuceso("Error Secuencia Scrap", int.Parse(Request.Cookies["app"]["id"]), 
            int.Parse(Request.QueryString["ln"]),
            "Intento de scrap " + piezaActual + " pero falta validar/scrap la " + pendienteAnterior, 
            Utilerias.turno(), wl.id, wl.orden, int.Parse(lblSp.Text));

        RepetirModal(lblErrorEtiquetaAScrap, txtEtiquetaAScrap, "modalEtiquetaScrap", 
            "Validar primero consecutivo #" + pendienteAnterior);
        return; 
    }

    // 5. BÚSQUEDA DE LA ETIQUETA EN BASE DE DATOS
    // Usamos el método que devuelve el [IdDetalle] único
    DataTable dt = wlDet.LecturaConsecutiva(ordenEscaneado, int.Parse(Request.QueryString["ln"]), worklistEscaneado, piezaActual, wl.id);

    if (dt.Rows.Count > 0)
    {
        string estatusActual = dt.Rows[0]["Estatus"].ToString();

        // Si la etiqueta NO está PENDIENTE ni esperando SCRAP, ya fue procesada.
        if (estatusActual != "PENDIENTE" && estatusActual != "WAITSCRAP")
        {
            // Consultamos cuál es la etiqueta que debería estar leyendo
            int siguientePendiente = wlDet.ObtenerSiguientePendiente(wl.id);
            
            string mensajeError = "Esta etiqueta ya fue procesada (" + estatusActual + ").";
            
            if (siguientePendiente > 0)
            {
                mensajeError += " Debe leer la etiqueta #" + siguientePendiente + ".";
            }

            Utilerias.insertarSuceso("Error Estatus Scrap", int.Parse(Request.Cookies["app"]["id"]), 
                int.Parse(Request.QueryString["ln"]),
                "Intento de scrap en etiqueta procesada: " + piezaActual + ". Se esperaba: " + siguientePendiente, 
                Utilerias.turno(), wl.id, wl.orden, int.Parse(lblSp.Text));

            RepetirModal(lblErrorEtiquetaAScrap, txtEtiquetaAScrap, "modalEtiquetaScrap", mensajeError);
            return;
        }

        // Recuperamos el ID único y el consecutivo real
        long idDetalleEspecifico = long.Parse(dt.Rows[0]["IdDetalle"].ToString());
        int consecutivos = Convert.ToInt32(dt.Rows[0]["piezas"]);

        // 6. OBTENER ID DEL CÓDIGO DE SCRAP (Seguro)
        Scrap scrapAux = new Scrap(); 
        string codigoBuscado = codigoScrapEscaneado.Value; 
        DataTable dtInfoScrap = scrapAux.BuscarScrap(codigoBuscado);

        int idCodigoScrap = 0;
        if (dtInfoScrap != null && dtInfoScrap.Rows.Count > 0)
        {
            idCodigoScrap = Convert.ToInt32(dtInfoScrap.Rows[0]["id"]);
        }

        // 7. REGISTRAR EN LOG SCRAP
        LogScrap lgScrap = new LogScrap();
        lgScrap.idScrap = idCodigoScrap;
        lgScrap.consecutivo = consecutivos;
        lgScrap.tipo = "Scrap";
        lgScrap.idUsuario = int.Parse(Request.Cookies["app"]["id"]);
        lgScrap.estacion = int.Parse(Request.QueryString["ln"]);
        lgScrap.turno = Utilerias.turno();
        lgScrap.idWl = long.Parse(Request.QueryString["id"]);
        lgScrap.orden = wl.orden;
        lgScrap.insertar(); 

        // 8. INVALIDAR LA ETIQUETA ESPECÍFICA (Por ID)
        // Esto asegura que se invalide la etiqueta escaneada (P2) y no otra
        wlDet.InvalidarEtiquetaPorID(idDetalleEspecifico, codigoScrapEscaneado.Value);

        // 9. DOCUMENTO ERP Y REDIRECCIÓN
        GuardarErpScrap(1, consecutivos);

        if (Request.QueryString["ret"] != null)
        {
            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
        }
        else
        {
            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
        }
    }
    else
    {
        // Error: No se encontró la etiqueta
        Utilerias.insertarSuceso("Codigo escaneado no encontrado", int.Parse(Request.Cookies["app"]["id"]), int.Parse(Request.QueryString["ln"]),
        txtEtiquetaAScrap.Text, Utilerias.turno(), long.Parse(Request.QueryString["id"]),
        wl.orden, int.Parse(lblSp.Text));

        RepetirModal(lblErrorEtiquetaAScrap, txtEtiquetaAScrap, "modalEtiquetaScrap", "Código no encontrado");
    }
}


internal void GuardarScrapNueva(int numeroPiezaScrap)
{
    int cantidad = 1;
    string cons = "";
    ajusteHoras = claseConfiguracion.obtenerAjusteDeHoras();

    // Buscamos el cliente según el número de parte
    prd.clave = wl.worklist;
    prd.claveCliente = wl.rfid;
    prd.productoCliente();
    clnt.id = prd.idCliente;
    clnt.clientes();

    // Leemos la plantilla de la etiqueta
    string individual;
    using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\etiquetaScrap.txt")))
    {
        individual = reader.ReadToEnd();
    }

    // Obtenemos la fecha/hora actual y le aplicamos el ajuste
    DateTime fechaAjustada = DateTime.Now.AddHours(ajusteHoras);

    // Formateo de fecha y hora
    string fechaJuliana = fechaAjustada.ToString("yy") + fechaAjustada.DayOfYear.ToString();
    string tiempo = fechaAjustada.ToString("HHmmss");   // Hora sin separadores
    string hora = fechaAjustada.ToString("HH:mm:ss");     // Hora con separadores

    // Reemplazamos los valores en la plantilla
    individual = individual.Replace("@Parte", wl.worklist)
                             .Replace("@NParte", hdCCliente.Value.ToUpper())
                             .Replace("@CCliente", hdCCliente.Value.ToUpper())
                             .Replace("@Cliente", hdCliente.Value)
                             .Replace("@@descripcionProducto", prd.descripcion)
                             .Replace("@fechaJuliana", fechaJuliana)
                             .Replace("@DD", fechaAjustada.Day.ToString("00"))
                             .Replace("@MM", fechaAjustada.Month.ToString("00"))
                             .Replace("@YY", fechaAjustada.Year.ToString())
                             .Replace("@yeartwo", fechaAjustada.ToString("yy"))
                             .Replace("@Consecutivo", cons)
                             .Replace("@Hora", hora)
                             .Replace("@Tiempo", tiempo)
                             .Replace("@ID", estacion.numero.ToString())
                             .Replace("@AY", fechaAjustada.Year.ToString().Substring(2))
                             .Replace("@Barra", hdCCliente.Value.ToUpper().Replace("/A", "").Replace("/B", "").Replace("/C", "").Trim())
                             .Replace("^PQ1,0,1,Y", string.Format("^PQ{0},0,1,Y", cantidad))
                             .Replace("@OrdenProduccion", wl.orden)
                             .Replace("@nParte", wl.worklist)
                             .Replace("@fechaImp", fechaAjustada.ToString())
                             .Replace("@descripcionProducto", prd.descripcion)
                             // CAMBIO 1: Usamos el parámetro 'numeroPiezaScrap' en lugar de calcularlo con lblTodasLasPiezas
                             .Replace("@numeroPieza", numeroPiezaScrap.ToString());

    // Construcción del nombre de archivo
    string nombreArchivo = string.Format("i{0}-{1}-{2}{3}SCRAP",
                             wl.worklist,
                             wl.orden,
                             fechaAjustada.ToString("ddMMyy"),
                             numeroPiezaScrap);
                             
    nombreArchivo = nombreArchivo.Replace(":", "--").Replace("/", "--");

    // Reemplazo para el nombre de la impresora
    if (!string.IsNullOrEmpty(impresoraInd.Value))
    {
        individual = individual.Replace("@impresoraNombre", impresoraInd.Value);
    }
    else
    {
        Linea nombreImpresora = new Linea();
        nombreImpresora.id = int.Parse(Request.QueryString["ln"]);
        nombreImpresora.buscar();
        individual = individual.Replace("@impresoraNombre", nombreImpresora.impresoraSingle);
    }

    // Comprobamos el tipo de impresión configurado
    config.getImpresionPorZPL();
    if (config.impresionZPL)
    {
        RawPrinterHelper.SendStringToPrinter(impresoraInd.Value, individual);
    }
    else
    {
        config.buscarConfiguracionesImpresión();
        string rutaCarpeta = config.pathCarpetaImpresiones;
        string rutaArchivo = Path.Combine(rutaCarpeta, nombreArchivo + ".DD");

        try
        {
            File.WriteAllText(rutaArchivo, individual);
            int idWorkList = int.Parse(Request.QueryString["id"]);
            
            // CAMBIO 3: Eliminamos la consulta a ContarTodasBYidWorkList porque traía el total global.
            // Usamos directamente el numeroPiezaScrap que recibimos.
            
            registrarEtiquetaImpresa(
                idWorkList,
                "SCRAP",
                nombreArchivo + ".DD",
                individual,
                fechaAjustada,
                wl.worklist,
                wl.orden,
                numeroPiezaScrap.ToString(), // <--- AQUÍ SE PASA EL NÚMERO CORRECTO (ej: "2")
                "",
                "GuardarScrapNueva"
            );

            guardarLogImpresiones(rutaArchivo, "ARCHIVO", "NA");
        }
        catch (Exception ex)
        {
            Response.Write("Error al guardar el archivo: " + ex.Message);
        }
    }
}


    internal void RepetirModal(Label labelError, TextBox txtbox, string idModal, string error)
    {
        labelError.Text = error;
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#" + idModal + "').modal('show');", true);
        txtbox.Text = "";
        txtbox.Focus();
    }

    protected void btnInvisiblePLC_Click(object sender, EventArgs e)
    {
        if (Timer5.Enabled)
        {
            Timer5.Enabled = false;
            ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "$('#myModal').modal('show');", true);
        }
    }

    internal void GuardarErpScrap(int isScrap, int consecutivoReal)
    {
        // Buscamos con el número de parte el cliente al que pertenece
        prd.clave = wl.worklist;
        prd.claveCliente = wl.rfid;
        prd.productoCliente();

        config.buscarConfiguracionesERP();
        string rutaCarpeta = config.pathERPTemporal;

        // Buscar si ya existe un archivo para la orden en la carpeta
        string[] archivosExistentes = Directory.GetFiles(rutaCarpeta, "BNScan_" + wl.orden + "_*.txt");
        string filePath;

        if (archivosExistentes.Length > 0)
        {
            // Si existe un archivo, usar ese
            filePath = archivosExistentes[0];
        }
        else
        {
            // Si no existe un archivo, crear uno nuevo con la fecha actual
            string fecha = DateTime.Now.ToString("yyyyMMdd");
            string nombreArchivoERP = "BNScan_" + wl.orden + "_" + fecha + ".txt";
            filePath = Path.Combine(rutaCarpeta, nombreArchivoERP);
        }

        // Obtener template de reporteo ERP
        string templateERP = obtenerTemplateERP();

        // Reemplazar los datos en el template
        templateERP = templateERP.Replace("@ProdOrderNumber", wl.orden);
        templateERP = templateERP.Replace("@PartNumber", wl.worklist);
        templateERP = templateERP.Replace("@PartDescription", prd.descripcion);
        templateERP = templateERP.Replace("@Quantity", "0");
        wlDet.idWl = long.Parse(Request.QueryString["id"]);
        templateERP = templateERP.Replace("@ConsecutivePiece", consecutivoReal.ToString());
        templateERP = templateERP.Replace("@IsScrap", isScrap.ToString());

        string nuevoContenido = templateERP;

        // Escribir en el archivo existente o crear uno nuevo si es necesario
        if (File.Exists(filePath))
        {
            // El archivo existe, abrirlo y agregar el contenido nuevo
            using (StreamWriter sw = File.AppendText(filePath))
            {
                sw.WriteLine(nuevoContenido);
            }
        }
        else
        {
            // El archivo no existe, crearlo y escribir el contenido
            using (StreamWriter sw = File.CreateText(filePath))
            {
                sw.WriteLine(nuevoContenido);
            }
        }  
    }

    protected void Timer7_Tick(object sender, EventArgs e)
    {
        // 1. Apagar timer inmediatamente para evitar ejecuciones múltiples
        Timer7.Enabled = false;

        try
        {
            // ---------------------------------------------------------
            // A. CARGA DE DATOS DEL WORKLIST Y PRODUCTO
            // ---------------------------------------------------------
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();
            prd.clave = wl.worklist;
            prd.productoCliente();

            config.buscarConfiguracionesImpresión();
            string folderPath = config.pathCarpetaImpresiones;
            
            // ---------------------------------------------------------
            // B. VALIDACIÓN DE ENTRADA
            // ---------------------------------------------------------
            int etiquetaNumero = 0;
            if (!int.TryParse(txtEtiquetaReimprimir.Text, out etiquetaNumero)) 
            {
                ForzarCierreModalConError("El número de etiqueta no es válido.");
                return;
            }

            // ---------------------------------------------------------
            // C. PREPARACIÓN DE FILTROS PARA BASE DE DATOS
            // ---------------------------------------------------------
            string tipoActual = ddlEtiqueta.SelectedValue;
            
            // Normalizamos el "Tipo" para que coincida con lo que tienes en BD (INDIVIDUAL, STDPACK, SCRAP)
            // Tu tabla muestra 'STDPACK' en mayúsculas, y 'INDIVIDUAL'. Ajustamos aquí:
            string tipoParaBD = tipoActual; 

            if (tipoEtiquetaStatic == "SCRAP") 
            {
                tipoParaBD = "SCRAP";
                tipoActual = "SCRAP"; // Para el log de sucesos final
            }
            else if (tipoActual == "stdPack")
            {
                tipoParaBD = "STDPACK"; // En tu BD aparece como "STDPACK"
            }
            else if (tipoActual == "individual")
            {
                tipoParaBD = "INDIVIDUAL"; // Aseguramos mayúsculas como en tu tabla
            }

            // ---------------------------------------------------------
            // D. RECUPERACIÓN Y GENERACIÓN (ESTRATEGIA "FIRE & FORGET")
            // ---------------------------------------------------------
            ArchivosZPL archZPL = new ArchivosZPL();
            
            // Consultamos la tabla archivosZPL directamente
            DataTable dt = archZPL.getDataZplFromTable(wl.orden, tipoParaBD, txtEtiquetaReimprimir.Text);

            bool archivoGenerado = false;

            if (dt != null && dt.Rows.Count > 0)
            {
                // Extraemos datos de la BD (según tu consulta SQL adjunta)
                string nombreArchivoDB = dt.Rows[0]["nombreArchivo"].ToString();
                string contenidoDB = dt.Rows[0]["contenido"].ToString();

                // Aseguramos que la extensión sea .DD (Tu BD ya lo tiene, pero por seguridad)
                string nombreFinal = Path.ChangeExtension(nombreArchivoDB, ".DD");
                string rutaCompleta = Path.Combine(folderPath, nombreFinal);

                try 
                {
                    // WriteAllText: Si existe lo sobreescribe, si no existe lo crea.
                    // Esto "revive" el archivo para que BarTender lo detecte de nuevo.
                    File.WriteAllText(rutaCompleta, contenidoDB);
                    archivoGenerado = true;
                }
                catch (Exception exIO)
                {
                    ForzarCierreModalConError("Error de escritura en servidor: " + exIO.Message);
                    return;
                }
            }
            else
            {
                // Si no hay registros en la tabla archivosZPL
                ForzarCierreModalConError("No se encontró la etiqueta #" + etiquetaNumero + " (" + tipoParaBD + ") en el historial.");
                return;
            }

            // ---------------------------------------------------------
            // E. FINALIZACIÓN Y REGISTRO
            // ---------------------------------------------------------
            if (archivoGenerado)
            {
                // Insertar suceso solo si no es stdPack (manteniendo tu lógica original)
                if (tipoActual != "stdPack")
                {
                    Utilerias.insertarSuceso("Calidad", wl.autoriza, wl.estacion, 
                        "Reimpresión de " + tipoActual + ": " + txtObs.Text, 
                        Utilerias.turno(), wl.id, wl.orden, wl.stdPack);
                }

                // Limpieza UI
                lblErrorMotivo.Text = "";
                txtEtiquetaReimprimir.Text = "";

                // Cerrar modales
                ScriptManager.RegisterStartupScript(this, this.GetType(), "hideAll", 
                    "$('#modalReimprimir').modal('hide'); $('#myReImp').modal('hide');", true);
            }
        }
        catch (Exception ex)
        {
            ForzarCierreModalConError("Error inesperado: " + ex.Message);
        }
    }
    
    // Método auxiliar OBLIGATORIO para cerrar y mostrar error
    private void ForzarCierreModalConError(string mensaje)
    {
        // Cierra el modal de carga
        ScriptManager.RegisterStartupScript(this, this.GetType(), "hideLoading", "$('#modalReimprimir').modal('hide');", true);
        
        // Asegura que el modal de captura esté visible
        ScriptManager.RegisterStartupScript(this, this.GetType(), "showReImp", "$('#myReImp').modal('show');", true);
        
        // Muestra el mensaje
        lblErrorMotivo.Text = mensaje;
        
        // Enfoca el campo (sin borrar el texto para que el usuario vea qué puso mal)
        txtEtiquetaReimprimir.Focus();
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
            guardarLogImpresiones(rutaArchivo, "ARCHIVO", "NA");

            // Mostrar un mensaje de éxito
            Response.Write("El archivo se ha guardado correctamente.");

            // Tener el registro de que se imprimio la etiqueta de stdpack
            string tipo = "STDPACK";
            int idUsuario = int.Parse(Request.Cookies["app"]["id"]);
            int idLinea = int.Parse(Request.QueryString["ln"]);
            int stdPack = int.Parse(lblCaja.Text) - 1;
            long idWorklist = long.Parse(Request.QueryString["id"]);
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            Utilerias.insertarSuceso(tipo, idUsuario, idLinea, nombreArchivo, Utilerias.turno(), idWorklist, wl.orden, stdPack);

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

    protected void txtEscanearStdPack_TextChanged(object sender, EventArgs e)
    {
        string prefijo = "s";
        WorkListDet formatoSerie = new WorkListDet();
        DataTable filaSerie = formatoSerie.FormatoSerie(int.Parse(Request.QueryString["id"]));
        DateTime fechaAlta = Convert.ToDateTime(filaSerie.Rows[0]["fechaInicio"]);
        // Convierte la fecha al formato "ddMMyy"
        string fecha = fechaAlta.ToString("ddMMyy");
        string serie = prefijo + fecha + lblCaja.Text;

        if (!string.IsNullOrEmpty(txtEscanearStdPack.Text))
        {
            if (serie.ToLower() == txtEscanearStdPack.Text.ToLower())
            {
                wlDet.ActualizarPendienteImpresionStdPack(int.Parse(Request.QueryString["id"]), "IMPRESION");
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('hide');", true);
                Timer1.Enabled = true;
            }
            else
            {
                lblErrorStdPack.Text = "Etiqueta incorrecta";
                lblErrorStdPack.Visible = true;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('show');", true);
                txtEscanearStdPack.Focus();
            }
        }
        else
        {
            lblErrorStdPack.Text = "Falta escanear etiqueta Std Pack!";
            lblErrorStdPack.Visible = true;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('show');", true);
            txtEscanearStdPack.Focus();
        }
    }

    protected void btnInvisibleStdPack_Click(object sender, EventArgs e)
    {
        string prefijo = "s";
        WorkListDet formatoSerie = new WorkListDet();
        DataTable filaSerie = formatoSerie.FormatoSerie(int.Parse(Request.QueryString["id"]));
        DateTime fechaAlta = Convert.ToDateTime(filaSerie.Rows[0]["fechaInicio"]);
        // Convierte la fecha al formato "ddMMyy"
        string fecha = fechaAlta.ToString("ddMMyy");
        string serie = prefijo + fecha + lblCaja.Text;

        if (!string.IsNullOrEmpty(txtEscanearStdPack.Text))
        {
            if (serie.ToLower() == txtEscanearStdPack.Text.ToLower())
            {
                wlDet.ActualizarPendienteImpresionStdPack(int.Parse(Request.QueryString["id"]), "IMPRESION");
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('hide');", true);
            }
            else
            {
                lblErrorStdPack.Text = "Etiqueta incorrecta";
                lblErrorStdPack.Visible = true;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('show');", true);
                txtEscanearStdPack.Focus();
            }
        }
        else
        {
            lblErrorStdPack.Text = "Falta escanear etiqueta Std Pack!";
            lblErrorStdPack.Visible = true;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('show');", true);
            txtEscanearStdPack.Focus();
        }
    }

    protected void ocultostdpack_SelectedIndexChanged(object sender, EventArgs e)
    {
        string prefijo = "s";
        WorkListDet formatoSerie = new WorkListDet();
        DataTable filaSerie = formatoSerie.FormatoSerie(int.Parse(Request.QueryString["id"]));
        DateTime fechaAlta = Convert.ToDateTime(filaSerie.Rows[0]["fechaInicio"]);
        // Convierte la fecha al formato "ddMMyy"
        string fecha = fechaAlta.ToString("ddMMyy");
        string serie = prefijo + fecha + (int.Parse(lblCaja.Text) + 2).ToString();

        if (!string.IsNullOrEmpty(txtEscanearStdPack.Text))
        {
            if (serie.ToLower() == txtEscanearStdPack.Text.ToLower())
            {
                wlDet.ActualizarPendienteImpresionStdPack(int.Parse(Request.QueryString["id"]), "IMPRESION");
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('hide');", true);
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                lblErrorStdPack.Text = "Etiqueta incorrecta";
                lblErrorStdPack.Visible = true;
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('show');", true);
                txtEscanearStdPack.Focus();
                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);

            }
        }
        else
        {
            lblErrorStdPack.Text = "Falta escanear etiqueta Std Pack!";
            lblErrorStdPack.Visible = true;
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "validacionStdpack", "$('#confirmacionStdPack').modal('show');", true);
            txtEscanearStdPack.Focus();
            Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);

        }
    }

internal void registrarEtiquetaImpresa(
    int idWorkList,
    string tipoEtiqueta,
    string nombreArchivo,
    string contenido,
    DateTime fechaCreacion,
    string nParte,
    string orden,
    string consecutivo,
    string serial,
    string metodoDeOrigen)
{

    // Se crea una instancia de la clase ArchivosZPL
    ArchivosZPL archivosZPL = new ArchivosZPL();
    
    // Se llama al método registrarEtiquetaImpresa de la clase ArchivosZPL, pasando los parámetros actualizados
    archivosZPL.registrarEtiquetaImpresa(idWorkList, tipoEtiqueta, nombreArchivo, contenido, fechaCreacion, nParte, orden, consecutivo, serial, metodoDeOrigen);
}



    


    

}