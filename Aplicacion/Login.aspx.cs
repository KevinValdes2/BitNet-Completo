using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Login : System.Web.UI.Page
{
    //Variables para la página
    Linea ln;
    Usuario user;
    
    protected void Page_Load(object sender, EventArgs e)
    {
        ln = new Linea();
        user = new Usuario();

        if (!IsPostBack)
        {
            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");

            //leemos el contenido del archivo de configuracion
            ln.id = int.Parse(Request.QueryString["ln"]);

            //realizamos la busqueda de la linea
            ln.buscar();

            //si la huella está en "SI" redirigimos a la pantalla de huella
            if (ln.huella == "SI")
            {
                Response.Redirect("Huella.aspx?ln=" + Request.QueryString["ln"]);
            }
            else if (ln.qr =="SI")
            {
                Response.Redirect("QR.aspx?ln=" + Request.QueryString["ln"]);
            }
        }
    }

    protected void Enviar_Click(object sender, EventArgs e)
    {
        try
        {
            //hacemos el login del usuario
            user.usuario = usuarioTxt.Text.Trim();
            user.contrasena = contrasenaTxt.Text.Trim();
            if(user.login() == true)
            {
                //generamos las variables de sesion
                Response.Cookies["app"]["usuario"] = user.nombre;
                Response.Cookies["app"]["perfil"] = user.perfil;
                Response.Cookies["app"]["id"] = user.id.ToString();

                Response.Cookies["app"].Expires = DateTime.Now.AddDays(1);
                
                //enviamos a la pagina principal
                Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //enviamos mensaje de error
                lblError.Text = "Usuario no Encontrado !";
            }
        }
        catch(Exception ex)
        {
            throw (ex);
        }
    }
}