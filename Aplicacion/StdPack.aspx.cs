using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_StdPack : System.Web.UI.Page
{
    Producto prd;
    WorkLists wl;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        prd = new Producto();
        wl = new WorkLists();

        if (!IsPostBack)
        {
            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");

            txtCantidad.Focus();
        }

    }

    protected void btnSiguiente_Click(object sender, EventArgs e)
    {
        //obtenemos los datos necesarios
        prd.idCliente = int.Parse(Request.QueryString["cliente"]);
        prd.clave = Request.QueryString["nparte"];
        prd.claveCliente = Request.QueryString["cCliente"];
        prd.descripcion = Request.QueryString["desc"];
        prd.stdPack = int.Parse(txtCantidad.Text);
        prd.activo = true;
        prd.npContenedor = "1";
        prd.campo1 = "";
        prd.campo2 = "";
        prd.campo3 = "";
        prd.unidad = "Kg";
        prd.materialHandlingCode = "";

        //insertamos en la tabla el nuevo producto
        prd.insertar("Sistema");

        //generamos suceso
        Utilerias.insertarSuceso("Calidad", int.Parse(Request.QueryString["user"]), Utilerias.leerConfig(), "Nuevo Numero de Parte", Utilerias.turno(), 0, "", prd.stdPack);

        //mostramos modal
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "lote", "$('#modalOk').modal('show');", true);

    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //creamos el wl
        wl.worklist = Request.QueryString["nparte"];
        wl.estacion = Utilerias.leerConfig();
        wl.idusuario = int.Parse(Request.Cookies["app"]["id"]);
        wl.usuario = Request.Cookies["app"]["usuario"];
        wl.stdPack = int.Parse(txtCantidad.Text);

        //insertamos en la tabla
        wl.insertar();

        //vamos a la siguiente pantalla
        Response.Redirect("Orden.aspx?id=" + wl.ultimoId() + "&ln=" + Request.QueryString["ln"]);
    }
}