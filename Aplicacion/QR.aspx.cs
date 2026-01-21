using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class Aplicacion_AdministracionQR : System.Web.UI.Page
{
    // Variables para la página
    private Linea ln;
    private Usuario user;
    private WorkLists wl;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Enfocar el control txtQR siempre
        txtQR.Focus();

        // Instanciar los objetos necesarios
        user = new Usuario();
        wl = new WorkLists();

        // Mostrar mensajes de error, si los hay
        MostrarMensajesError();

        int lnId = 0;
        if (int.TryParse(Request.QueryString["ln"], out lnId))
        {
            // En cada carga (incluso en postback) se crea una nueva instancia de Linea
            ln = new Linea();
            ln.id = lnId;
            // Consultar la base de datos para obtener la información actual
            ln.buscar();

            // Solo en la carga inicial se actualiza la interfaz
            if (!IsPostBack)
            {
                string lado = (ln.lado == "derecho") ? "DERECHO" : "IZQUIERDO";
                string ladoDosLetras = (ln.lado == "derecho") ? "RH" : "LH";
                lblLinea.Text = ln.linea + " (" + ladoDosLetras + ") - " + lado;
            }
        }
    }

    private void MostrarMensajesError()
    {
        if (Request.QueryString["msg"] != null)
        {
            lblError.CssClass = "label label-danger fa-2x";
            if (Request.QueryString["msg"].Equals("3"))
            {
                lblError.Text = "Usuario no encontrado, intente de nuevo";
            }
        }
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        int lnId = 0;
        if (!int.TryParse(Request.QueryString["ln"], out lnId))
        {
            return;
        }

        int usuario = Utilerias.obtenerUsuarioHuella(lnId, "LoginAdmin");

        if (usuario > 0)
        {
            if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                long wlId = 0;
                if (long.TryParse(Request.QueryString["id"], out wlId))
                {
                    wl.id = wlId;
                    wl.obtenerWl();
                }
            }
            else
            {
                wl.orden = "";
            }

            Utilerias.insertarSuceso(
                "Administracion",
                usuario,
                lnId,
                "Acceso del Administrador por medio de la Huella",
                Utilerias.turno(),
                wl.id,
                wl.orden,
                wl.stdPack);

            Utilerias.desactivarLoginHuella(lnId, "LoginAdmin");

            user.id = usuario;
            if (user.usuarioId())
            {
                Response.Redirect("Administracion.aspx?user=" + user.id + "&ln=" + lnId);
            }
        }
    }

    protected void txtQR_TextChanged(object sender, EventArgs e)
    {
        // En Page_Load ya se ejecutó la consulta, por lo que ln ya contiene la información actual
        // Procesamos el QR del usuario
        user.qr = txtQR.Text;
        if (!user.obtenerUsuarioByQR())
        {
            Response.Redirect("QR.aspx?id=" + Request.QueryString["id"] +
                              "&ln=" + Request.QueryString["ln"] + "&msg=3");
        }
        else
        {
            // Configurar cookies con la información necesaria
            Response.Cookies["app"]["usuario"] = user.nombre;
            Response.Cookies["app"]["perfil"] = user.perfil;
            Response.Cookies["app"]["id"] = user.id.ToString();
            Response.Cookies["app"]["subProceso"] = ln.subProceso.ToString();
            Response.Cookies["app"].Expires = DateTime.Now.AddDays(1);

            // Redireccionar según el valor de subProceso
            if (ln.subProceso)
            {
                Response.Redirect("SubProceso.aspx?ln=" + Request.QueryString["ln"]);
            }
            else
            {
                Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
            }
        }
    }
}
