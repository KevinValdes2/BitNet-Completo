using System;
using System.Data;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;

public partial class DashboardOrdenes : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // 1) Inicializar dropdown Planta
            ddlPlanta.Items.Clear();
            ddlPlanta.Items.Add(new ListItem("Todas", "0"));
            ddlPlanta.Items.Add(new ListItem("Planta 5",     "1"));
            ddlPlanta.Items.Add(new ListItem("Planta 1",     "2"));
            ddlPlanta.SelectedValue = "0";

            // 2) Inicializar fechas
            DateTime fechaInicio    = DateTime.Today;
            DateTime fechaFinal = fechaInicio.AddDays(1);
            txtFechaInicio.Text = fechaInicio.ToString("dd/MM/yyyy");
            txtFechaFin.Text    = fechaInicio.ToString("dd/MM/yyyy");

            // 3) Cargar datos
            CargarOrdenes(fechaInicio, fechaFinal);
        }
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        DateTime fechaInicio, fechaFin;
        // Parseo estricto de fechas en dd/MM/yyyy
        if (DateTime.TryParseExact(txtFechaInicio.Text, "dd/MM/yyyy", null,
                System.Globalization.DateTimeStyles.None, out fechaInicio)
         && DateTime.TryParseExact(txtFechaFin.Text,    "dd/MM/yyyy", null,
                System.Globalization.DateTimeStyles.None, out fechaFin))
        {
            // Incluir todo el día final
            fechaFin = fechaFin.AddDays(1);
            CargarOrdenes(fechaInicio, fechaFin);
        }
    }

    protected void btnHistorial_Click(object sender, EventArgs e)
    {
        // 1) Forzar planta = "Todas"
        ddlPlanta.SelectedValue = "0";

        // 2) (Opcional) Vaciar los inputs de fecha para indicar “todos”
        txtFechaInicio.Text = string.Empty;
        txtFechaFin.Text = string.Empty;

        // 3) Fechas: de la primera orden a hoy
        Reportes cReportes = new Reportes();
        DateTime fechaInicioGlobal = cReportes.ObtenerFechaInicioGlobal();
        // ...hasta el final del día de hoy
        DateTime fechaFinGlobal = DateTime.Today.AddDays(1);

        // 4) Mostrar en los campos
        txtFechaInicio.Text = fechaInicioGlobal.ToString("dd/MM/yyyy");
        txtFechaFin.Text    = fechaFinGlobal.ToString("dd/MM/yyyy");

        // 5) Llamar a tu cargador con rango completo
        CargarOrdenes(fechaInicioGlobal, fechaFinGlobal.AddDays(1));
    }

    private void CargarOrdenes(DateTime fechaInicio, DateTime fechaFin)
    {
        // Leer planta seleccionada
        int planta = 0;
        if (!string.IsNullOrEmpty(ddlPlanta.SelectedValue))
        {
            int.TryParse(ddlPlanta.SelectedValue, out planta);
        }
        // Obtener datos desde la clase Reportes
        Reportes rep = new Reportes();
        DataTable dtOrdenes = rep.ObtenerOrdenes(fechaInicio, fechaFin,planta);

        // Contar estados (normalizados a mayúsculas)
        var dictEstatus = new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in dtOrdenes.Rows)
        {
            string est = row["Estatus"].ToString().Trim().ToUpper();
            if (dictEstatus.ContainsKey(est))
                dictEstatus[est]++;
            else
                dictEstatus[est] = 1;
        }

        // Asignar contadores a los labels
        lblReleasedCount.Text  = dictEstatus.ContainsKey("RELEASED")  ? dictEstatus["RELEASED"].ToString()  : "0";
        lblActiveCount.Text    = dictEstatus.ContainsKey("ACTIVE")    ? dictEstatus["ACTIVE"].ToString()    : "0";
        lblCompletedCount.Text = dictEstatus.ContainsKey("COMPLETED") ? dictEstatus["COMPLETED"].ToString() : "0";
        lblPartialCount.Text   = dictEstatus.ContainsKey("PARTIAL")   ? dictEstatus["PARTIAL"].ToString()   : "0";
        lblCloseCount.Text     = dictEstatus.ContainsKey("CLOSE")     ? dictEstatus["CLOSE"].ToString()     : "0";

        // --- Aquí definimos un orden fijo para la gráfica ---
        var fixedLabels = new List<string> { "Released", "Active", "Completed", "Partial", "Close" };
        var fixedValues = new List<int>
        {
            dictEstatus.ContainsKey("RELEASED")  ? dictEstatus["RELEASED"]  : 0,
            dictEstatus.ContainsKey("ACTIVE")    ? dictEstatus["ACTIVE"]    : 0,
            dictEstatus.ContainsKey("COMPLETED") ? dictEstatus["COMPLETED"] : 0,
            dictEstatus.ContainsKey("PARTIAL")   ? dictEstatus["PARTIAL"]   : 0,
            dictEstatus.ContainsKey("CLOSE")     ? dictEstatus["CLOSE"]     : 0
        };

        var js = new JavaScriptSerializer();
        hfChartLabels.Value = js.Serialize(fixedLabels);
        hfChartValues.Value = js.Serialize(fixedValues);

        // Enlazar al GridView
        gvOrdenes.DataSource = dtOrdenes;
        gvOrdenes.DataBind();

        // Asegura que el header vaya en <thead> y el footer en <tfoot>
        gvOrdenes.UseAccessibleHeader = true;
        gvOrdenes.HeaderRow.TableSection = TableRowSection.TableHeader;
        if (gvOrdenes.FooterRow != null)
            gvOrdenes.FooterRow.TableSection = TableRowSection.TableFooter;
    }

    /// <summary>
    /// Devuelve la clase de badge adecuada según el valor de Estado.
    /// </summary>
    protected string GetBadgeClass(object status)
    {
        if (status == null) return "badge-secondary";
        switch (status.ToString().Trim().ToUpper())
        {
            case "RELEASED":  return "badge-released";
            case "ACTIVE":    return "badge-active";
            case "COMPLETED": return "badge-completed";
            case "PARTIAL":   return "badge-partial";
            case "CLOSE":     return "badge-close";
            default:          return "badge-secondary";
        }
    }
}
