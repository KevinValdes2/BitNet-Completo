using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_Cliente : System.Web.UI.Page
{
    Cliente clnt;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        clnt = new Cliente();

        if (!IsPostBack)
        {
            //llenamos el combo de clientes
            ddlCliente.DataSource = clnt.clientes("AND infoGeneral = 'True'", "Clave", "ASC");
            ddlCliente.DataValueField = "ID";
            ddlCliente.DataTextField = "Clave";
            ddlCliente.DataBind();
            ddlCliente.Items.Insert(0, new ListItem("Seleccionar", ""));
        }

    }

    protected void btnSiguiente_Click(object sender, EventArgs e)
    {
        //vamos a la siguiente pantalla
        Response.Redirect("ClaveCliente.aspx?nparte=" + Request.QueryString["nparte"] + "&user=" + Request.QueryString["user"] + "&cliente=" + ddlCliente.SelectedValue + "&ln = " + Request.QueryString["ln"]);
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        //regresamos a la pantalla anterior
        Response.Redirect("WorkList.aspx?ln=" + Request.QueryString["ln"]);
    }
   
}