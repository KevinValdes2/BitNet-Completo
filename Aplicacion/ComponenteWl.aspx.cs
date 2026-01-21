using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_ComponenteWl : System.Web.UI.Page
{
    ComponenteWL cWl;
    WorkLists wl;
    Producto prd;
    Componente comp;
    LogErrores logE;
    Linea estacion;
    Usuario user;
    Linea linea; // Esta linea es usada para ver si tiene habilitada la opcion de anotar usuarios

    int usuario = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        cWl = new ComponenteWL();
        wl = new WorkLists();
        prd = new Producto();
        comp = new Componente();
        logE = new LogErrores();
        estacion = new Linea();
        user = new Usuario();

        if (!IsPostBack)
        {
            llenarComponentesWl();
            /*Validamos si el producto contiene componentes*/
            int idprod = 0;
            //obtenemos los datos necesarios
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();
            idprod = int.Parse(prd.obtenerIdProductoPorNparte(wl.worklist).ToString());
            //Validamos que el Producto tenga componentes
            DataTable dtComponente = new DataTable();
            dtComponente = comp.ObtenerComponentesPorIdProducto(idprod);
            if (dtComponente.Rows.Count > 0)
            {
                //Mostramos la imagen del componente guardada en la BD
                Image1.ImageUrl = "~/" + dtComponente.Rows[0]["imagenComponente"].ToString();
                Image1.Width = 400;
                Image1.Height = 300;
                //ocultamos el boton de siguiente
                btnSiguiente.Visible = false;

            }

            txtComp.Focus();
        }
    }

    protected void txtComp_TextChanged(object sender, EventArgs e)
    {
        //obtenemos los datos necesarios
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();
        cWl.componente = txtComp.Text.Trim();
        cWl.idWl = wl.id;
        cWl.orden = wl.orden;

        //Validamos si el producto de la WL tiene componente asignado para validar contra ese componente asignado
        int idProd = 0;
        idProd = int.Parse(prd.obtenerIdProductoPorNparte(wl.worklist).ToString());
        DataTable dtComponente = new DataTable();
        dtComponente = comp.ObtenerComponentesPorIdProducto(idProd);
        if (dtComponente.Rows.Count > 0)
        {
            //validamos si el texto ingresado corresponde al componente del producto
            if (txtComp.Text.Trim() == dtComponente.Rows[0]["componente"].ToString())
            {
                //insertamos en la tabla
                cWl.insertar();

                //Insertamos log
                //registramos el log exitoso
                Componente componente = new Componente();
                componente.insertarLogComponentes(int.Parse(Request.QueryString["id"]), Request.QueryString["id"].ToString(), wl.orden.ToString(), txtComp.Text.Trim(), int.Parse(Request.QueryString["ln"]), Request.Cookies["app"]["usuario"], "Registro normal");

                //Enviamos a la siguiente vista, tal cual como estaba programado en el botón de "Siguiente" en la versión anterior
                /*INICIO*/
                redireccionar();
                /*FIN*/
            }
            else
            {
                //Mostramos login de calidad para permita continuar
                /*Agregar llamado a modales de calidad*/
                //leemos el contenido del archivo de configuracion
                estacion.id = int.Parse(Request.QueryString["ln"]);

                //realizamos la busqueda de la linea para saber que tipo de login tiene configurado
                estacion.buscar();

                //validamos si la linea tiene activado la huella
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


                lblErrorComponente.Text = "El componente ingresado no corresponde al Producto.";
                
                //guardamos en la tabla de errores
                logE.nparte = Request.QueryString["id"].ToString();
                logE.orden = cWl.orden.ToString();
                logE.claveCliente = "NA";
                logE.estacion = int.Parse(Request.QueryString["ln"]);
                logE.usuario = Request.Cookies["app"]["usuario"];
                logE.observacion = "Componente Erroneo, se ingreso el componente: " + txtComp.Text.Trim();
                logE.tipo = "Componente";
                logE.fecha = DateTime.Now;
                logE.insertar();

                //buscamos los datos recien insertados
                logE.id = logE.ultimoID();
                //Enviar correo de notificacion
                EnviarCorreoError();

                //actualizamos el correo
                logE.actualizarCorreo();
                
            }
        }
        else
        //si no tiene insertamos como normalmente se hacia, sin validar el componente
        {
            //insertamos en la tabla
            cWl.insertar();

            //recargamos la pagina
            Response.Redirect("ComponenteWl.aspx?id=" + wl.id + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
        }
        
    }

    internal void redireccionar() {
        linea = new Linea();

        // Buscamos en que linea estamos
        linea.id = int.Parse(Request.QueryString["ln"]);
        linea.buscar();
        //validamos si la orden no fue reabierta
        if (Request.QueryString["ret"] != null) {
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
                    WorkLists wl = new WorkLists();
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
        else {
            if (linea.anotarUsuarios) {
                // Redireccionamos a UsuariosWl.aspx
                if (Request.QueryString["pqt"] == "si") {
                    Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                }
                else {
                    Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
            else {
                // Redireccionamos a Alertas.aspx
                if (linea.alerta) // Si tiene alerta la linea
                    {
                    // obtenemos worklist
                    WorkLists wl = new WorkLists();
                    wl.id = long.Parse(Request.QueryString["id"]);
                    wl.obtenerWl();

                    if (Request.QueryString["pqt"] == "si") {
                        Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + wl.worklist);
                    }
                    else {
                        Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + wl.worklist);
                    }
                }
                else // Si no tiene alerta
                {
                    if (Request.QueryString["pqt"] == "si") {
                        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                    }
                    else {
                        Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                    }
                }
            }
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        //regresamos a la pagina principal
        Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);

    }

    protected void btnSiguiente_Click(object sender, EventArgs e)
    {
        redireccionar();
    }

    protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            //obtenemos los datos necesarios 
            cWl.id = long.Parse(e.CommandArgument.ToString());
            
            //eliminamos el registro
            cWl.eliminar();

            //recargamos la pagina
            Response.Redirect("ComponenteWl.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
        }
    }

    //metodo para mostrar los datos guardados
    internal void llenarComponentesWl()
    {
        cWl.idWl = long.Parse(Request.QueryString["id"]);
        ListView1.DataSource = cWl.componentesWL();
        ListView1.DataBind();
    }
    public void EnviarCorreoError()
    {
        //buscamos los datos de la configuracion
        Sistema conf = new Sistema();
        conf.buscar();

        //variables a utilizar
        string credencialsmtp = conf.smtp;
        string credencialcorreo = conf.correoSmtp;
        string credencialpassword = conf.passSmtp;
        SmtpClient smtp = new SmtpClient();

        //agregamos los datos para el envio de correos
        try
        {
            using (MailMessage correo = new MailMessage())
            {
                correo.From = new MailAddress(credencialcorreo);
                correo.To.Clear();
                correo.To.Add(conf.correoEmbarque);
                //correo.To.Add("soporte@catedralsoftware.com");
                //correo.CC.Add("soporte@catedralsoftware.com");
                correo.Subject = "Componentes   Linea:" + Request.QueryString["ln"];
                correo.Body = "Se detectó lectura erronea de Componente correspondiente al Número de parte " + Request.QueryString["id"] + ",<br /> " +
                    "el Componente leído es: " + txtComp.Text.Trim() + " con fecha de: " + logE.fecha + " y por el operador: " + Request.Cookies["app"]["usuario"];
                correo.IsBodyHtml = true;
                correo.Priority = MailPriority.Normal;

                //llenamos los datos para el smtp
                smtp.Host = credencialsmtp;
                smtp.Port = 25;
                smtp.Credentials = new NetworkCredential(credencialcorreo, credencialpassword);
                smtp.EnableSsl = false;
                smtp.Send(correo);

                logE.envioCorreo = "SI";
            }
        }
        catch (Exception ex)
        {
            logE.envioCorreo = ex.ToString();
        }
    }

    /*controles de modales de calidad*/
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        //hacemos el login del usuario de calidad
        user.usuario = txtUsuario.Text.Trim();
        user.contrasena = txtPass.Text.Trim();
        //verificamos si el usuario que intenta loguearse es de calidad
        if (user.loginCalidad() == true)
        {
            //obtenemos los datos necesarios
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();
                  
            //insertamos en la tabla de sucesos
            Utilerias.insertarSuceso("Acceso Calidad Normal", user.id, int.Parse(Request.QueryString["ln"]),
            "Acceso para desbloqueo por escaneo de componente erroneo", Utilerias.turno(), long.Parse(Request.QueryString["id"]),
            wl.orden, 0);

            //cerramos el modal
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myLogin').modal('hide');", true);

            //recargamos la pagina
            Response.Redirect("ComponenteWl.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
            txtComp.Focus();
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


            //obtenemos los datos necesarios
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();


                //insertamos el suceso
                Utilerias.insertarSuceso("Acceso Calidad Huella", usuario, int.Parse(Request.QueryString["ln"]), "Acceso para desbloqueo por escaneo de componente erroneo",
                    Utilerias.turno(), long.Parse(Request.QueryString["id"]), wl.orden, 0);

            //desactivamos el login de huella
            Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Calidad");

            //cerramos el modal
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myHuella').modal('hide');", true);
                           

        }
    }

    //Metodo login calidad por QR
    protected void btnQR_Click(object sender, EventArgs e)
    {
        //Obtenemos el usuario mediante el QR
        user.qr = TextQR.Text;
        if (user.obtenerUsuarioByQR() == true)
        {

            //obtenemos los datos necesarios
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            //insertamos el suceso
            Utilerias.insertarSuceso("Acceso Calidad QR", user.id, int.Parse(Request.QueryString["ln"]), "Acceso para desbloqueo por escaneo de componente erroneo",
                Utilerias.turno(), long.Parse(Request.QueryString["id"]), wl.orden, 0);

            //cerramos el modal 
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "$('#myQR').modal('hide');", true);
            
        }
        else
        {
            //enviamos mensaje de error
            lblErrorQR.Text = "Usuario no encontrado, intenta de nuevo !";
            TextQR.Text = "";
            TextQR.Focus();
        }
    }

}