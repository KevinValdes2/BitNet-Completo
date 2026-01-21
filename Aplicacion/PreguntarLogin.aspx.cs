using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_PreguntarLogin : System.Web.UI.Page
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
        //generamos el login para la huella
        Utilerias.accesoCalidad(ln.id, "LoginAdmin");

        //vamos a la siguiente pantalla
        Response.Redirect("HuellaAgregar.aspx?ln=" + Request.QueryString["ln"]);
    }
}