using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_CodigosTiemposMuertosAdd : System.Web.UI.Page
{
    CodigoDescansos codigoDescansos;
    protected void Page_Load(object sender, EventArgs e)
    {
        codigoDescansos = new CodigoDescansos();
        codigoDescansos.IdTiempoMuerto = int.Parse(Request.QueryString["idTMuerto"]);

        Descanso descanso = new Descanso();
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        codigoDescansos.Codigo = txtCodigo.Value;
        codigoDescansos.Descripcion = txtDescripcion.Value;

        codigoDescansos.Insertar();
        Response.Redirect("CodigosTiemposMuertos.aspx?idTMuerto=" + codigoDescansos.IdTiempoMuerto);

    }
}