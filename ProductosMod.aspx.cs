using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ProductosMod : System.Web.UI.Page
{
    Producto prd;

    protected void Page_Load(object sender, EventArgs e)
    {
        prd = new Producto();

        if (!IsPostBack)
        {
            llenarGrid("", "ID", SortDirection.Descending);
        }
    }

    protected string clase(object valor)
    {
        var marca = "";

        if (valor.ToString() == "True")
        {
            marca = "fa-check text-success";
        }
        else
        {
            marca = "fa-close text-danger";
        }

        return marca;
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
        GridView1.DataSource = prd.producto(filtro, col, orden);
        GridView1.DataBind();
    }
    
    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        llenarGrid(hdParametros.Value, "ID", SortDirection.Descending);
    }

    internal string paquete(string valor, long id)
    {
        string enlace = "";

        if (valor == "SI")
        {
            enlace = "<a href='Aplicacion/Paquete.aspx?idP=" + id + "'>";
            enlace += "<i class='fa fa-archive fa-2x'></i></a>";
        }

        return enlace;
    }

    internal string centerblock(long id)
    {
        string enlace = "";



        enlace = "<a href='Aplicacion/CenterBlock.aspx?idP=" + id + "'>";
        enlace += "<i class='fa fa-archive fa-2x'></i></a>";


        return enlace;
    }
    internal string componentes(long id)
    {
        string enlace = "";



        enlace = "<a href='Aplicacion/Componentes.aspx?idP=" + id + "'>";
        enlace += "<i class='fa fa-archive fa-2x'></i></a>";


        return enlace;
    }
}