using System;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class Aplicacion_AdministracionQR : System.Web.UI.Page
{
    //Variables para la página
    Linea ln;
    Usuario user;
    WorkLists wl;

    protected void Page_Load(object sender, EventArgs e)
    {
        //ln = new Linea();
        //user = new Usuario();
        //wl = new WorkLists();
        //int id = 0;

        //if (!IsPostBack)
        //{
        //    //buscamos la estacion
        //    ln.id = int.Parse(Request.QueryString["ln"]);
        //    ln.buscar();

        //    //mostramos el nombre de la estacion en la aplicacion
        //    lblLinea.Text = ln.linea;

        //    //preguntamos si ya hay un login con esta estacion
        //    using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        //    {
        //        conn.Open();
        //        using (SqlCommand cmd = new SqlCommand("SELECT id FROM LoginHuella WHERE estacion = @linea AND idUsuario IS NULL AND tipo = 'LoginAdmin'", conn))
        //        {
        //            cmd.Parameters.Add(new SqlParameter("@linea", ln.id));
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                if (reader.HasRows)
        //                {
        //                    while (reader.Read())
        //                    {
        //                        id = int.Parse(reader["id"].ToString());
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    if (id == 0)
        //    {
        //        Utilerias.accesoCalidad(ln.id, "LoginAdmin");
        //    }
        //}

        ln = new Linea();
        user = new Usuario();
        wl = new WorkLists();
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
                if (Request.QueryString["msg"].Equals("4"))
                {
                    lblError.Text = "Usuario sin permisos, intente de nuevo";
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

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        int usuario = 0;

        //preguntamos si ya se actualizó el usuario
        usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "LoginAdmin");

        if (usuario > 0)
        {
            //insertamos en la tabla de sucesos
            if (Request.QueryString["id"] != null && Request.QueryString["id"] != "")
            {
                this.wl.id = long.Parse(Request.QueryString["id"]); ;
                this.wl.obtenerWl();
            }
            else
            {
                wl.orden = "";
            }
            Utilerias.insertarSuceso("Administracion", usuario, int.Parse(Request.QueryString["ln"]), "Acceso del Administrador por medio de la Huella", Utilerias.turno(), this.wl.id, this.wl.orden, this.wl.stdPack);

            //desactivamos el login de la huella en la tabla
            Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "LoginAdmin");

            //hacemos el login del usuario
            user.id = usuario;
            if (user.usuarioId() == true)
            {
                //enviamos a la pagina principal
                Response.Redirect("Administracion.aspx?user=" + user.id + "&ln=" + Request.QueryString["ln"]);
            }
        }
    }
    protected void txtQR_TextChanged(object sender, EventArgs e)
    {
        // Obtenemos datos del usuario por el QR
        user.qr = txtQR.Text;

        // Si el usuario es un operador válido por QR
        if (user.ValidarUsuarioEsOperadorByQR(user.qr))
        {
            RedirectWithMessage(4);
            return;
        }

        // Si se obtiene el usuario por QR
        if (user.obtenerUsuarioByQR())
        {
            // Si el usuario tiene un ID válido
            if (user.usuarioId())
            {
                Response.Redirect("Administracion.aspx?user=" + user.id + "&ln=" + Request.QueryString["ln"]);
                return;
            }
        }

        // Si no es operador ni usuario válido
        RedirectWithMessage(3);
    }

    // Método auxiliar para simplificar la redirección con mensaje
    private void RedirectWithMessage(int msg)
    {
        Response.Redirect("AdministracionQR.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&msg=" + msg);
    }

}