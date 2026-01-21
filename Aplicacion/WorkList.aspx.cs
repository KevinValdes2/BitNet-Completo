using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_WorkList : System.Web.UI.Page
{
    //variables de la pagina
    WorkLists wl;
    Producto prd;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        wl = new WorkLists();
        prd = new Producto();

        if (!IsPostBack)
        {
            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");
            txtWl.Focus();

        }
    }

    protected void txtWl_TextChanged(object sender, EventArgs e)
    {
        if (IsValid)
        {
            //tomamos los datos necesarios
            wl.worklist = txtWl.Text.Trim();
            wl.estacion = int.Parse(Request.QueryString["ln"]);
            wl.estacion = int.Parse(Request.QueryString["ln"]);
            wl.idusuario = int.Parse(Request.Cookies["app"]["id"]);
            wl.usuario = Request.Cookies["app"]["usuario"];
            wl.stdPack = int.Parse(hdfStdp.Value);
            wl.stdBolsa = int.Parse(hdfBolsa.Value);

            //buscamos si ya hay un worklist pendiente
            if (wl.existeWlReleasedOrActive())
            {
                //vamos a la pantalla de orden con el id encontrado
                Response.Redirect("Orden.aspx?nparte=" + wl.worklist + "&ln=" + Request.QueryString["ln"]);
            }
            else
            {
                //insertamos en la tabla
                wl.insertar();

                //vamos a la siguiente pagina
                Response.Redirect("Orden.aspx?id=" + wl.ultimoId() + "&ln=" + Request.QueryString["ln"] + "nparte = " + wl.worklist);

            }
        }
        else
        {
            txtWl.Text = "";
            txtWl.Focus();
            //enviamos a la pagina para preguntar si se agrega un nuevo producto
            //Response.Redirect("AgregarNparte.aspx?nparte=" + txtWl.Text.Trim());
        }
    }

    protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //obtenemos los datos necesarios
        prd.clave = txtWl.Text.Trim();

        //buscamos si existe el producto 
        if (prd.existeProducto())
        {
            hdfStdp.Value = prd.stdPack.ToString();
            hdfBolsa.Value = prd.bolsa.ToString();
            args.IsValid = true;
        }
        else
        {
            args.IsValid = false;
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        //salimos a la pantalla principal sin url
        Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
    }
    protected void btnOracle_Click(object sender, EventArgs e)
    {
        //salimos a la pantalla principal sin url
        Response.Redirect("EscogerOrdenes.aspx?ln=" + Request.QueryString["ln"]);
    }
}