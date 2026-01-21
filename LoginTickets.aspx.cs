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
using System.Net.Mail;
using System.Drawing;
using System.Web.UI.HtmlControls;

public partial class LoginTickets : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            txtusuario.Focus();
        }
    }

  
    public void ValidaUsuario()
    {
        string Usuario = txtusuario.Text;

        try
        {
            SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ToString());
            string textocmand = "Exec LoginTickets'" + txtusuario.Text + "','" + txtpassword.Text + "'";
            SqlCommand comando = new SqlCommand(textocmand, conexion);
            comando.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter();
            ad.SelectCommand = comando;
            DataSet ds = new DataSet();
            conexion.Open();

            ad.Fill(ds, "Tabla");


            if (ds.Tables[0].Rows.Count > 0)
            {

                //ocultar modal
                Response.Redirect("RpteTickets.aspx?Valor="+Usuario, false);
                Context.ApplicationInstance.CompleteRequest(); ;
                txtusuario.Text = "";
                txtpassword.Text = "";

            }
            else
            {

                ScriptManager.RegisterStartupScript(this, typeof(Page), "alerta", "alert('Usuario y/o Contraseña Incorrectos');", true);
                txtusuario.Text = "";
                txtpassword.Text = "";
            }

            conexion.Close();
            conexion.Dispose();
        }
        catch (Exception ver_error) { ver_error.ToString(); }

    }

    protected void btn_login_Click(object sender, EventArgs e)
    {
        ValidaUsuario();
    }
}