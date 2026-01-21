using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UsuariosMod : System.Web.UI.Page
{
    Usuario user;

    protected void Page_Load(object sender, EventArgs e)
    {
        user = new Usuario();

        if (!IsPostBack)
        {
            llenarGrid("", "ID", SortDirection.Descending);
        }
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        llenarGrid(hdParametrosUsuarios.Value, "ID", SortDirection.Descending);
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

        llenarGrid(hdParametrosUsuarios.Value, columna, direction);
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
        GridView1.DataSource = user.usuarios(filtro, col, orden);
        GridView1.DataBind();
    }

    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        llenarGrid(hdParametrosUsuarios.Value, "ID", SortDirection.Descending);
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

    public string contraseña(string valor)
    {
        if (string.IsNullOrEmpty(valor))
        {
            return valor;  // O puedes manejarlo de otra manera según sea necesario.
        }

        string cambio = valor.Replace(valor, "*******");
        return cambio;
    }


}