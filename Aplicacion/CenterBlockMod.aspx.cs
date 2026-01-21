using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Aplicacion_CenterBlockMod : System.Web.UI.Page
{

    //Kits kit;
    CenterBlock CenterB;

    protected void Page_Load(object sender, EventArgs e)
    {
        //kit = new Kits();
        CenterB = new CenterBlock();

        if (!IsPostBack)
        {
            //kit.id = long.Parse(Request.QueryString["id"]);
            CenterB.id = long.Parse(Request.QueryString["id"]);
            CenterB.obtenerCenterBlock();
            vossTxt.Value = CenterB.ubicacion;
            
            cantidadTxt.Value = CenterB.cantidad.ToString();
           
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        CenterB.id = long.Parse(Request.QueryString["id"]);
        CenterB.ubicacion = vossTxt.Value.Trim();
        CenterB.cantidad = int.Parse(cantidadTxt.Value.Trim());
        CenterB.idNumeroParte = long.Parse(Request.QueryString["idP"]);

        //validamos si ya se registró el Center Block para este producto
        if (!CenterB.existemod())
        {
            //Modificamos en la tabla
            CenterB.modificar();

            //regresamos a la pantalla anterior
            Response.Redirect("CenterBlock.aspx?idP=" + Request.QueryString["idP"]);
        }
        else
        {
            //mostramos error

            LabelAlerta.Text = "Este Center Block ya se registro anteriormente para este Producto";
        }
    }

}