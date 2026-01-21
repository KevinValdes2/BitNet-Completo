using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_ClaveCliente : System.Web.UI.Page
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

            txtWl.Focus();
        }
    }

    protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
    {
        if (txtWl.Text.Trim() != Request.QueryString["nparte"])
        {
            args.IsValid = true;
        }
        else
        {
            args.IsValid = false;
        }
    }

    protected void btnSiguiente_Click(object sender, EventArgs e)
    {
        if (IsValid)
        {
            //vamos a la siguiente pantalla
            Response.Redirect("Descripcion.aspx?nparte=" + Request.QueryString["nparte"] + "&user=" + Request.QueryString["user"] + "&cliente=" +
                Request.QueryString["cliente"] + "&cCliente=" + txtWl.Text.Trim() + "&ln=" + Request.QueryString["ln"]);
        }
        else
        {
            txtWl.Text = string.Empty;
            txtWl.Focus();
        }
    }
}