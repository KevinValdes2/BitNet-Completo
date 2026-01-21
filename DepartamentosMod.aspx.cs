using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class DepartamentosMod : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Cargar los departamentos inicialmente
            CargarDepartamentos();
        }
    }

    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        CargarDepartamentos();
    }

    // Método para cargar los departamentos en el GridView
    private void CargarDepartamentos()
    {
        string parametros = hdParametros.Value;
        string query = "SELECT ID, Departamento FROM Departamento WHERE 1=1 " + parametros + " ORDER BY Departamento " + hdOrden.Value;

        using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }
    }

    // Paginación del GridView
    protected void GridView1_PageIndexChanging(object sender, System.Web.UI.WebControls.GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        CargarDepartamentos();
    }

    protected void GridView1_Sorting(object sender, System.Web.UI.WebControls.GridViewSortEventArgs e)
    {
        hdOrden.Value = (hdOrden.Value == "ASC") ? "DESC" : "ASC";
        CargarDepartamentos();
    }
}
