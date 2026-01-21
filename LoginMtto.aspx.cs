using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class LoginMtto : System.Web.UI.Page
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
            SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ToString());
            string textocmand = "Exec LoginTicketsMtto'" + txtusuario.Text + "','" + txtpassword.Text + "'";
            SqlCommand comando = new SqlCommand(textocmand, conexion);
            comando.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter();
            ad.SelectCommand = comando;
            DataTable ds = new DataTable();
            conexion.Open();

            ad.Fill(ds);

            if (ds.Rows.Count == 1)
            {
                if (ds.Rows[0][0].ToString() == "Administrador")
                {
                    //enlazar a menú o graficas
                    Response.Redirect("RpteTicketsMtto.aspx?Valor=" + ds.Rows[0][0].ToString(), false);
                    Context.ApplicationInstance.CompleteRequest(); ;
                    txtusuario.Text = "";
                    txtpassword.Text = "";
                }
                else
                {
                    Response.Redirect("RpteTicketsMtto.aspx?Valor=" + Usuario, false);
                    Context.ApplicationInstance.CompleteRequest(); ;
                    txtusuario.Text = "";
                    txtpassword.Text = "";
                }
                //ocultar modal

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