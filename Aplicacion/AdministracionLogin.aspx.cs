using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_AdministracionLogin : System.Web.UI.Page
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
                Response.Redirect("AdministracionHuella.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            }
            //else if (!String.IsNullOrEmpty(ln.qr))
            else if (ln.qr == "SI")
            {
                Response.Redirect("AdministracionQR.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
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
            if (user.loginAdmin() == true)
            {
                //enviamos a la pagina principal
                Response.Redirect("Administracion.aspx?id=" + Request.QueryString["id"] + "&user=" + user.id + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //enviamos mensaje de error
                lblError.Text = "Usuario no Encontrado o no es Administrador!";
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
}