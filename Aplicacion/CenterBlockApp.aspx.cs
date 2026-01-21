using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;


public partial class Aplicacion_CenterBlockApp : System.Web.UI.Page
{
    WorkLists wl;
    CenterBlock CB;
    Producto Producto;
    LogErrores logE;
    protected void Page_Load(object sender, EventArgs e)
    {
        wl = new WorkLists();
        CB = new CenterBlock();
        Producto = new Producto();
        logE = new LogErrores();
        if(!IsPostBack)
        {
            txtCB.Focus();

            //string ubi = txtCB.Text.ToString();
            mostrarCB();

            //validamos si la cantidad coincide con la cantidad escaneada
            int totalCant = 0;
            int totalEscaneado = 0;

            int idNumeroParte = int.Parse(Producto.obtenerIdProductoPorNparte(Request.QueryString["nparte"]));
            DataTable dtCenterB = CB.obtenerCB(idNumeroParte);
            int i = 0;
            for (i = 0; i < dtCenterB.Rows.Count; i++)
            {
                totalCant = totalCant + int.Parse(dtCenterB.Rows[i]["cantidad"].ToString()); //lo que trae dt en la posicion [i]
                totalEscaneado = totalEscaneado + int.Parse(dtCenterB.Rows[i]["cantLeidas"].ToString()); //lo que trae dt en la posicion [i]
                if (i == (dtCenterB.Rows.Count-1))
                {
                   

                    if (totalCant == totalEscaneado)
                    {
                        for (int j = 0; j < dtCenterB.Rows.Count; j++)
                        {
                            int idCB = int.Parse(dtCenterB.Rows[j]["id"].ToString());
                            CB.LimpiarCantEscaneados(idCB);
                            
                        }
                        Response.Redirect("Cantidad.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                    }
                }

            }
        }
    }

    private void mostrarCB()
    {
        int idNumeroParte = int.Parse(Producto.obtenerIdProductoPorNparte(Request.QueryString["nparte"]));
        DataTable dtCenterB = CB.obtenerCB(idNumeroParte);
        if (dtCenterB.Rows.Count > 0)
        {
            string param = "<table class='table'>";
            param += "<thead>";
            param += "<tr style='background-color:#337ab7;color:white;'>";
            param += "<td ><strong>Ubicacion</strong> </td>";
            param += "<td ><strong>Cantidad</strong> </td>";
            param += "<td><strong>Cantidad Escaneada</strong> </td>";
            param += "</tr>";
            param += "</thead>";
            param += "<tbody>";
            for (int i = 0; i < dtCenterB.Rows.Count; i++)
            {
                param += "<tr>";
                param += "<td>" + dtCenterB.Rows[i]["ubicacion"].ToString() + " </td>";
                param += "<td><center>" + dtCenterB.Rows[i]["cantidad"].ToString() + "</center> </td>";
                param += "<td><center>" + dtCenterB.Rows[i]["cantLeidas"].ToString() + "</center> </td>";
                
                param += "</tr>";
            }
            param += "</tbody>";
            param += "</table>";
            Label2.Text = param;
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        //regresamos a la pagina principal
        Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
    }
    protected void btnModalAceptar_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "aviso", "aviso();", false);
        txtCB.Text = "";
        txtCB.Focus();
        //int cant1 = int.Parse(dtCenterBlock.Rows[0]["cantidad"].ToString());
        //int cantLeidas1 = int.Parse(dtCenterBlock.Rows[0]["cantLeidas"].ToString()) + 1;

    }
    protected void txtCB_TextChanged(object sender, EventArgs e)
    {
        //verificamos si la validacion es correcta
        if (IsValid)
        {
            //si nparte = null entonces lo vamos a buscar apartir del id de la wl
            //obtener el id del nparte a partir del nparte
            Label1.Text = "";
            int idNumeroParte = int.Parse(Producto.obtenerIdProductoPorNparte(Request.QueryString["nparte"]));
            string ubi = txtCB.Text.ToString();
            DataTable dtCenterBlock = CB.obtenerCBPorNPyUbi(idNumeroParte, ubi);
            Label1.Text=dtCenterBlock.Rows.Count.ToString();
            if(dtCenterBlock.Rows.Count > 0)
            {
              
                int cant = int.Parse(dtCenterBlock.Rows[0]["cantidad"].ToString());
                int cantLeidas = int.Parse(dtCenterBlock.Rows[0]["cantLeidas"].ToString()) + 1;

                
                //validamos que la cant leída coincida con cantidad de CB
                if (cantLeidas <= cant)
                {
                    CB.cantLeidas = cantLeidas;
                    CB.id = int.Parse(dtCenterBlock.Rows[0]["id"].ToString());
                    CB.modificarCantLeidas();
                    Response.Redirect("CenterBlockApp.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"]);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "aviso", "aviso();", true);
                    Label1.Text = "";
                }
            }
            else
            {
                Label1.Text = "El Center Block no pertenece a este Numero de Parte";
                
                //guardamos en la tabla de errores
                logE.nparte = Request.QueryString["nparte"].ToString();
                logE.orden = "NA";
                logE.claveCliente = txtCB.Text.Trim();
                logE.estacion = int.Parse(Request.QueryString["ln"]);
                logE.usuario = Request.Cookies["app"]["usuario"];
                logE.observacion = "Center Block Erroneo";
                logE.tipo = "Center Block";
                logE.fecha = DateTime.Now;
                logE.insertar();

                //buscamos los datos recien insertador
                logE.id = logE.ultimoID();

                EnviarCorreoError();

                //actualizamos el correo
                logE.actualizarCorreo();

                txtCB.Text = "";
                txtCB.Focus();
            }
           
        }
        else
        {
            txtCB.Text = "";
            txtCB.Focus();
        }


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
                correo.Subject = "Center Block   Linea:" + Request.QueryString["ln"];
                correo.Body = "Se detectó lectura erronea de Center Block correspondiente al Número de parte " + Request.QueryString["nparte"] + ",<br /> " +
                    "el Center Block leido es: " + txtCB.Text.Trim() + " con fecha de: " + logE.fecha + " y por el operador: " + Request.Cookies["app"]["usuario"];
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


}