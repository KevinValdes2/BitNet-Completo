using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Data;
using System.Linq;

public partial class Apendice : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("../Login.aspx?ln=" + Request.QueryString["idLinea"]);
        }
        if (!IsPostBack)
        {

        }
    }

}
