using System;
using System.Web.UI;

public partial class widgetsProduccion_WorkList_widget : System.Web.UI.UserControl
{
    // Helper para las funciones del ASPX
    WorkListDet datosHelper; 

    protected void Page_Load(object sender, EventArgs e)
    {
        datosHelper = new WorkListDet();
        CargarDatosAutomaticamente();
    }

    private void CargarDatosAutomaticamente()
    {
        int idLinea = 0;
        long idWlUrl = 0;

        if (Request.QueryString["ln"] != null) int.TryParse(Request.QueryString["ln"], out idLinea);
        if (Request.QueryString["id"] != null) long.TryParse(Request.QueryString["id"], out idWlUrl);

        if (idLinea > 0)
        {
            WorkListDet datos = new WorkListDet();
            // Llama a tu método que filtra por línea y worklist (si aplica)
            lvWL.DataSource = datos.workListEstacionWidget(idLinea, idWlUrl);
            lvWL.DataBind();
        }
        else
        {
            lvWL.DataSource = null;
            lvWL.DataBind();
        }
    }

    // Método helper llamado desde <%# fecha(...) %>
    protected string fecha(int user, long id)
    {
        if (datosHelper == null) datosHelper = new WorkListDet();
        
        datosHelper.idWl = id;
        
        // CORREGIDO: Usamos 'userMesa' según tu archivo WorkListDet.cs
        datosHelper.userMesa = user; 
        
        // CORREGIDO: Usamos 'ultimaFechaHora()' según tu archivo WorkListDet.cs
        return datosHelper.ultimaFechaHora().ToString(); 
    }
}