using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PerfilesMod : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void paginado_PreRender(object sender, EventArgs e)
    {
        paginado.PageSize = 10;
        perfilLv.DataBind();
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

}