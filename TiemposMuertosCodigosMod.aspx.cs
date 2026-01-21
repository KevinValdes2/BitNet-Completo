using System;
using System.Data; // DataRowView
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class TiemposMuertosCodigosMod : System.Web.UI.Page
{
    private TiempoMuertoCodigo _svc;

    protected void Page_Load(object sender, EventArgs e)
    {
        _svc = new TiempoMuertoCodigo();

        if (!IsPostBack)
        {
            // Estado inicial: orden por id DESC
            ViewState["SortExpression"] = "id";
            ViewState["SortDirection"]  = SortDirection.Descending;

            hdColumna.Value = "id";
            hdOrden.Value   = "DESC";

            LlenarGrid("", "id", SortDirection.Descending);
        }
    }

    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        // Usa lo que armó parametros() en el hidden hdParametros
        string filtro = hdParametros.Value ?? "";
        string col    = hdColumna.Value;
        SortDirection dir = GetSortDirectionFromHidden();

        LlenarGrid(filtro, col, dir);
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;

        string filtro = hdParametros.Value ?? "";
        string col    = Convert.ToString(ViewState["SortExpression"]) ?? "id";
        SortDirection dir = ViewState["SortDirection"] != null ? (SortDirection)ViewState["SortDirection"] : SortDirection.Descending;

        LlenarGrid(filtro, col, dir);
    }

    protected void GridView1_Sorting(object sender, GridViewSortEventArgs e)
    {
        string nuevaColumna = e.SortExpression;

        string colAnterior  = Convert.ToString(ViewState["SortExpression"]) ?? "id";
        SortDirection dirAnterior = ViewState["SortDirection"] != null ? (SortDirection)ViewState["SortDirection"] : SortDirection.Descending;

        SortDirection nuevaDireccion;
        if (!string.Equals(nuevaColumna, colAnterior, StringComparison.OrdinalIgnoreCase))
            nuevaDireccion = SortDirection.Ascending;
        else
            nuevaDireccion = (dirAnterior == SortDirection.Ascending) ? SortDirection.Descending : SortDirection.Ascending;

        ViewState["SortExpression"] = nuevaColumna;
        ViewState["SortDirection"]  = nuevaDireccion;

        hdColumna.Value = nuevaColumna;
        hdOrden.Value   = (nuevaDireccion == SortDirection.Ascending) ? "ASC" : "DESC";

        string filtro = hdParametros.Value ?? "";
        LlenarGrid(filtro, nuevaColumna, nuevaDireccion);
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            var drv = e.Row.DataItem as DataRowView;
            if (drv != null)
            {
                bool esControlado = false;
                int? tolerancia   = null;

                // esControlado puede venir en minúsculas o mayúsculas
                if (drv.Row.Table.Columns.Contains("esControlado") && drv["esControlado"] != DBNull.Value)
                    esControlado = Convert.ToBoolean(drv["esControlado"]);
                else if (drv.Row.Table.Columns.Contains("EsControlado") && drv["EsControlado"] != DBNull.Value)
                    esControlado = Convert.ToBoolean(drv["EsControlado"]);

                if (drv.Row.Table.Columns.Contains("toleranciaMin") && drv["toleranciaMin"] != DBNull.Value)
                    tolerancia = Convert.ToInt32(drv["toleranciaMin"]);
                else if (drv.Row.Table.Columns.Contains("ToleranciaMin") && drv["ToleranciaMin"] != DBNull.Value)
                    tolerancia = Convert.ToInt32(drv["ToleranciaMin"]);

                var litCtrl = e.Row.FindControl("litControlado") as Literal;
                var litTol  = e.Row.FindControl("litTolerancia") as Literal;

                if (litCtrl != null) litCtrl.Text = esControlado ? "Sí" : "No";
                if (litTol  != null) litTol.Text  = (esControlado && tolerancia.HasValue) ? tolerancia.Value.ToString() : "—";
            }
        }
    }

    internal void LlenarGrid(string filtro, string col, SortDirection dir)
    {
        string orden = (dir == SortDirection.Ascending) ? "ASC" : "DESC";

        hdColumna.Value = col;
        hdOrden.Value   = orden;

        // TiempoMuertoCodigo.GetTableByOrder devuelve:
        // id, idTiempoMuerto, codigo, descripcion, esControlado, toleranciaMin
        GridView1.DataSource = _svc.GetTableByOrder(filtro, col, orden);
        GridView1.DataBind();
    }

    private SortDirection GetSortDirectionFromHidden()
    {
        string o = (hdOrden.Value ?? "").ToUpperInvariant();
        return o == "ASC" ? SortDirection.Ascending : SortDirection.Descending;
    }
}
