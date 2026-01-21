using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_HuellaParte : System.Web.UI.Page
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
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "login", "window.location.assign('appurl3://algo');", true);
        }
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        int usuario = 0;

        //preguntamos si ya se actualizó el usuario
        usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "LoginAdmin");

        if (usuario > 0)
        {
            //insertamos en la tabla de sucesos
            Utilerias.insertarSuceso("Calidad", usuario, int.Parse(Request.QueryString["ln"]), "Agregar Nuevo Numero de Parte", Utilerias.turno(), 0, " ", 0);

            //desactivamos el login de la huella en la tabla
            Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "LoginAdmin");

            //vamos a la siguiente pagina para pedir el cliente
            Response.Redirect("Cliente.aspx?nparte=" + Request.QueryString["nparte"] + "&user=" + usuario + "&ln=" + Request.QueryString["ln"]);
        }
    }
}