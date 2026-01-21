using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Script.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class TiemposMuertosCodigos : System.Web.UI.Page
{
    private const string CONTROLADO_VAL = "CONTROLADO";

    // ===== Helpers de controles =====
    private Control FindControlRecursive(Control root, string id)
    {
        if (root == null) return null;
        Control found = root.FindControl(id);
        if (found != null) return found;
        foreach (Control c in root.Controls)
        {
            Control f = FindControlRecursive(c, id);
            if (f != null) return f;
        }
        return null;
    }
    private T Get<T>(string id) where T : Control
    {
        Control root = this;
        if (this.Master != null)
        {
            var cph = this.Master.FindControl("ContentPlaceHolder1");
            if (cph != null) root = cph;
        }
        return FindControlRecursive(root, id) as T;
    }

    // Accesores
    private HtmlInputText TxtCodigo          { get { return Get<HtmlInputText>("txtCodigo"); } }
    private HtmlTextArea TxtDescripcion      { get { return Get<HtmlTextArea>("txtDescripcion"); } }
    private DropDownList DdlTiempoMuerto     { get { return Get<DropDownList>("ddlTiempoMuerto"); } }
    private HtmlInputHidden HfIdCodDesc      { get { return Get<HtmlInputHidden>("idTiemposMuertosCodigos"); } }
    private HtmlInputGenericControl TxtTol   { get { return Get<HtmlInputGenericControl>("txtTolerancia"); } }
    private Label LblError                   { get { return Get<Label>("lblError"); } }
    private Label LblErrorTol                { get { return Get<Label>("lblErrorTol"); } }

    // Nueva DAL
    private TiempoMuertoCodigo _svc;

    protected void Page_Load(object sender, EventArgs e)
    {
        _svc = new TiempoMuertoCodigo();
        if (!IsPostBack)
        {
            CargarTiemposMuertos();
            Limpiar();
        }
    }

    protected void AgregarLbtn_Click(object sender, EventArgs e)
    {
        CargarTiemposMuertos();
        Limpiar();
    }

    protected void GuardarLbtn_Click(object sender, EventArgs e)
    {
        try
        {
            if (LblError != null)    { LblError.Text = string.Empty;    LblError.Visible = false; }
            if (LblErrorTol != null) { LblErrorTol.Text = string.Empty; LblErrorTol.Visible = false; }

            if (TxtCodigo == null || string.IsNullOrWhiteSpace(TxtCodigo.Value))
            { MostrarError("Falta el código."); return; }

            if (TxtDescripcion == null || string.IsNullOrWhiteSpace(TxtDescripcion.Value))
            { MostrarError("Falta la descripción."); return; }

            if (DdlTiempoMuerto == null || string.IsNullOrEmpty(DdlTiempoMuerto.SelectedValue))
            { MostrarError("Selecciona una opción en el listado."); return; }

            bool dropEsControlado = string.Equals(DdlTiempoMuerto.SelectedValue, CONTROLADO_VAL, StringComparison.OrdinalIgnoreCase);

            int? idTiempoMuerto = null;
            if (!dropEsControlado)
            {
                int tm;
                if (!int.TryParse(DdlTiempoMuerto.SelectedValue, out tm))
                { MostrarError("El tiempo muerto seleccionado no es válido."); return; }
                idTiempoMuerto = tm;
            }

            bool esControlado = dropEsControlado;
            int toleranciaMinParsed = 0;

            if (esControlado)
            {
                if (TxtTol == null || string.IsNullOrWhiteSpace(TxtTol.Value))
                { MostrarErrorTolerancia("Falta el tiempo de tolerancia (minutos)."); return; }

                if (!int.TryParse(TxtTol.Value, out toleranciaMinParsed) || toleranciaMinParsed < 0)
                { MostrarErrorTolerancia("El tiempo de tolerancia debe ser un entero mayor o igual a 0."); return; }
            }

            _svc.IdTiempoMuerto = idTiempoMuerto;                  // NULL si CONTROLADO
            _svc.Codigo         = TxtCodigo.Value.Trim();
            _svc.Descripcion    = TxtDescripcion.Value.Trim();
            _svc.EsControlado   = esControlado;
            _svc.ToleranciaMin  = esControlado ? (int?)toleranciaMinParsed : null;

            bool esInsert = (HfIdCodDesc == null || string.IsNullOrWhiteSpace(HfIdCodDesc.Value));
            int idActual = 0; if (!esInsert) int.TryParse(HfIdCodDesc.Value, out idActual);

            if (CodigoExiste(_svc.Codigo, idActual))
            {
                MostrarError("El código ya existe.");
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Existe", "existeScrapt()", true);
                return;
            }

            if (esInsert)
            {
                _svc.Insertar();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);
            }
            else
            {
                _svc.Id = idActual;
                _svc.Update();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Actualizar", "actualizar()", true);
            }

            CargarTiemposMuertos();
            Limpiar();
        }
        catch (Exception ex)
        {
            MostrarError("Ocurrió un error al guardar: " + ex.Message);
        }
    }

    protected void EliminarLbtn_Click(object sender, EventArgs e)
    {
        try
        {
            if (HfIdCodDesc == null || string.IsNullOrWhiteSpace(HfIdCodDesc.Value))
            { MostrarError("No hay un registro seleccionado para eliminar."); return; }

            int id;
            if (!int.TryParse(HfIdCodDesc.Value, out id))
            { MostrarError("El identificador a eliminar no es válido."); return; }

            _svc.Id = id;
            _svc.Eliminar();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
            CargarTiemposMuertos();
            Limpiar();
        }
        catch (Exception ex)
        {
            MostrarError("Ocurrió un error al eliminar: " + ex.Message);
        }
    }

    // ===== Helpers de página =====
    private void CargarTiemposMuertos()
    {
        var ddl = DdlTiempoMuerto; if (ddl == null) return;

        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            conn.Open();
            const string sql = @"
                SELECT TM.id, DP.Departamento
                FROM dbo.TiemposMuertos AS TM
                INNER JOIN dbo.Departamento AS DP ON DP.ID = TM.idDepartamento
                ORDER BY DP.Departamento;";

            using (var da = new SqlDataAdapter(sql, conn))
            {
                var dt = new DataTable(); da.Fill(dt);

                ddl.Items.Clear();
                ddl.Items.Add(new ListItem("CONTROLADO", CONTROLADO_VAL)); // Opción especial
                foreach (DataRow r in dt.Rows)
                {
                    ddl.Items.Add(new ListItem(Convert.ToString(r["Departamento"]), Convert.ToString(r["id"])));
                }
                ddl.SelectedIndex = 0; // CONTROLADO por defecto
            }
        }
    }

    private void Limpiar()
    {
        if (TxtCodigo != null)      TxtCodigo.Value = string.Empty;
        if (TxtDescripcion != null) TxtDescripcion.Value = string.Empty;

        if (DdlTiempoMuerto != null)
        {
            if (DdlTiempoMuerto.Items.Count > 0) DdlTiempoMuerto.SelectedIndex = 0;
            else DdlTiempoMuerto.ClearSelection();
        }

        if (HfIdCodDesc != null) HfIdCodDesc.Value = string.Empty;

        if (LblError != null)    { LblError.Text = string.Empty;    LblError.Visible = false; }
        if (LblErrorTol != null) { LblErrorTol.Text = string.Empty; LblErrorTol.Visible = false; }

        if (TxtTol != null) { TxtTol.Value = string.Empty; }
    }

    private void MostrarError(string mensaje)
    {
        if (LblError != null) { LblError.Text = mensaje; LblError.Visible = true; }
    }

    private void MostrarErrorTolerancia(string mensaje)
    {
        if (LblErrorTol != null) { LblErrorTol.Text = mensaje; LblErrorTol.Visible = true; }
        if (LblError != null) { LblError.Text = string.Empty; LblError.Visible = false; }
    }

    private bool CodigoExiste(string codigo, int excludeId)
    {
        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            conn.Open();
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.TiemposMuertosCodigos
                WHERE codigo = @codigo AND (@excludeId = 0 OR id <> @excludeId);";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@codigo", codigo);
                cmd.Parameters.AddWithValue("@excludeId", excludeId);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
    }

    // ===== WebMethod (AJAX) =====
    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static System.Collections.Generic.List<CodigoDto> GetTiempoMuertoCodigo(long ids)
    {
        try
        {
            var list = new System.Collections.Generic.List<CodigoDto>();
            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(
                    "SELECT id, idTiempoMuerto, codigo, descripcion, esControlado, toleranciaMin FROM dbo.TiemposMuertosCodigos WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", ids));
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new CodigoDto();
                            item.Id             = reader["id"] != DBNull.Value ? Convert.ToInt32(reader["id"]) : 0;
                            item.IdTiempoMuerto = reader["idTiempoMuerto"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["idTiempoMuerto"]);
                            item.Codigo         = reader["codigo"] != DBNull.Value ? Convert.ToString(reader["codigo"]) : null;
                            item.Descripcion    = reader["descripcion"] != DBNull.Value ? Convert.ToString(reader["descripcion"]) : null;
                            item.EsControlado   = reader["esControlado"] != DBNull.Value && Convert.ToBoolean(reader["esControlado"]);
                            item.ToleranciaMin  = reader["toleranciaMin"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["toleranciaMin"]);
                            list.Add(item);
                        }
                    }
                }
            }
            return list;
        }
        catch (Exception ex)
        {
            throw new Exception("Error en GetTiempoMuertoCodigo: " + ex.Message, ex);
        }
    }

    public class CodigoDto
    {
        public int Id { get; set; }
        public int? IdTiempoMuerto { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public bool EsControlado { get; set; }
        public int? ToleranciaMin { get; set; }
    }
}
