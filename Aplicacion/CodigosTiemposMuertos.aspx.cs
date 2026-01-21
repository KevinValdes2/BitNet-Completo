using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_CodigosTiemposMuertos : System.Web.UI.Page
{
    CodigoDescansos codigoDescansos;
    protected void Page_Load(object sender, EventArgs e)
    {
        codigoDescansos = new CodigoDescansos();
        if (!IsPostBack)
        {
            codigoDescansos.IdTiempoMuerto = int.Parse(Request.QueryString["idTMuerto"]);
            perfilLv.DataSource = codigoDescansos.GetTableByIdDescanso(codigoDescansos.IdTiempoMuerto);
            perfilLv.DataBind();
        }
    }

    protected void agregarBtn_Click(object sender, EventArgs e)
    {
        Response.Redirect("CodigosTiemposMuertosAdd.aspx?idTMuerto=" + Request.QueryString["idTMuerto"]);
    }

    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        codigoDescansos.IdTiempoMuerto = int.Parse(Request.QueryString["idTMuerto"]);
        codigoDescansos.Codigo = codigoTxt.Text;
        perfilLv.DataSource = codigoDescansos.GetByTMuertoAndCodigo();
        perfilLv.DataBind();
    }
}