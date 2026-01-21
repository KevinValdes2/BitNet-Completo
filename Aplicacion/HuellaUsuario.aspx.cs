using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_HuellaUsuario : System.Web.UI.Page
{
    Usuario user;
    Linea ln;

    protected void Page_Load(object sender, EventArgs e)
    {
        ln = new Linea();
        user = new Usuario();

        if (!IsPostBack)
        {
            //buscamos la estacion
            ln.id = int.Parse(Request.QueryString["ln"]);
            ln.buscar();

            //mostramos el nombre de la estacion en la aplicacion
            lblLinea.Text = ln.linea;

            mensaje.Visible = false;
        }

    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        //buscamos el ultimo usuario
        user.id = int.Parse(Request.QueryString["usuarioID"]);

        //buscamos los datos del usuario
        user.usuarioId();

        //preguntamos si el campo de huella no está vacío
        if (user.huella != "")
        {
            //paramos el timer
            Timer1.Enabled = false;

            //mostramos el mensaje y si quiere agregar otro usuario
            mensaje.Visible = true;
            lblUser.Text = "El usuario " + user.nombre + " fue enrolado correctamente";
        }
    }
}