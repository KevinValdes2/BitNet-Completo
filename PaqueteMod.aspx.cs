using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_PaqueteMod : System.Web.UI.Page
{
    Kits kit;

    protected void Page_Load(object sender, EventArgs e)
    {
        kit = new Kits();

        if (!IsPostBack)
        {
            kit.id = long.Parse(Request.QueryString["id"]);
            kit.obtenerKit();
            vossTxt.Value = kit.nParte;
            clienteTxt.Value = kit.parteCliente;
            cantidadTxt.Value = kit.cantidad.ToString();
            zplTxt.Value = kit.zpl;
            if (kit.activo == "SI")
            {
                chkActivo.Checked = true;
            }
            else
            {
                chkActivo.Checked = false;
            }
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        kit.id = long.Parse(Request.QueryString["id"]);
        kit.nParte = vossTxt.Value.Trim();
        kit.parteCliente = clienteTxt.Value.Trim();
        kit.cantidad = int.Parse(cantidadTxt.Value.Trim());
        kit.zpl = zplTxt.Value.Trim();
        if (chkActivo.Checked)
            kit.activo = "SI";
        else
            kit.activo = "NO";
        //Modificamos en la tabla
        kit.modificar();

        //regresamos a la pantalla anterior
        Response.Redirect("Paquete.aspx?idP=" + Request.QueryString["idP"]);
    }
}