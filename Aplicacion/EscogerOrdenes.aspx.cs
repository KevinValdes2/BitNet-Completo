using System;
using System.Activities.Statements;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services;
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

    internal void llenarGrid(string filtro, string col, SortDirection dir)
    {
        string orden = dir == SortDirection.Ascending ? "ASC" : "DESC";
        hdOrden.Value = orden;
        Cliente cliente = new Cliente();
        int idClienteGeneral = cliente.GetIdClienteGeneral();

        estacion.id = int.Parse(Request.QueryString["ln"]);
        estacion.buscar();

        DataTable dtOrdenes = ordenes.ObtenerTablaOrdenes(filtro, col, orden, estacion.numero, estacion.lado, estacion.linea);

        // Añadir columna IconoHtml
        dtOrdenes.Columns.Add("IconoHtml", typeof(string));

        foreach (DataRow row in dtOrdenes.Rows)
        {
            int nParteId = int.Parse(row["nParte"].ToString());
            Producto prdVerificar = new Producto { id = nParteId };
            prdVerificar.SearchById();

            int cantidadOrden = int.Parse(row["cantidad"].ToString());
            int stdPackOrden;
            // Verificar si 'stdpack' es nulo
            if (row["stdpack"] == DBNull.Value)
            {
                stdPackOrden = cantidadOrden;
            }
            else
            {
                stdPackOrden = int.Parse(row["stdpack"].ToString());
            }

            // Verificar si falta información, si el idCliente coincide con el idClienteGeneral, o si cantidad es igual a stdPack
            bool faltaInformacion = NoSeleccionar(
                new List<string> { 
                prdVerificar.clave, 
                prdVerificar.claveCliente, 
                prdVerificar.rfid, 
                prdVerificar.descripcion,
                prdVerificar.molde,
                prdVerificar.machineName,
                prdVerificar.metaPieza
                },
                new List<int> { prdVerificar.idCliente },
                new List<bool> { prdVerificar.activo }
            ) 
            || prdVerificar.idCliente == idClienteGeneral 
            || cantidadOrden == stdPackOrden;

            string iconoHtml = faltaInformacion
                ? "<img src='recursos/caution.png' alt='Precaución' style='width: 40px; height: 40px;' />"
                : "<i class='fa fa-arrow-right'></i>";

            row["IconoHtml"] = iconoHtml;
        }

        GridView1.DataSource = dtOrdenes;
        GridView1.DataBind();
    }



    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e) {
        GridView1.PageIndex = e.NewPageIndex;
        llenarGrid(hdParametros.Value, "ID", SortDirection.Descending);
    }

    protected void Empezar_Click(object sender, EventArgs e)
    {
        // Se obtiene el id de la fila seleccionada
        LinkButton btn = (LinkButton)sender;
        string idBoton = btn.CommandArgument;
        ordenAIniciar.Value = idBoton;

        Cliente cliente = new Cliente();
        int idClienteGeneral = cliente.GetIdClienteGeneral();

        // Se buscan los datos de la orden completa por medio del id
        Ordenes ordenesStart = new Ordenes();
        ordenesStart.id = int.Parse(idBoton);
        ordenesStart.Buscar();
        hdfWorklist.Value = ordenesStart.claveProducto;

        // Buscar la informacion del numero de parte
        Producto prdVerificar = new Producto();
        prdVerificar.id = int.Parse(ordenesStart.nParte);
        prdVerificar.SearchById();

        int cantidadOrden = ordenesStart.cantidad;
        int stdPackOrden = ordenesStart.stdpack;

        // Crear listas para almacenar los campos obligatorios y opcionales faltantes
        List<string> configuracionesObligatorias = new List<string>();
        List<string> configuracionesOpcionales = new List<string>();

        // Verificar cada campo obligatorio y añadir el mensaje adecuado si falta
        if (string.IsNullOrEmpty(prdVerificar.clave)) configuracionesObligatorias.Add("Falta Clave");
        if (string.IsNullOrEmpty(prdVerificar.claveCliente)) configuracionesObligatorias.Add("Falta Clave Cliente");
        if (string.IsNullOrEmpty(prdVerificar.rfid)) configuracionesObligatorias.Add("Falta RFID");
        if (string.IsNullOrEmpty(prdVerificar.descripcion)) configuracionesObligatorias.Add("Falta Descripción");
        if (prdVerificar.idCliente == 0) configuracionesObligatorias.Add("Falta Seleccionar el Cliente");
        if (!prdVerificar.activo) configuracionesObligatorias.Add("Falta activar el Producto");

        if (string.IsNullOrEmpty(prdVerificar.molde)) 
        {
            configuracionesObligatorias.Add("Falta Molde");
        }

        if (string.IsNullOrEmpty(prdVerificar.machineName)) 
        {
            configuracionesObligatorias.Add("Falta Nombre de Máquina");
        }
        
        if (string.IsNullOrEmpty(prdVerificar.metaPieza) || prdVerificar.metaPieza == "0") 
        {
            configuracionesObligatorias.Add("Falta Meta");
        }

        if (stdPackOrden <= 0)
        {
            configuracionesObligatorias.Add("El StdPack no es válido (es 0).");
        }
        
        // Verificar condiciones opcionales
        bool esClienteGeneral = prdVerificar.idCliente == idClienteGeneral;
        bool cantidadEsStdPack = cantidadOrden == stdPackOrden || stdPackOrden == 0;

        if (esClienteGeneral) configuracionesOpcionales.Add("Cambiar el cliente del producto porque es el cliente general");
        if (cantidadEsStdPack) configuracionesOpcionales.Add("Cambiar el stdpack de la orden");

        // Generar el HTML para el mensaje con listas y estilos de colores
        string mensajeObligatorio = "";
        if (configuracionesObligatorias.Count > 0)
        {
            mensajeObligatorio = "<p style='color: red;'>Se deben de realizar las siguientes configuraciones en el producto:</p><ul>";
            foreach (var config in configuracionesObligatorias)
            {
                mensajeObligatorio += "<li>" + config + "</li>";
            }
            mensajeObligatorio += "</ul>";
        }

        string mensajeOpcional = "";
        if (configuracionesOpcionales.Count > 0)
        {
            mensajeOpcional = "<p style='color: blue;'>Se recomienda realizar las siguientes configuraciones:</p><ul>";
            foreach (var config in configuracionesOpcionales)
            {
                mensajeOpcional += "<li>" + config + "</li>";
            }
            mensajeOpcional += "</ul>";
        }

        // Unir ambos mensajes, si existen, en el mensaje final
        string mensajeFaltante = mensajeObligatorio + mensajeOpcional;

        // Mostrar el mensaje en el modal si hay configuraciones faltantes
        bool contieneObligatorios = configuracionesObligatorias.Count > 0;
        bool noSeleccionar = configuracionesObligatorias.Count > 0 || configuracionesOpcionales.Count > 0;

        if (noSeleccionar)
        {
            string script = "$('#faltaInfoProducto .modal-body .mensaje').html(`" + mensajeFaltante + "`); $('#faltaInfoProducto').modal('show');";
            ScriptManager.RegisterStartupScript(Page, GetType(), "showModal", script, true);

            // Mostrar el botón si cumple con las condiciones de cliente general o stdPack igual a cantidad y no faltan obligatorios
            if ((esClienteGeneral || cantidadEsStdPack) && !contieneObligatorios)
            {
                btnConfirmarContinuar.Visible = true;
            }
            else
            {
                btnConfirmarContinuar.Visible = false;
            }
            return;
        }

        // Si no hay problemas, continuar con la orden
        ordenesStart.GetClaveProducto();
        VerificarSiExiste(ordenesStart);


    }



    internal bool NoSeleccionar(List<string> columnasString, List<int> columnasInt, List<bool> columnasBool) {
        int indice = 1;
        // Verificar las columnas de tipo string
        foreach (string columna in columnasString) {
            if (string.IsNullOrEmpty(columna)) {
                pauso.Value = "Pauso en ColumnaString" + indice;
                return true;
            }
            indice++;
        }

        indice = 1;
        // Verificar las columnas de tipo int
        foreach (int columna in columnasInt) {
            if (columna == 0) {
                pauso.Value = "Pauso en ColumnaInt" + indice;
                return true;
            }
            indice++;
        }

        indice = 1;
        // Verificar las columnas de tipo bool
        foreach (bool columna in columnasBool) {
            if (!columna) {
                pauso.Value = "Pauso en ColumnaBool" + indice;
                return true;
            }
            indice++;
        }

        return false;
    }

    internal void VerificarSiExiste(Ordenes ordenesStart) {
        wl.orden = ordenesStart.orden;
        //buscamos si la orden ya fue terminada
        if (wl.existeOrden()) {
            // Llenamos el numero de parte
            wl.worklist = ordenesStart.claveProducto;
            // Buscamos si la orden existe
            if (wl.wlOrden()) {
                // Actualizar el stdpack de la orden
                wl.ModificarStdPack(ordenesStart.stdpack);

                //validamos si ya está completa la orden
                WorkListDet det = new WorkListDet();
                det.idWl = wl.id;
                int cant = det.PiezasBuenas();
                hdfLeido.Value = cant.ToString();
                hdfIdWl.Value = wl.id.ToString();
                //buscamos el producto
                prd.clave = ordenesStart.claveProducto;
                prd.productoCliente();
                hdfPack.Value = prd.stdPack.ToString();
                hdfCliente.Value = prd.claveCliente.Trim();

                estacion.id = int.Parse(Request.QueryString["ln"]);
                estacion.buscar();
                hdfOrden.Value = ordenesStart.orden;

                if (estacion.cantidadPiezasCorrectas)
                {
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

                } else
                {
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
                    if (estacion.autorizacionOP)
                    {
                        //preguntamos si el modal es de login normal o login huella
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
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "1", "CalidadQR();", true);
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
                        //vamos a la siguiente pantalla
                        Redireccionar();
                    }
                }

            } else {
                NoExisteOrden(ordenesStart);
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
        if (!string.IsNullOrEmpty(ordenesStart.stdpack.ToString()))
        {
            wl.stdPack = ordenesStart.stdpack;
        } else
        {
            wl.stdPack = prd.stdPack;
        }
        wl.stdBolsa = prd.bolsa;
        wl.idusuario = int.Parse(Request.Cookies["app"]["id"]);
        wl.usuario = Request.Cookies["app"]["usuario"];
        wl.worklist = ordenesStart.claveProducto;

        //insertamos en la tabla
        wl.insertar();
        wl.id = long.Parse(wl.ultimoId());
        hdfIdWl.Value = wl.id.ToString();

        //modificamos el numero de orden
        wl.orden = ordenesStart.orden;
        wl.modificarOrden();

        // Modificamos la cantidad
        wl.cantidad = ordenesStart.cantidad;
        wl.modificarCantidad();

        // Modificamos el rfid
        wl.rfid = ordenesStart.claveProducto;
        wl.modificarRfid();

        Redireccionar();
        // Response.Redirect("Principal.aspx?id=" + wl.id + "&ret=" + r.Next(1, 1000) + "&ln=" + Request.QueryString["ln"]);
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

    //[WebMethod]
    //public static void ActualizarTerminada(List<int> ids) {
    //    try {
    //        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString)) {
    //            conn.Open();

    //            // Convertimos la lista de IDs en una cadena separada por comas
    //            string idList = string.Join(",", ids);

    //            // Actualizamos las órdenes con estatus 'Terminado' dependiendo del id
    //            string query = "UPDATE Ordenes SET estatus = 'Terminado' WHERE id IN (" + idList + ")";
    //            SqlCommand cmd = new SqlCommand(query, conn);
    //            cmd.ExecuteNonQuery();

    //            // Guardamos el archivo en reporteoAux
    //            string nombreArchivo = NombreOrdenesTerminadas();
    //            string contenidoArchivo = OrdenesTerminadas(idList);

    //            GuardarArchivo(nombreArchivo, contenidoArchivo); // Guardar el archivo
    //        }
    //    }
    //    catch (Exception ex) { throw ex; }
    //}
    //internal static string NombreOrdenesTerminadas()
    //{
    //    string fechaActual = DateTime.Now.ToString("yyyyMMddHHmmss");
    //    string nombre = "BNPartial_"+ "A" + "_" + fechaActual;

    //    return nombre;
    //}

    [WebMethod]
    public static void ActualizarClose(List<int> ids)
    {
        if (ids == null || ids.Count == 0)
        {
            throw new ArgumentException("La lista de IDs no puede estar vacía.");
        }

        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();

                // Convertimos los IDs en parámetros
                List<string> paramNames = new List<string>();
                for (int i = 0; i < ids.Count; i++)
                {
                    paramNames.Add("@id" + i);
                }
                string idParams = string.Join(",", paramNames);

                // Actualizamos las órdenes a 'CLOSE'
                string updateQuery = "UPDATE Ordenes SET estatus = 'CLOSE' WHERE id IN (" + idParams + ")";

                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    for (int i = 0; i < ids.Count; i++)
                    {
                        updateCmd.Parameters.AddWithValue("@id" + i, ids[i]);
                    }
                    updateCmd.ExecuteNonQuery();
                }

                // Consultamos los valores de 'orden' para cada ID actualizado 
                string selectQuery = "SELECT id, orden FROM Ordenes WHERE id IN (" + idParams + ")";

                using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                {
                    for (int i = 0; i < ids.Count; i++)
                    {
                        selectCmd.Parameters.AddWithValue("@id" + i, ids[i]);
                    }

                    using (SqlDataReader reader = selectCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32(0);
                            string orden = reader.GetString(1);
                                
                            // Generamos el nombre del archivo usando el campo 'orden'
                            string fechaActual = DateTime.Now.ToString("yyyyMMdd");
                            string nombreArchivo = "BNPartial_" + orden + "_" + fechaActual;

                            // Obtenemos el contenido del archivo
                            string contenidoArchivo = OrdenesTerminadas(id.ToString());

                            // Guardamos el archivo para cada registro
                            GuardarArchivo(nombreArchivo, contenidoArchivo);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al actualizar las órdenes.", ex);
        }
    }





    internal static string OrdenesTerminadas(string idList) {
        string resultado = "";
        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString)) {
            conn.Open();

            // Obtenemos todas las órdenes
            string query = "SELECT orden FROM Ordenes WHERE id IN (" + idList + ")";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            // Concatenamos las órdenes en un solo string
            while (reader.Read()) {
                resultado += reader["orden"].ToString() + Environment.NewLine;
            }
        }
        return resultado.Trim();
    }



    internal static void GuardarArchivo(string nombreArchivo, string contenidoArchivo) {
        // Ruta para reporteo Aux
        Sistema config = new Sistema();
        config.buscarConfiguracionesERP();
        string rutaCarpeta = config.pathERPTemporal;

        // Ruta para guardar el archivo con nombre
        string filePath = Path.Combine(rutaCarpeta, nombreArchivo + ".txt");
        string nuevoContenido = contenidoArchivo;

        if (File.Exists(filePath)) {
            // El archivo existe, ábrelo, escribe nuevo contenido y ciérralo
            using (StreamWriter sw = File.AppendText(filePath)) {
                sw.WriteLine(nuevoContenido);
            }
        }
        else {
            // El archivo no existe, créalo y escribe contenido
            using (StreamWriter sw = File.CreateText(filePath)) {
                sw.WriteLine(nuevoContenido);
            }
        }
    }


    protected void btnConfirmarContinuar_Click(object sender, EventArgs e)
    {
        Cliente cliente = new Cliente();
        int idClienteGeneral = cliente.GetIdClienteGeneral();

        // Se buscan los datos de la orden completa por medio del id
        Ordenes ordenesStart = new Ordenes();
        ordenesStart.id = int.Parse(ordenAIniciar.Value);
        ordenesStart.Buscar();
        hdfWorklist.Value = ordenesStart.claveProducto;

        // Buscar la información del número de parte
        Producto prdVerificar = new Producto();
        prdVerificar.id = int.Parse(ordenesStart.nParte);
        prdVerificar.SearchById();

        //int cantidadOrden = ordenesStart.cantidad;
        //int stdPackOrden = ordenesStart.stdpack;

        //// Crear una lista para almacenar los campos faltantes
        //List<string> camposFaltantes = new List<string>();

        //// Verificar cada campo y añadir al mensaje si falta
        //if (string.IsNullOrEmpty(prdVerificar.clave)) camposFaltantes.Add("Clave");
        //if (string.IsNullOrEmpty(prdVerificar.claveCliente)) camposFaltantes.Add("Clave Cliente");
        //if (string.IsNullOrEmpty(prdVerificar.rfid)) camposFaltantes.Add("RFID");
        //if (string.IsNullOrEmpty(prdVerificar.descripcion)) camposFaltantes.Add("Descripción");
        //if (prdVerificar.stdPack == 0) camposFaltantes.Add("StdPack");
        //if (prdVerificar.idCliente == 0) camposFaltantes.Add("ID Cliente");
        //if (!prdVerificar.activo) camposFaltantes.Add("Activo");

        //// Añadir condición del cliente general y comparación cantidad == stdPack
        //if (prdVerificar.idCliente == idClienteGeneral) camposFaltantes.Add("ID Cliente coincide con Cliente General");
        //if (cantidadOrden == stdPackOrden) camposFaltantes.Add("Cantidad igual a StdPack");

        //// Mostrar el mensaje y controlar la visibilidad del botón
        //bool noSeleccionar = camposFaltantes.Count > 0;

        //if (noSeleccionar)
        //{
        //    // Generar mensaje con los campos faltantes
        //    string mensajeFaltante = "Se debe de configurar los siguientes campos del producto: " + string.Join(", ", camposFaltantes);

        //    // Mostrar el mensaje en el modal
        //    string script = "$('#faltaInfoProducto .modal-body .mensaje').text('" + mensajeFaltante + "'); $('#faltaInfoProducto').modal('show');";
        //    ScriptManager.RegisterStartupScript(Page, GetType(), "showModal", script, true);

        //    // Ocultar el botón de continuar si falta algún atributo
        //    if (cantidadOrden == stdPackOrden || prdVerificar.idCliente == idClienteGeneral)
        //    {
        //        btnConfirmarContinuar.Visible = true;
        //    } else
        //    {
        //        btnConfirmarContinuar.Visible = false;
        //    }
        //    return;
        //}
        //else
        //{
        //    // Mostrar el botón si todos los campos están completos
        //    btnConfirmarContinuar.Visible = true;
        //}

        // Si no hay problemas, continuar con la orden
        ordenesStart.GetClaveProducto();
        VerificarSiExiste(ordenesStart);
    }


    protected void btnCerrarOrd_Click(object sender, EventArgs e)
    {
        Response.Redirect("EscogerOrdenes.aspx?ln=" + Request.QueryString["ln"]);
    }
}