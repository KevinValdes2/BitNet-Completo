using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_Descripcion : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        if (!IsPostBack)
        {
            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");
            txtDesc.Focus();
        }
    }

    protected void btnSiguiente_Click(object sender, EventArgs e)
    {
        //vamos a la siguiente pantalla
        Response.Redirect("StdPack.aspx?nparte=" + Request.QueryString["nparte"] + "&user=" + Request.QueryString["user"] + "&cliente=" +
            Request.QueryString["cliente"] + "&cCliente=" + Request.QueryString["cCliente"] + "&desc=" + txtDesc.Text.Trim() + "&ln=" + Request.QueryString["ln"]);
    }
}