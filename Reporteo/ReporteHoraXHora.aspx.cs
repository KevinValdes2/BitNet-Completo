using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.Script.Serialization;

public partial class ReporteHoraXHora : System.Web.UI.Page
{
    #region Tipos auxiliares

    /// <summary>
    /// Encapsula la ventana de trabajo del turno (12h).
    /// </summary>
    public class FechasYHoras
    {
        public DateTime FechaInicio { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public TimeSpan HoraFin { get; set; }
    }

    /// <summary>
    /// Info básica del molde tomada de la tabla Moldes.
    /// </summary>
    public class DatosMolde
    {
        public string Tool { get; set; }
        public int PiecesHr { get; set; }
    }

    public class ParetoParoDTO {
        public string Motivo { get; set; }
        public double Minutos { get; set; }
        public string Color { get; set; }
    }

    #endregion

    #region Propiedades de ViewState

    private string SelectedMolde
    {
        get { return ViewState["SelectedMolde"] as string; }
        set { ViewState["SelectedMolde"] = value; }
    }

    private string SelectedLinea
    {
        get { return ViewState["SelectedLinea"] as string; }
        set { ViewState["SelectedLinea"] = value; }
    }

    private string UltimaLineaSeleccionada
    {
        get { return ViewState["UltimaLineaSeleccionada"] as string; }
        set { ViewState["UltimaLineaSeleccionada"] = value; }
    }

    private DateTime? UltimaFechaInicio
    {
        get { return ViewState["UltimaFechaInicio"] as DateTime?; }
        set { ViewState["UltimaFechaInicio"] = value; }
    }

    #endregion

    #region Ciclo de vida

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            bool modoAutomatico = !string.IsNullOrEmpty(Request.QueryString["ln"]);

            // Si viene ln, ocultamos el panel de filtros y la barra de navegación del master (si aplica)
            if (modoAutomatico)
            {
                if (pnlFiltros != null)
                {
                    pnlFiltros.Attributes.Add("style", "display:none;");
                }

                var nav = Master != null ? Master.FindControl("navBarReporteo") as HtmlGenericControl : null;
                if (nav != null) nav.Visible = false;
            }

