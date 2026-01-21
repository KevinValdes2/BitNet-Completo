using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_NotificacionesAdd : System.Web.UI.Page {
    Notificaciones notificacion;
    protected void Page_Load(object sender, EventArgs e) {
        notificacion = new Notificaciones();
        notificacion.IdTMuerto = int.Parse(Request.QueryString["idTMuerto"]);
        if (!IsPostBack) {
            Label1.Text = "Correo:";
            txtMedio.Attributes.Add("placeholder", "ejemplo: correo1@algo.com");
            txtMedio.Attributes["type"] = "email";
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e) {
        notificacion.TipoNotificacion = int.Parse(ddlTipo.SelectedValue);
        notificacion.MedioNotificacion = txtMedio.Value;
        notificacion.NombreReceptor = txtNombreReceptor.Value;
        notificacion.TiempoRetraso = TimeSpan.Parse(txtTiempo.Value);
        notificacion.Departamento = txtDepartamento.Value;

        notificacion.Insert();

        Response.Redirect("Notificaciones.aspx?idTMuerto=" + notificacion.IdTMuerto);
    }

    protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e) {
        if (ddlTipo.SelectedValue == "1") {
            //Correo
            Label1.Text = "Correo:";
            txtMedio.Attributes.Add("placeholder", "ejemplo: correo1@algo.com");
            txtMedio.Attributes["type"] = "email";
        }
        else {
            //WhatsApp o Telegram
            Label1.Text = "Teléfono:";
            txtMedio.Attributes.Add("placeholder", "ejemplo: 8441001122");
            txtMedio.Attributes["type"] = "text";
        }
    }
}