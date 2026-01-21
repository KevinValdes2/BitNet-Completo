using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_UsuariosWl : System.Web.UI.Page
{
    Usuario user;
    UsuarioWL uWl;
    WorkLists wl;

    protected void Page_Load(object sender, EventArgs e)
    {
        user = new Usuario();
        uWl = new UsuarioWL();
        wl = new WorkLists();

        if (!IsPostBack)
        {
            llenarUsuariosWl();

            ddlUser.DataSource = user.usuarios("", "Nombre", "ASC");
            ddlUser.DataValueField = "ID";
            ddlUser.DataTextField = "Nombre";
            ddlUser.DataBind();
            ddlUser.Items.Insert(0, new ListItem("Seleccionar", ""));
        }
    }

    protected void btnSiguiente_Click(object sender, EventArgs e)
    {
        //validamos si la linea tiene activadas las alertas
        Linea ln = new Linea();
        ln.id = int.Parse(Request.QueryString["ln"]);
        ln.buscar();

        if (ln.alerta) // Si tiene alerta
        {
            //validamos si el numero de parte no tiene alertas
            WorkLists wl = new WorkLists();
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            //validamos si la orden no es reabierta
            if (Request.QueryString["ret"] != null)
            {
                if (Request.QueryString["pqt"] == "si")
                {
                    Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + wl.worklist);
                }
                else
                {
                    Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + wl.worklist);
                }
            }
            else
            {
                if (Request.QueryString["pqt"] == "si")
                {
                    Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + wl.worklist);
                }
                else
                {
                    Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + wl.worklist);
                }
            }
        }
        else // Si no tiene alerta
        {
            //validamos si la orden no es reabierta
            if (Request.QueryString["ret"] != null)
            {
                if (Request.QueryString["pqt"] == "si")
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
            else
            {
                if (Request.QueryString["pqt"] == "si")
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
        }
    }

    protected void ddlUser_SelectedIndexChanged(object sender, EventArgs e)
    {
        //obtenemos los datos necesarios
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        uWl.idUsuario = int.Parse(ddlUser.SelectedValue);
        uWl.nombre = ddlUser.SelectedItem.Text;
        uWl.idWl = wl.id;
        uWl.orden = wl.orden;

        //insertamos en la tabla
        uWl.insertar();

        //recargamos la pagina
        Response.Redirect("UsuariosWl.aspx?id=" + uWl.idWl + "&ln=" + Request.QueryString["ln"]+ "&ret=" + Request.QueryString["ret"] );

    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
    }

    protected void ListView1_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            uWl.id = long.Parse(e.CommandArgument.ToString());
            uWl.eliminar();

            Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]+ "&ret=" + Request.QueryString["ret"] );

        }
    }

    //metodo para mostrar los datos guardados
    internal void llenarUsuariosWl()
    {
        uWl.idWl = long.Parse(Request.QueryString["id"]);
        ListView1.DataSource = uWl.usuariosWL();
        ListView1.DataBind();
    }

}