            ObtenerDatosDropDownPlanta();
            int intervaloMs = new Reportes().ObtenerIntervaloConfiguracion();
            hdnIntervaloConfig.Value = intervaloMs.ToString();
            CargarDropDownListTurnos();
            CargarDatos();
        }
    }

    #endregion

    #region Utilidades de filtros

    private void ObtenerDatosDropDownPlanta()
    {
        if (dropDownListPlanta == null) return;

        dropDownListPlanta.Items.Clear();
        dropDownListPlanta.Items.Add(new ListItem("Todas", "0"));
        dropDownListPlanta.Items.Add(new ListItem("Planta 5", "1"));
        dropDownListPlanta.Items.Add(new ListItem("Planta 1", "2"));
        dropDownListPlanta.SelectedValue = "0";
    }

    /// <summary>
    /// Si usas auto-refresh en front, aquí puedes leer el intervalo de configuración (ms).
    /// </summary>
    public int ConfigurarIntervaloRecarga()
    {
        return new Reportes().ObtenerIntervaloConfiguracion();
    }

    private DateTime ObtenerFechaBase()
    {
        if (string.IsNullOrEmpty(txtFechaInicio.Text))
            txtFechaInicio.Text = DateTime.Now.ToString("dd/MM/yyyy");

        return DateTime.ParseExact(txtFechaInicio.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Calcula inicio y fin del turno (12 horas).
    /// Turno 1 → 07:00; Turno 2 → 19:00. Usa el valor del dropdown de turno.
    /// </summary>
    private FechasYHoras EstablecerFechayHoraPorTurno(DateTime fechaBase)
    {
        DateTime fechaInicio;
        const int duracionTurno = 12;

        switch (dropDownListTurno.SelectedValue)
        {
            case "1": // Turno 1
                fechaInicio = new DateTime(fechaBase.Year, fechaBase.Month, fechaBase.Day, 7, 0, 0);
                break;
            case "2": // Turno 2
                fechaInicio = new DateTime(fechaBase.Year, fechaBase.Month, fechaBase.Day, 19, 0, 0);
                break;
            default:
                // Si no viene turno válido, usa la fecha tal cual
                fechaInicio = fechaBase;
                break;
        }

        DateTime fechaFin = fechaInicio.AddHours(duracionTurno);

        return new FechasYHoras
        {
            FechaInicio = fechaInicio,
            HoraInicio = fechaInicio.TimeOfDay,
            FechaFin = fechaFin,
            HoraFin = fechaFin.TimeOfDay
        };
    }

    /// <summary>
    /// Consulta la tabla Moldes para obtener PiecesHr del molde seleccionado.
    /// </summary>
    public DatosMolde ObtenerDatosMolde(string nombreMolde)
    {
        DataTable dtMolde = new Reportes().getMolde(nombreMolde);
        if (dtMolde != null && dtMolde.Rows.Count > 0)
        {
            DataRow row = dtMolde.Rows[0];
            return new DatosMolde
            {
                Tool = row["tool"].ToString(),
                PiecesHr = Convert.ToInt32(row["piecesHr"])
            };
        }
        return new DatosMolde { Tool = nombreMolde, PiecesHr = 0 };
    }

    #endregion

    #region Carga principal de datos

    private void CargarDatos()
    {
        try
        {
            // 1. Detectar modo y configurar fechas/turnos
            bool modoAutomatico = !string.IsNullOrEmpty(Request.QueryString["ln"]);
            DateTime fechaBase;

            if (modoAutomatico)
            {
                // --- LÓGICA DE MODO AUTOMÁTICO (SOLICITASTE DEJARLA IGUAL) ---
                fechaBase = DateTime.Now;
                txtFechaInicio.Text = fechaBase.ToString("dd/MM/yyyy");

                int horaActual = fechaBase.Hour;
                string turno = (horaActual >= 7 && horaActual < 19) ? "1" : "2";
                if (dropDownListTurno != null)
                    dropDownListTurno.SelectedValue = turno;
            }
            else
            {
                fechaBase = ObtenerFechaBase();
            }

            // Calculamos ventana del turno (inicio/fin) con base en fechaBase + turno
            FechasYHoras fechasYHoras = EstablecerFechayHoraPorTurno(fechaBase);

            // Variable crítica para filtrar paros: debe contener el 'machineName' (ej: 'IM P506')
            string lineaSeleccionada = "";

            // Instanciamos Reportes aquí para usarlo en ambos bloques
            Reportes r = new Reportes();

            if (!modoAutomatico)
            {
                // --- MODO MANUAL (Usuario selecciona en DropDown) ---
                CargarLineas(fechasYHoras.FechaInicio);
                
                // Capturamos el machineName directamente del DropDown
                lineaSeleccionada = (dropDownListLineas != null) ? dropDownListLineas.SelectedValue : "";
                
                CargarMolde(fechasYHoras.FechaInicio, lineaSeleccionada);
            }
            else
            {
                // --- MODO AUTOMÁTICO (?ln=X) ---
                int idLinea = Convert.ToInt32(Request.QueryString["ln"]);

                // 1. Cargar combo de moldes (tu lógica original)
                DataTable dtMolde = r.ObtenerMoldesPorIdLineaTurnoAjustado(fechasYHoras.FechaInicio, idLinea);
                dropDownListMolde.Items.Clear();
                if (dtMolde != null && dtMolde.Rows.Count > 0)
                {
                    dropDownListMolde.DataSource = dtMolde;
                    dropDownListMolde.DataTextField = "molde";
                    dropDownListMolde.DataValueField = "molde";
                    dropDownListMolde.DataBind();
                    dropDownListMolde.SelectedIndex = 0;
                }
                else
                {
                    dropDownListMolde.Items.Add(new ListItem("Datos no disponibles", ""));
                }

                // 2. Obtener información de la máquina (Nombre visual y MachineName para BD)
                // Asegúrate de que tu método 'getNombreMaquinaByIdLinea' en Reportes.cs traiga la columna 'machineName'
                DataTable dtNombreLinea = r.getNombreMaquinaByIdLinea(idLinea);

                if (dtNombreLinea != null && dtNombreLinea.Rows.Count > 0)
                {
                    // --- CAMBIO IMPORTANTE: ASIGNAR LA VARIABLE lineaSeleccionada ---
                    // Esto es lo que faltaba. Sin esto, la consulta de paros recibía "" y no traía nada.
                    lineaSeleccionada = dtNombreLinea.Rows[0]["machineName"].ToString();
                    // ---------------------------------------------------------------

                    // Asignar título visual
                    if (lblTitulo != null)
                    {
                        string nombreLinea = dtNombreLinea.Rows[0]["LineaMachine"].ToString();
                        // Usamos una asignación limpia para evitar duplicar el título si se recarga
                        lblTitulo.InnerText = "Reporte Hora por Hora - " + nombreLinea;
                    }
                }
            }

            // Molde seleccionado (del combo, ya sea cargado manual o automáticamente)
            string moldeSeleccionado = dropDownListMolde.SelectedValue ?? string.Empty;

            // --- CÁLCULOS Y REPORTE ---

            // Traer PiecesHr (meta/hora) del molde
            DatosMolde datosMolde = ObtenerDatosMolde(moldeSeleccionado);
            int metaAcumulada = CalcularMetaAcumulada(fechasYHoras.FechaInicio, datosMolde.PiecesHr);

            // Generar la tabla principal
            DataTable registrosEtiquetas = r.reporteHoraPorHora(fechasYHoras.FechaInicio, moldeSeleccionado);
            DataTable dtReporte = GenerarReporte(registrosEtiquetas, fechasYHoras.FechaInicio, fechasYHoras.FechaFin);

            if (reporteLv != null)
            {
                reporteLv.DataSource = dtReporte;
                reporteLv.DataBind();
            }

            // --- KPIS ---

            // Totales por lado
            ActualizarTotales(dtReporte);
            
            // 1. Performance
            double perfLH = 0, perfRH = 0;
            CalcularPerformance(dtReporte, metaAcumulada, out perfLH, out perfRH);

            // 2. Disponibilidad
            // IMPORTANTE: Aquí pasamos 'lineaSeleccionada' que ahora sí tiene valor en modo automático
            double dispFull = CalcularDisponibilidad(fechasYHoras.FechaInicio, fechasYHoras.FechaFin, r, lineaSeleccionada);

            // 3. Calidad
            double calLH = 0, calRH = 0;
            CalcularCalidad(dtReporte, out calLH, out calRH);

            // 4. OEE
            CalcularOEE(dispFull, perfLH, perfRH, calLH, calRH);

            // 5. Cargar Paros (Gráfica y Contador)
            // IMPORTANTE: Esta función fallaba antes porque 'lineaSeleccionada' estaba vacía
            CargarDesgloseTiempoMuerto(fechasYHoras.FechaInicio, lineaSeleccionada);

            // 6. Gráfica Producción
            RellenarDatosChart(dtReporte, datosMolde.PiecesHr);
            
            // Tablas inferiores
            RellenarPartNumbers(registrosEtiquetas);
            MostrarPartesFaltantes(fechasYHoras.FechaInicio);
        }
        catch (Exception ex)
        {
            // En producción, logear la excepción
            System.Diagnostics.Debug.WriteLine("ReporteHoraXHora.CargarDatos error: " + ex);
            if (lblTitulo != null) 
                lblTitulo.InnerText += " Error: " + ex.Message; 
        }
    }

    private int CalcularMetaAcumulada(DateTime fechaInicioTurno, int piecesHr)
    {
        // Si es el día de hoy y el turno está en curso, meta hasta la hora actual
        if (fechaInicioTurno.Date == DateTime.Now.Date)
        {
            TimeSpan ts = DateTime.Now - fechaInicioTurno;
            int horasTranscurridas = (int)Math.Floor(ts.TotalHours);
            if (horasTranscurridas < 0) horasTranscurridas = 0;
            if (horasTranscurridas > 12) horasTranscurridas = 12;
            return piecesHr * horasTranscurridas;
        }
        // Si el turno ya terminó (día anterior), meta completa de 12h
        return piecesHr * 12;
    }

    #endregion

    #region KPIs y helpers de presentación

    private void CalcularPerformance(DataTable dtReporte, int metaAcumulada, out double pLH, out double pRH)
    {
        pLH = 0; 
        pRH = 0;
        
        if (dtReporte == null || dtReporte.Rows.Count == 0) return;

        DataRow totalesRow = dtReporte.Rows[dtReporte.Rows.Count - 1];

        int totalImpresosLH = 0;
        int totalImpresosRH = 0;

        int.TryParse(totalesRow["Registros_impresos_LH"].ToString(), out totalImpresosLH);
        int.TryParse(totalesRow["Registros_impresos_RH"].ToString(), out totalImpresosRH);

        pLH = metaAcumulada > 0 ? (totalImpresosLH * 100.0 / metaAcumulada) : 0;
        pRH = metaAcumulada > 0 ? (totalImpresosRH * 100.0 / metaAcumulada) : 0;

        if (lblPerformanceLH != null) lblPerformanceLH.Text = Math.Floor(pLH).ToString("0") + "%";
        if (lblPerformanceRH != null) lblPerformanceRH.Text = Math.Floor(pRH).ToString("0") + "%";

        // Tooltips
        if (tooltipPerformanceLH != null)
            tooltipPerformanceLH.Attributes["title"] =
                string.Format("Performance = (Producido / Meta)*100 = ({0}/{1})*100 = {2:F2}%",
                            totalImpresosLH, metaAcumulada, pLH);

        if (tooltipPerformanceRH != null)
            tooltipPerformanceRH.Attributes["title"] =
                string.Format("Performance = (Producido / Meta)*100 = ({0}/{1})*100 = {2:F2}%",
                            totalImpresosRH, metaAcumulada, pRH);
    }

    /// <summary>
    /// Usa Reportes.totalSegundosEnParoPorLinea para el turno; devuelve % disponibilidad (0-100).
    /// </summary>
    private double CalcularDisponibilidad(DateTime fechaInicio, DateTime fechaFin, Reportes reportes, string machineName)
    {
        // CAMBIO: Llamamos al nuevo método pasando el machineName
        DataTable datosDeParo = reportes.totalSegundosEnParoPorLinea(fechaInicio, machineName);
        
        double disponibilidadFull = 0;

        // Segundos transcurridos de la ventana (si es hoy y turno en curso, hasta ahora)
        int segundosTranscurridos = (fechaInicio.Date == DateTime.Now.Date)
            ? (int)Math.Max(0, (DateTime.Now - fechaInicio).TotalSeconds)
            : (int)Math.Max(0, (fechaFin - fechaInicio).TotalSeconds);

        if (segundosTranscurridos <= 0) segundosTranscurridos = 12 * 3600;

        if (datosDeParo != null && datosDeParo.Rows.Count > 0)
        {
            int totalSegundosParo = 0;
            object o = datosDeParo.Rows[0]["totalSegundosParo"];
            if (o != DBNull.Value) totalSegundosParo = Convert.ToInt32(o);

            // Cálculos
            int segundosDisponibles = Math.Max(0, segundosTranscurridos - totalSegundosParo);
            disponibilidadFull = (segundosTranscurridos > 0)
                ? (segundosDisponibles * 100.0 / segundosTranscurridos)
                : 100.0;

            // Asignación a Labels (Aquí se llena lblTiempoMuerto como pediste)
            if (lblDisponibilidadLH != null) lblDisponibilidadLH.Text = Math.Floor(disponibilidadFull).ToString("0") + "%";
            if (lblDisponibilidadRH != null) lblDisponibilidadRH.Text = Math.Floor(disponibilidadFull).ToString("0") + "%";
            
            // CAMBIO: Mostrar el tiempo muerto formateado
            if (lblTiempoMuerto != null) lblTiempoMuerto.Text = ConvertirSegundosAHoras(totalSegundosParo, "minutos");

            // Tooltips
            string horasDisponible = ConvertirSegundosAHoras(segundosDisponibles, "segundos");
            string horasTranscurrido = ConvertirSegundosAHoras(segundosTranscurridos, "segundos");

            if (tooltipDisponibilidadLH != null)
                tooltipDisponibilidadLH.Attributes["title"] =
                    string.Format("Disp = (T.Disp / T.Total) | ({0}/{1}) = {2:F2}% - Paro: {3}",
                                  horasDisponible, horasTranscurrido, disponibilidadFull, ConvertirSegundosAHoras(totalSegundosParo, "minutos"));

            if (tooltipDisponibilidadRH != null)
                tooltipDisponibilidadRH.Attributes["title"] = tooltipDisponibilidadLH.Attributes["title"];
        }
        else
        {
            // Sin datos de paro = 100% disponibilidad
            disponibilidadFull = 100;
            if (lblDisponibilidadLH != null) lblDisponibilidadLH.Text = "100%";
            if (lblDisponibilidadRH != null) lblDisponibilidadRH.Text = "100%";
            if (lblTiempoMuerto != null) lblTiempoMuerto.Text = "0m";
        }

        return disponibilidadFull;
    }

    private void CargarDesgloseTiempoMuerto(DateTime fechaInicio, string machineName)
    {
        Reportes r = new Reportes();
        DataTable dt = r.ObtenerParetoTiemposMuertos(fechaInicio, machineName);

        List<ParetoParoDTO> lista = new List<ParetoParoDTO>();
        
        if (dt != null && dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new ParetoParoDTO {
                    Motivo = row["Motivo"].ToString(),
                    Minutos = Convert.ToDouble(row["Minutos"]),
                    Color = row["Color"].ToString()
                });
            }
        }
        
        JavaScriptSerializer js = new JavaScriptSerializer();
        if (hdnParosPareto != null)
            hdnParosPareto.Value = js.Serialize(lista);
    }

    private void CalcularCalidad(DataTable dtReporte, out double cLH, out double cRH)
    {
        cLH = 0; cRH = 0;
        if (dtReporte == null || dtReporte.Rows.Count == 0) return;

        DataRow totalesRow = dtReporte.Rows[dtReporte.Rows.Count - 1];
        
        int totalImpresosLH = 0;
        int totalImpresosRH = 0;
        int totalInvalidosLH = 0;
        int totalInvalidosRH = 0;

        int.TryParse(totalesRow["Registros_impresos_LH"].ToString(), out totalImpresosLH);
        int.TryParse(totalesRow["Registros_impresos_RH"].ToString(), out totalImpresosRH);
        int.TryParse(totalesRow["Registros_invalidos_LH"].ToString(), out totalInvalidosLH);
        int.TryParse(totalesRow["Registros_invalidos_RH"].ToString(), out totalInvalidosRH);

        cLH = totalImpresosLH > 0 ? ((totalImpresosLH - totalInvalidosLH) * 100.0 / totalImpresosLH) : 0;
        cRH = totalImpresosRH > 0 ? ((totalImpresosRH - totalInvalidosRH) * 100.0 / totalImpresosRH) : 0;

        if (lblCalidadLH != null) lblCalidadLH.Text = Math.Floor(cLH).ToString("0") + "%";
        if (lblCalidadRH != null) lblCalidadRH.Text = Math.Floor(cRH).ToString("0") + "%";

        if (tooltipCalidadLH != null)
            tooltipCalidadLH.Attributes["title"] =
                string.Format("Calidad = ((Buenas) / Impresas)*100 = (({0}-{1})/{0})*100 = {2:F2}%",
                            totalImpresosLH, totalInvalidosLH, cLH);

        if (tooltipCalidadRH != null)
            tooltipCalidadRH.Attributes["title"] =
                string.Format("Calidad = ((Buenas) / Impresas)*100 = (({0}-{1})/{0})*100 = {2:F2}%",
                            totalImpresosRH, totalInvalidosRH, cRH);
    }

    private void CalcularOEE(double disponibilidadFull, double perfLH, double perfRH, double calLH, double calRH)
    {
        // Convertir disponibilidad a decimal (0.0 a 1.0) para el cálculo
        double disp = disponibilidadFull / 100.0;

        // Cálculo del OEE
        double OEE_LH = (perfLH / 100.0) * (calLH / 100.0) * disp * 100.0;
        double OEE_RH = (perfRH / 100.0) * (calRH / 100.0) * disp * 100.0;

        // Asignar textos a los Labels
        if (lblOEELH != null) lblOEELH.Text = Math.Floor(OEE_LH).ToString("0") + "%";
        if (lblOEERH != null) lblOEERH.Text = Math.Floor(OEE_RH).ToString("0") + "%";

        // Asignar Tooltips (CORREGIDO: usando las variables perfLH, calLH, etc.)
        if (tooltipOEELH != null)
            tooltipOEELH.Attributes["title"] =
                string.Format("OEE = (Performance * Calidad * Disponibilidad) = ({0:F2}% * {1:F2}% * {2:F2}%)/10000 = {3:F2}%",
                            perfLH, calLH, disponibilidadFull, OEE_LH);

        if (tooltipOEERH != null)
            tooltipOEERH.Attributes["title"] =
                string.Format("OEE = (Performance * Calidad * Disponibilidad) = ({0:F2}% * {1:F2}% * {2:F2}%)/10000 = {3:F2}%",
                            perfRH, calRH, disponibilidadFull, OEE_RH);
    }

    private void RellenarDatosChart(DataTable dtReporte, int piecesHr)
    {
        if (dtReporte == null) return;

        List<string> labels = new List<string>();
        List<string> metas = new List<string>();
        List<string> lh = new List<string>();
        List<string> rh = new List<string>();

        foreach (DataRow row in dtReporte.Rows)
        {
            string h = row["HoraDelDia"].ToString();
            if (h == "Total") continue;

            labels.Add(h);
            metas.Add(piecesHr.ToString());
            lh.Add(row["Registros_impresos_LH"].ToString());
            rh.Add(row["Registros_impresos_RH"].ToString());
        }

        if (hdnLabels != null) hdnLabels.Value = string.Join(",", labels);
        if (hdnMeta != null) hdnMeta.Value = string.Join(",", metas);
        if (hdnLH != null) hdnLH.Value = string.Join(",", lh);
        if (hdnRH != null) hdnRH.Value = string.Join(",", rh);
    }

    private void RellenarPartNumbers(DataTable registrosEtiquetas)
    {
        if (registrosEtiquetas == null || registrosEtiquetas.Rows.Count == 0)
        {
            if (lblListNParteLH != null) lblListNParteLH.Text = string.Empty;
            if (lblListNParteRH != null) lblListNParteRH.Text = string.Empty;
            return;
        }

        var partNumbersLH = registrosEtiquetas.AsEnumerable()
            .Where(r => (r["lado"] + "").ToUpper() == "IZQUIERDO")
            .Select(r => r["nParte"] + "")
            .Distinct();

        var partNumbersRH = registrosEtiquetas.AsEnumerable()
            .Where(r => (r["lado"] + "").ToUpper() == "DERECHO")
            .Select(r => r["nParte"] + "")
            .Distinct();

        if (lblListNParteLH != null) lblListNParteLH.Text = string.Join(", ", partNumbersLH);
        if (lblListNParteRH != null) lblListNParteRH.Text = string.Join(", ", partNumbersRH);
    }

    private void MostrarPartesFaltantes(DateTime inicioTurno)
    {
        DataTable dtFaltante = new Reportes().getNPartesInformacionFaltante(inicioTurno);

        // Verificamos si estamos en modo automático revisando el QueryString "ln"
        bool modoAutomatico = !string.IsNullOrEmpty(Request.QueryString["ln"]);

        if (dtFaltante != null && dtFaltante.Rows.Count > 0)
        {
            if (alertBoxparte != null) alertBoxparte.Visible = true;

            List<string> liList = new List<string>();
            foreach (DataRow row in dtFaltante.Rows)
            {
                string nparte = row["Clave"] + "";
                string idProducto = row["ID"] + ""; // Obtenemos el ID gracias al cambio en Reportes.cs
                
                // Construcción del botón de edición
                string botonEdicion = "";

                // Solo generamos el botón si NO estamos en modo automático
                if (!modoAutomatico)
                {
                    // Resolvemos la URL para asegurar que funcione desde cualquier carpeta
                    string urlDestino = ResolveUrl("~/Productos.aspx") + "?id=" + idProducto;

                    botonEdicion = string.Format(
                        @"<a href='{0}' target='_blank' class='btn btn-outline-primary btn-sm ms-3' title='Ir a edición'>
                            <i class='fas fa-edit me-1'></i> Editar
                        </a>", 
                        urlDestino);
                }

                // Construimos el LI usando Flexbox para separar texto y botón
                // 'd-flex justify-content-between align-items-center' son clases de Bootstrap
                liList.Add(string.Format(
                    @"<li class='list-group-item d-flex justify-content-between align-items-center text-dark fw-semibold'>
                        <span>{0}</span>
                        {1}
                    </li>", 
                    nparte, botonEdicion));
            }

            if (litIncompleteInfoNPartes != null)
                litIncompleteInfoNPartes.Text = string.Join("", liList.ToArray());

            // Script para scroll si hay muchos elementos
            if (dtFaltante.Rows.Count > 5)
            {
                string script = @"
                <script>
                document.addEventListener('DOMContentLoaded', function() {
                try {
                    var el = document.getElementById('lista-partes');
                    if(el){ el.style.maxHeight='200px'; el.style.overflowY='auto'; }
                } catch(e){}
                });
                </script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "ListaPartesScroll", script);
            }
        }
        else
        {
            if (alertBoxparte != null) alertBoxparte.Visible = false;
            if (litIncompleteInfoNPartes != null) litIncompleteInfoNPartes.Text = string.Empty;
        }
    }

    private static string ConvertirSegundosAHoras(int cantidad, string modo)
    {
        int horas = cantidad / 3600;
        int minutos = (cantidad % 3600) / 60;
        int segundos = cantidad % 60;

        switch ((modo ?? "").ToLower())
        {
            case "horas":
                return horas + "h";
            case "minutos":
                return (horas > 0 ? horas + "h " : "") + (minutos > 0 ? minutos + "m" : (horas > 0 ? "" : "0m"));
            default: // "segundos"
                StringBuilder sb = new StringBuilder();
                if (horas > 0) sb.Append(horas + "h ");
                if (minutos > 0) sb.Append(minutos + "m ");
                if (segundos > 0) sb.Append(segundos + "s");
                string res = sb.ToString().Trim();
                return string.IsNullOrEmpty(res) ? "0s" : res;
        }
    }

    #endregion

    #region Generación de reporte (tabla hora a hora)

    private DataTable GenerarReporte(DataTable registrosEtiquetas, DateTime shiftStart, DateTime shiftEnd)
    {
        DataTable dt = new DataTable();
        dt.Columns.Add("HoraDelDia", typeof(string));
        dt.Columns.Add("Registros_impresos_LH", typeof(int));
        dt.Columns.Add("Registros_invalidos_LH", typeof(int));
        dt.Columns.Add("Registros_impresos_RH", typeof(int));
        dt.Columns.Add("Registros_invalidos_RH", typeof(int));

        int totalImpLH = 0, totalInvLH = 0, totalImpRH = 0, totalInvRH = 0;

        for (DateTime h = shiftStart; h < shiftEnd; h = h.AddHours(1))
        {
            DateTime hNext = h.AddHours(1);

            int impLH = Contar(registrosEtiquetas, h, hNext, "IZQUIERDO", "IMPRESION");
            int invLH = Contar(registrosEtiquetas, h, hNext, "IZQUIERDO", "INVALIDA");
            int impRH = Contar(registrosEtiquetas, h, hNext, "DERECHO", "IMPRESION");
            int invRH = Contar(registrosEtiquetas, h, hNext, "DERECHO", "INVALIDA");

            totalImpLH += impLH;
            totalInvLH += invLH;
            totalImpRH += impRH;
            totalInvRH += invRH;

            DataRow r = dt.NewRow();
            r["HoraDelDia"] = h.Hour.ToString("00");
            r["Registros_impresos_LH"] = impLH;
            r["Registros_invalidos_LH"] = invLH;
            r["Registros_impresos_RH"] = impRH;
            r["Registros_invalidos_RH"] = invRH;
            dt.Rows.Add(r);
        }

        // Fila de totales
        DataRow tot = dt.NewRow();
        tot["HoraDelDia"] = "Total";
        tot["Registros_impresos_LH"] = totalImpLH;
        tot["Registros_invalidos_LH"] = totalInvLH;
        tot["Registros_impresos_RH"] = totalImpRH;
        tot["Registros_invalidos_RH"] = totalInvRH;
        dt.Rows.Add(tot);

        return dt;
    }

    private static int Contar(DataTable registros, DateTime inicio, DateTime fin, string lado, string tipo)
    {
        if (registros == null || registros.Rows.Count == 0) return 0;

        return registros.AsEnumerable().Count(r =>
        {
            DateTime fechaAlta = (DateTime)r["fechaAltaAjustada"];
            string ladoRow = (r["lado"] + "").ToUpper();
            string tipoRow = (r["tipo"] + "");

            return fechaAlta >= inicio && fechaAlta < fin &&
                   ladoRow == lado &&
                   tipoRow == tipo;
        });
    }

    private void ActualizarTotales(DataTable dtReporte)
    {
        if (dtReporte == null || dtReporte.Rows.Count == 0) return;

        DataRow totales = dtReporte.Rows[dtReporte.Rows.Count - 1];
        if (lblTotalPartesLH != null)
            lblTotalPartesLH.Text = totales["Registros_impresos_LH"].ToString();
        if (lblTotalPartesRH != null)
            lblTotalPartesRH.Text = totales["Registros_impresos_RH"].ToString();
    }

    #endregion

    #region Carga de DropDownLists

    private void CargarLineas(DateTime fechaInicio)
    {
        CargarDropDownListDeLineas(fechaInicio);
    }

    private void CargarMolde(DateTime fechaInicio, string machineName)
    {
        CargarDropDownListMolde(fechaInicio, machineName);
    }

    /// <summary>
    /// Llena el combo de líneas (texto: linea, valor: machineName) con las
    /// líneas que tuvieron lecturas en la ventana del turno (ajustada).
    /// </summary>
