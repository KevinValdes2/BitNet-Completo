using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_Notificaciones : System.Web.UI.Page {
    Notificaciones notificacion;
    protected void Page_Load(object sender, EventArgs e) {
        notificacion = new Notificaciones();
        if (!IsPostBack) {
            notificacion.IdTMuerto = int.Parse(Request.QueryString["idTMuerto"]);
            perfilLv.DataSource = notificacion.GetByTMuerto();
            perfilLv.DataBind();
        }
    }

    protected void agregarBtn_Click(object sender, EventArgs e) {
        Response.Redirect("NotificacionesAdd.aspx?idTMuerto=" + Request.QueryString["idTMuerto"]);
    }

    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        notificacion.IdTMuerto = int.Parse(Request.QueryString["idTMuerto"]);
        notificacion.NombreReceptor = perfilTxt.Text;
        perfilLv.DataSource = notificacion.GetByTMuertoAndNombreReceptor();
        perfilLv.DataBind();
    }
}