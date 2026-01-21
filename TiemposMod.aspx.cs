using System;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TiemposMod : System.Web.UI.Page
{
    TiempoMuerto _cTiempoMuerto;

    protected void Page_Load(object sender, EventArgs e)
    {
        _cTiempoMuerto = new TiempoMuerto();

        if (!IsPostBack)
        {
            // Inicial: orden por ID descendente (insensible a mayúsculas)
            llenarGrid("", "id", SortDirection.Descending);
        }
    }

    internal void llenarGrid(string filtro, string col, SortDirection dir)
    {
        string orden = (dir == SortDirection.Ascending) ? "ASC" : "DESC";
        hdOrden.Value = orden;

        string filtroNormalizado = NormalizarFiltro(filtro);

        // Nota: TiempoMuerto.GetTableByOrder mapea el nombre de columna de ordenamiento de forma segura
        GridView1.DataSource = _cTiempoMuerto.GetTableByOrder(filtroNormalizado, col, orden);
        GridView1.DataBind();
    }

    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        // hdParametros.Value viene de tu UI; lo normalizamos dentro de llenarGrid(...)
        llenarGrid(hdParametros.Value, "ID", SortDirection.Descending);
    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {
        string columna = e.SortExpression;
        SortDirection direction;

        if (ViewState["DIRECCION"] == null)
        {
            direction = SortDirection.Ascending;
            ViewState["DIRECCION"] = SortDirection.Descending;
        }
        else
        {
            direction = (SortDirection)ViewState["DIRECCION"];
            ViewState["DIRECCION"] = (direction == SortDirection.Ascending)
                ? SortDirection.Descending
                : SortDirection.Ascending;
        }

        llenarGrid(hdParametros.Value, columna, direction);
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        llenarGrid(hdParametros.Value, "ID", SortDirection.Descending);
    }

    /// <summary>
    /// Permite que filtros escritos con "alias de UI" sigan funcionando:
    ///  - Descripcion  -> DP.Departamento
    ///  - ID           -> D.id
    ///  - Color        -> D.color
    ///  - Alarma       -> D.alarma
    ///  - idDepartamento -> D.idDepartamento
    /// También quita espacios sobrantes.
    /// </summary>
    private string NormalizarFiltro(string filtro)
    {
        if (string.IsNullOrWhiteSpace(filtro)) return string.Empty;

        string res = filtro;

        // Reemplazos case-insensitive, con límites de palabra para evitar falsos positivos
        res = Regex.Replace(res, @"\bDescripcion\b",    "DP.Departamento", RegexOptions.IgnoreCase);
        res = Regex.Replace(res, @"\bID\b",             "D.id",            RegexOptions.IgnoreCase);
        res = Regex.Replace(res, @"\bColor\b",          "D.color",         RegexOptions.IgnoreCase);
        res = Regex.Replace(res, @"\bAlarma\b",         "D.alarma",        RegexOptions.IgnoreCase);
        res = Regex.Replace(res, @"\bidDepartamento\b", "D.idDepartamento",RegexOptions.IgnoreCase);

        // Limpieza suave de espacios
        res = Regex.Replace(res, @"\s+", " ").Trim();

        // Asegura que los AND/OR tengan espacios (por si vinieran pegados)
        res = res.Replace("AND(", "AND (").Replace("OR(", "OR (");

        // Si el filtro no empieza con AND/OR y no está vacío, añade un espacio líder
        if (!res.StartsWith("AND ", StringComparison.OrdinalIgnoreCase) &&
            !res.StartsWith("OR ",  StringComparison.OrdinalIgnoreCase))
        {
            res = " " + res;
        }

        return res;
    }
}
