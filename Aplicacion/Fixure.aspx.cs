using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
public partial class Aplicacion_Fixure : System.Web.UI.Page
{
    LogErrores logE;
    Producto prd;
    WorkLists wl;
    Linea linea;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        logE = new LogErrores();
        prd = new Producto();
        wl = new WorkLists();

        if (!IsPostBack)
        {
            //buscamos la clave del wl
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            //buscamos el producto en la tabla de productos para validar si se valida el gage
            prd.clave = wl.worklist;
            prd.obtenerProducto();

            //validamos si el numero de parte se salta esta pantalla
            if (prd.noGage == "SI")
            {
                //obtenemos los datos necesarios
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.rfid = prd.claveCliente;

                //actualizamos 
                wl.modificarRfid();

                // Esta funcion redirecciona a ComponentesWl si esta habilitada, si no
                // Redirecciona a UsuariosWl.aspx si esta habilitada, si no
                // Redirecciona a Alertas.aspx
                redireccionar();
            }

            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");             
        }

        txtWl.Focus();
    }

    protected void txtWl_TextChanged(object sender, EventArgs e)
    {
        if (IsValid)
        {
            //obtenemos los datos necesarios
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.rfid = hdfRfid.Value;

            //actualizamos 
            wl.modificarRfid();

            redireccionar();
        }
        else
        {
            txtWl.Text = "";
            txtWl.Focus();
        }
    }

    internal void redireccionar() {
        linea = new Linea();

        // Buscamos en que linea estamos
        linea.id = int.Parse(Request.QueryString["ln"]);
        linea.buscar();

        // Si la orden no fue reabierta
        if (Request.QueryString["ret"] != null) {
            // Verificamos si anotar componentes esta habilitado
            if (linea.anotarComponentes) {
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
        } // Si si fue reabierta
        else {
            // Verificamos si anotar componentes esta habilitado
            if (linea.anotarComponentes) {
                //vamos a la pagina para pedir el numero de partes
                Response.Redirect("ComponenteWl.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            else {
                // Verificamos si anotar usuarios esta habilitado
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
    }

    protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //buscamos si el texto introducido es igual al rfid
        prd.rfid = txtWl.Text.Trim();
        if (prd.rfidProducto())
        {
            hdfRfid.Value = prd.claveCliente;
            args.IsValid = true;
        }
        else
        {
            //si no validamos que sea igual a la clave del cliente
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();
            string inicio = txtWl.Text.Substring(0, 1).Trim();
            if (inicio == "G" || inicio == "g")
            {
                prd.claveCliente = txtWl.Text.Trim().Substring(1, txtWl.Text.Length - 1);
            }
            else
            {
                prd.claveCliente = txtWl.Text.Trim();
            }
            prd.clave = wl.worklist;

            if (prd.claveProducto())
            {
                hdfRfid.Value = prd.claveCliente;
                args.IsValid = true;
            }
            else
            {
                //guardamos en la tabla de errores
                logE.nparte = wl.worklist;
                logE.orden = wl.orden;
                logE.claveCliente = txtWl.Text.Trim();
                logE.estacion = int.Parse(Request.QueryString["ln"]);
                logE.usuario = Request.Cookies["app"]["usuario"];
                logE.observacion = "Gage Equivocado";
                logE.tipo = "Gage";
                logE.fecha = DateTime.Now;
                logE.insertar();

                //buscamos los datos recien insertador
                logE.id = logE.ultimoID();

                //enviamos correo
                // enviarCorreo();

                //actualizamos el correo
                logE.actualizarCorreo();

                args.IsValid = false;
            }
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        //regresamos a la pagina principal
        Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
    }

    //metodo para enviar el correo
    internal void enviarCorreo()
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
               // correo.CC.Add("soporte@catedralsoftware.com");
                correo.Subject = "Sistema Fractal Mesa " + Request.QueryString["ln"];
                correo.Body = "Se detectó lectura erronea de Gage correspondiente al Número de parte " + wl.worklist + ",<br /> " +
                    "el gage leido es: " + txtWl.Text.Trim() + " con fecha de: " + logE.fecha + " y por el operador: " + Request.Cookies["app"]["usuario"];
                correo.IsBodyHtml = true;
                correo.Priority = MailPriority.Normal;

                //llenamos los datos para el smtp
                smtp.Host = credencialsmtp;
                smtp.Port = conf.puerto;
                smtp.Credentials = new NetworkCredential(credencialcorreo, credencialpassword);
                smtp.EnableSsl = false;
                smtp.Send(correo);

                logE.envioCorreo = "SI";
            }
        }
        catch (Exception ex)
        {
            logE.envioCorreo = ex.Message;
        }
    }

}