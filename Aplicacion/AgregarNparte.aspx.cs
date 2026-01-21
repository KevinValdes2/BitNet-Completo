using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_AgregarNparte : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        Linea ln = new Linea();
        //buscamos la estacion
        ln.id = Utilerias.leerConfig();
        ln.buscar();
        //insertamos login para huella
        Utilerias.accesoCalidad(ln.id, "LoginAdmin");
        //vamos a la pantalla para pedir la huella
        Response.Redirect("HuellaParte.aspx?nparte=" + Request.QueryString["nparte"] + "&ln=" + Request.QueryString["ln"]);
        //Response.Redirect("Cliente.aspx?nparte=" + Request.QueryString["nparte"]);
    }

    protected void btnSalir_Click(object sender, EventArgs e)
    {
        //regresamos a la pantalla anterior
        Response.Redirect("WorkList.aspx?ln=" + Request.QueryString["ln"]);
    }
}