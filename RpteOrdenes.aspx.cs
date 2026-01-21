using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Security.Principal;
using System.Text;
using System.Web.UI.HtmlControls;


public partial class RpteOrdenes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Usuario user = new Usuario();
        Linea estacion = new Linea();

        if (!IsPostBack)
        {
            //llenamos el combo de las lineas
            cmbestacion.DataSource = estacion.lineas("", "linea", "ASC");
            cmbestacion.DataTextField = "linea";
            cmbestacion.DataValueField = "Id";
            cmbestacion.DataBind();
            cmbestacion.Items.Insert(0, new ListItem("Seleccionar", ""));

            //LlenarGrid();
        }

    }
    protected void buscarLbtn_Click(object sender, EventArgs e)
    {
        LlenarGrid();
        cmbestacion.SelectedIndex = 0;
        txtfechaI.Text = "";
        txtfechaF.Text = "";
    
    }

    protected void exportarLbtn_Click(object sender, EventArgs e)
    {
        if (GridView1.Rows.Count == 0)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Reporte", "datos()", true);
        }
        else
        {
            try
            {
                //añadimos las cabeceras para la generacion del archivo
                Response.Clear();
                Response.AddHeader("content-disposition", "attachment;filename=ReporteOrdenes" + DateTime.Today.ToShortDateString() + ".xls");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";
                Response.Cache.SetCacheability(HttpCacheability.NoCache);

                //instanciamos un objeto  stringWriter
                using (StringWriter sw = new StringWriter())
                {
                    //instanciamos un objeto htmlTextWriter
                    HtmlTextWriter hw = new HtmlTextWriter(sw);
                    HtmlForm frm = new HtmlForm();

                    sw.WriteLine();

                    GridView1.Parent.Controls.Add(frm);
                    frm.Controls.Add(GridView1);
                    frm.RenderControl(hw);

                    Response.Write(sw.ToString());

                }
            }
            catch (Exception ex)
            {

                throw (ex);
            }
            finally
            {
                Response.End();
            }
        }
    }
    public void LlenarGrid()
    {
        try
        {
            SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ToString());
            string textocmand = "Exec ReporteOrdenes'"  + cmbestacion.SelectedValue + "','" + txtfechaI.Text + "','" + txtfechaF.Text + "'";

            SqlCommand comando = new SqlCommand(textocmand, conexion);
            comando.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter();
            ad.SelectCommand = comando;
            DataSet ds = new DataSet();
            conexion.Open();

            ad.Fill(ds, "Tabla");
            if (ds.Tables[0].Rows.Count > 0)
            {

                GridView1.DataSource = ds;
                GridView1.DataBind();

            }
            else {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
            conexion.Close();
            conexion.Dispose();
        }
        catch (Exception e) { e.ToString(); }

    
}
      

}