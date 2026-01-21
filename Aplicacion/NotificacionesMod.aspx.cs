using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_NotificacionesMod : System.Web.UI.Page {
    Notificaciones notificacion;
    protected void Page_Load(object sender, EventArgs e) {
        notificacion = new Notificaciones();
        notificacion.Id = int.Parse(Request.QueryString["id"]);
        notificacion.GetById();
        if (!IsPostBack) {
            ddlTipo.SelectedValue = notificacion.TipoNotificacion.ToString();
            txtMedio.Value = notificacion.MedioNotificacion;
            txtNombreReceptor.Value = notificacion.NombreReceptor;
            txtTiempo.Value = notificacion.TiempoRetraso.ToString();
            txtDepartamento.Value = notificacion.Departamento;

            if (ddlTipo.SelectedValue == "1") {
                //Correo
                Label1.Text = "Correo:";
                txtMedio.Attributes.Add("placeholder", "ejemplo: correo1@algo.com;correo2@algo.com");
            }
            else {
                //WhatsApp o Telegram
                Label1.Text = "Teléfono:";
                txtMedio.Attributes.Add("placeholder", "ejemplo: 8441001122;8441003344");
            }

        }

    }

    protected void btnAgregar_Click(object sender, EventArgs e) {
        notificacion.TipoNotificacion = int.Parse(ddlTipo.SelectedValue);
        notificacion.MedioNotificacion = txtMedio.Value;
        notificacion.NombreReceptor = txtNombreReceptor.Value;
        notificacion.TiempoRetraso = TimeSpan.Parse(txtTiempo.Value);
        notificacion.Departamento = txtDepartamento.Value;

        notificacion.Update();

        Response.Redirect("Notificaciones.aspx?idTMuerto=" + notificacion.IdTMuerto);
    }

    protected void btnEliminar_Click(object sender, EventArgs e) {
        notificacion.Delete();

        Response.Redirect("Notificaciones.aspx?idTMuerto=" + notificacion.IdTMuerto);
    }

    protected void ddlTipo_SelectedIndexChanged(object sender, EventArgs e) {
        if (ddlTipo.SelectedValue == "1") {
            //Correo
            Label1.Text = "Correo:";
            txtMedio.Attributes.Add("placeholder", "ejemplo: correo1@algo.com;correo2@algo.com");
        }
        else {
            //WhatsApp o Telegram
            Label1.Text = "Teléfono:";
            txtMedio.Attributes.Add("placeholder", "ejemplo: 8441001122;8441003344");
        }
    }
}