using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class ReporteSucesos : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Usuario user = new Usuario();
            Linea estacion = new Linea();

            //llenamos el combo con los operarios
            usuarioDdl.DataSource = user.usuarios(" AND seg.Perfil.Descripcion = 'Operador'", "seg.Usuario.Nombre", "ASC");
            usuarioDdl.DataTextField = "Nombre";
            usuarioDdl.DataValueField = "ID";
            usuarioDdl.DataBind();
            usuarioDdl.Items.Insert(0, new ListItem("Seleccionar", ""));

            //llenamos el combo de las lineas
            lineaDdl.DataSource = estacion.lineas("", "linea", "ASC");
            lineaDdl.DataTextField = "linea";
            lineaDdl.DataValueField = "Id";
            lineaDdl.DataBind();
            lineaDdl.Items.Insert(0, new ListItem("Seleccionar", ""));
        }
    }

    protected void buscarLbtn_Click(object sender, EventArgs e)
    {
        string parametros = "";
        Log historial = new Log();

        if (lineaDdl.SelectedValue != "")
        {
            parametros += " AND log.estacion = " + lineaDdl.SelectedValue;
        }

        if (usuarioDdl.SelectedValue != "")
        {
            parametros += " AND log.idUsuario = " + usuarioDdl.SelectedValue;
        }

        if (ordeTxt.Text != "")
        {
            parametros += " AND worklist.orden = '" + ordeTxt.Text + "'";
        }

        if (claveTxt.Text != "")
        {
            parametros += " AND worklist.workList = '" + claveTxt.Text.Trim() + "'";
        }

        if (fechaITxt.Text != "" && fechaFTxt.Text != "")
        {
            parametros += " AND (fechaInicio BETWEEN CONVERT(datetime, '" + fechaITxt.Text + "', 103) AND CONVERT(datetime, '" + fechaFTxt.Text + "', 103))";
        }

        reporteLv.DataSource = historial.sucesosHU(parametros);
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
                Response.AddHeader("content-disposition", "attachment;filename=ReporteValidacionHU" + DateTime.Today.ToShortDateString() + ".xls");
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

    protected string clase(object valor)
    {
        var marca = "";

        if (valor.ToString() != "0")
        {
            marca = "SI";
        }
        else
        {
            marca = "NO";
        }

        return marca;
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