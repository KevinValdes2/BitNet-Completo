using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;
using System.Web.UI;

public partial class TiemposM : System.Web.UI.Page
{
    private TiempoMuerto _tm;

    // === IMPORTANTE: incluir el valor posteado antes de que ASP.NET valide el postback ===
    protected void Page_Init(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            string postedDept = Request.Form[ddlDepartamento.UniqueID];
            int includeId;
            if (int.TryParse(postedDept, out includeId) && includeId > 0)
            {
                CargarDepartamentos(includeId); // incluye el depto actual del postback
            }
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        _tm = new TiempoMuerto();

        if (!IsPostBack)
        {
            CargarDepartamentos(); // solo NO usados
            Limpiar();
        }
    }

    protected void AgregarLbtn_Click(object sender, EventArgs e)
    {
        CargarDepartamentos();
        Limpiar();
    }

    protected void GuardarLbtn_Click(object sender, EventArgs e)
    {
        try
        {
            TiempoMuerto modelo;
            string validationError;
            if (!TryBuildModelFromForm(out modelo, out validationError))
            {
                ShowError(validationError);
                RegisterClientAlert(validationError, "warning");
                return;
            }

            int id;
            bool esInsert = !TryGetIdFromHidden(out id);

            if (esInsert)
            {
                if (modelo.ExisteTiempoMuertoPorDepartamento(modelo.idDepartamento))
                {
                    ShowError("Ya existe un Tiempo muerto para el departamento seleccionado.");
                    RegisterClientCall("Existe", "existeScrapt()");
                    RegisterClientAlert("Ya existe un Tiempo muerto para el departamento seleccionado.", "warning");
                    return;
                }

                modelo.insertar();
                RegisterClientCall("Guardar", "guardar()");
            }
            else
            {
                modelo.id = id;
                modelo.modificar();
                RegisterClientCall("Actualizar", "actualizar()");
            }

            CargarDepartamentos();
            Limpiar();
        }
        catch (Exception ex)
        {
            ShowError("Ocurrió un error al guardar: " + ex.Message);
            RegisterClientAlert("Ocurrió un error al guardar: " + ex.Message, "error");
        }
    }

    protected void EliminarLbtn_Click(object sender, EventArgs e)
    {
        try
        {
            int id;
            if (!TryGetIdFromHidden(out id))
            {
                ShowError("No hay un registro seleccionado para eliminar.");
                RegisterClientAlert("No hay un registro seleccionado para eliminar.", "warning");
                return;
            }

            _tm.id = id;
            _tm.eliminar();

            RegisterClientCall("Eliminar", "eliminar()");
            CargarDepartamentos();
            Limpiar();
        }
        catch (Exception ex)
        {
            ShowError("Ocurrió un error al eliminar: " + ex.Message);
            RegisterClientAlert("Ocurrió un error al eliminar: " + ex.Message, "error");
        }
    }

    protected void btnCargarSeleccion_Click(object sender, EventArgs e)
    {
        int idRegistro;
        if (!TryGetIdFromHidden(out idRegistro))
        {
            ShowError("No se recibió el identificador del registro a editar.");
            RegisterClientAlert("No se recibió el identificador del registro a editar.", "warning");
            return;
        }

        int idDepto;
        string colorTexto;
        string colorHex;
        bool alarma;

        if (!TryGetTiempoMuertoById(idRegistro, out idDepto, out colorTexto, out colorHex, out alarma))
        {
            ShowError("No se encontró el registro solicitado.");
            RegisterClientAlert("No se encontró el registro solicitado.", "warning");
            return;
        }

        // Re-llenar el dropdown incluyendo el id del registro
        CargarDepartamentos(idDepto);

        // Asignar valores a controles
        ddlDepartamento.SelectedValue = idDepto.ToString();

        // Selección del color por valor HEX almacenado
        if (!string.IsNullOrEmpty(colorHex) && ddlColorTMuerto.Items.FindByValue(colorHex) != null)
            ddlColorTMuerto.SelectedValue = colorHex;
        else if (ddlColorTMuerto.Items.Count > 0)
            ddlColorTMuerto.SelectedIndex = 0;

        chAlarma.Checked = alarma;

        RegisterClientAlert("Registro cargado para edición.", "info");
    }

    // ================= Helpers de UI / Form =================

    private void CargarDepartamentos()
    {
        CargarDepartamentos(null);
    }

    private void CargarDepartamentos(int? incluirIdDepartamento)
    {
        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            conn.Open();

            string sql = @"
                SELECT d.ID, d.Departamento
                FROM dbo.Departamento AS d
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM dbo.TiemposMuertos AS x
                    WHERE x.idDepartamento = d.ID
                )";

            if (incluirIdDepartamento.HasValue)
            {
                sql += " OR d.ID = @incluir";
            }

            sql += " ORDER BY d.Departamento;";