public void CargarDropDownListDeLineas(DateTime fechaInicio)
{
    try
    {
        bool mismaFecha = UltimaFechaInicio.HasValue && UltimaFechaInicio.Value == fechaInicio;
        if (!mismaFecha)
        {
            Reportes reportes = new Reportes();
            DataTable dataTable = reportes.ObtenerListaDeLineasActivasEnWorkListDet(fechaInicio);

            dropDownListLineas.Items.Clear();
            if (dataTable != null && dataTable.Rows.Count > 0)
            {
                dropDownListLineas.DataSource = dataTable;
                dropDownListLineas.DataTextField  = "LineaMachine";  // ← mostrar "linea - machineName"
                dropDownListLineas.DataValueField = "machineName";   // ← seguir usando machineName como valor
                dropDownListLineas.DataBind();

                // (opcional) actualiza lo que guardas en cookies
                List<string> valores = dataTable.AsEnumerable()
                    .Select(row => row["machineName"] + ":" + row["LineaMachine"])
                    .Select(x => x.ToString())
                    .ToList();

                HttpCookie valoresCookie = new HttpCookie("DropdownValores", string.Join(",", valores));
                valoresCookie.Expires = DateTime.Now.AddDays(1);
                HttpContext.Current.Response.Cookies.Add(valoresCookie);
            }
            else
            {
                dropDownListLineas.Items.Add(new ListItem("Datos no disponibles", ""));
            }
        }

        if (!string.IsNullOrEmpty(dropDownListLineas.SelectedValue))
            SelectedLinea = dropDownListLineas.SelectedValue;
        else
            SelectedLinea = null;
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine("Error al cargar líneas: " + ex.Message);
    }
}


    /// <summary>
    /// Llena el combo de moldes (texto/valor: molde) con los que tuvieron lecturas
    /// en la ventana del turno para la línea seleccionada (machineName).
    /// </summary>
    public void CargarDropDownListMolde(DateTime fechaInicio, string machineName)
    {
        try
        {
            bool mismaFecha = UltimaFechaInicio.HasValue && UltimaFechaInicio.Value == fechaInicio;
            bool mismaLinea = !string.IsNullOrEmpty(UltimaLineaSeleccionada) && UltimaLineaSeleccionada == machineName;
            if (!mismaFecha || !mismaLinea)
            {
                UltimaFechaInicio = fechaInicio;
                UltimaLineaSeleccionada = machineName;

                Reportes reportes = new Reportes();
                DataTable dataTable = reportes.ObtenerListaDeMolde(fechaInicio, machineName);

                dropDownListMolde.Items.Clear();
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    dropDownListMolde.DataSource = dataTable;
                    dropDownListMolde.DataTextField = "molde";
                    dropDownListMolde.DataValueField = "molde";
                    dropDownListMolde.DataBind();

                    List<string> valores = dataTable.AsEnumerable()
                        .Select(row => row["molde"].ToString())
                        .ToList();

                    HttpCookie valoresCookie = new HttpCookie("DropdownValoresMolde", string.Join(",", valores));
                    valoresCookie.Expires = DateTime.Now.AddDays(1);
                    HttpContext.Current.Response.Cookies.Add(valoresCookie);
                }
                else
                {
                    dropDownListMolde.Items.Add(new ListItem("Datos no disponibles", ""));
                }
            }

            // Restaurar selección desde cookie si existiera
            HttpCookie seleccionCookie = HttpContext.Current.Request.Cookies["DropdownSeleccionMolde"];
            if (seleccionCookie != null)
            {
                string[] partes = (seleccionCookie.Value ?? "").Split('|');
                if (partes.Length == 2)
                {
                    SelectedMolde = partes[0];
                    machineName = partes[1];
                }
            }

            if (!string.IsNullOrEmpty(dropDownListMolde.SelectedValue))
                SelectedMolde = dropDownListMolde.SelectedValue;

            int index = dropDownListMolde.Items.IndexOf(dropDownListMolde.Items.FindByValue(SelectedMolde));
            dropDownListMolde.SelectedIndex = index != -1 ? index : 0;

            if (!string.IsNullOrEmpty(SelectedMolde) && !string.IsNullOrEmpty(machineName))
            {
                HttpCookie nuevaSeleccion = new HttpCookie("DropdownSeleccionMolde", SelectedMolde + "|" + machineName);
                nuevaSeleccion.Expires = DateTime.Now.AddDays(1);
                HttpContext.Current.Response.Cookies.Add(nuevaSeleccion);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error al cargar moldes: " + ex.Message);
        }
    }

    /// <summary>
    /// Simple: llena Turno 1 y Turno 2.
    /// </summary>
    public void CargarDropDownListTurnos()
    {
        try
        {
            dropDownListTurno.Items.Clear();
            dropDownListTurno.Items.Add(new ListItem("Turno 1", "1"));
            dropDownListTurno.Items.Add(new ListItem("Turno 2", "2"));
            dropDownListTurno.SelectedValue = "1";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error al cargar turnos: " + ex.Message);
        }
    }

    #endregion

    #region Eventos

    protected void BtnFiltrar_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void txtFechaInicio_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void dropDownListLineas_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void dropDownListTurno_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void dropDownListPlanta_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void dropDownListMoldes_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    #endregion
}
