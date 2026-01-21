using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_CenterBlockAdd : System.Web.UI.Page
{
    CenterBlock CenterB;
    protected void Page_Load(object sender, EventArgs e)
    {
        CenterB = new CenterBlock();
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        CenterB.idNumeroParte = long.Parse(Request.QueryString["idP"]);
        CenterB.ubicacion = ubicacionTxt.Value.Trim().ToString();
        CenterB.cantidad = int.Parse(cantidadTxt.Value.Trim());
        
        //validamos si ya se registró el Center Block para este producto
        if (!CenterB.existeUbicacion())
        {
            //insertamos en la tabla
            CenterB.insertar();

            //regresamos a la pantalla anterior
            Response.Redirect("CenterBlock.aspx?idP=" + Request.QueryString["idP"]);
        }
        else
        {
            //mostramos error
            LabelAlerta.Text = "Este Center Block ya se registro anteriormente para este Producto";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "prdo", "$('#modalAlert').modal('show');", true);
        }
    }

}