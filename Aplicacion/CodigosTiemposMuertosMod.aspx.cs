using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_CodigosTiemposMuertosMod : System.Web.UI.Page
{
    CodigoDescansos codigoDescansos;
    protected void Page_Load(object sender, EventArgs e)
    {
        codigoDescansos = new CodigoDescansos();
        codigoDescansos.Id = int.Parse(Request.QueryString["id"]);
        codigoDescansos.GetById();
        
        if (!IsPostBack)
        {
            txtCodigo.Value = codigoDescansos.Codigo;
            txtDescripcion.Value = codigoDescansos.Descripcion;
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        codigoDescansos.Codigo = txtCodigo.Value;
        codigoDescansos.Descripcion = txtDescripcion.Value;

        codigoDescansos.Update();
        Response.Redirect("CodigosTiemposMuertos.aspx?idTMuerto=" + codigoDescansos.IdTiempoMuerto);
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        codigoDescansos.Eliminar();
        Response.Redirect("CodigosTiemposMuertos.aspx?idTMuerto=" + codigoDescansos.IdTiempoMuerto);
    }
}