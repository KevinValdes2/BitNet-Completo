using System;
using System.Data;
using System.Linq;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections.Generic;

public partial class ReporteProduccion : System.Web.UI.Page
{
    // Mantenemos el pivot en un campo privado en lugar de Session
    private DataTable _productionReportPivot;

    // Persistimos las fechas en ViewState para evitar recargas innecesarias
    private DateTime? LastStartDate
    {
        get { return ViewState["LastStartDate"] as DateTime?; }
        set { ViewState["LastStartDate"] = value; }
    }

    private DateTime? LastEndDate
    {
        get { return ViewState["LastEndDate"] as DateTime?; }
        set { ViewState["LastEndDate"] = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // 1. Obtener hoy a las 00:00:00
            DateTime today = DateTime.Today;

            // 2. Calcular el final de hoy (23:59:59.999...)
            DateTime endOfToday = today.AddDays(1).AddTicks(-1);

            // 3. Inicializar los TextBox con la misma fecha (sin hora)
            txtFechaInicio.Text = today.ToString("dd/MM/yyyy");
            txtFechaFin.Text    = today.ToString("dd/MM/yyyy");

            // 4. Llamar al método pasando el rango completo de hoy
            LoadStationDropDown(today, endOfToday);

            // Construyo lista de todos los IDs disponibles
            List<int> allIds = lstEstacion.Items
                .Cast<ListItem>()
                .Select(li => int.Parse(li.Value))
                .ToList();

            LoadProductionReport(today, endOfToday, allIds);
        }
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        DateTime startDate, endDate;
        bool validStart = DateTime.TryParseExact(
            txtFechaInicio.Text, "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out startDate);
        bool validEnd = DateTime.TryParseExact(
            txtFechaFin.Text, "dd/MM/yyyy",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out endDate);

        if (!validStart || !validEnd) 
            return;

        // incluir todo el día final
        endDate = endDate.AddDays(1);

        // Lista de IDs seleccionados
        List<int> selectedIds = lstEstacion.Items
            .Cast<ListItem>()
            .Where(li => li.Selected)
            .Select(li => int.Parse(li.Value))
            .ToList();

        // Si no marcó nada, interpretamos como "todas"
        if (selectedIds.Count == 0)
        {
            selectedIds = lstEstacion.Items
                .Cast<ListItem>()
                .Select(li => int.Parse(li.Value))
                .ToList();
        }

        LoadProductionReport(startDate, endDate, selectedIds);
    }

    protected void lstEstacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Refresco automático al cambiar selección
        btnFiltrar_Click(sender, e);
    }

    /// <summary>
    /// Carga el dropdown de estaciones usando DataBinding
    /// </summary>
private void LoadStationDropDown(DateTime startDate, DateTime endDate)
{
    // Si ya cargamos con esas fechas, salimos
    if (LastStartDate.HasValue && LastEndDate.HasValue
        && LastStartDate.Value == startDate
        && LastEndDate.Value   == endDate)
    {
        return;
    }

    LastStartDate = startDate;
    LastEndDate   = endDate;

    Reportes rep = new Reportes();

    // ← usar el nuevo método
    DataTable dt = rep.ObtenerLineasParaReporteProduccion(startDate, endDate) ?? new DataTable();

    lstEstacion.DataSource     = dt;
    lstEstacion.DataTextField  = "Maquina";    // muestra "<linea> LH/RH"
    lstEstacion.DataValueField = "MaquinaID";  // usa Linea.id como valor
    lstEstacion.DataBind();
}


    /// <summary>
    /// Obtiene el reporte, pivotea los datos y enlaza el GridView
    /// </summary>
    private void LoadProductionReport(
        DateTime startDate,
        DateTime endDate,
        List<int> stationIds)
    {
        // Aseguramos que el dropdown esté actualizado
        LoadStationDropDown(startDate, endDate);

        Reportes rep = new Reportes();
        DataTable raw = rep.ObtenerReporteDeProduccion(startDate, endDate, stationIds);
        _productionReportPivot = BuildHourlyPivotTable(raw);

        gvReporteProduccion.DataSource = _productionReportPivot;
        gvReporteProduccion.DataBind();

        gvReporteProduccion.UseAccessibleHeader = true;
        if (gvReporteProduccion.HeaderRow != null)
            gvReporteProduccion.HeaderRow.TableSection = TableRowSection.TableHeader;
        if (gvReporteProduccion.FooterRow != null)
            gvReporteProduccion.FooterRow.TableSection = TableRowSection.TableFooter;

        // Actualizamos ViewState para el filtro de fechas
        LastStartDate = startDate;
        LastEndDate   = endDate;
    }

    /// <summary>
    /// Construye una tabla pivot con una columna por cada hora (0–23)
    /// </summary>
    private DataTable BuildHourlyPivotTable(DataTable raw)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("FechaDia",            typeof(DateTime));
        dt.Columns.Add("Linea",              typeof(string));
        dt.Columns.Add("orden",              typeof(string));
        dt.Columns.Add("nParte",             typeof(string));
        dt.Columns.Add("ClienteDescripcion", typeof(string));
        dt.Columns.Add("ProductoPiezasXHora", typeof(string));
        dt.Columns.Add("TotalTurno1", typeof(int)); 
        dt.Columns.Add("TotalTurno2", typeof(int));
        dt.Columns.Add("TotalImpresiones",   typeof(int));
        for (int h = 0; h < 24; h++)
        {
            dt.Columns.Add("RegImp_" + h, typeof(int));
        }

        var grupos = raw.AsEnumerable()
                        .GroupBy(r => new
                        {
                            FechaDia = r.Field<DateTime>("FechaDia"),
                            Linea = r.Field<string>("linea") + " " +
                                       (r.Field<string>("lado") == "izquierdo" ? "LH"
                                     : r.Field<string>("lado") == "derecho" ? "RH"
                                                                               : r.Field<string>("lado")),
                            Orden = r.Field<string>("orden"),
                            Parte = r.Field<string>("nParte"),
                            Cliente = r.Field<string>("ClienteDescripcion"),
                            PiezasXHora = r.Field<string>("ProductoPiezasXHora"),                            
                        });

        foreach (var g in grupos)
        {
            DataRow row = dt.NewRow();
            row["FechaDia"]           = g.Key.FechaDia;
            row["Linea"]              = g.Key.Linea;
            row["orden"]              = g.Key.Orden;
            row["nParte"]             = g.Key.Parte;
            row["ClienteDescripcion"] = g.Key.Cliente;
            row["ProductoPiezasXHora"] = g.Key.PiezasXHora;

            int sumT1 = 0;
            int sumT2 = 0;
            for (int h = 0; h < 24; h++)
            {
                int cnt = g.Count(x =>
                    x.Field<string>("tipo") == "IMPRESION" &&
                    x.Field<int>("Hora")       == h);
                
                // Llenamos la celda de la hora individual
                row["RegImp_" + h] = cnt;

                // Acumulamos según el turno
                if (h >= 7 && h <= 18) 
                {
                    sumT1 += cnt;
                }
                else 
                {
                    sumT2 += cnt; // Esto cubre 0-6 y 19-23
                }
            }
            row["TotalTurno1"] = sumT1;
            row["TotalTurno2"] = sumT2;
            row["TotalImpresiones"] = sumT1 + sumT2;
            dt.Rows.Add(row);
        }

        return dt;
    }
}
