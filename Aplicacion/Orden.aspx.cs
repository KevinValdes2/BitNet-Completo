using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Aplicacion_Orden : System.Web.UI.Page
{
    Linea estacion;
    OrdenParcial oParcial;
    Producto prd;
    WorkLists wl;
    CenterBlock CB;
    int usuario = 0;
    Random r = new Random();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        estacion = new Linea();
        oParcial = new OrdenParcial();
        prd = new Producto();
        wl = new WorkLists();
        CB = new CenterBlock();

        if (!IsPostBack)
        {
            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");
            txtWl.Focus();

        }
    }

    protected void txtWl_TextChanged(object sender, EventArgs e)
    {
        //verificamos si la validacion es correcta
        if (IsValid)
        {
            Label estacion = (Label)this.Master.FindControl("lblLinea");

            //preguntamos si el nparte está vacio
            if (Request.QueryString["nparte"] != null)
            {
                //buscamos el producto
                prd.clave = Request.QueryString["nparte"];
                prd.productoCliente();

                //tomamos los datos necesarios
                wl.estacion = int.Parse(Request.QueryString["ln"]);
                wl.worklist = prd.clave;
                wl.stdPack = prd.stdPack;
                wl.orden = txtWl.Text.Trim();
                wl.stdBolsa = prd.bolsa;
                wl.idusuario = int.Parse(Request.Cookies["app"]["id"]);
                wl.usuario = Request.Cookies["app"]["usuario"];

                //insertamos en la tabla
                wl.insertar();

                //modificamos el numero de orden
                wl.id = long.Parse(wl.ultimoId());
                wl.modificarOrden();


                //validamos si tiene o no tiene center block
                int idparte = int.Parse(prd.obtenerIdProductoPorNparte(Request.QueryString["nparte"]));

                DataTable dtCB = CB.obtenerCB(idparte);
                int validacionCB = dtCB.Rows.Count;

                if (validacionCB > 0) 
                {
                    
                    //vamos a validar center block
                    Response.Redirect("CenterBlockApp.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
                }
                else
                {
                    //vamos a la pagina del rfid
                    Response.Redirect("Cantidad.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
                }

               
            }
            else
            {
                //obtenemos el id del url
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.orden = txtWl.Text.Trim();

                //modificamos el numero de orden
                wl.modificarOrden();

                //validamos si tiene o no tiene center block
                int idparte = int.Parse(prd.obtenerIdProductoPorNparte(Request.QueryString["nparte"]));

                DataTable dtCB = CB.obtenerCB(idparte);
                int validacionCB = dtCB.Rows.Count;

                if (validacionCB > 0)
                {
                    //vamos a la pagina del rfid
                    //vamos a validar center block
                    Response.Redirect("CenterBlockApp.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
                }
                else
                {
                    Response.Redirect("Cantidad.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
                }
            }
        }
        else
        {
            txtWl.Text = "";
            txtWl.Focus();
        }
    }

    protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //validamos si la orden tiene el numero de caracteres correcto
        if (txtWl.Text.Trim().Length == 6)
        {
            wl.orden = txtWl.Text.Trim();

            //buscamos si la orden ya fue terminada
            if (wl.existeOrden())
            {
                //preguntamos si el nparte está vacio
                if (Request.QueryString["nparte"] != null)
                {
                    //tomamos el dato y lo buscamos en la tabla
                    wl.worklist = Request.QueryString["nparte"];

                    //preguntamos si existe con el nParte y está en pendiente
                    if (wl.wlOrden())
                    {
                        //validamos si ya está completa la orden
                        WorkListDet det = new WorkListDet();
                        det.idWl = wl.id;
                        int cant = det.PiezasBuenas();
                        hdfLeido.Value = cant.ToString();
                        hdfIdWl.Value = wl.id.ToString();
                        //buscamos el producto
                        prd.clave = Request.QueryString["nparte"];
                        prd.productoCliente();
                        hdfPack.Value = prd.stdPack.ToString();
                        hdfCliente.Value = prd.claveCliente.Trim();

                        if (wl.cantidad == cant)
                        {
                            //si ya está completa mostramos mensaje preguntando si se requiere continuar
                            ScriptManager.RegisterStartupScript(Page, GetType(), "seccion1", "$('#modalPregunta').modal('show');", true);
                            args.IsValid = false;
                        }
                        else
                        {
                            if (cant > 0)
                            {
                                //mostramos la cantidad en el campo de texto
                                txtCantidad.Text = cant.ToString();
                                hdfOrden.Value = txtWl.Text.Trim();
                                preguntaMod.InnerText = "Esta Orden es parcial y cuenta con la cantida de " + cant + " piezas leidas, es correcto?";
                                //preguntamos si se cuenta con los materiales disponibles
                                ScriptManager.RegisterStartupScript(Page, GetType(), "seccion2", "$('#modalDisponible').modal('show');", true);
                                args.IsValid = false;
                            }
                            else
                            {


                                //validamos si tiene o no tiene center block
                                int idparte = int.Parse(prd.obtenerIdProductoPorNparte(Request.QueryString["nparte"]));

                                DataTable dtCB = CB.obtenerCB(idparte);
                                int validacionCB = dtCB.Rows.Count;

                                if (validacionCB > 0)
                                {
                                    //vamos a la pagina del rfid
                                    //vamos a validar center block
                                    Response.Redirect("CenterBlockApp.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
                                }
                                else
                                {
                                    Response.Redirect("Cantidad.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
                                }
                            }
                        }
                    }
                    else
                    {
                        //enviamos el parametro en true
                        args.IsValid = true;
                    }
                }

                //preguntamos si el id está vacio
                if (Request.QueryString["id"] != null)
                {
                    args.IsValid = true;
                }
            }
            //else
            //{
            //    CustomValidator1.ErrorMessage = "La Orden ya fue procesada anteriormente";
            //    args.IsValid = false;
            //}
        }
        else
        {
            CustomValidator1.ErrorMessage = "La Orden no tiene el minimo de caracteres";
            args.IsValid = false;
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        //regresamos a la pagina principal
        Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        //hacemos el login del usuario de calidad
        Usuario user = new Usuario();
        user.usuario = txtUsuario.Text.Trim();
        user.contrasena = txtPass.Text.Trim();
        if (user.loginCalidad() == true)
        {
            //obtenemos los datos de la wl con el usuario autoriza ya modificado
            oParcial.id = long.Parse(hdfIdParcial.Value);
            oParcial.usuarioCalidad = user.id;
            //modificamos la autorizacion de la cantidad
            oParcial.modificarSI();

            //agregamos un evento
            //insertamos en la tabla de sucesos
            Utilerias.insertarSuceso("Acceso Calidad Normal", user.id, int.Parse(Request.QueryString["ln"]),
                "Autorización de Orden Parcial con la cantidad de piezas disponibles de " + txtCantidad.Text,
                Utilerias.turno(), long.Parse(hdfIdWl.Value), txtWl.Text, int.Parse(hdfPack.Value));

            //hacemos el ajuste en la cantidad de piezas de la orden
            ajusteCantidad(double.Parse(hdfLeido.Value), double.Parse(txtCantidad.Text), user.id, prd.bolsa);

            //vamos a la siguiente pantalla
            siguientePagina(hdfRespuesta.Value);
        }
        else
        {
            //enviamos mensaje de error
            lblErrorLogin.Text = "Usuario no Encontrado !";
        }
    }

    protected void Timer2_Tick(object sender, EventArgs e)
    {
        //buscamos si el login se realizó
        usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

        //validamos que el usuario no sea vacio
        if (usuario > 0)
        {
            //desactivamos el timer de la huella
            Timer2.Enabled = false;

            //si es por aprobacion de calidad hacemos lo siguiente
            //obtenemos los datos de la wl con el usuario autoriza ya modificado
            oParcial.id = long.Parse(hdfIdParcial.Value);
            oParcial.usuarioCalidad = usuario;
            //modificamos la autorizacion de la cantidad
            oParcial.modificarSI();

            //insertamos el suceso
            Utilerias.insertarSuceso("Acceso Calidad Huella", usuario, int.Parse(Request.QueryString["ln"]), "Autorización de Orden Parcial con la cantidad de " +
                "piezas disponibles de: " + txtCantidad.Text, Utilerias.turno(), long.Parse(hdfIdWl.Value), txtWl.Text, int.Parse(hdfPack.Value));

            //desactivamos el login de huella
            Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

            //hacemos el ajuste en la cantidad de piezas de la orden
            ajusteCantidad(double.Parse(hdfLeido.Value), double.Parse(txtCantidad.Text), usuario, prd.bolsa);

            //cerramos el modal y vamos a la siguiente pagina
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myHuella').modal('hide');", true);
            siguientePagina(hdfRespuesta.Value);
        }
    }

    //Metodo login por QR
    protected void btnQR_Click(object sender, EventArgs e)
    {
        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "$('#myQR').modal('hide');", true);
        lblErrorQR.Text = "";
        //Obtenemos el usuario mediante el QR
        Usuario user = new Usuario();
        user.qr = TextQR.Text;
        if (user.obtenerUsuarioByQR() == true)
        {
            //obtenemos los datos de la wl con el usuario autoriza ya modificado
            oParcial.id = long.Parse(hdfIdParcial.Value);
            oParcial.usuarioCalidad = user.id;
            //modificamos la autorizacion de la cantidad
            oParcial.modificarSI();

            //agregamos un evento
            //insertamos en la tabla de sucesos
            Utilerias.insertarSuceso("Acceso Calidad QR", user.id, int.Parse(Request.QueryString["ln"]),
                "Autorización de Orden Parcial con la cantidad de piezas disponibles de " + txtCantidad.Text,
                Utilerias.turno(), long.Parse(hdfIdWl.Value), txtWl.Text, int.Parse(hdfPack.Value));

            //hacemos el ajuste en la cantidad de piezas de la orden
            ajusteCantidad(double.Parse(hdfLeido.Value), double.Parse(txtCantidad.Text), user.id, prd.bolsa);

            //vamos a la siguiente pantalla
            siguientePagina(hdfRespuesta.Value);
        }
        else
        {
            Console.WriteLine("No se localizo el usuario");
            //enviamos mensaje de error
            lblErrorQR.Text = "Usuario no encontrado, intenta de nuevo !";
            TextQR.Text = "";
            TextQR.Focus();
            //mostramos el modal de qr
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "11", "CalidadQR();", true);
        }
    }

    protected void btnSi_Click(object sender, EventArgs e)
    {
        //ocultamos este cuadro
        ScriptManager.RegisterStartupScript(Page, GetType(), "seccion3", "$('#modalDisponible').modal('hide');", true);

        //insertamos en la tabla de ordenes parciales
        oParcial.linea = int.Parse(Request.QueryString["ln"]);
        oParcial.workList = Request.QueryString["nparte"];
        oParcial.orden = hdfOrden.Value.Trim();
        oParcial.rfid = hdfCliente.Value;
        oParcial.cantidadDisponible = double.Parse(txtCantidad.Text);
        oParcial.cantidadLeida = double.Parse(hdfLeido.Value);
        oParcial.usuarioLinea = int.Parse(Request.Cookies["app"]["id"]);
        oParcial.continuarOrden = "SI";
        oParcial.insertar();
        hdfIdParcial.Value = oParcial.id.ToString();
        hdfRespuesta.Value = "SI";
        //validamos si se autoriza con huella o normal
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();
        if (estacion.autorizacionOP) {
            //preguntamos si el modal es de login normal o login huella
            if (estacion.huella == "SI") {
                //realizamos el insert en la tabla de logHuella
                Utilerias.accesoCalidad(int.Parse(Request.QueryString["ln"]), "Calidad");

                //activamos el timer para buscar los datos
                Timer2.Enabled = true;

                //mostramos el modal de huella
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "CalidadHuella();", true);
            }
            else if (estacion.qr == "SI") {
                //mostramos el modal de qr
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadQR();", true);
            }
            else {
                //mostramos el modal de login
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLogin').modal('show');", true);

                //focus en el campo de usuarios
                txtUsuario.Focus();
            }
        }
        else {
            //vamos a la siguiente pantalla
            siguientePagina(hdfRespuesta.Value);
        }
        
    }

    protected void btnNo_Click(object sender, EventArgs e)
    {
        //insertamos en la tabla de ordenes parciales
        //oParcial.linea = int.Parse(Request.QueryString["ln"]);
        //oParcial.workList = Request.QueryString["nparte"];
        //oParcial.orden = hdfOrden.Value.Trim();
        //oParcial.rfid = hdfCliente.Value;
        //oParcial.cantidadDisponible = 0;
        //oParcial.cantidadLeida = double.Parse(hdfLeido.Value);
        //oParcial.usuarioLinea = int.Parse(Request.Cookies["app"]["id"]);
        //oParcial.continuarOrden = "NO";
        //oParcial.insertar();
        //hdfIdParcial.Value = oParcial.id.ToString();
        //hdfRespuesta.Value = "NO";
        ////validamos si se autoriza con huella o normal
        //estacion.id = int.Parse(Request.QueryString["ln"]);
        //estacion.buscar();

        ////preguntamos si el modal es de login normal o login huella
        //if (estacion.huella == "SI")
        //{
        //    //realizamos el insert en la tabla de logHuella
        //    Utilerias.accesoCalidad(int.Parse(Request.QueryString["ln"]), "Calidad");

        //    //activamos el timer para buscar los datos
        //    Timer2.Enabled = true;

        //    //mostramos el modal de huella
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "CalidadHuella();", true);
        //}
        //else
        //{
        //    //mostramos el modal de login
        //    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLogin').modal('show');", true);

        //    //focus en el campo de usuarios
        //    txtUsuario.Focus();
        //}

        //mostramos el cuadro para llenar la cantidad
        ScriptManager.RegisterStartupScript(Page, GetType(), "seccion4", "$('#modalCantidad').modal('show');", true);

    }

    protected void txtCantidad_TextChanged(object sender, EventArgs e)
    {
        //insertamos en las ordenes parciales
        insertarParcial();
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        //insertamos en las ordenes parciales
        insertarParcial();
    }

    protected void btnContinuar_Click(object sender, EventArgs e)
    {
        //redirigimos a la pantalla principal
        siguientePagina("SI");
    }

    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        //vamos a la pantalla para comenzar a leer una orden nueva
        siguientePagina("NO");
    }

    //metodo para ir a la siguiente página
    internal void siguientePagina(string respuesta)
    {
        if (respuesta == "SI")
        {
            //generamos un numero random para la variable de reabrir la orden
            Random r = new Random();

            //validamos si tiene o no tiene center block
            int idparte = int.Parse(prd.obtenerIdProductoPorNparte(Request.QueryString["nparte"]));

            DataTable dtCB = CB.obtenerCB(idparte);
            int validacionCB = dtCB.Rows.Count;

            if (validacionCB > 0)
            {
                //vamos a la pagina del rfid
                //vamos a validar center block
                Response.Redirect("CenterBlockApp.aspx?id=" + hdfIdWl.Value + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
            }
            else
            {
                Response.Redirect("Cantidad.aspx?id=" + hdfIdWl.Value + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
            }
        }
        else
        {
            Response.Redirect("WorkList.aspx?ln=" + Request.QueryString["ln"]);
        }
    }

    //metodo para ajustar el total de 
    internal void ajusteCantidad(double actual, double captura, int usuario, int bolsa)
    {
        //validamos si la captura es mayor a la actual
        if (captura > actual)
        {
            //comenzamos el query para hacer el insert de varios registros a la vez
            string query = "INSERT INTO WorkListDet(idWl, nParte, fechaAlta, lote, userMesa, autoriza, stdPack, stdBolsa) VALUES";
            for (double i = actual; i < captura; i++)
            {
                //generamos los values para insertar
                query += "(" + hdfIdWl.Value + ", '" + hdfCliente.Value + "', GETDATE(), CONCAT('Ajuste de Lectura de Pieza de la WorkList con ID ', " + hdfIdWl.Value + ", ' Fecha ', GETDATE()), "
                    + Request.Cookies["app"]["id"] + ", " + usuario + ", " + hdfPack.Value + ", " + bolsa + "),";
            }

            //quitamos la ultima coma
            query = query.Substring(0, query.Length - 1);

            //insertamos en la tabla
            WorkListDet det = new WorkListDet();
            det.ajustarAMasOrden(query);
        }
        else
        {
            if (captura < actual)
            {
                //comenzamos el query para hacer el update de las piezas a lo introducido
                WorkListDet det = new WorkListDet();
                for (double i = actual; i > captura; i--)
                {
                    //obtenemos el ultimo id de detalles de la lista
                    det.idWl = long.Parse(hdfIdWl.Value);
                    det.ultimoRegistro();
                    //actualizamos a menos la cantidad de piezas leidas
                    det.ajustarAMenosOrden();
                }

            }
        }
    }

    //metodo para insertar en ordenes parciales
    internal void insertarParcial()
    {
        //insertamos en la tabla de ordenes parciales
        oParcial.linea = int.Parse(Request.QueryString["ln"]);
        oParcial.workList = Request.QueryString["nparte"];
        oParcial.orden = hdfOrden.Value.Trim();
        oParcial.rfid = hdfCliente.Value;
        oParcial.cantidadDisponible = double.Parse(txtCantidad.Text);
        oParcial.cantidadLeida = double.Parse(hdfLeido.Value);
        oParcial.usuarioLinea = int.Parse(Request.Cookies["app"]["id"]);
        oParcial.continuarOrden = "SI";
        oParcial.insertar();
        hdfIdParcial.Value = oParcial.id.ToString();
        hdfRespuesta.Value = "SI";
        //validamos si se autoriza con huella o normal
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        //preguntamos si el modal es de login normal o login huella
        if (estacion.autorizacionOP) {
            if (estacion.huella == "SI") {
                //realizamos el insert en la tabla de logHuella
                Utilerias.accesoCalidad(int.Parse(Request.QueryString["ln"]), "Calidad");

                //activamos el timer para buscar los datos
                Timer2.Enabled = true;

                //mostramos el modal de huella
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cal", "CalidadHuella();", true);
            }
            else if (estacion.qr == "SI") {
                //mostramos el modal de qr
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadQR();", true);
            }
            else {
                //mostramos el modal de login
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLogin').modal('show');", true);

                //focus en el campo de usuarios
                txtUsuario.Focus();
            }
        }
        else {
            //hacemos el ajuste en la cantidad de piezas de la orden
            int userID;
            try {
                userID = int.Parse(Request.Cookies["app"]["id"].ToString());
            }
            catch (Exception) {
                userID = 0;
            }
            ajusteCantidad(double.Parse(hdfLeido.Value), double.Parse(txtCantidad.Text), userID, prd.bolsa);

            //vamos a la siguiente pantalla
            siguientePagina(hdfRespuesta.Value);
        }
        
    }

}