using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class widgetsProduccion_ReporteHoraXHora_Widget : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Carga inicial completa
            CargarDatosAutomaticamente();
        }
    }

    // Evento al cambiar el Dropdown manualmenente
    protected void ddlMoldes_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Recuperamos el ID de línea de la URL para mantener el contexto
        int idLinea = 0;
        if (Request.QueryString["ln"] != null) int.TryParse(Request.QueryString["ln"], out idLinea);

        if (idLinea > 0)
        {
            // Solo recargamos la tabla, respetando el molde que el usuario acaba de elegir
            CargarInformacionDelMolde(idLinea, ddlMoldes.SelectedValue);
        }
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
            InicializarWidget(idLinea);
        }
        else
        {
            LimpiarWidget();
        }
    }

    private void InicializarWidget(int idLinea)
    {
        try
        {
            Reportes r = new Reportes();

            // 1. Calcular fechas de Turno
            DateTime fechaBase = DateTime.Now;
            DateTime inicioTurno = CalcularInicioTurno(fechaBase);
            
            // 2. Título y Lado
            string ladoLinea = ObtenerLadoDeLinea(idLinea);
            lblTituloWidget.Text = "Hora Por Hora " + (ladoLinea == "IZQUIERDO" ? "(LH)" : "(RH)");

            // 3. Obtener Moldes Disponibles en este turno
            // (La consulta en Reportes.cs ahora viene ordenada por "UltimaActividad DESC")
            DataTable dtMoldes = r.ObtenerMoldesPorIdLineaTurnoAjustado(inicioTurno, idLinea);

            if (dtMoldes != null && dtMoldes.Rows.Count > 0)
            {
                // HAY DATOS: Mostrar Dropdown
                pnlSelectorMolde.Visible = true;

                // Llenamos el Dropdown
                ddlMoldes.DataTextField = "molde";
                ddlMoldes.DataValueField = "molde";
                ddlMoldes.DataSource = dtMoldes;
                ddlMoldes.DataBind();

                // 4. Lógica de Selección del Molde
                string moldeASeleccionar = "";

                // CASO A: ¿Viene un parámetro 'id' específico en la URL?
                if (Request.QueryString["id"] != null)
                {
                    int idUrl = 0;
                    if (int.TryParse(Request.QueryString["id"], out idUrl))
                    {
                        // Buscamos el nombre del molde asociado a ese ID
                        string moldePorId = r.ObtenerMoldePorIdWorkList(idUrl);
                        
                        // Verificamos si ese molde existe en nuestra lista del turno actual
                        if (!string.IsNullOrEmpty(moldePorId) && ddlMoldes.Items.FindByValue(moldePorId) != null)
                        {
                            moldeASeleccionar = moldePorId;
                        }
                    }
                }

                // CASO B: Si no hay ID o no se encontró, seleccionamos el "Último Trabajado"
                // Como la query de SQL ya viene ordenada por fecha DESC, el índice 0 es el último trabajado.
                if (string.IsNullOrEmpty(moldeASeleccionar))
                {
                    moldeASeleccionar = dtMoldes.Rows[0]["molde"].ToString();
                }

                // Asignar selección al Dropdown
                if (ddlMoldes.Items.FindByValue(moldeASeleccionar) != null)
                {
                    ddlMoldes.SelectedValue = moldeASeleccionar;
                }

                // 5. Cargar la Tabla con el molde seleccionado
                CargarInformacionDelMolde(idLinea, ddlMoldes.SelectedValue);
            }
            else
            {
                // NO HAY DATOS: Ocultar Dropdown, Limpiar Tabla (mostrará EmptyDataTemplate)
                pnlSelectorMolde.Visible = false;
                lvReporteHxH.DataSource = null;
                lvReporteHxH.DataBind();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error Widget HxH: " + ex.Message);
        }
    }

    private void CargarInformacionDelMolde(int idLinea, string moldeSeleccionado)
    {
        Reportes r = new Reportes();
        DateTime fechaBase = DateTime.Now;
        DateTime inicioTurno = CalcularInicioTurno(fechaBase);
        DateTime finTurno = inicioTurno.AddHours(12);
        string ladoLinea = ObtenerLadoDeLinea(idLinea);

        // Obtener datos crudos
        DataTable datosCrudos = r.reporteHoraPorHora(inicioTurno, moldeSeleccionado);

        // Procesar tabla visual
        DataTable dtFinal = GenerarTablaFiltrada(datosCrudos, inicioTurno, finTurno, ladoLinea);

        lvReporteHxH.DataSource = dtFinal;
        lvReporteHxH.DataBind();
    }

    private void LimpiarWidget()
    {
        pnlSelectorMolde.Visible = false;
        lvReporteHxH.DataSource = null;
        lvReporteHxH.DataBind();
        lblTituloWidget.Text = "Hora Por Hora";
    }

    // --- Helpers de Fecha y Lógica Auxiliar ---

    private DateTime CalcularInicioTurno(DateTime fechaBase)
    {
        if (fechaBase.Hour >= 7 && fechaBase.Hour < 19)
        {
            return new DateTime(fechaBase.Year, fechaBase.Month, fechaBase.Day, 7, 0, 0);
        }
        else
        {
            if (fechaBase.Hour < 7) fechaBase = fechaBase.AddDays(-1);
            return new DateTime(fechaBase.Year, fechaBase.Month, fechaBase.Day, 19, 0, 0);
        }
    }

    // (El resto de tus métodos privados: ObtenerLadoDeLinea, GenerarTablaFiltrada, Contar se mantienen igual)
    // Solo asegúrate de copiar los existentes debajo de aquí.
    
    private string ObtenerLadoDeLinea(int idLinea)
    {
        string lado = "";
        string connStr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(connStr))
        {
            conn.Open();
            string sql = "SELECT lado FROM Linea WHERE id = @id";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", idLinea);
                object res = cmd.ExecuteScalar();
                if (res != null) lado = res.ToString().ToUpper();
            }
        }
        return lado;
    }

    private DataTable GenerarTablaFiltrada(DataTable registros, DateTime inicio, DateTime fin, string ladoObjetivo)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("Hora");
        dt.Columns.Add("Real", typeof(int));
        dt.Columns.Add("Scrap", typeof(int));
        dt.Columns.Add("ClaseCss"); 

        int totalReal = 0;
        int totalScrap = 0;

        for (DateTime h = inicio; h < fin; h = h.AddHours(1))
        {
            DateTime hNext = h.AddHours(1);

            int real = Contar(registros, h, hNext, ladoObjetivo, "IMPRESION");
            int scrap = Contar(registros, h, hNext, ladoObjetivo, "INVALIDA");

            totalReal += real;
            totalScrap += scrap;

            DataRow r = dt.NewRow();
            r["Hora"] = h.ToString("HH"); 
            r["Real"] = real;
            r["Scrap"] = scrap;
            r["ClaseCss"] = ""; 
            dt.Rows.Add(r);
        }

        DataRow t = dt.NewRow();
        t["Hora"] = "TOTAL";
        t["Real"] = totalReal;
        t["Scrap"] = totalScrap;
        t["ClaseCss"] = "fila-total-destacada"; 
        dt.Rows.Add(t);

        return dt;
    }

    private int Contar(DataTable registros, DateTime inicio, DateTime fin, string lado, string tipo)
    {
        if (registros == null || registros.Rows.Count == 0) return 0;
        return registros.AsEnumerable().Count(r =>
        {
            DateTime f = (DateTime)r["fechaAltaAjustada"];
            string l = (r["lado"] + "").ToUpper();
            string t = (r["tipo"] + "");
            return f >= inicio && f < fin && l == lado && t == tipo;
        });
    }
}