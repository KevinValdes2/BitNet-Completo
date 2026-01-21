using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Serialization;

public partial class ReporteFTQ : System.Web.UI.Page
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
        Log scrap = new Log();

        if (lineaDdl.SelectedValue != "")
        {
            parametros += " AND A.estacion = " + lineaDdl.SelectedValue;
        }

        if (usuarioDdl.SelectedValue != "")
        {
            parametros += " AND A.IdUsuario = " + usuarioDdl.SelectedValue;
        }

        if (ordeTxt.Text != "")
        {
            parametros += " AND B.orden = '" + ordeTxt.Text + "'";
        }

        if (claveTxt.Text != "")
        {
            parametros += " AND B.workList = '" + claveTxt.Text.Trim() + "'";
        }

        if (fechaITxt.Text != "" && fechaFTxt.Text != "")
        {
            parametros += " AND (A.FechaInicio BETWEEN CONVERT(datetime, '" + fechaITxt.Text + "', 103) AND CONVERT(datetime, '" + fechaFTxt.Text + "', 103))";
        }

        reporteLv.DataSource = scrap.obtenerScrap(parametros);
        reporteLv.DataBind();
    }

    internal string GenerarParametrosConsulta()
    {
        string parametros = "";
        if (lineaDdl.SelectedValue != "")
        {
            parametros += " AND A.estacion = " + lineaDdl.SelectedValue;
        }

        if (usuarioDdl.SelectedValue != "")
        {
            parametros += " AND A.IdUsuario = " + usuarioDdl.SelectedValue;
        }

        if (ordeTxt.Text != "")
        {
            parametros += " AND B.orden = '" + ordeTxt.Text + "'";
        }

        if (claveTxt.Text != "")
        {
            parametros += " AND B.workList = '" + claveTxt.Text.Trim() + "'";
        }

        if (fechaITxt.Text != "" && fechaFTxt.Text != "")
        {
            parametros += " AND (A.FechaInicio BETWEEN CONVERT(datetime, '" + fechaITxt.Text + "', 103) AND CONVERT(datetime, '" + fechaFTxt.Text + "', 103))";
        }
        return parametros;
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
                Response.AddHeader("content-disposition", "attachment;filename=ReporteFTQ" + DateTime.Today.ToShortDateString() + ".xls");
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
    internal string usuario(int id)
    {
        string nombre = string.Empty;

        Usuario user = new Usuario();

        user.id = id;
        user.usuarioId();

        return user.nombre
;
    }

    //metodo para obtener el total de piezas trabajadas
    internal long totalPiezasTrabajadas(int estacion, int usuario, long wl)
    {
        WorkListDet det = new WorkListDet();

        det.idWl = wl;
        det.userMesa = usuario;
        det.autoriza = estacion;

        return det.totalPiezaOrdenUsuario();
    }

    //metodo para obtener el total de piezas scrap
    internal long totalPiezasScrap(int estacion, int usuario, long wl)
    {
        Log scrap = new Log();

        scrap.estacion = estacion;
        scrap.idUsuario = usuario;
        scrap.idWl = wl;

        return scrap.sumaScrap();
    }

    //metodo para obtener el total de piezas OK
    internal double totalPiezasOK(int estacion, int usuario, long wl)
    {
        double totalTrabajado = totalPiezasTrabajadas(estacion, usuario, wl);
        WorkLists wls = new WorkLists();
        wls.id = wl;
        wls.obtenerWl();
        Log scrap = new Log();

        scrap.estacion = estacion;
        scrap.idUsuario = usuario;
        scrap.idWl = wl;
        double totalScrap = scrap.sumaScrap();
        double piezasOK = totalTrabajado - totalScrap;

        return piezasOK;
    }

    //metodo para obtener el ftq de la orden
    internal double ftq(int estacion, int usuario, long wl)
    {
        double totalTrabajado = totalPiezasTrabajadas(estacion, usuario, wl);
        WorkLists wls = new WorkLists();
        wls.id = wl;
        wls.obtenerWl();

        //Obtenemos la cantidad de Scrap
        Log scrap = new Log();
        scrap.estacion = estacion;
        scrap.idUsuario = usuario;
        scrap.idWl = wl;

        long totalScrap = scrap.sumaScrap();   
        //scrap.obtenerCantidadScrap(wl);

        //double totalScrap = double.Parse(scrap.observaciones);
        double total = 0;
        //formula para calcular el porcentaje de scrap
        total = ((totalTrabajado-totalScrap) / totalTrabajado) * 100;
        return Math.Round(total, 2);
    }

    //metodo para obtener el total de piezas de la orden
    internal double totalPiezasOrden(int estacion, long wls)
    {
        double total = 0;
        WorkLists wl = new WorkLists();
        wl.id = wls;
        wl.obtenerWl();

        //if (wl.estado == "Terminado")
        //{
        //    total = wl.cantidad;
        //}
        //else
        //{
        //    total = totalPiezasTrabajadas(estacion, usuario, wls);
        //}

        total = wl.cantidad;

        return total;
    }

    //metodo para saber el estatus de la orden
    internal string estatus(int estacion, int usuario, long wl)
    {
        string estado = "";
        if (totalPiezasOrden(estacion, wl) == totalPiezasTrabajadas(estacion,usuario,wl))
        {
            estado = "Terminada";
        }
        else
        {
            estado = "Pendiente";
        }
        return estado;
    }

    public string obtenerDatosGraficaEstacion(string parametros)
    {
        Log scrap = new Log();
        DataTable dt = scrap.obtenerScrapEstacion(parametros);
        var labels = new System.Collections.Generic.List<string>();
        var data = new System.Collections.Generic.List<int>();

        foreach (DataRow row in dt.Rows)
        {
            string estacion = row["Estacion"].ToString();
            int cantidad = dt.Select("Estacion = '" + estacion + "'").Length;

            if (!labels.Contains(estacion))
            {
                labels.Add(estacion);
                data.Add(cantidad);
            }
        }

        var chartData = new
        {
            labels = labels.ToArray(),
            data = data.ToArray()
        };

        JavaScriptSerializer js = new JavaScriptSerializer();
        return js.Serialize(chartData);
    }

    public string obtenerDatosGraficaUsuario(string parametros)
    {
        Log scrap = new Log();
        DataTable dt = scrap.obtenerScrapUsuario(parametros);
        var labels = new System.Collections.Generic.List<string>();
        var data = new System.Collections.Generic.List<int>();

        foreach (DataRow row in dt.Rows)
        {
            string nombre = row["nombre"].ToString();
            int cantidad = dt.Select("nombre = '" + nombre + "'").Length;

            if (!labels.Contains(nombre))
            {
                labels.Add(nombre);
                data.Add(cantidad);
            }
        }

        var chartData = new
        {
            labels = labels.ToArray(),
            data = data.ToArray()
        };

        JavaScriptSerializer js = new JavaScriptSerializer();
        return js.Serialize(chartData);
    }

    public string obtenerDatosGraficaNParte(string parametros)
    {
        Log scrap = new Log();
        DataTable dt = scrap.obtenerScrapNParte(parametros);
        var labels = new List<string>();
        var data = new List<int>();
        var percentages = new List<double>();

        // Sumar todos los scraps para calcular porcentajes
        int totalScraps = dt.Rows.Count;

        foreach (DataRow row in dt.Rows)
        {
            string workList = row["workList"].ToString();
            int cantidad = dt.Select("workList = '" + workList + "'").Length;

            if (!labels.Contains(workList))
            {
                labels.Add(workList);
                data.Add(cantidad);
                percentages.Add((double)cantidad / totalScraps * 100);
            }
        }

        var chartData = new
        {
            labels = labels.ToArray(),
            data = percentages.ToArray()
        };

        JavaScriptSerializer js = new JavaScriptSerializer();
        return js.Serialize(chartData);
    }
}