            using (var cmd = new SqlCommand(sql, conn))
            {
                if (incluirIdDepartamento.HasValue)
                    cmd.Parameters.AddWithValue("@incluir", incluirIdDepartamento.Value);

                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    ddlDepartamento.DataSource = dt;
                    ddlDepartamento.DataTextField = "Departamento";
                    ddlDepartamento.DataValueField = "ID";
                    ddlDepartamento.DataBind();

                    ddlDepartamento.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Selecciona --", ""));
                }
            }
        }
    }

    internal void Limpiar()
    {
        if (ddlDepartamento.Items.Count > 0) ddlDepartamento.SelectedIndex = 0;
        else ddlDepartamento.ClearSelection();

        if (ddlColorTMuerto.Items.Count > 0) ddlColorTMuerto.SelectedIndex = 0; // Amarillo/#FFFF00
        else ddlColorTMuerto.ClearSelection();

        chAlarma.Checked = false;

        idTiemposMod.Value = string.Empty;

        lblError.Text = string.Empty;
        lblError.Visible = false;
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }

    private void RegisterClientCall(string key, string script)
    {
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), key, script, true);
    }

    private void RegisterClientAlert(string message, string icon = "info")
    {
        var safeMsg  = HttpUtility.JavaScriptStringEncode(message ?? "");
        var safeIcon = HttpUtility.JavaScriptStringEncode(icon ?? "info");

        var script = "showAlert('" + safeIcon + "','" + safeMsg + "');";
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), Guid.NewGuid().ToString("N"), script, true);
    }

    private bool TryGetIdFromHidden(out int id)
    {
        id = 0;
        if (string.IsNullOrWhiteSpace(idTiemposMod.Value)) return false;
        return int.TryParse(idTiemposMod.Value, out id);
    }

    private bool TryBuildModelFromForm(out TiempoMuerto model, out string error)
    {
        model = new TiempoMuerto();
        error = null;

        int idDepartamentoSel;
        if (string.IsNullOrEmpty(ddlDepartamento.SelectedValue) ||
            !int.TryParse(ddlDepartamento.SelectedValue, out idDepartamentoSel))
        {
            error = "Selecciona un departamento.";
            return false;
        }

        if (ddlColorTMuerto.SelectedItem == null || string.IsNullOrEmpty(ddlColorTMuerto.SelectedValue))
        {
            error = "Selecciona un color.";
            return false;
        }

        // Texto visible -> columna 'color'; Valor (HEX) -> 'colorHexadecimal'
        model.idDepartamento   = idDepartamentoSel;
        model.color            = ddlColorTMuerto.SelectedItem.Text;   // "Amarillo"
        model.colorHexadecimal = ddlColorTMuerto.SelectedValue;       // "#FFFF00"
        model.alarma           = chAlarma.Checked;

        return true;
    }

    // ================= Data helpers =================

    private bool TryGetTiempoMuertoById(int idRegistro, out int idDepto, out string colorTexto, out string colorHex, out bool alarma)
    {
        idDepto = 0;
        colorTexto = null;
        colorHex = null;
        alarma = false;

        using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            conn.Open();
            const string sql = @"
                SELECT TM.idDepartamento, TM.color, TM.colorHexadecimal, TM.alarma
                FROM dbo.TiemposMuertos AS TM
                WHERE TM.id = @id;";

            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idRegistro;

                using (var rdr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (rdr.HasRows && rdr.Read())
                    {
                        idDepto    = Convert.ToInt32(rdr["idDepartamento"]);
                        colorTexto = rdr["color"] == DBNull.Value ? null : Convert.ToString(rdr["color"]);
                        colorHex   = rdr["colorHexadecimal"] == DBNull.Value ? null : Convert.ToString(rdr["colorHexadecimal"]);
                        alarma     = Convert.ToBoolean(rdr["alarma"]);
                        return true;
                    }
                }
            }
        }
        return false;
    }

    // ================= WebMethods / AJAX (si los usas en otras vistas) =================
    [WebMethod]
    [System.Web.Script.Services.ScriptMethod(
        UseHttpGet = false,
        ResponseFormat = System.Web.Script.Services.ResponseFormat.Json)]
    public static System.Collections.Generic.List<TiempoMuertoEnviar> GetDownTime(long ids)
    {
        try
        {
            var resultado = new System.Collections.Generic.List<TiempoMuertoEnviar>();

            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();

                const string sql = @"
                    SELECT TM.id,
                           TM.idDepartamento,
                           DP.Departamento,
                           TM.color,
                           TM.colorHexadecimal,
                           TM.alarma
                    FROM dbo.TiemposMuertos AS TM
                    LEFT JOIN dbo.Departamento AS DP
                           ON DP.ID = TM.idDepartamento
                    WHERE TM.id = @id;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@id", SqlDbType.BigInt).Value = ids;

                    using (var rdr = cmd.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (rdr.HasRows && rdr.Read())
                        {
                            resultado.Add(new TiempoMuertoEnviar
                            {
                                id = Convert.ToInt64(rdr["id"]),
                                idDepartamento = Convert.ToInt32(rdr["idDepartamento"]),
                                departamento = Convert.ToString(rdr["Departamento"]),
                                color = rdr["color"] == DBNull.Value ? null : Convert.ToString(rdr["color"]),
                                colorHexadecimal = rdr["colorHexadecimal"] == DBNull.Value ? null : Convert.ToString(rdr["colorHexadecimal"]),
                                alarma = Convert.ToBoolean(rdr["alarma"])
                            });
                        }
                    }
                }
            }

            return resultado;
        }
        catch
        {
            throw;
        }
    }

    public class TiempoMuertoEnviar
    {
        public long id { get; set; }
        public int idDepartamento { get; set; }
        public string departamento { get; set; }
        public string color { get; set; }
        public string colorHexadecimal { get; set; }
        public bool alarma { get; set; }
    }
}
