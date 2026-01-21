using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_EscogerOrdenes : System.Web.UI.Page {
    Ordenes ordenes;
    WorkLists wl;
    Linea estacion;
    Producto prd;
    CenterBlock CB;
    OrdenParcial oParcial;
    Random r = new Random();
    int usuario = 0;

    protected void Page_Load(object sender, EventArgs e) {
        if (Request.Cookies["app"] == null) {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        estacion = new Linea();
        ordenes = new Ordenes();
        wl = new WorkLists();
        prd = new Producto();
        oParcial = new OrdenParcial();
        CB = new CenterBlock();



        if (!IsPostBack) {
            llenarGrid("", "id", SortDirection.Descending);
        }
    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e) {
        string columna = e.SortExpression;
        SortDirection direction;

        if (ViewState["DIRECCION"] == null) {
            direction = SortDirection.Ascending;
            ViewState["DIRECCION"] = SortDirection.Descending;
        }
        else {
            direction = (SortDirection)ViewState["DIRECCION"];
            if (direction == SortDirection.Ascending) {
                ViewState["DIRECCION"] = SortDirection.Descending;
            }
            else {
                ViewState["DIRECCION"] = SortDirection.Ascending;
            }
        }

        llenarGrid(hdParametros.Value, columna, direction);
    }

    internal void llenarGrid(string filtro, string col, SortDirection dir) {
        string orden = "";

        if (dir == SortDirection.Ascending) {
            orden = "ASC";
        }
        else {
            orden = "DESC";
        }
        hdOrden.Value = orden;
        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();
        GridView1.DataSource = ordenes.ObtenerTablaOrdenes(filtro, col, orden, estacion.numero, estacion.lado, estacion.linea);
        GridView1.DataBind();
    } 

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e) {
        GridView1.PageIndex = e.NewPageIndex;
        llenarGrid(hdParametros.Value, "ID", SortDirection.Descending);
    }

    protected void Empezar_Click(object sender, EventArgs e) {
        // Se obtiene el id de la fila seleccionada
        LinkButton btn = (LinkButton)sender;
        string idBoton = btn.CommandArgument;

        // Se buscan los datos de la orden completa por medio del id
        Ordenes ordenesStart = new Ordenes();
        ordenesStart.id = int.Parse(idBoton);
        ordenesStart.Buscar();
        hdfWorklist.Value = ordenesStart.claveProducto;
        // Buscamos el producto
        ordenesStart.GetClaveProducto();
        VerificarSiExiste(ordenesStart);
    }

    internal void VerificarSiExiste(Ordenes ordenesStart) {
        wl.orden = ordenesStart.orden;
        //buscamos si la orden ya fue terminada
        if (wl.existeOrden()) {
            // Llenamos el numero de parte
            wl.worklist = ordenesStart.claveProducto;
            //preguntamos si existe con el nParte y está en pendiente
            if (wl.wlOrden()) {
                //validamos si ya está completa la orden
                WorkListDet det = new WorkListDet();
                det.idWl = wl.id;
                int cant = det.totalPiezaUsuario();
                hdfLeido.Value = cant.ToString();
                hdfIdWl.Value = wl.id.ToString();
                //buscamos el producto
                prd.clave = ordenesStart.claveProducto;
                prd.productoCliente();
                hdfPack.Value = prd.stdPack.ToString();
                hdfCliente.Value = prd.claveCliente.Trim();

                if (cant > 0) {
                    //mostramos la cantidad en el campo de texto
                    txtCantidad.Text = cant.ToString();
                    hdfOrden.Value = ordenesStart.orden;
                    preguntaMod.InnerText = "Esta Orden es parcial y cuenta con la cantida de " + cant + " piezas leidas, es correcto?";
                    //preguntamos si se cuenta con los materiales disponibles
                    ScriptManager.RegisterStartupScript(Page, GetType(), "seccion2", "$('#modalDisponible').modal('show');", true);
                    return;
                }
                else {
                    //validamos si tiene o no tiene center block
                    int idparte = int.Parse(prd.obtenerIdProductoPorNparte(ordenesStart.claveProducto));

                    DataTable dtCB = CB.obtenerCB(idparte);
                    int validacionCB = dtCB.Rows.Count;

                    if (validacionCB > 0) {
                        //vamos a la pagina del rfid
                        //vamos a validar center block
                        Response.Redirect("CenterBlockApp.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + ordenesStart.claveProducto);
                    }
                    else {
                        Response.Redirect("Cantidad.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + ordenesStart.claveProducto);
                    }
                }
            }
        } else {
            NoExisteOrden(ordenesStart);
        }
    }

    internal void NoExisteOrden(Ordenes ordenesStart) {
        // Insertamos los datos en la tabla de la worklist //
        prd.clave = ordenesStart.claveProducto; // AQUI CAMBIAR POR EL NOMBRE, PORQUE EN ESTE MOMENTO SE ESTA UTILIZANDO EL ID PARA BUSCAR Y BUSCA POR CLAVE NO POR ID
        prd.productoCliente();

        //tomamos los datos necesarios
        wl.estacion = int.Parse(Request.QueryString["ln"]);
        wl.stdPack = prd.stdPack;
        wl.stdBolsa = prd.bolsa;
        wl.idusuario = int.Parse(Request.Cookies["app"]["id"]);
        wl.usuario = Request.Cookies["app"]["usuario"];
        wl.worklist = ordenesStart.claveProducto;

        //insertamos en la tabla
        wl.insertar();
        wl.id = long.Parse(wl.ultimoId());

        //modificamos el numero de orden
        wl.orden = ordenesStart.orden;
        wl.modificarOrden();

        // Modificamos la cantidad
        wl.cantidad = ordenesStart.cantidad;
        wl.modificarCantidad();

        // Modificamos el rfid
        wl.rfid = ordenesStart.claveProducto;
        wl.modificarRfid();

        Response.Redirect("Principal.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"]);
    }

    protected void btnNo_Click(object sender, EventArgs e) {
        ScriptManager.RegisterStartupScript(Page, GetType(), "seccion4", "$('#modalCantidad').modal('show');", true);
    }

    protected void btnSi_Click(object sender, EventArgs e) {
        //ocultamos este cuadro
        ScriptManager.RegisterStartupScript(Page, GetType(), "seccion3", "$('#modalDisponible').modal('hide');", true);

        //insertamos en la tabla de ordenes parciales
        oParcial.linea = int.Parse(Request.QueryString["ln"]);
        oParcial.workList = hdfWorklist.Value;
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
            Redireccionar();
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e) {
        //hacemos el login del usuario de calidad
        Usuario user = new Usuario();
        user.usuario = txtUsuario.Text.Trim();
        user.contrasena = txtPass.Text.Trim();
        if (user.loginCalidad() == true) {
            //obtenemos los datos de la wl con el usuario autoriza ya modificado
            oParcial.id = long.Parse(hdfIdParcial.Value);
            oParcial.usuarioCalidad = user.id;
            //modificamos la autorizacion de la cantidad
            oParcial.modificarSI();

            //agregamos un evento
            //insertamos en la tabla de sucesos
            Utilerias.insertarSuceso("Acceso Calidad Normal", user.id, int.Parse(Request.QueryString["ln"]),
                "Autorización de Orden Parcial con la cantidad de piezas disponibles de " + txtCantidad.Text,
                Utilerias.turno(), long.Parse(hdfIdWl.Value), hdfWorklist.Value, int.Parse(hdfPack.Value));

            //hacemos el ajuste en la cantidad de piezas de la orden
            ajusteCantidad(double.Parse(hdfLeido.Value), double.Parse(txtCantidad.Text), user.id, prd.bolsa);

            //vamos a la siguiente pantalla
            siguientePagina(hdfRespuesta.Value);
        }
        else {
            //enviamos mensaje de error
            lblErrorLogin.Text = "Usuario no Encontrado !";
        }
    }

    internal void ajusteCantidad(double actual, double captura, int usuario, int bolsa) {
        //validamos si la captura es mayor a la actual
        if (captura > actual) {
            //comenzamos el query para hacer el insert de varios registros a la vez
            string query = "INSERT INTO WorkListDet(idWl, nParte, fechaAlta, lote, userMesa, autoriza, stdPack, stdBolsa) VALUES";
            for (double i = actual; i < captura; i++) {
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
        else {
            if (captura < actual) {
                //comenzamos el query para hacer el update de las piezas a lo introducido
                WorkListDet det = new WorkListDet();
                for (double i = actual; i > captura; i--) {
                    //obtenemos el ultimo id de detalles de la lista
                    det.idWl = long.Parse(hdfIdWl.Value);
                    det.ultimoRegistro();
                    //actualizamos a menos la cantidad de piezas leidas
                    det.ajustarAMenosOrden();
                }

            }
        }
    }

    //metodo para ir a la siguiente página
    internal void siguientePagina(string respuesta) {
        if (respuesta == "SI") {
            //generamos un numero random para la variable de reabrir la orden
            Random r = new Random();

            //validamos si tiene o no tiene center block
            int idparte = int.Parse(prd.obtenerIdProductoPorNparte(hdfWorklist.Value));

            DataTable dtCB = CB.obtenerCB(idparte);
            int validacionCB = dtCB.Rows.Count;

            if (validacionCB > 0) {
                //vamos a la pagina del rfid
                //vamos a validar center block
                Response.Redirect("CenterBlockApp.aspx?id=" + hdfIdWl.Value + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + hdfWorklist.Value);
            }
            else {
                Response.Redirect("Cantidad.aspx?id=" + hdfIdWl.Value + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"] + "&nparte=" + hdfWorklist.Value);
            }
        }
        else {
            Response.Redirect("WorkList.aspx?ln=" + Request.QueryString["ln"]);
        }
    }

    //Metodo login por QR
    protected void btnQR_Click(object sender, EventArgs e) {
        //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "$('#myQR').modal('hide');", true);
        lblErrorQR.Text = "";
        //Obtenemos el usuario mediante el QR
        Usuario user = new Usuario();
        user.qr = TextQR.Text;
        if (user.obtenerUsuarioByQR() == true) {
            //obtenemos los datos de la wl con el usuario autoriza ya modificado
            oParcial.id = long.Parse(hdfIdParcial.Value);
            oParcial.usuarioCalidad = user.id;
            //modificamos la autorizacion de la cantidad
            oParcial.modificarSI();

            //agregamos un evento
            //insertamos en la tabla de sucesos
            Utilerias.insertarSuceso("Acceso Calidad QR", user.id, int.Parse(Request.QueryString["ln"]),
                "Autorización de Orden Parcial con la cantidad de piezas disponibles de " + txtCantidad.Text,
                Utilerias.turno(), long.Parse(hdfIdWl.Value), hdfWorklist.Value, int.Parse(hdfPack.Value));

            //hacemos el ajuste en la cantidad de piezas de la orden
            ajusteCantidad(double.Parse(hdfLeido.Value), double.Parse(txtCantidad.Text), user.id, prd.bolsa);

            //vamos a la siguiente pantalla
            siguientePagina(hdfRespuesta.Value);
        }
        else {
            Console.WriteLine("No se localizo el usuario");
            //enviamos mensaje de error
            lblErrorQR.Text = "Usuario no encontrado, intenta de nuevo !";
            TextQR.Text = "";
            TextQR.Focus();
            //mostramos el modal de qr
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "11", "CalidadQR();", true);
        }
    }

    protected void Timer2_Tick(object sender, EventArgs e) {
        //buscamos si el login se realizó
        usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

        //validamos que el usuario no sea vacio
        if (usuario > 0) {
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
                "piezas disponibles de: " + txtCantidad.Text, Utilerias.turno(), long.Parse(hdfIdWl.Value), hdfWorklist.Value, int.Parse(hdfPack.Value));

            //desactivamos el login de huella
            Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

            //hacemos el ajuste en la cantidad de piezas de la orden
            ajusteCantidad(double.Parse(hdfLeido.Value), double.Parse(txtCantidad.Text), usuario, prd.bolsa);

            //cerramos el modal y vamos a la siguiente pagina
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myHuella').modal('hide');", true);
            siguientePagina(hdfRespuesta.Value);
        }
    }
    protected void txtCantidad_TextChanged(object sender, EventArgs e) {
        //insertamos en las ordenes parciales
        insertarParcial();
    }

    protected void btnAceptar_Click(object sender, EventArgs e) {
        //insertamos en las ordenes parciales
        insertarParcial();
    }

    protected void btnContinuar_Click(object sender, EventArgs e) {
        //redirigimos a la pantalla principal
        siguientePagina("SI");
    }

    protected void btnRegresar_Click(object sender, EventArgs e) {
        //vamos a la pantalla para comenzar a leer una orden nueva
        siguientePagina("NO");
    }

    //metodo para insertar en ordenes parciales
    internal void insertarParcial() {
        //insertamos en la tabla de ordenes parciales
        oParcial.linea = int.Parse(Request.QueryString["ln"]);
        oParcial.workList = hdfWorklist.Value;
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
            Redireccionar();
        }
    }

    internal void Redireccionar() {
        Linea linea = new Linea();

        // Buscamos en que linea estamos
        linea.id = int.Parse(Request.QueryString["ln"]);
        linea.buscar();

        // Si la orden no fue reabierta
        if (Request.QueryString["ret"] != null) {
            if (linea.anotarFixure) {
                //vamos a la pantalla fixure
                Response.Redirect("Fixure.aspx?id=" + hdfWorklist.Value + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
            }
            else {
                // Insertamos el mismo numero de orden en la fixure
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                wl.rfid = wl.worklist;
                wl.modificarRfid();
                if (linea.anotarComponentes) { // Verificamos si anotar componentes esta habilitado
                    //vamos a la pagina para pedir el numero de partes
                    Response.Redirect("ComponenteWl.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                }
                else {
                    // Verificamos si anotar usuarios esta habilitado
                    if (linea.anotarUsuarios) {
                        // Redireccionamos a UsuariosWl.aspx
                        if (Request.QueryString["pqt"] == "si") {
                            Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                        }
                        else {
                            Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                        }
                    }
                    else {
                        // Redireccionamos a Alertas.aspx
                        if (linea.alerta) // Si tiene alerta la linea
                            {
                            wl.id = long.Parse(Request.QueryString["id"]);
                            wl.obtenerWl();

                            if (Request.QueryString["pqt"] == "si") {
                                Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + wl.worklist);
                            }
                            else {
                                Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + wl.worklist);
                            }
                        }
                        else // Si no tiene alerta
                        {
                            if (Request.QueryString["pqt"] == "si") {
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                            }
                            else {
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                            }
                        }
                    }
                }
            }
        } // Si si fue reabierta
        else {
            if (linea.anotarFixure) {
                //vamos a la pantalla fixure
                Response.Redirect("Fixure.aspx?id=" + hdfIdWl.Value + "&ln=" + Request.QueryString["ln"]);
            }
            else {
                // Insertamos el mismo numero de orden en la fixure
                wl.id = long.Parse(hdfIdWl.Value);
                wl.obtenerWl();

                wl.rfid = wl.worklist;
                wl.modificarRfid();
                // Verificamos si anotar componentes esta habilitado
                if (linea.anotarComponentes) {
                    //vamos a la pagina para pedir el numero de partes
                    Response.Redirect("ComponenteWl.aspx?id=" + hdfIdWl.Value + "&ln=" + Request.QueryString["ln"]);
                }
                else {
                    // Verificamos si anotar usuarios esta habilitado
                    if (linea.anotarUsuarios) {
                        // Redireccionamos a UsuariosWl.aspx
                        if (Request.QueryString["pqt"] == "si") {
                            Response.Redirect("UsuariosWl.aspx?id=" + hdfIdWl.Value + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                        }
                        else {
                            Response.Redirect("UsuariosWl.aspx?id=" + hdfIdWl.Value + "&ln=" + Request.QueryString["ln"]);
                        }
                    }
                    else {
                        // Redireccionamos a Alertas.aspx
                        if (linea.alerta) // Si tiene alerta la linea
                            {
                            wl.id = long.Parse(hdfIdWl.Value);
                            wl.obtenerWl();

                            if (Request.QueryString["pqt"] == "si") {
                                Response.Redirect("Alertas.aspx?id=" + hdfIdWl.Value + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + wl.worklist);
                            }
                            else {
                                Response.Redirect("Alertas.aspx?id=" + hdfIdWl.Value + "&ln=" + Request.QueryString["ln"] + "&nparte=" + wl.worklist);
                            }
                        }
                        else // Si no tiene alerta
                        {
                            if (Request.QueryString["pqt"] == "si") {
                                Response.Redirect("Principal.aspx?id=" + hdfIdWl.Value + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                            }
                            else {
                                Response.Redirect("Principal.aspx?id=" + hdfIdWl.Value + "&ln=" + Request.QueryString["ln"]);
                            }
                        }
                    }
                }
            }
        }
    }
}