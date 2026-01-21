using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_PaqueteAdd : System.Web.UI.Page
{
    Kits kit;

    protected void Page_Load(object sender, EventArgs e)
    {
        kit = new Kits();
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        kit.idProducto = long.Parse(Request.QueryString["idP"]);
        kit.nParte = vossTxt.Value.Trim();
        kit.parteCliente = clienteTxt.Value.Trim();
        kit.cantidad = int.Parse(cantidadTxt.Value.Trim());
        kit.zpl = zplTxt.Value.Trim();
        if (chkActivo.Checked)
        {
            kit.activo = "SI";
        }
        //validamos si ya se registró el producto en el kit
        if (!kit.existeNParte())
        {
            //insertamos en la tabla
            kit.insertar();

            //regresamos a la pantalla anterior
            Response.Redirect("Paquete.aspx?idP=" + Request.QueryString["idP"]);
        }
        else
        {
            //mostramos error
            lblMensaje.Text = "Este Kit ya se registro anteriormente para este Producto";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "prdo", "$('#modalAlert').modal('show');", true);
        }
    }
}