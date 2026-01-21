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

public partial class Aplicacion_Huella : System.Web.UI.Page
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
            //buscamos la estacion
            ln.id = int.Parse(Request.QueryString["ln"]);
            ln.buscar();

            //mostramos el nombre de la estacion en la aplicacion
            lblLinea.Text = ln.linea;

            //preguntamos si ya hay un login con esta estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT id FROM LoginHuella WHERE estacion = @linea AND idUsuario IS NULL AND tipo = 'Login'", conn))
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
                Utilerias.accesoCalidad(ln.id, "Login");
            }
        }

    }
    
    protected void Timer1_Tick(object sender, EventArgs e)
    {
        int usuario = 0;

        //preguntamos si ya se actualizó el usuario
        usuario = Utilerias.obtenerUsuarioHuella(int.Parse(Request.QueryString["ln"]), "Login");

        if (usuario > 0)
        {
            //insertamos en la tabla de sucesos
            Utilerias.insertarSuceso("LoginAdmin", usuario, int.Parse(Request.QueryString["ln"]), "", Utilerias.turno(), 0, " ", 0);

            //desactivamos el login de la huella en la tabla
            Utilerias.desactivarLoginHuella(int.Parse(Request.QueryString["ln"]), "Login");

            //hacemos el login del usuario
            user.id = usuario;
            if (user.usuarioId() == true)
            {
                //generamos las variables de sesion
                Response.Cookies["app"]["usuario"] = user.nombre;
                Response.Cookies["app"]["perfil"] = user.perfil;
                Response.Cookies["app"]["id"] = user.id.ToString();

                Response.Cookies["app"].Expires = DateTime.Now.AddDays(1);

                //enviamos a la pagina principal
                Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
            }
        }
    }
}