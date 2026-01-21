using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_PreguntarLoginQR : System.Web.UI.Page
{
    Linea ln;
    protected void Page_Load(object sender, EventArgs e)
    {
        ln = new Linea();

        if (!IsPostBack)
        {
            //buscamos la estacion
            ln.id = Utilerias.leerConfig();
            ln.buscar();

            //mostramos el nombre de la estacion en la aplicacion
            lblLinea.Text = ln.linea;
        }

    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
      

        //vamos a la siguiente pantalla
        Response.Redirect("QrAgregar.aspx?ln=" + Request.QueryString["ln"]);
    }
}