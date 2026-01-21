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

public partial class Aplicacion_AdministracionHuella : System.Web.UI.Page
{
    //Variables para la página
    Linea ln;
    Usuario user;
    WorkLists wl;

    protected void Page_Load(object sender, EventArgs e)
    {
        ln = new Linea();
        user = new Usuario();
        wl = new WorkLists();
        int id = 0;

        if (!IsPostBack)
        {
            //buscamos la estacion
            ln.id = int.Parse(Request.QueryString["ln"]);
            ln.buscar();

            //mostramos el nombre de la estacion en la aplicacion
            lblLinea.Text = ln.linea;

            //preguntamos si ya hay un login con esta estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT id FROM LoginHuella WHERE estacion = @linea AND idUsuario IS NULL AND tipo = 'LoginAdmin'", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@linea", ln.id));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["id"].ToString());
                            }
                        }
                    }
                }
            }

            if (id == 0)
            {
                Utilerias.accesoCalidad(ln.id, "LoginAdmin");
            }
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
}