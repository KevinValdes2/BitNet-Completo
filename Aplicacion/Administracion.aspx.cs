using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_Administracion : System.Web.UI.Page
{
    Cliente clnt;
    Descanso tM;
    Linea estacion;
    Log registro;
    Producto prd;
    Usuario user;
    WorkLists wl;
    WorkListDet wlDet;
    Unidad unity;
    Perfil perfil;

    protected void Page_Load(object sender, EventArgs e)
    {
        clnt = new Cliente();
        tM = new Descanso();
        estacion = new Linea();
        registro = new Log();
        prd = new Producto();
        user = new Usuario();
        wl = new WorkLists();
        wlDet = new WorkListDet();
        unity = new Unidad();
        estacion.id = int.Parse(Request.QueryString["ln"]);
        perfil = new Perfil();

        if (!IsPostBack)
        {
            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");

            //------------ CODIGO PARA LINEA ---------------------
            //buscamos los datos de la linea
            estacion.buscar();

            //mostramos los datos de la linea
            txtLinea.Text = estacion.linea;
            txtNum.Text = estacion.numero.ToString();
            txtSegundos.Text = estacion.segundos.ToString();
            txtSingle.Text = estacion.impresoraSingle;
            txtMaster.Text = estacion.impresoraMaster;
            txtImp3.Text = estacion.impresora3;
            txtImp4.Text = estacion.impresora4;

            // lado
            txtlado.SelectedValue = estacion.lado;

            impresora200dp.Text = estacion.impresora200dp;
            impresora600dp.Text = estacion.impresora600dp;
            if (estacion.huella == "SI")
            {
                chkHuella.Checked = true;
            }

            if (chkQR.Checked)
            {
                estacion.qr = "SI";
            }
            else
            {
                estacion.qr = "NO";
            }

            if (estacion.stdPack == "NO")
            {
                chkStdp.Checked = true;
            }
            if (estacion.single600 == "SI")
            {
                chkI600.Checked = true;
            }
            if (estacion.master600 == "SI")
            {
                chkM600.Checked = true;
            }
            if (estacion.impresora3600 == "SI")
            {
                chkimp3600.Checked = true;
            }
            if (estacion.impresora4600 == "SI")
            {
                chkimp4600.Checked = true;
            }
            if (estacion.qr =="SI")
            {
                chkQR.Checked = true;
            }
            if (estacion.alerta)
            {
                chkAlerta.Checked = true;
            }
            if (estacion.ftq)
            {
                chkFtq.Checked = true;
            }
            if (estacion.autorizacionPP) {
                chkAutorizacionPP.Checked = true;
            }
            if (estacion.autorizacionOP) {
                chkAutorizacionOP.Checked = true;
            }

            // Conteo PLC
            chkConteoPLC.Checked = estacion.conteoPLC;

            // Lectura por escaner
            lecturaEscaner.Checked = estacion.lecturaEscaner;

            chblecturaStdPack.Checked = estacion.lecturaStdPack;

            // Anotar componentes
            chkComponentes.Checked = estacion.anotarComponentes;

            // Anotar usuarios
            chkUsuarios.Checked = estacion.anotarUsuarios;

            // Cantidad de piezas correctas
            cantidadPiezasCorrectas.Checked = estacion.cantidadPiezasCorrectas;

            // anotar fixure
            chkFixure.Checked = estacion.anotarFixure;

            // Incrementar +1
            incrementarDespues.Checked = estacion.incrementarDespues;

            // Configuraciones del sensor 1
            chkSensor1.Checked = estacion.sensor1 == "SI";
            txtDireccionIp1.Text = estacion.apiSensor1;
            txtDistancia1.Text = estacion.distanciaSensor1.ToString();
            txtSegundosSensor1.Text = estacion.tiempoDeteccion1.ToString();

            // Configuraciones del sensor 2
            chkSensor2.Checked = estacion.sensor2 == "SI";
            txtDireccionIp2.Text = estacion.apiSensor2;
            txtDistancia2.Text = estacion.distanciaSensor2.ToString();
            txtSegundosSensor2.Text = estacion.tiempoDeteccion2.ToString();

            txtZplSingle600.Value = estacion.zplSingle600;
            txtZplMaster600.Value = estacion.zplMaster600;
            txtZplImp3600.Value = estacion.zplImpresora3600;
            txtZplImp4600.Value = estacion.zplImpresora4600;
            lineaHF.Value = Request.QueryString["ln"];
            txtMensaje.Value = estacion.mensajeAlerta;
            txtMensajeNo.Value = estacion.mensajeNoAlerta;
            txtTiempo.Text = estacion.tiempoAlerta.ToString();
            txtZoom.Text = estacion.zoomAlerta.ToString();

            if (estacion.validacionPresencia)
            {
                chkPresencia.Checked = true;
            }
            txtIPPLC.Text = estacion.ipPLC;
            txtPuertoPLC.Text = estacion.puertoPLC;
            txtVarPLC.Text = estacion.variablePLC.ToString();
            //------------ CODIGO PARA LINEA ---------------------

            //------------- CODIGO PARA PRODUCTOS ------------------------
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

            //llenamos el combo de impresoras para excepciones
            ddlImpresoraInd.Items.Insert(0, new ListItem("Seleccionar", ""));
            ddlImpresoraInd.Items.Insert(1, new ListItem(estacion.impresoraSingle, estacion.impresoraSingle));
            ddlImpresoraInd.Items.Insert(2, new ListItem(estacion.impresoraMaster, estacion.impresoraMaster));
            if (estacion.impresora3 != "")
            {
                ddlImpresoraInd.Items.Insert(3, new ListItem(estacion.impresora3, estacion.impresora3));
            }
            if (estacion.impresora4 != "")
            {
                ddlImpresoraInd.Items.Insert(4, new ListItem(estacion.impresora4, estacion.impresora4));
            }

            ddlImpresoraBolsa.Items.Insert(0, new ListItem("Seleccionar", ""));
            ddlImpresoraBolsa.Items.Insert(1, new ListItem(estacion.impresoraSingle, estacion.impresoraSingle));
            ddlImpresoraBolsa.Items.Insert(2, new ListItem(estacion.impresoraMaster, estacion.impresoraMaster));
            if (estacion.impresora3 != "")
            {
                ddlImpresoraBolsa.Items.Insert(3, new ListItem(estacion.impresora3, estacion.impresora3));
            }
            if (estacion.impresora4 != "")
            {
                ddlImpresoraBolsa.Items.Insert(4, new ListItem(estacion.impresora4, estacion.impresora4));
            }
            //------------- CODIGO PARA PRODUCTOS ------------------------

            //------------ CODIGO PARA ENROLAMIENTO -------------------------
            //buscamos el tipo de usuario que se logueó
            user.id = int.Parse(Request.QueryString["user"]);
            user.usuarioId();

            //llenamos el combo de acuerdo al tipo de usuario logueado
            if (user.perfil == "Administrador")
            {
                perfilDdl.Items.Insert(0, new ListItem("Operador", "4"));
            }
            else
            {
                if (user.perfil == "Calidad")
                {
                    perfilDdl.Items.Insert(0, new ListItem("Calidad", "5"));
                    perfilDdl.Items.Insert(1, new ListItem("Logistica", "6"));
                }
            }
            //llenamos el caombo
            //perfilDdl.DataSource = perfil.combo();
            //perfilDdl.DataValueField = "ID";
            //perfilDdl.DataTextField = "Descripcion";
            //perfilDdl.DataBind();
            //perfilDdl.Items.Insert(0, new ListItem("Seleccionar", ""));

            //validamos que pantalla mostrar
            switch (Request.QueryString["tipo"])
            {
                case "Usuario":
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "tipo", "enrolamiento();", true);
                    break;
                case "Cliente":
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "tipo", "clientesAdmin();", true);
                    break;
                case "TM":
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "tipo", "tiempoMuerto();", true);
                    break;
                default:
                    break;
            }
            //------------ CODIGO PARA ENROLAMIENTO -------------------------
        }
    }
    protected void chkQR_CheckedChanged(object sender, EventArgs e)
    {
        if (chkQR.Checked)
        {
            chkHuella.Checked = false;
            chkQR.Checked = true;
        }
        else
            chkQR.Checked = false; 
    }

    protected void chkHuella_CheckedChanged(object sender, EventArgs e)
    {
        if (chkHuella.Checked)
        {
            chkQR.Checked = false;
            chkHuella.Checked = true;
        }
        else
            chkHuella.Checked = false;
    }
    
    // METODO PARA MODIFICAR LA LINEA
    protected void btnModificar_Click(object sender, EventArgs e)
    {
        //obtenemos los datos de la linea
        estacion.linea = txtLinea.Text.Trim();
        estacion.numero = int.Parse(txtNum.Text.Trim());
        estacion.segundos = double.Parse(txtSegundos.Text.Trim());
        estacion.impresoraSingle = txtSingle.Text.Trim();
        estacion.impresoraMaster = txtMaster.Text.Trim();
        estacion.impresora3 = txtImp3.Text.Trim();
        estacion.impresora4 = txtImp4.Text.Trim();

        estacion.impresora200dp = impresora200dp.Text.Trim();
        estacion.impresora600dp = impresora600dp.Text.Trim();
        if (chkHuella.Checked)
        {
            estacion.huella = "SI";
        }
        else
        {
            estacion.huella = "NO";
        }

        if (chkQR.Checked)
        {
            estacion.qr = "SI";
        }
        else
        {
            estacion.qr = "NO";
        }

        if (chkStdp.Checked)
        {
            estacion.stdPack = "NO";
        }
        else
        {
            estacion.stdPack = "SI";
        }
        if (chkI600.Checked)
        {
            estacion.single600 = "SI";
        }
        else
        {
            estacion.single600 = "NO";
        }
        if (chkM600.Checked)
        {
            estacion.master600 = "SI";

        }
        else
        {
            estacion.master600 = "NO";
        }
        if (chkimp3600.Checked)
        {
            estacion.impresora3600 = "SI";
        }
        else
        {
            estacion.impresora3600 = "NO";
        }
        if (chkimp4600.Checked)
        {
            estacion.impresora4600 = "SI";
        }
        else
        {
            estacion.impresora4600 = "NO";
        }
        if (chkAlerta.Checked)
        {
            estacion.alerta = true;
        }
        else
        {
            estacion.alerta = false;
        }
        if (chkFtq.Checked)
        {
            estacion.ftq = true;
        }
        else
        {
            estacion.ftq = false;
        }
        //Modificado por Enrique Sandoval 16/02/2023 - Validar si hay autorización o no
        if (chkAutorizacionOP.Checked) {
            estacion.autorizacionOP = true;
        }
        else {
            estacion.autorizacionOP = false;
        }
        if (chkAutorizacionPP.Checked) {
            estacion.autorizacionPP = true;
        }
        else {
            estacion.autorizacionPP = false;
        }
        //PLC - 23/02/2024 fix - Luis Moctezuma
        if (chkPresencia.Checked)
        {
            estacion.validacionPresencia = true;
        }
        else
        {
            estacion.validacionPresencia = false;
        }
        estacion.ipPLC = txtIPPLC.Text.Trim();
        estacion.puertoPLC = txtPuertoPLC.Text.Trim();
        int varPLC; // Variable para almacenar el valor entero

        if (int.TryParse(txtVarPLC.Text.Trim(), out varPLC))
        {
            // La conversión a int fue exitosa
            estacion.variablePLC = varPLC;
        }

        // Conteo PLC
        estacion.conteoPLC = chkConteoPLC.Checked;

        // Anotar componentes
        estacion.anotarComponentes = chkComponentes.Checked;

        // Anotar usuarios
        estacion.anotarUsuarios = chkUsuarios.Checked;

        estacion.lecturaStdPack = chblecturaStdPack.Checked;

        // Cantidad de piezas correctas
        estacion.cantidadPiezasCorrectas = cantidadPiezasCorrectas.Checked;

        // Lectura de escaner
        estacion.lecturaEscaner = lecturaEscaner.Checked;

        // Incrementar +1
        estacion.incrementarDespues = incrementarDespues.Checked;

        // anotar fixure
        estacion.anotarFixure = chkFixure.Checked;

        // Configuraciones del sensor 1
        estacion.sensor1 = chkSensor1.Checked ? "SI" : "NO";
        estacion.apiSensor1 = txtDireccionIp1.Text;
        estacion.distanciaSensor1 = float.Parse(txtDistancia1.Text.Trim());
        estacion.tiempoDeteccion1 = int.Parse(txtSegundosSensor1.Text.Trim());

        // Configuraciones del sensor 2
        estacion.sensor2 = chkSensor2.Checked ? "SI" : "NO";
        estacion.apiSensor2 = txtDireccionIp2.Text;
        estacion.distanciaSensor2 = float.Parse(txtDistancia2.Text.Trim());
        estacion.tiempoDeteccion2 = int.Parse(txtSegundosSensor2.Text.Trim());

        estacion.zplSingle600 = txtZplSingle600.Value.Trim();
        estacion.zplMaster600 = txtZplMaster600.Value.Trim();
        estacion.zplImpresora3600 = txtZplImp3600.Value.Trim();
        estacion.zplImpresora4600 = txtZplImp4600.Value.Trim();
        estacion.mensajeAlerta = txtMensaje.Value.Trim();
        estacion.mensajeNoAlerta = txtMensajeNo.Value.Trim();
        estacion.tiempoAlerta = double.Parse(txtTiempo.Text.Trim());

        // lado
        estacion.lado = txtlado.SelectedValue;

        //modificamos los datos
        estacion.modificar();

        //insertamos suceso
        if (Request.QueryString["id"] != null && Request.QueryString["id"] != "")
        {
            this.wl.id = long.Parse(Request.QueryString["id"]); ;
            this.wl.obtenerWl();
        }
        else
        {
            this.wl.id = 0;
            this.wl.orden = "";
            this.wl.stdPack = 0;
        }

        //error
        lblMensaje.Text = "Linea modificada !";
        //mostramos mensaje de error
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "ln", "mesa();", true);

        Utilerias.insertarSuceso("Administracion", int.Parse(Request.QueryString["user"]), estacion.id, "Modificaciones a los Datos de la Linea", Utilerias.turno(), this.wl.id, this.wl.orden, this.wl.stdPack);

    }

    protected void txtGage_TextChanged(object sender, EventArgs e)
    {

    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        Excepciones exp = new Excepciones();

        //obtenemos los datos de los controles html
        prd.clave = claveTxt.Value;
        prd.descripcion = descTxt.Value;
        prd.idCliente = clnt.buscaId(clienteSlct.Value);
        prd.claveCliente = claveCTxt.Value;
        prd.claveCliente2 = claveC2Txt.Value.Trim();
        prd.stdPack = int.Parse(stdPackTxt.Value);
        prd.campo1 = campo1Txt.Value;
        prd.campo2 = campo2Txt.Value;
        prd.campo3 = campo3Txt.Value;
        prd.peso = double.Parse(pesoTxt.Value.Trim());
        prd.unidad = unidadSlct.SelectedValue;
        prd.taraContenedor = double.Parse(taraTxt.Value.Trim());
        prd.npContenedor = npTxt.Value.Trim();
        prd.materialHandlingCode = matH.Value.Trim();
        prd.alt = "";
        if (stdBolsa.Value != "")
        {
            prd.bolsa = int.Parse(stdBolsa.Value);
        }
        else
        {
            prd.bolsa = 0;
        }
        if (activoChk.Checked == true)
        {
            prd.activo = true;
        }
        else
        {
            prd.activo = false;
        }
        if (bolsaChk.Checked == true)
        {
            prd.impBolsa = "SI";
        }
        else
        {
            prd.impBolsa = "NO";
        }
        if (paqueteChk.Checked == true)
        {
            prd.paquete = "SI";
        }
        else
        {
            prd.paquete = "NO";
        }
        if (gageChk.Checked == true)
        {
            prd.noGage = "SI";
        }
        else
        {
            prd.noGage = "NO";
        }
        if (lecturaChk.Checked == true)
        {
            prd.lectura = "SI";
        }
        else
        {
            prd.lectura = "NO";
        }
        if (validacionHUChk.Checked == true)
        {
            prd.validacionHU = "SI";
        }
        else
        {
            prd.validacionHU = "NO";
        }
        if (individualx2.Checked == true)
        {
            prd.individualX2 = true;
        }
        else
        {
            prd.individualX2 = false;
        }
        prd.zpl = zplTxt.Value.Trim();
        prd.zplBolsa = bolsaTxt.Value.Trim();

        //excepciones
        exp.clave = claveTxt.Value;
        exp.descripcion = descTxt.Value;
        exp.idCliente = clnt.buscaId(clienteSlct.Value);
        exp.claveCliente = claveCTxt.Value;
        exp.claveCliente2 = claveC2Txt.Value.Trim();
        exp.stdPack = int.Parse(stdPackTxt.Value);
        exp.campo1 = campo1Txt.Value;
        exp.campo2 = campo2Txt.Value;
        exp.campo3 = campo3Txt.Value;
        exp.peso = double.Parse(pesoTxt.Value.Trim());
        exp.unidad = unidadSlct.SelectedValue;
        exp.taraContenedor = double.Parse(taraTxt.Value.Trim());
        exp.npContenedor = npTxt.Value.Trim();
        exp.materialHandlingCode = matH.Value.Trim();
        exp.linea = int.Parse(Request.QueryString["ln"]);
        if (stdBolsa.Value != "")
        {
            exp.bolsa = int.Parse(stdBolsa.Value);
        }
        else
        {
            exp.bolsa = 0;
        }
        if (activoChk.Checked == true)
        {
            exp.activo = true;
        }
        else
        {
            exp.activo = false;
        }
        if (bolsaChk.Checked == true)
        {
            exp.impBolsa = "SI";
        }
        else
        {
            exp.impBolsa = "NO";
        }
        if (paqueteChk.Checked == true)
        {
            exp.paquete = "SI";
        }
        else
        {
            exp.paquete = "NO";
        }
        if (gageChk.Checked == true)
        {
            exp.noGage = "SI";
        }
        else
        {
            exp.noGage = "NO";
        }
        if (lecturaChk.Checked == true)
        {
            exp.lectura = "SI";
        }
        else
        {
            exp.lectura = "NO";
        }
        exp.zpl = zplTxt.Value.Trim();
        exp.zplBolsa = bolsaTxt.Value.Trim();
        //exp///
        exp.impresoraSingle = ddlImpresoraInd.SelectedValue;
        exp.impresoraMaster = ddlImpresoraBolsa.SelectedValue;
        if (bolsaChk.Checked == true)
        {
            exp.impBolsa = "SI";
        }
        else
        {
            exp.impBolsa = "NO";
        }
        if (gageChk.Checked == true)
        {
            exp.noGage = "SI";
        }
        else
        {
            exp.noGage = "NO";
        }

        //validamos si es una actualizacion o una insercion
        if (idProducto.Value == "")
        {
            //buscamos si ya se dio de alta el producto
            if (prd.productoDuplicado())
            {
                //error
                lblMensaje.Text = "El Producto ya existe !";

                //mostramos mensaje de error
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "prdo", "productos();", true);
            }
            else
            {
                //insertamos en la bd
                prd.insertar("Catalogo");

                //insertamos en las exepciones
                exp.insertar();

                //error
                lblMensaje.Text = "Producto agregado !";
                //mostramos mensaje de error
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "prdo", "productos();", true);

                //limpiamos
                limpiar();

                //obtenemos el ultimo id
                prd.ultimoID();

            }
        }
        else
        {
            //si es false obtenemos el idProducto
            prd.id = int.Parse(idProducto.Value);

            //modificamos el producto
            prd.modificar("Catalogo");

            //validamos si se han seleccionado alguna impresora
            if (ddlImpresoraInd.SelectedValue != "" || ddlImpresoraBolsa.SelectedValue != "")
            {
                //buscamos si existe la excepcion
                if (!exp.existeExcepcion())
                {
                    exp.insertar();
                }
                else
                {
                    exp.modificar();
                }
            }

            //error
            lblMensaje.Text = "Producto Modificado !";
            //mostramos mensaje de error
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "prdo", "productos();", true);

            //limpiamos
            limpiar();
        }

        //validamos si el producto forma parte de un paquete
        if (prd.paquete == "SI")
        {
            //vamos a la siguiente pantalla
            //13012022 SE COMENTO A SOLICITUD
            //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "pr", "buscar('Paquete.aspx?idP=" + prd.id + "');", true);
        }
    }

    protected void eliminarLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos el idProducto
        prd.id = int.Parse(idProducto.Value);

        //eliminamos
        prd.eliminar();

        //error
        lblMensaje.Text = "Producto eliminado !";
        //mostramos mensaje de error
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "prdo", "productos();", true);

        //limpiamos
        limpiar();

    }

    protected void imprimirLbtn_Click(object sender, EventArgs e)
    {
        if (claveTxt.Value != "" && claveCTxt.Value != "")
        {
            string individual = "";
            //abrimos los archivos del zpl
            using (StreamReader reader = new StreamReader(Server.MapPath(@"zpl\Gage.txt")))
            {
                //obtnemos la info del archivo
                individual = reader.ReadToEnd();
            }

            //llenamos los datos necesarios
            individual = individual.Replace("@Gage", claveCTxt.Value);
            individual = individual.Replace("@Clave", claveTxt.Value);
            individual = individual.Replace("@CCliente", claveCTxt.Value);

            //imprimimos la etiqueta
            RawPrinterHelper.SendStringToPrinter(txtSingle.Text, individual);

            //mensaje
            lblMensaje.Text = "Imprimiendo !";
            
            //mandamos mensaje de que no hay numero de parte 
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "impError", "imprimir();", true);
        }
        else
        {
            //error
            lblMensaje.Text = "No hay Numero de Parte para Imprimir !";

            //mandamos mensaje de que no hay numero de parte 
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "impError", "imprimir();", true);
        }
    }

    internal void limpiar()
    {
        claveTxt.Value = "";
        txtNum.Text = string.Empty;
        descTxt.Value = "";
        clienteSlct.SelectedIndex = 0;
        claveCTxt.Value = "";
        stdPackTxt.Value = "2";
        campo1Txt.Value = "";
        campo2Txt.Value = "";
        campo3Txt.Value = "";
        pesoTxt.Value = "0";
        taraTxt.Value = "0";
        npTxt.Value = "";
        idProducto.Value = "";
        matH.Value = "";
        activoChk.Checked = false;
        bolsaChk.Checked = false;
        paqueteChk.Checked = false;
        gageChk.Checked = false;
        stdBolsa.Value = "0";
        zplTxt.Value = string.Empty;
        bolsaTxt.Value = string.Empty;
        ddlImpresoraInd.SelectedIndex = 0;
        ddlImpresoraBolsa.SelectedIndex = 0;
        validacionHUChk.Checked = false;
        individualx2.Checked = false;
    }
    
    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        user.nombre = nombreTxt.Value;
        user.usuario = usuarioTxt.Value;
        user.contrasena = passTxt.Value;
        user.perfil = perfilDdl.Value;

        if (activoChk.Checked == true)
            user.activo = false;
        else
            user.activo = true;
        user.linea = int.Parse(Request.QueryString["ln"]);

        //validamos si no existe un usuario con el mismo nombre
        if (user.existeNombre() == true)
        {
            //error
            lblMensaje.Text = "Nombre de Usuario ya existente !";
            //mostramos mensaje de error
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "existe1", "existeNombre();", true);
        }
        else
        {
            //si es false validamos que no exista un usuario con el mismo usuario
            if (user.existeUsuario() == true)
            {
                //error
                lblMensaje.Text = "Usuario ya existente !";
                //mostramos mensaje de error
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "existe2", "existeUsuario();", true);
            }
            else
            {
                //si es false insertamos en la tabla
                user.insertar();
                user.ultimoUsuario();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "rol('" + Request.QueryString["id"] + "', '" + Request.QueryString["user"] + "', " + Request.QueryString["ln"] + ", " + user.id + " );", true);
                
                //limpiamos
                nombreTxt.Value = "";
                usuarioTxt.Value = "";
                passTxt.Value = "";
                perfilDdl.SelectedIndex = 0;
                activoChk.Checked = true;
            }
        }
    }

    protected void lkbGuardarClnt_Click(object sender, EventArgs e)
    {
        if (txtClaveCliente.Text != "")
        {
            //obtenemos los datos de los textbox
            clnt.clave = txtClaveCliente.Text;
            clnt.descripcion = txtDescCliente.Text;
            if (activoClntChk.Checked == true)
                clnt.activo = true;
            else
                clnt.activo = false;
            clnt.infoGeneral = true;
            clnt.alterno = txtAlterno.Text.Trim();

            if (idCliente.Value == "")
            {
                //validamos si no existe una clave anterior
                if (!clnt.existe())
                {
                    //guardamos el cliente
                    clnt.insertar();

                    //error
                    lblMensaje.Text = "Cliente agregado !";
                    //mostramos mensaje de error
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar3", "clientesAdmin();", true);
                }
                else
                {
                    //error
                    lblMensaje.Text = "Ya existe un Cliente con esa clave !";
                    //mostramos mensaje de error
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar3", "existeCliente();", true);
                }
            }
            else
            {
                clnt.id = int.Parse(idCliente.Value);
                clnt.modificar();

                //error
                lblMensaje.Text = "Cliente modificado !";
                //mostramos mensaje de error
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "mod2", "clientesAdmin();", true);
            }

            //limpiamos
            txtClaveCliente.Text = string.Empty;
            txtDescCliente.Text = string.Empty;
            activoClntChk.Checked = true;
            txtAlterno.Text = string.Empty;
        }
    }

    protected void lkbEliminarClnt_Click(object sender, EventArgs e)
    {
        if (idCliente.Value != "")
        {
            clnt.id = int.Parse(idCliente.Value);

            clnt.eliminar();

            //error
            lblMensaje.Text = "Cliente Eliminado !";
            //mostramos mensaje de error
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar1", "existeCliente();", true);

            //limpiamos
            txtClaveCliente.Text = string.Empty;
            txtDescCliente.Text = string.Empty;
            activoClntChk.Checked = true;
            txtAlterno.Text = string.Empty;
        }
    }

    // BOTON PARA GUARDAR DE TIEMPOS MUERTOS
    protected void guardarTMLbtn_Click(object sender, EventArgs e) {
        if (descTMtxt.Text != "") {
            //obtenemos los datos necesarios
            tM.descripcion = descTMtxt.Text.Trim();
            tM.color = ddlColorTMuerto.SelectedValue;
            tM.alarma = chAlarma.Checked;

            if (hdfMuerto.Value != "") {
                tM.id = int.Parse(hdfMuerto.Value);
                tM.modificar();

                //error
                lblMensaje.Text = "Tiempo Muerto modificado !";
                //mostramos mensaje de error
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "mod1", "tiempoMuerto();", true);
            }
            else {
                //insertamos en la tabla
                tM.insertar();

                //error
                lblMensaje.Text = "Tiempo Muerto agregado !";
                //mostramos mensaje de error
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar1", "tiempoMuerto();", true);
            }

            //limpiamos
            descTMtxt.Text = string.Empty;
            hdfMuerto.Value = string.Empty;
        }
    }

    // METODO PARA ELIMINAR DE TIEMPOS MUERTOS
    protected void eliminarTMLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos los datos necesarios
        tM.id = int.Parse(hdfMuerto.Value);

        //borramos
        tM.eliminar();

        //error
        lblMensaje.Text = "Tiempo Muerto Eliminado !";
        //mostramos mensaje de error
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar1", "tiempoMuerto();", true);

        //limpiamos
        descTMtxt.Text = string.Empty;
        hdfMuerto.Value = string.Empty;
    }

    //-----------Pate para la busqueda con JQuery------------//
    //metodo para obtener los datos del producto
    [WebMethod]
    public static List<Excpt> excep(string clv, string ccliente, int ln)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                List<Excpt> custom = new List<Excpt>();
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Excepciones WHERE Clave = @clv AND ClaveCliente = @ccliente AND linea = @ln", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clv", clv));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", ccliente));
                    cmd.Parameters.Add(new SqlParameter("@ln", ln));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                custom.Add(new Excpt
                                {
                                    //obtenemos todos los datos del cliente
                                    impresoraSingle = reader["impresoraSingle"].ToString(),
                                    zplBolsa = reader["zplBolsa"].ToString(),
                                    impresoraMaster = reader["impresoraMaster"].ToString(),
                                    impBolsa = reader["impBolsa"].ToString(),
                                    noGage = reader["noGage"].ToString(),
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
    public class Excpt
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
        public string paquete { get; set; }
        public string noGage { get; set; }
        public string impresoraSingle { get; set; }
        public string zplBolsa { get; set; }
        public string impresoraMaster { get; set; }
        public int linea { get; set; }
        public string validacionHU { get; set; }
        public string individualX2 { get; set; }
    }

    protected void chkAutorizacionPP_CheckedChanged(object sender, EventArgs e) {
        if (chkAutorizacionPP.Checked) {
            chkAutorizacionPP.Checked = true;
        }
        else {
            chkAutorizacionPP.Checked = false;
        }

    }

    protected void chkAutorizacionOP_CheckedChanged(object sender, EventArgs e) {
        if (chkAutorizacionOP.Checked) {
            chkAutorizacionOP.Checked = true;
        }
        else {
            chkAutorizacionOP.Checked = false;
        }
    }
    protected void chkValidacionPresencia_CheckedChanged(object sender, EventArgs e)
    {
        if (chkPresencia.Checked)
        {
            chkPresencia.Checked = true;
        }
        else
        {
            chkPresencia.Checked = false;
        }
    }

    protected void chkConteoPLC_CheckedChanged(object sender, EventArgs e) {
        if (chkConteoPLC.Checked) {
            chkConteoPLC.Checked = true;
        }
        else {
            chkConteoPLC.Checked = false;
        }

    }
}