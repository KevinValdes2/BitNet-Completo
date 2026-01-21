using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LineasMod : System.Web.UI.Page
{
    Linea estacion;

    protected void Page_Load(object sender, EventArgs e)
    {
        estacion = new Linea();

        if (!IsPostBack)
        {
            llenarGrid("", "ID", SortDirection.Descending);
        }
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        llenarGrid(hdParametros.Value, "ID", SortDirection.Descending);
    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {
        string columna = e.SortExpression;
        SortDirection direction;

        if (ViewState["DIRECCION"] == null)
        {
            direction = SortDirection.Ascending;
            ViewState["DIRECCION"] = SortDirection.Descending;
        }
        else
        {
            direction = (SortDirection)ViewState["DIRECCION"];
            if (direction == SortDirection.Ascending)
            {
                ViewState["DIRECCION"] = SortDirection.Descending;
            }
            else
            {
                ViewState["DIRECCION"] = SortDirection.Ascending;
            }
        }

        llenarGrid(hdParametros.Value, columna, direction);
    }

    protected string clase(object valor)
    {
        var marca = "";

        if (valor.ToString() == "SI")
        {
            marca = "fa-check text-success";
        }
        else
        {
            marca = "fa-close text-danger";
        }

        return marca;
    }

    internal void llenarGrid(string filtro, string col, SortDirection dir)
    {
        string orden = "";

        if (dir == SortDirection.Ascending)
        {
            orden = "ASC";
        }
        else
        {
            orden = "DESC";
        }
        hdOrden.Value = orden;
        GridView1.DataSource = estacion.lineas(filtro, col, orden);
        GridView1.DataBind();
    }



    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        llenarGrid(hdParametros.Value, "ID", SortDirection.Descending);
    }
}