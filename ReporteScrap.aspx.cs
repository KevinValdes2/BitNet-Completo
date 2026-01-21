using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class ReporteScrap : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Usuario user = new Usuario();
            Linea estacion = new Linea();
        }
    }

    protected void buscarLbtn_Click(object sender, EventArgs e)
    {
        string parametros = "";
        WorkListDet WorkListDet = new WorkListDet();

        if (fechaITxt.Text != "" && fechaFTxt.Text != "")
	{
    		parametros += " WHERE (WorkListDet.fechaAlta BETWEEN CONVERT(datetime, '" + 
                   fechaITxt.Text + " 00:00:00', 103) AND CONVERT(datetime, '" + 
                   fechaFTxt.Text + " 23:59:59', 103))";
	}

        reporteLv.DataSource = WorkListDet.ObtenerScrap(parametros);
        reporteLv.DataBind();
    }

    protected void exportarLbtn_Click(object sender, EventArgs e)
    {
        if (reporteLv.Items.Count == 0)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Reporte", "datos()", true);
        }
        else
        {
            try
            {
                //añadimos las cabeceras para la generacion del archivo
                Response.Clear();
                Response.AddHeader("content-disposition", "attachment;filename=ReporteErroresEtiquetas" + DateTime.Today.ToShortDateString() + ".xls");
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

                    reporteLv.Parent.Controls.Add(frm);
                    frm.Controls.Add(reporteLv);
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

    //metodo para obtener el nombre del usuario de la linea
    internal string usuario(object id)
    {
        string nombre = string.Empty;

        if (id.ToString() != "" && id != null && id.ToString() != "0")
        {
            Usuario user = new Usuario();

            user.id = int.Parse(id.ToString());
            user.usuarioId();
            nombre = user.nombre;
        }
        else
        {
            nombre = "Sin Autorizar";
        }

        return nombre
;
    }
}