using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CodigosDescansos : System.Web.UI.Page
{
    CodigoDescansos codigoDescansos;
    protected void Page_Load(object sender, EventArgs e)
    {
        codigoDescansos = new CodigoDescansos();
        if (!IsPostBack)
        {
            Descanso descanso = new Descanso();
            //llenamos el combo de los tiempos muertos
            ddlTiempoMuerto.DataSource = descanso.GetTableDescanso("descripcion", "ASC");
            ddlTiempoMuerto.DataTextField = "descripcion";
            ddlTiempoMuerto.DataValueField = "id";
            ddlTiempoMuerto.DataBind();
            ddlTiempoMuerto.Items.Insert(0, new ListItem("Seleccionar", ""));
        }
    }

    protected void AgregarLbtn_Click(object sender, EventArgs e)
    {
        Limpiar();
    }

    protected void GuardarLbtn_Click(object sender, EventArgs e)
    {
        if (codigoDescansos.ExisteCodigoDescanso(txtCodigo.Value))
        {
            lblError.Text = "El codigo ya existe";
            lblError.Visible = true;
            return;
        }

        codigoDescansos.Codigo = txtCodigo.Value;
        codigoDescansos.IdTiempoMuerto = int.Parse(ddlTiempoMuerto.SelectedValue);
        codigoDescansos.Descripcion = txtDescripcion.Value;

        if (idCodigosDescansos.Value == "")
        {
            codigoDescansos.Insertar();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);

            Limpiar();
        }
        else
        {
            //si no está vacio obtenemos el id
            codigoDescansos.Id = int.Parse(idCodigosDescansos.Value);

            //actualizamos el registro
            codigoDescansos.Update();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "actualizar()", true);
            Limpiar();
        }
    }

    protected void EliminarLbtn_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(idCodigosDescansos.Value))
        {
            codigoDescansos.Id = int.Parse(idCodigosDescansos.Value);

            //actualizamos el registro
            codigoDescansos.Eliminar();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
            Limpiar();

        }
    }

    //metodo para limipiar
    internal void Limpiar()
    {
        txtCodigo.Value = "";
        txtDescripcion.Value = "";
        ddlTiempoMuerto.SelectedValue = "";
        idCodigosDescansos.Value = string.Empty;
        lblError.Visible = false;
    }

    //-----------Pate para la busqueda con JQuery------------//
    //metodo para obtener los datos del producto
    [WebMethod]
    public static List<CodigosD> GetCodigoDescanso(long ids)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                List<CodigosD> custom = new List<CodigosD>();
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM CodigosDescansos WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", ids));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                custom.Add(new CodigosD
                                {
                                    // Obtenemos los datos del scrap
                                    Id = int.Parse(reader["id"].ToString()),
                                    IdTiempoMuerto = int.Parse(reader["idTiempoMuerto"].ToString()),
                                    Codigo = reader["codigo"].ToString(),
                                    Descripcion = reader["descripcion"].ToString()
                                });
                            }
                        }
                    }
                    return custom;
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    public class CodigosD
    {
        public int Id;
        public int IdTiempoMuerto;
        public string Codigo;
        public string Descripcion;
    }
}