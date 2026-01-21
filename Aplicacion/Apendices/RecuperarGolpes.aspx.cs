using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class RecuperarGolpes : System.Web.UI.Page
{
    private Plc _cPlc;

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        _cPlc = new Plc();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            InicializarPantalla();
        }
    }

    private void InicializarPantalla()
    {
        // Parámetros de URL
        string qsId = Request.QueryString["id"];
        string qsLn = Request.QueryString["ln"];
        string qsVar = Request.QueryString["variablePlc"]; // <== usa variablePlc

        long idWl = 0L;
        int varPlc = 0;
        long.TryParse(qsId, out idWl);
        int.TryParse(qsVar, out varPlc);

        // WL en badge
        lblIdWl.Text = idWl > 0 ? idWl.ToString() : "-";

        // Validación de configuración (molde / número de partes)
        bool configValida = false;
        string cavityStr = "-";
        try
        {
            if (idWl > 0)
            {
                bool esCorrecta;
                DataTable dtCfg = _cPlc.ConfiguracionCorrectaDeMoldeDeNumeroDePartes(idWl, out esCorrecta);
                configValida = esCorrecta;

                if (dtCfg != null && dtCfg.Rows.Count > 0)
                {
                    string col = dtCfg.Columns.Contains("cavity") ? "cavity" :
                                 (dtCfg.Columns.Contains("Cavity") ? "Cavity" : null);
                    if (col != null && dtCfg.Rows[0][col] != DBNull.Value)
                    {
                        cavityStr = dtCfg.Rows[0][col].ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            configValida = false;
            cavityStr = "-";
            MostrarValidacion(false, "Ocurrió un error al validar la configuración. Verifique el molde y el valor de cavity. Detalle: " + Server.HtmlEncode(ex.Message));
        }

        lblCavity.Text = cavityStr;
        hdnConfigValida.Value = configValida ? "true" : "false";

        if (configValida)
        {
            MostrarValidacion(true, "Configuración válida. Puede seleccionar los registros. Valor de cavity: " + Server.HtmlEncode(cavityStr) + ".");
        }
        else
        {
            MostrarValidacion(false, "La configuración del molde/número de partes no es correcta para la WorkList seleccionada. Verifique el molde y el valor de cavity.");
        }

        // Habilitar / deshabilitar botón Recuperar (Cancelar siempre habilitado)
        btnRecuperarSeleccionados.Enabled = configValida;

        // Aviso si falta 'variablePlc'
        if (varPlc == 0)
        {
            pnlParametrosFaltantes.Visible = true;
            QuitarClase(pnlParametrosFaltantes, "d-none");
        }

        // Cargar registros (lista)
        CargarRegistrosConError(varPlc, idWl);

        // (Opcional) Desactivar el botón si no hay datos aunque la configuración sea válida
        btnRecuperarSeleccionados.Enabled = btnRecuperarSeleccionados.Enabled && (rptErrores.Items.Count > 0);
    }

    private void CargarRegistrosConError(int variablePlc, long idWl)
    {
        try
        {
            string machineName = _cPlc.ObtenerMachineNamePorIdLinea(int.Parse(Request.QueryString["ln"] ?? "0"));
            DataTable dt = _cPlc.ObtenerRegistrosConError(machineName, variablePlc, idWl);

            rptErrores.DataSource = dt;
            rptErrores.DataBind();

            bool sinDatos = (dt == null || dt.Rows.Count == 0);
            pnlSinRegistros.Visible = sinDatos;

            if (sinDatos)
                QuitarClase(pnlSinRegistros, "d-none");
            else
                AgregarClase(pnlSinRegistros, "d-none");
        }
        catch (Exception ex)
        {
            pnlSinRegistros.Visible = true;
            QuitarClase(pnlSinRegistros, "d-none");
            pnlSinRegistros.Controls.Clear();
            pnlSinRegistros.Controls.Add(new LiteralControl("Ocurrió un error al cargar los datos: " + Server.HtmlEncode(ex.Message)));
        }
    }

    protected void btnRecuperarSeleccionados_Click(object sender, EventArgs e)
    {
        // Si la configuración no es válida, no continuar
        if (hdnConfigValida.Value != "true")
        {
            MostrarAccion(false, "No se puede recuperar: la configuración no es válida.");
            return;
        }

        string seleccionados = hdfSeleccionados.Value ?? string.Empty;
        if (seleccionados.Trim().Length == 0)
        {
            MostrarAccion(false, "No seleccionaste registros con error.");
            return;
        }

        // Parseo de IDs
        string[] parts = seleccionados.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        List<int> ids = new List<int>();
        for (int i = 0; i < parts.Length; i++)
        {
            int idParsed;
            if (int.TryParse(parts[i], out idParsed))
            {
                ids.Add(idParsed);
            }
        }

        if (ids.Count == 0)
        {
            MostrarAccion(false, "No seleccionaste registros con error.");
            return;
        }

        long idWl = 0L;
        int varPlc = 0;
        long.TryParse(Request.QueryString["id"], out idWl);
        int.TryParse(Request.QueryString["variablePlc"], out varPlc);

        try
        {
            // Actualiza a status='CORRECTO' y marca Resuelto=1; asigna idWL
            int afectados = _cPlc.MarcarRegistrosEstatus2ComoResueltosPorIds(idWl, ids);

            MostrarAccion(true, "Se actualizaron a ‘Resuelto’ los registros seleccionados. Filas afectadas: " + afectados + ".");

            // Recargar lista
            CargarRegistrosConError(varPlc, idWl);
            hdfSeleccionados.Value = string.Empty;

            btnRecuperarSeleccionados.Enabled = (rptErrores.Items.Count > 0) && (hdnConfigValida.Value == "true");
        }
        catch (Exception ex)
        {
            MostrarAccion(false, "Error al actualizar: " + Server.HtmlEncode(ex.Message));
        }
    }

    // NUEVO: marcar seleccionados como VACIO (no requiere config válida, ajusta si lo deseas)
    protected void btnGolpeVacio_Click(object sender, EventArgs e)
    {
        string seleccionados = hdfSeleccionados.Value ?? string.Empty;
        if (seleccionados.Trim().Length == 0)
        {
            MostrarAccion(false, "No seleccionaste registros para marcar como VACÍO.");
            return;
        }

        // Parseo de IDs
        string[] parts = seleccionados.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        List<int> ids = new List<int>();
        for (int i = 0; i < parts.Length; i++)
        {
            int idParsed;
            if (int.TryParse(parts[i], out idParsed))
            {
                ids.Add(idParsed);
            }
        }

        if (ids.Count == 0)
        {
            MostrarAccion(false, "No seleccionaste registros para marcar como VACÍO.");
            return;
        }

        long idWl = 0L;
        int varPlc = 0;
        long.TryParse(Request.QueryString["id"], out idWl);
        int.TryParse(Request.QueryString["variablePlc"], out varPlc);

        try
        {
            // Marca VACIO y (opcional) asocia idWL actual y Resuelto=1
            int afectados = _cPlc.MarcarRegistrosComoVacioPorIds(idWl, ids);

            MostrarAccion(true, "Se marcaron como ‘VACÍO’ los registros seleccionados. Filas afectadas: " + afectados + ".");

            // Recargar lista (deben desaparecer de los errores)
            CargarRegistrosConError(varPlc, idWl);
            hdfSeleccionados.Value = string.Empty;
        }
        catch (Exception ex)
        {
            MostrarAccion(false, "Error al marcar como VACÍO: " + Server.HtmlEncode(ex.Message));
        }
    }

    protected void btnRegresarPrincipal_Click(object sender, EventArgs e)
    {
        // Redirige a Principal.aspx?id={id}&ln={ln}
        string id = Request.QueryString["id"] ?? string.Empty;
        string ln = Request.QueryString["ln"] ?? string.Empty;

        string url = "../Principal.aspx?id=" + id + "&ln=" + ln;
        Response.Redirect(url, false);
    }

    private void MostrarValidacion(bool exito, string mensaje)
    {
        pnlValidacion.Visible = true;

        RemoverAlertClasses(pnlValidacion);
        AgregarClase(pnlValidacion, exito ? "alert-success" : "alert-danger");
        QuitarClase(pnlValidacion, "d-none");

        litValidacion.Text = mensaje;
    }

    private void MostrarAccion(bool exito, string mensaje)
    {
        pnlAccion.Visible = true;

        RemoverAlertClasses(pnlAccion);
        AgregarClase(pnlAccion, exito ? "alert-success" : "alert-danger");
        QuitarClase(pnlAccion, "d-none");

        litAccion.Text = mensaje;
    }

    // Helpers CSS
    private void QuitarClase(Control ctrl, string clase)
    {
        string cls = null;
        WebControl wc = ctrl as WebControl;
        HtmlControl hc = ctrl as HtmlControl;

        if (wc != null)
        {
            cls = wc.CssClass;
        }
        else if (hc != null)
        {
            cls = hc.Attributes["class"];
        }
        else
        {
            return;
        }

        string nuevo = cls;
        if (!string.IsNullOrEmpty(cls))
        {
            nuevo = (" " + cls + " ").Replace(" " + clase + " ", " ").Trim();
        }
        else
        {
            nuevo = string.Empty;
        }

        if (wc != null)
            wc.CssClass = nuevo;
        else
            hc.Attributes["class"] = nuevo;
    }

    private void AgregarClase(Control ctrl, string clase)
    {
        string cls = null;
        WebControl wc = ctrl as WebControl;
        HtmlControl hc = ctrl as HtmlControl;

        if (wc != null)
        {
            cls = wc.CssClass;
        }
        else if (hc != null)
        {
            cls = hc.Attributes["class"];
        }
        else
        {
            return;
        }

        string nuevo;
        if (string.IsNullOrEmpty(cls))
        {
            nuevo = clase;
        }
        else
        {
            nuevo = cls.Contains(clase) ? cls : (cls + " " + clase);
        }

        if (wc != null)
            wc.CssClass = nuevo;
        else
            hc.Attributes["class"] = nuevo;
    }

    private void RemoverAlertClasses(Control ctrl)
    {
        QuitarClase(ctrl, "alert-primary");
        QuitarClase(ctrl, "alert-secondary");
        QuitarClase(ctrl, "alert-success");
        QuitarClase(ctrl, "alert-danger");
        QuitarClase(ctrl, "alert-warning");
        QuitarClase(ctrl, "alert-info");
        QuitarClase(ctrl, "alert-light");
        QuitarClase(ctrl, "alert-dark");
        AgregarClase(ctrl, "alert");
    }
}
