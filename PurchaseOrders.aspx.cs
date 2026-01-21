using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PurchaseOrders : System.Web.UI.Page
{
    PurchaseOrder po;

    protected void Page_Load(object sender, EventArgs e)
    {
        po = new PurchaseOrder();
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        limpiar();
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos los datos necesarios
        po.destino = clienteTxt.Text.Trim();
        po.nParte = prodTxt.Value.Trim();
        po.po = poTxt.Value.Trim();

        if (idPo.Value != "")
        {
            po.id = int.Parse(idPo.Value);
            po.modificar();

            //mostramos mensaje
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Modificar", "actualizar()", true);
            limpiar();
        }
        else
        {
            //buscamos si existe el producto con el destino ya dado de alta
            if (po.existePO())
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "alert('Ya se dio de alta este destino con este numero de parte y PO');", true);
            }
            else
            {
                po.insertar();
                //mostramos mensaje
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);

                //limpiamos
                limpiar();
            }
        }
    }

    protected void eliminarLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos el idProducto
        po.id = int.Parse(idPo.Value);

        //eliminamos
        po.eliminar();

        //mandamos mensaje
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);

        //limpiamos
        limpiar();
    }

    protected void subirBtn_Click(object sender, EventArgs e)
    {

    }

    protected void clienteTxt_TextChanged(object sender, EventArgs e)
    {

    }

    internal void limpiar()
    {
        prodTxt.Value = string.Empty;
        poTxt.Value = string.Empty;
        clienteTxt.Text = string.Empty;
        idPo.Value = string.Empty;
    }
}