using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_CenterBlock : System.Web.UI.Page
{
    CenterBlock CenterB;
    Kits paquete;
    Producto prd;

    //variables
    string hoja;

    protected void Page_Load(object sender, EventArgs e)
    {
        CenterB = new CenterBlock();
        paquete = new Kits();
        prd = new Producto();

        if (!IsPostBack)
        {
            //mostramos los datos del producto
            prd.id = long.Parse(Request.QueryString["idP"]);
            prd.datoProducto();
            lblParte.Text = "Numero de Parte " + prd.clave + " Numero de Cliente " + prd.claveCliente;

            //llenamos el listview
            mostrar();

        }
    }

    private void mostrar()
    {
        prd.id = long.Parse(Request.QueryString["idP"]);        
        CenterB.idNumeroParte = prd.id;
        CenterBlockLv.DataSource = CenterB.tablacenterblock();
        CenterBlockLv.DataBind();
    }

    protected void subirBtn_Click(object sender, EventArgs e)
    {
       CenterB.ubicacion = ubicacionCB.Value;
       CenterB.id = long.Parse(idCB.Value);
        CenterB.EliminarCB();
        mostrar();

    }


    //Eliminar Center Block
    protected void btnEliminarCB_Command(object sender, CommandEventArgs e)
    {
        string[] arg = e.CommandArgument.ToString().Split(';');
        ubicacionCB.Value = arg[1];
        idCB.Value = (arg[0]);
        lblCB.InnerText = "¿Seguro(a) que desea eliminar "+ arg[1] + "?";
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "mostrarmodal", "$('#myModal').modal('show');", true);
        //CenterB.EliminarCB();
        //mostrar();
    }

   



    protected string clase(object valor)
    {
        var marca = "";

        if (valor.ToString() == "SI")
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