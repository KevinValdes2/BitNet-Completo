using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class widgetsProduccion_TiempoMuerto_widget : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        CargarDatosAutomaticamente();
    }

    private void CargarDatosAutomaticamente()
    {
        int idLinea = 0;
        if (Request.QueryString["ln"] != null)
        {
            int.TryParse(Request.QueryString["ln"], out idLinea);
        }

        if (idLinea > 0)
        {
            CargarInformacion(idLinea);
        }
        else
        {
            lvMuerto.DataSource = null;
            lvMuerto.DataBind();
        }
    }

    private void CargarInformacion(int idLinea)
    {
        // Instancia local para frescura de datos
        TiempoMuertoLog tmLog = new TiempoMuertoLog();

        DataTable dt = tmLog.ListadoTiemposMuertosDelDia(idLinea);
        lvMuerto.DataSource = dt;
        lvMuerto.DataBind();

        // Cálculo de totales para el footer
        long totalSec = 0;
        if (dt != null)
        {
            foreach (DataRow r in dt.Rows)
            {
                DateTime fi, ff;
                bool hasFi = DateTime.TryParse(Convert.ToString(r["fechaInicial"]), out fi);
                bool hasFf = DateTime.TryParse(Convert.ToString(r["fechaFinal"]), out ff);

                if (hasFi)
                {
                    if (!hasFf) ff = DateTime.Now;
                    TimeSpan span = ff - fi;
                    if (span.TotalSeconds > 0)
                        totalSec += (long)Math.Round(span.TotalSeconds, MidpointRounding.AwayFromZero);
                }
            }
        }

        // Mostrar totales si hay datos
        var trTotal = lvMuerto.FindControl("trTotalMuerto") as HtmlTableRow;
        var lblTot = lvMuerto.FindControl("lblTotalFooter") as Label;

        if (trTotal != null && lblTot != null)
        {
            if (dt != null && dt.Rows.Count > 0)
            {
                trTotal.Visible = true;
                long hh = totalSec / 3600;
                long mm = (totalSec % 3600) / 60;
                long ss = totalSec % 60;

                string totalFmt = (hh > 0) ? string.Format("{0:00}hr:{1:00}min:{2:00}seg", hh, mm, ss) :
                                  (mm > 0) ? string.Format("{0:00}min:{1:00}seg", mm, ss) :
                                  string.Format("{0}seg", ss);
                lblTot.Text = totalFmt;
            }
            else
            {
                trTotal.Visible = false;
            }
        }
    }

    public string horaNoNull(string hora)
    {
        if (string.IsNullOrEmpty(hora)) return "--:--";
        DateTime dt;
        if (DateTime.TryParse(hora, out dt))
            return dt.ToString("HH:mm:ss");
        return hora;
    }
}