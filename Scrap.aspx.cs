using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ScrapPage : System.Web.UI.Page {
    Scrap cScrap;
    protected void Page_Load(object sender, EventArgs e) {
        cScrap = new Scrap();
    }

    //metodo para limipiar
    private void Limpiar() {
        txtCodigo.Value = "";
        txtDescripcionScrap.Value = "";
    }
    protected void AgregarLbtn_Click(object sender, EventArgs e) {
        Limpiar();
    }
    protected void GuardarLbtn_Click(object sender, EventArgs e) {
        //obtenemos los datos necesarios
        cScrap.codigo = txtCodigo.Value;
        cScrap.descripcion = txtDescripcionScrap.Value;

        // Verificar si el código de cScrap ya existe
        DataTable dt = cScrap.BuscarScrap(cScrap.codigo);
        if (dt.Rows.Count > 0) {
            // Mostrar mensaje de error si el código ya existe
            lblError.Text = "El código de cScrap ya existe.";
            lblError.Visible = true;
            return;
        }

        if (idScrapMod.Value == "") {
            //si es false insertamos en la tabla
            cScrap.Insertar();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);

            Limpiar();
        }
        else {
            //si no está vacio obtenemos el id
            cScrap.id = int.Parse(idScrapMod.Value);

            //actualizamos el registro
            cScrap.Modificar();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "actualizar()", true);
            Limpiar();
        }
    }
    protected void EliminarLbtn_Click(object sender, EventArgs e) {
        cScrap.id = int.Parse(idScrapMod.Value);

        //actualizamos el registro
        cScrap.Eliminar();

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
        Limpiar();
    }

    //-----------Pate para la busqueda con JQuery------------//
    //metodo para obtener los datos del producto
    [WebMethod]
    public static List<Scrapi> GetScrap(long ids) {
        try {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString)) {
                List<Scrapi> custom = new List<Scrapi>();
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Scrap WHERE id = @id", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", ids));

                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                custom.Add(new Scrapi {
                                    // Obtenemos los datos del cScrap
                                    id = int.Parse(reader["id"].ToString()),
                                    codigo = reader["codigo"].ToString(),
                                    descripcion = reader["descripcion"].ToString()
                                });
                            }
                        }
                    }
                    return custom;
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    public class Scrapi {
        public int id;
        public string codigo;
        public string descripcion;
    }
}