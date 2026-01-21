using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Notificacion : System.Web.UI.Page {
    Notificaciones notificacion;

    protected void Page_Load(object sender, EventArgs e) {
        notificacion = new Notificaciones();

        if (!IsPostBack) {
            Descanso descanso = new Descanso();
            Departamento departamento = new Departamento();

            //llenamos el combo de los tiempos muertos
            ddlTiempoMuerto.DataSource = descanso.GetTableDescanso("descripcion", "ASC");
            ddlTiempoMuerto.DataTextField = "descripcion";
            ddlTiempoMuerto.DataValueField = "id";
            ddlTiempoMuerto.DataBind();
            ddlTiempoMuerto.Items.Insert(0, new ListItem("Seleccionar", ""));

            //llenamos el combo de los tiempos muertos
            ddlDepartamentos.DataSource = departamento.GetTableDepartamento("Departamento", "ASC");
            ddlDepartamentos.DataTextField = "Departamento";
            ddlDepartamentos.DataValueField = "Id";
            ddlDepartamentos.DataBind();
            ddlDepartamentos.Items.Insert(0, new ListItem("Seleccionar", ""));
        }
    }

    protected void AgregarLbtn_Click(object sender, EventArgs e) {
        Limpiar();
    }

    protected void GuardarLbtn_Click(object sender, EventArgs e) {
        //obtenemos los datos necesarios
        notificacion.TipoNotificacion = int.Parse(ddlTipo.SelectedValue);
        notificacion.MedioNotificacion = txtMedio.Value;
        notificacion.NombreReceptor = txtNombreReceptor.Value;
        TimeSpan tiempoRetraso;
        if (!TimeSpan.TryParse(txtTiempos.Value, out tiempoRetraso)) {
            lblError.Visible = true;
            lblError.Text = "Ingrese un tiempo valido";
            return;
        }

        // Si la conversión es exitosa, asigna el valor
        notificacion.TiempoRetraso = tiempoRetraso;
        notificacion.Departamento = ddlDepartamentos.SelectedValue;
        if (ddlTiempoMuerto.SelectedValue != "" || ddlTiempoMuerto.SelectedValue != string.Empty) {
            notificacion.IdTMuerto = int.Parse(ddlTiempoMuerto.SelectedValue);
        }
        else {
            lblErrorTiempo.Visible = true;
            lblErrorTiempo.Text = "Seleccione un tiempo muerto";
            return;
        }

        if (idNotificacionMod.Value == "") {
            notificacion.Insert();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);

            Limpiar();
        }
        else {
            //si no está vacio obtenemos el id
            notificacion.Id = int.Parse(idNotificacionMod.Value);

            //actualizamos el registro
            notificacion.Update();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "actualizar()", true);
            Limpiar();
        }
    }

    protected void EliminarLbtn_Click(object sender, EventArgs e) {
        notificacion.Id = int.Parse(idNotificacionMod.Value);

        //actualizamos el registro
        notificacion.Delete();

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
        Limpiar();
    }

    internal void Limpiar() {
        txtMedio.Value = string.Empty;
        txtNombreReceptor.Value = string.Empty;
        txtTiempos.Value = string.Empty;
        ddlDepartamentos.SelectedValue = string.Empty;
        idNotificacionMod.Value = string.Empty;
        lblError.Text = string.Empty;
        lblError.Visible = false;
        lblErrorTiempo.Visible = false;
        lblErrorTiempo.Text = string.Empty;
    }

    // Metodo para obtener los datos de la notificacion
    [WebMethod]
    public static List<NotificacionEnviar> GetNotifyMod(long ids) {
        try {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString)) {
                List<NotificacionEnviar> custom = new List<NotificacionEnviar>();
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Notificaciones WHERE id = @id", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", ids));

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows) {
                        while (reader.Read()) {
                            custom.Add(new NotificacionEnviar {
                                Id = int.Parse(reader["id"].ToString()),
                                TipoNotificacion = int.Parse(reader["tipoNotificacion"].ToString()),
                                MedioNotificacion = reader["medioNotificacion"].ToString(),
                                NombreReceptor = reader["nombreReceptor"].ToString(),
                                TiempoRetraso = TimeSpan.Parse(reader["tiempoRetraso"].ToString()),
                                Departamento = reader["Departamento"].ToString(),
                                IdTMuerto = int.Parse(reader["idTMuerto"].ToString())
                            });
                        }
                    }
                    return custom;
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    public class NotificacionEnviar {
        public int Id { get; set; }
        public int TipoNotificacion { get; set; }
        public string MedioNotificacion { get; set; }
        public string NombreReceptor { get; set; }
        public TimeSpan TiempoRetraso { get; set; }
        public string Departamento { get; set; }
        public int IdTMuerto { get; set; }
    }
}