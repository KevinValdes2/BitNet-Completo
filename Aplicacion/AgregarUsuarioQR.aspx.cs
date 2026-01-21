using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_AgregarUsuarioQR : System.Web.UI.Page
{
    Linea ln;
    Usuario user;
    Perfil perfil;
    protected void Page_Load(object sender, EventArgs e)
    {
        ln = new Linea();
        user = new Usuario();
        perfil = new Perfil();

        if (!IsPostBack)
        {
            //buscamos la estacion
            ln.id = int.Parse(Request.QueryString["ln"]);
            ln.buscar();

            //mostramos el nombre de la estacion en la aplicacion
            lblLinea.Text = ln.linea;

            //buscamos el tipo de usuario que se logueó
            //user.id = int.Parse(Request.QueryString["user"]);
            //user.usuarioId();

            //llenamos el combo de acuerdo al tipo de usuario logueado
            ddlTipo.Items.Insert(0, new ListItem("Operador", "4"));
            ddlTipo.Items.Insert(1, new ListItem("Calidad", "5"));
            ddlTipo.Items.Insert(2, new ListItem("Logistica", "6"));

            //if (user.perfil == "Administrador")
            //{
            //    ddlTipo.Items.Insert(0, new ListItem("Operador", "4"));
            //}
            //else
            //{
            //    if (user.perfil == "Calidad")
            //    {
            //        ddlTipo.Items.Insert(0, new ListItem("Calidad", "5"));
            //        ddlTipo.Items.Insert(1, new ListItem("Logistica", "6"));
            //    }
            //}
            //ddlTipo.DataSource = perfil.combo();
            //ddlTipo.DataValueField = "ID";
            //ddlTipo.DataTextField = "Descripcion";
            //ddlTipo.DataBind();
            //ddlTipo.Items.Insert(0, new ListItem("Seleccionar", ""));
        }
    }

    protected void CustomValidator0_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //obtenemos los datos necesarios
        user.nombre = txtNombre.Text.Trim();

        if (user.existeNombre())
        {
            args.IsValid = false;
        }
        else
        {
            args.IsValid = true;
        }
    }

    protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //obtenemos los datos necesarios
        user.usuario = txtUsuario.Text.Trim();
        user.nombre = txtNombre.Text.Trim();

        //buscamos si existe el usuario ingresado
        if (user.existeUsuario())
        {
            args.IsValid = false;
        }
        else
        {
            args.IsValid = true;
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        if (IsValid)
        {
            //validamos si el idUser está vacio
            if (txtNombre.Text != "")
            {
                user.nombre = txtNombre.Text;
                user.usuario = txtUsuario.Text;
                user.contrasena = txtPass.Text;
                user.perfil = ddlTipo.SelectedValue;
                user.qr = NumUsuarioTxt.Text;
                user.activo = true;
                user.linea = int.Parse(Request.QueryString["ln"]);

                //si es false insertamos en la tabla
                user.insertarQR();

                user.ultimoUsuario();

                ////mostramos el mensaje y si quiere agregar otro usuario
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "mostrarmodal", "$('#myModal').modal('show');", true);
                mensaje.Visible = true;
                lblUser.Style.Add("display", "block");
                lblUser.Text = "El usuario " + user.nombre + "  &nbsp;&nbsp; <br> &nbsp;&nbsp; fue enrolado correctamente";
            }
        }
    }
}