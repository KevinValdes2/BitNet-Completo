using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_QrAgregar : System.Web.UI.Page
{
    //Variables para la página
    Linea ln;
    Usuario user;

    protected void Page_Load(object sender, EventArgs e)
    {
        ln = new Linea();
        user = new Usuario();
        int id = 0;

        if (!IsPostBack)
        {
            txtQR.Focus();
            if (Request.QueryString["msg"] != null)
            {
                lblError.CssClass = "";
                lblError.CssClass = "label label-danger fa-2x";
                if (Request.QueryString["msg"].Equals("3"))
                {
                    lblError.Text = "Usuario no encontrado, intente de nuevo";
                }
            }
            //buscamos la estacion
            ln.id = int.Parse(Request.QueryString["ln"]);
            if (!string.IsNullOrEmpty(Request.QueryString["err"]))
                if (Request.QueryString["err"].Equals("1"))
                    lblError.Text = "QR no Encontrado !";

            ln.buscar();

            //mostramos el nombre de la estacion en la aplicacion
            lblLinea.Text = ln.linea;
        }
        txtQR.Focus();
    }

    //protected void Timer1_Tick(object sender, EventArgs e)
    //{
    //    int usuario = 0;

    //    //preguntamos si ya se actualizó el usuario
    //    usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "LoginAdmin");

    //    if (usuario > 0)
    //    {
    //        //insertamos en la tabla de sucesos
    //        Utilerias.insertarSuceso("Administracion", usuario, int.Parse(Request.QueryString["ln"]), "Acceso del Administrador por medio de la Huella", Utilerias.turno(), 0, "0", 0);

    //        //desactivamos el login de la huella en la tabla
    //        Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "LoginAdmin");

    //        //hacemos el login del usuario
    //        user.id = usuario;
    //        if (user.usuarioId() == true)
    //        {
    //            //enviamos a la pagina principal
    //            Response.Redirect("AgregarUsuario.aspx?id=" + Request.QueryString["id"] + "&user=" + user.id + "&ln=" + Request.QueryString["ln"]);
    //        }
    //    }
    //}

    protected void txtQR_TextChanged(object sender, EventArgs e)
    {
        //Obtenemos datos del usuario por el QR
        user.qr = txtQR.Text;
        if (!user.obtenerUsuarioByQR())
        {
            //Response.Redirect("QR.aspx?ln=" + Request.QueryString["ln"] + "&err=1");
            Response.Redirect("QrAgregar.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&msg=" + 3);
        }
        else
        {

            //generamos las variables de sesion
            Response.Cookies["app"]["usuario"] = user.nombre;
            Response.Cookies["app"]["perfil"] = user.perfil;
            Response.Cookies["app"]["id"] = user.id.ToString();

            Response.Cookies["app"].Expires = DateTime.Now.AddDays(1);

            //enviamos a la pagina principal
            Response.Redirect("AgregarUsuarioQR.aspx?id=" + Request.QueryString["id"] + "&user=" + user.id + "&ln=" + Request.QueryString["ln"]);

        }

    }
}