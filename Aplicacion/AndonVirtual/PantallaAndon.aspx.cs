using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PantallaAndon : System.Web.UI.Page
{
    // ==========================================
    // SERVICIOS Y CLASES DE NEGOCIO
    // ==========================================
    private Perfil _perfilService;
    private TiempoMuertoLog _cTiempoMuertoLog;
    private Usuario _cUsuario;
    private TiempoMuerto _cTiempoMuerto;

    // ==========================================
    // CONFIGURACIÓN TORRETA (HARDWARE)
    // ==========================================
    // [NOTA] Idealmente mover a Web.Config para evitar recompilación al cambiar IP
    private const string TORRETA_IP = "10.213.3.120";
    private const int TORRETA_SPORT = 3;
    private const bool TORRETA_MSB = true;
    private const bool TORRETA_SOLO_PDOUT = false;

    // ==========================================
    // ESTADO DE LA PÁGINA (VIEWSTATE)
    // ==========================================
    private int UsuarioAutenticadoId
    {
        get { object o = ViewState["UsuarioAutenticadoId"]; return (o == null) ? 0 : (int)o; }
        set { ViewState["UsuarioAutenticadoId"] = value; }
    }

    private int CodigoSeleccionado
    {
        get { object o = ViewState["CodigoSeleccionado"]; return (o == null) ? 0 : (int)o; }
        set { ViewState["CodigoSeleccionado"] = value; }
    }

    private int ToleranciaMinSeleccionada
    {
        get { object o = ViewState["ToleranciaMinSeleccionada"]; return (o == null) ? 0 : (int)o; }
        set { ViewState["ToleranciaMinSeleccionada"] = value; }
    }

    // ==========================================
    // CICLO DE VIDA DE LA PÁGINA
    // ==========================================

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        // Inicialización de objetos de negocio
        _perfilService = new Perfil();
        _cTiempoMuertoLog = new TiempoMuertoLog();
        _cUsuario = new Usuario();
        _cTiempoMuerto = new TiempoMuerto();

        // Suscripción manual a eventos si el control existe (para QR)
        if (txtQr != null)
        {
            txtQr.AutoPostBack = true;
            txtQr.TextChanged += txtQr_TextChanged;
        }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            // 1. OBTENER ESTADO DEL PARO SIEMPRE
            // Esto es crucial para que el reloj JS funcione incluso tras un PostBack (ej. error de pass)
            int idLinea = GetIntQS("idLinea");
            
            DateTime fechaInicial;
            int idTmLog;
            bool abierto = _cTiempoMuertoLog.ObtenerUltimoTiempoMuertoSinFechaFinal(idLinea, out fechaInicial, out idTmLog);

            // [SOLUCIÓN BUG RELOJ] Llenar HiddenField en cada carga si está abierto
            if (abierto)
            {
                hfHoraInicioServer.Value = fechaInicial.ToString("yyyy-MM-dd HH:mm:ss");
            }

            // 2. LÓGICA DE PRIMERA CARGA
            if (!IsPostBack)
            {
                int idWorkList = GetIntQS("idWorkList");
                
                string tmParam = (Request.QueryString["idTiempoMuerto"] ?? "NULL").Trim();
                bool esControlado = tmParam.Equals("NULL", StringComparison.OrdinalIgnoreCase);
                int idTiempoMuertoCat = esControlado ? 0 : SafeParseInt(tmParam);

                // Si no había paro abierto, lo iniciamos ahora
                if (!abierto)
                {
                    int idUsuarioInicial = ObtenerUsuarioPorCookie();
                    int turnoActual = ObtenerTurnoActual();

                    idTmLog = _cTiempoMuertoLog.IniciarTiempoMuerto(
                        pIdWl: idWorkList,
                        pIdLinea: idLinea,
                        pIdUsuarioInicial: idUsuarioInicial,
                        pIdTiempoMuerto: esControlado ? 0 : idTiempoMuertoCat,
                        pTurno: turnoActual
                    );
                    
                    fechaInicial = DateTime.Now;
                    
                    // Actualizamos HF inmediatamente para el JS
                    hfHoraInicioServer.Value = fechaInicial.ToString("yyyy-MM-dd HH:mm:ss");
                }

                // Variable Legacy (opcional)
                RegistrarBootVarString("HORA_INICIO", fechaInicial.ToString("yyyy-MM-dd HH:mm:ss"));

                if (esControlado)
                {
                    MostrarOpcionesControlados();
                    pnlLoginFinalizar.Visible = false;
                }
                else
                {
                    pnlControlados.Visible = false;
                    pnlSeleccionControlado.Visible = false;
                    pnlNoControlados.Visible = false;
                    
                    // Mostrar Auth inicial con mensaje default
                    MostrarMensaje("Tiempo muerto NO CONTROLADO. Autentíquese para continuar.", false);
                    ConfigurarAutenticacionSegunLinea(true);
                }
            }
        }
        catch (Exception ex)
        {
            // Manejo de error catastrófico al cargar (ej. BD caída)
            pnlControlados.Visible = false;
            pnlLoginFinalizar.Visible = false;
            MostrarMensaje("Error de sistema al iniciar: " + ex.Message, true);
        }
    }

    // ==========================================
    // HELPERS Y UTILIDADES
    // ==========================================

    private int GetIntQS(string key)
    {
        int v;
        // Fix C# 5: Variable declarada fuera
        return int.TryParse(Request.QueryString[key], out v) ? v : 0;
    }

    private int SafeParseInt(string s)
    {
        int v;
        return int.TryParse(s, out v) ? v : 0;
    }
    
    private bool EsControladoQS()
    {
        string tmParam = (Request.QueryString["idTiempoMuerto"] ?? "NULL").Trim();
        return tmParam.Equals("NULL", StringComparison.OrdinalIgnoreCase);
    }

    private void MostrarMensaje(string texto, bool esError)
    {
        lblMensaje.Text = texto;
        pnlMensaje.Visible = true;
        pnlMensaje.CssClass = esError ? "alert-andon alert-andon-error" : "alert-andon alert-andon-info";
    }

    private int ObtenerUsuarioPorCookie()
    {
        try
        {
            HttpCookie c = Request.Cookies["app"];
            if (c == null || string.IsNullOrWhiteSpace(c.Value)) return 0;

            // Fix C# 5
            int idDirect;
            if (c.HasKeys && int.TryParse(c["id"], out idDirect))
                return idDirect;

            string decoded = HttpUtility.UrlDecode(c.Value);
            var values = HttpUtility.ParseQueryString(decoded);
            
            // Fix C# 5
            int idParsed;
            if (values["id"] != null && int.TryParse(values["id"], out idParsed))
                return idParsed;

            return 0;
        }
        catch { return 0; }
    }

    private int ObtenerTurnoActual()
    {
        int h = DateTime.Now.Hour;
        if (h >= 6 && h < 14) return 1;
        if (h >= 14 && h < 22) return 2;
        return 3;
    }

    // ==========================================
    // LOGICA DE CARGA DE DATOS (CONTROLADOS / NO CONTROLADOS)
    // ==========================================

    private void MostrarOpcionesControlados()
    {
        DataTable dt = _cTiempoMuertoLog.ObtenerTiemposMuertosControlados();

        // Validación bloqueante
        if (dt == null || dt.Rows.Count == 0)
        {
            pnlControlados.Visible = false;
            pnlSeleccionControlado.Visible = false;
            pnlNoControlados.Visible = false;

            MostrarMensaje("Este Tiempo Muerto no cuenta con códigos asignados.", true);
            return;
        }

        MostrarMensaje("Seleccione un código de tiempo muerto (CONTROLADO).", false);

        pnlControlados.Visible = true;
        pnlSeleccionControlado.Visible = false;
        pnlNoControlados.Visible = false;
        
        rptControlados.DataSource = dt;
        rptControlados.DataBind();
    }

    private void MostrarOpcionesNoControlados(int idUsuario)
    {
        if (idUsuario <= 0)
        {
            MostrarMensaje("Error: Usuario autenticado pero sin perfil válido. Intente de nuevo.", true);
            ConfigurarAutenticacionSegunLinea(false); // No borrar mensaje de error
            return;
        }

        // [MEJORA] Obtener nombre del Departamento del Tiempo Muerto
        try
        {
            string tmParam = Request.QueryString["idTiempoMuerto"];
            if (!string.IsNullOrEmpty(tmParam))
            {
                int idTmCat = SafeParseInt(tmParam);
                if (idTmCat > 0)
                {
                    _cTiempoMuerto.id = idTmCat;
                    _cTiempoMuerto.GetTiempoMuertoById(); // Esto llena .descripcion con el nombre del Depto (JOIN)
                    
                    // Usamos .descripcion que contiene el nombre (ej. "Calidad")
                    lblNombreDepartamento.Text = _cTiempoMuerto.descripcion; 
                }
            }
        }
        catch 
        { 
            lblNombreDepartamento.Text = ""; 
        }

        DataTable dt = _cTiempoMuertoLog.ObtenerTiemposMuertosNoControladosPorUsuario(idUsuario);

        // [VALIDACIÓN NO BLOQUEANTE]
        // Si no hay códigos, mostramos error Y reactivamos la autenticación para permitir reintentos.
        if (dt == null || dt.Rows.Count == 0)
        {
            pnlNoControlados.Visible = false;
            
            MostrarMensaje("El usuario autenticado no tiene códigos asignados para este Tiempo Muerto.", true);
            
            // Reactivar Auth pasando false para NO sobrescribir el mensaje de error anterior
            ConfigurarAutenticacionSegunLinea(false); 
            return;
        }

        MostrarMensaje("Seleccione un código NO CONTROLADO para finalizar.", false);

        pnlNoControlados.Visible = true;
        rptNoControlados.DataSource = dt;
        rptNoControlados.DataBind();
    }

    // ==========================================
    // NAVEGACIÓN Y CÁLCULOS
    // ==========================================

    private void RedirigirAPrincipal()
    {
        int idLinea = GetIntQS("idLinea");
        int idWorkList = GetIntQS("idWorkList");
        Response.Redirect(string.Format("../Principal.aspx?id={0}&ln={1}", idWorkList, idLinea), false);
    }

    private static int MinutosTranscurridos(DateTime inicio, DateTime ahoraLocal)
    {
        TimeSpan diff = ahoraLocal - inicio;
        if (diff.TotalMinutes < 0) return 0;
        return (int)Math.Floor(diff.TotalMinutes);
    }

    // ==========================================
    // HELPERS JAVASCRIPT / CLIENT SIDE
    // ==========================================

    private void ClientToggle(Control c, bool show)
    {
        if (c == null) return;
        string js = "try{var el=document.getElementById('" + c.ClientID + "'); if(el){ " +
                    (show ? "el.classList.remove('d-none');" : "el.classList.add('d-none');") +
                    "}}catch(e){}";
        ScriptManager.RegisterStartupScript(this, GetType(), "tog_" + c.ClientID + "_" + Guid.NewGuid().ToString("N"), js, true);
    }

    private void ClientCall(string jsBody, string keyPrefix)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), keyPrefix + "_" + Guid.NewGuid().ToString("N"), jsBody, true);
    }

    private void RegistrarBootVarString(string nombre, string valor)
    {
        string safeValue = (valor ?? string.Empty).Replace("\\", "\\\\").Replace("'", "\\'");
        string scriptBody = "window." + nombre + "='" + safeValue + "';";
        ScriptManager.RegisterStartupScript(this, GetType(), "boot_" + nombre, scriptBody, true);
    }

    private void RegistrarBootVarNumber(string nombre, int valor)
    {
        string scriptBody = "window." + nombre + "=" + valor + ";";
        ScriptManager.RegisterStartupScript(this, GetType(), "boot_" + nombre, scriptBody, true);
    }

    private void FocusLoginUsuario()
    {
        ClientCall("setTimeout(function(){var el=document.getElementById('" + txtUsuario.ClientID + "'); if(el){ el.focus(); el.select();}},150);", "focLog");
    }

    private void FocusQrTextbox()
    {
        ClientCall("focusQrField('" + txtQr.ClientID + "');", "focQr");
    }

    private string AgregarClase(string clases, string clase)
    {
        string c = (clases ?? string.Empty);
        if (c.IndexOf(clase, StringComparison.OrdinalIgnoreCase) >= 0) return c;
        return (c.Length == 0) ? clase : (c + " " + clase);
    }

    private string QuitarClase(string clases, string clase)
    {
        string c = (clases ?? string.Empty);
        if (c.Length == 0) return c;
        string[] parts = c.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        foreach (string p in parts)
        {
            if (!string.Equals(p, clase, StringComparison.OrdinalIgnoreCase))
                sb.Append(p + " ");
        }
        return sb.ToString().Trim();
    }

    // ==========================================
    // LÓGICA DE AUTENTICACIÓN
    // ==========================================

    private void OcultarTodosLosMetodos()
    {
        grpAuthQR.Attributes["class"] = AgregarClase(grpAuthQR.Attributes["class"], "d-none");
        grpAuthHuella.Attributes["class"] = AgregarClase(grpAuthHuella.Attributes["class"], "d-none");
        
        ClientToggle(grpAuthQR, false);
        ClientToggle(grpAuthHuella, false);

        pnlLoginFinalizar.Visible = false;
        pnlAuthUsuarioPass.Visible = false;

        tmHuella.Enabled = false;
    }

    private void MostrarQR()
    {
        OcultarTodosLosMetodos();
        
        grpAuthQR.Attributes["class"] = QuitarClase(grpAuthQR.Attributes["class"], "d-none");
        ClientToggle(grpAuthQR, true);

        if (txtQr != null)
        {
            txtQr.AutoPostBack = true;
            txtQr.Style["background-color"] = "transparent"; 
            txtQr.Style["color"] = "transparent";
            txtQr.Style["border"] = "none";
            txtQr.Style["box-shadow"] = "none";
            txtQr.Style["caret-color"] = "transparent";

            txtQr.Attributes["onkeydown"] = "if(event.key==='Enter'||event.keyCode===13){event.preventDefault(); setTimeout(function(){__doPostBack('" + txtQr.UniqueID + "','');}, 30);}";
            txtQr.Attributes["onblur"] = "setTimeout(function(){__doPostBack('" + txtQr.UniqueID + "','');}, 30);";
        }

        FocusQrTextbox();
        ClientCall("setTimeout(function(){ setupQrMirror(); }, 300);", "setup_qr_ui");
    }

    private void MostrarHuella()
    {
        try
        {
            int idLinea = GetIntQS("idLinea");
            TiempoMuertoLog.RegistrarAccesoHuellaCalidad(idLinea, "Calidad");
        }
        catch { }

        OcultarTodosLosMetodos();

        grpAuthHuella.Attributes["class"] = QuitarClase(grpAuthHuella.Attributes["class"], "d-none");
        ClientToggle(grpAuthHuella, true);

        tmHuella.Interval = 3000;
        tmHuella.Enabled = true;

        ClientCall("setTimeout(function(){ try{window.location.assign('appurl2://algo');}catch(e){} }, 200);", "huella_launch");
    }

    private void MostrarUsuarioYPass()
    {
        OcultarTodosLosMetodos();
        pnlLoginFinalizar.Visible = true;
        pnlAuthUsuarioPass.Visible = true;
        FocusLoginUsuario();
    }

    // [IMPORTANTE] Parámetro opcional para controlar si se muestra el mensaje default
    private void ConfigurarAutenticacionSegunLinea(bool mostrarMensajeDefault = true)
    {
        OcultarTodosLosMetodos();

        int idLinea = GetIntQS("idLinea");
        string metodo = _cTiempoMuertoLog.ObtenerMetodoAutenticacionPorId(idLinea);
        hfAuthMethod.Value = metodo;

        RegistrarBootVarString("AUTH_METHOD", metodo);

        if (string.Equals(metodo, "HUELLA", StringComparison.OrdinalIgnoreCase))
        {
            MostrarHuella();
            if (mostrarMensajeDefault) MostrarMensaje("Coloque su dedo en el lector.", false);
        }
        else if (string.Equals(metodo, "QR", StringComparison.OrdinalIgnoreCase))
        {
            MostrarQR();
            if (mostrarMensajeDefault) MostrarMensaje("Escanee su identificador.", false);
        }
        else
        {
            MostrarUsuarioYPass();
            if (mostrarMensajeDefault) MostrarMensaje("Ingrese usuario y contraseña.", false);
        }

        upTm.Update();
    }

    // ==========================================
    // EVENT HANDLERS
    // ==========================================

    protected void rptControlados_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "SelectControlado")
        {
            string[] parts = (e.CommandArgument ?? "").ToString().Split('|');
            if (parts.Length >= 3)
            {
                int idCodigo = SafeParseInt(parts[0]);
                string codigo = parts[1];
                string descripcion = parts[2];

                int idLinea = GetIntQS("idLinea");
                DateTime fi; int idTmLog;
                
                if (_cTiempoMuertoLog.ObtenerUltimoTiempoMuertoSinFechaFinal(idLinea, out fi, out idTmLog))
                {
                    int idUsuario = ObtenerUsuarioPorCookie();
                    _cTiempoMuertoLog.ActualizarUsuarioInicialYCodigo(idTmLog, idUsuario, idCodigo);

                    CodigoSeleccionado = idCodigo;
                    var cod = _cTiempoMuertoLog.ObtenerCodigoPorId(idCodigo);
                    
                    // [CORRECCIÓN CS1061 y CS0019]
                    // Usamos 'toleranciaMin' (minúscula) y asumimos que es 'int' (no nullable)
                    int tol = (cod != null) ? cod.toleranciaMin : 0;
                    
                    ToleranciaMinSeleccionada = tol;
                    RegistrarBootVarNumber("TOL_MIN", tol);

                    pnlControlados.Visible = false;
                    pnlSeleccionControlado.Visible = true;
                    pnlLoginFinalizar.Visible = false;

                    lblCodigoSel.Text = codigo;
                    lblDescSel.Text = descripcion;

                    divReanudarTm.Visible = true;

                    MostrarMensaje("Presione “Reanudar Tiempo Muerto”.", false);
                    upTm.Update();
                }
                else
                {
                    MostrarMensaje("No se encontró un tiempo muerto abierto para la línea.", true);
                    upTm.Update();
                }
            }
        }
    }

    protected void btnReanudarTm_Click(object sender, EventArgs e)
    {
        if (CodigoSeleccionado <= 0)
        {
            MostrarMensaje("Seleccione primero un código CONTROLADO.", true);
            pnlLoginFinalizar.Visible = false;
            MostrarOpcionesControlados();
            upTm.Update();
            return;
        }

        int idLinea = GetIntQS("idLinea");
        DateTime fi; int idTmLog;
        if (!_cTiempoMuertoLog.ObtenerUltimoTiempoMuertoSinFechaFinal(idLinea, out fi, out idTmLog))
        {
            MostrarMensaje("No hay un tiempo muerto abierto para reanudar.", true);
            upTm.Update();
            return;
        }

        int tolMin = ToleranciaMinSeleccionada;
        if (tolMin < 0) tolMin = 0;

        int minsTrans = MinutosTranscurridos(fi, DateTime.Now);

        if (minsTrans <= tolMin)
        {
            int idUsuarioFinal = ObtenerUsuarioPorCookie();
            _cTiempoMuertoLog.FinalizarTiempoMuerto(idTmLog, idUsuarioFinal, CodigoSeleccionado);
            RedirigirAPrincipal();
            return;
        }

        divReanudarTm.Visible = false;
        
        // No borrar este mensaje con el mensaje default de Auth
        MostrarMensaje("Tiempo de tolerancia excedido. Se requiere autorización.", false);
        ConfigurarAutenticacionSegunLinea(false);
    }

    protected void btnAcceder_Click(object sender, EventArgs e)
    {
        Page.Validate("vgLogin");
        if (!Page.IsValid) return;

        string usuario = (txtUsuario.Text ?? string.Empty).Trim();
        string pass = (txtPass.Text ?? string.Empty);

        try
        {
            DataTable dt = _cTiempoMuertoLog.ObtenerUsuarioActivoPorCredencialesYPerfil(usuario, pass);
            if (dt == null || dt.Rows.Count == 0)
            {
                lblErrorLogin.Text = "Credenciales incorrectas o sin perfil.";
                lblErrorLogin.Visible = true;
                upTm.Update();
                return;
            }

            lblErrorLogin.Visible = false;
            
            // Fix C# 5: Declarar fuera
            int idUsuarioAut;
            int.TryParse(dt.Rows[0]["ID"].ToString(), out idUsuarioAut);

            ProcesarDesbloqueoTrasAutenticacion(idUsuarioAut);
        }
        catch (Exception ex)
        {
            lblErrorLogin.Text = "Error: " + ex.Message;
            lblErrorLogin.Visible = true;
            upTm.Update();
        }
    }

    protected void rptNoControlados_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        if (e.CommandName == "SelectNoControlado")
        {
            string[] parts = (e.CommandArgument ?? "").ToString().Split('|');
            if (parts.Length >= 1)
            {
                int idCodigo = SafeParseInt(parts[0]);
                int idLinea = GetIntQS("idLinea");
                DateTime fi; int idTmLog;
                
                if (_cTiempoMuertoLog.ObtenerUltimoTiempoMuertoSinFechaFinal(idLinea, out fi, out idTmLog))
                {
                    if (UsuarioAutenticadoId <= 0)
                    {
                        MostrarMensaje("Para finalizar, autentícate primero.", true);
                        ConfigurarAutenticacionSegunLinea(false);
                        upTm.Update();
                        return;
                    }

                    _cTiempoMuertoLog.FinalizarTiempoMuerto(idTmLog, UsuarioAutenticadoId, idCodigo);
                    RedirigirAPrincipal();
                }
                else
                {
                    MostrarMensaje("No se encontró un tiempo muerto abierto.", true);
                    upTm.Update();
                }
            }
        }
    }

    // ==========================================
    // QR Y HUELLA (HANDLERS)
    // ==========================================

    protected void btnQrAceptar_Click(object sender, EventArgs e)
    {
        string qr = ObtenerQrDesdeRequest();
        ValidarQrYProcesar(qr);
    }

    protected void txtQr_TextChanged(object sender, EventArgs e)
    {
        string qr = ObtenerQrDesdeRequest();
        ValidarQrYProcesar(qr);
    }

    private string ObtenerQrDesdeRequest()
    {
        try
        {
            string posted = Request[txtQr.UniqueID];
            if (posted != null) return posted.Trim();
        }
        catch { }
        return (txtQr.Text ?? string.Empty).Trim();
    }

    private void ValidarQrYProcesar(string qr)
    {
        if (string.IsNullOrWhiteSpace(qr))
        {
            MostrarMensaje("Lectura vacía o QR inválido.", true);
            txtQr.Text = string.Empty;
            FocusQrTextbox();
            upTm.Update();
            return;
        }

        try
        {
            DataTable dt = _cTiempoMuertoLog.ObtenerUsuarioActivoPorQRyPerfil(qr);
            if (dt == null || dt.Rows.Count == 0)
            {
                MostrarMensaje("QR no reconocido o sin permisos.", true);
                txtQr.Text = string.Empty;
                FocusQrTextbox();
                upTm.Update();
                return;
            }

            // Fix C# 5
            int idUsuarioAut;
            int.TryParse(dt.Rows[0]["ID"].ToString(), out idUsuarioAut);

            txtQr.Text = string.Empty;
            ClientToggle(grpAuthQR, false);
            pnlMensaje.Visible = false; 

            ProcesarDesbloqueoTrasAutenticacion(idUsuarioAut);
        }
        catch (Exception ex)
        {
            MostrarMensaje("Error técnico: " + ex.Message, true);
            upTm.Update();
        }
    }

    protected void tmHuella_Tick(object sender, EventArgs e)
    {
        if (!grpAuthHuella.Visible && !tmHuella.Enabled) 
        {
            tmHuella.Enabled = false;
            return;
        }
        try
        {
            int lnId = GetIntQS("idLinea");
            int usuario = TiempoMuertoLog.GetUsuarioActivoHuella(lnId, "Calidad");
            if (usuario > 0)
            {
                tmHuella.Enabled = false;
                try { TiempoMuertoLog.SetNoActivoLoginHuella(lnId, "Calidad"); } catch { }

                ClientToggle(grpAuthHuella, false);
                ProcesarDesbloqueoTrasAutenticacion(usuario);
            }
        }
        catch (Exception ex)
        {
            MostrarMensaje("Error en lectura de huella: " + ex.Message, true);
            upTm.Update();
        }
    }

    // ==========================================
    // LÓGICA FINAL Y TORRETA
    // ==========================================

    private void ProcesarDesbloqueoTrasAutenticacion(int idUsuarioAut)
    {
        UsuarioAutenticadoId = idUsuarioAut;

        int idLinea = GetIntQS("idLinea");
        DateTime fi; int idTmLog;
        
        if (!_cTiempoMuertoLog.ObtenerUltimoTiempoMuertoSinFechaFinal(idLinea, out fi, out idTmLog))
        {
            MostrarMensaje("No hay un tiempo muerto abierto para reanudar.", true);
            upTm.Update();
            return;
        }

        // Limpiar paneles Auth
        ClientToggle(grpAuthQR, false);
        ClientToggle(grpAuthHuella, false);
        pnlLoginFinalizar.Visible = false;
        pnlAuthUsuarioPass.Visible = false;
        tmHuella.Enabled = false;

        bool esControlado = EsControladoQS();

        if (esControlado)
        {
            if (CodigoSeleccionado <= 0)
            {
                MostrarMensaje("La sesión expiró o se perdió la selección. Por favor seleccione el código nuevamente.", true);
                pnlLoginFinalizar.Visible = false;
                MostrarOpcionesControlados();
                upTm.Update();
                return;
            }

            _cTiempoMuertoLog.FinalizarTiempoMuerto(idTmLog, idUsuarioAut, CodigoSeleccionado);
            RedirigirAPrincipal();
        }
        else
        {
            if (!pnlNoControlados.Visible)
            {
                pnlLoginFinalizar.Visible = false;
                MostrarOpcionesNoControlados(idUsuarioAut);
                upTm.Update();
                return;
            }
            
            pnlLoginFinalizar.Visible = false;
            upTm.Update();
        }
    }

    private void AplicarColorTorretaInicial(bool esControlado, int idTiempoMuertoCat)
    {
        try
        {
            string colorNombre;
            if (esControlado)
            {
                colorNombre = "Azul";
            }
            else
            {
                var tm = new TiempoMuerto();
                tm.id = idTiempoMuertoCat;
                tm.GetTiempoMuertoById();
                colorNombre = tm.color;
                if (string.IsNullOrWhiteSpace(colorNombre)) colorNombre = "Azul";
            }

            TorretaIOLink.EstablecerTorreCompletaPorNombreEspanolExacto(
                ip: TORRETA_IP,
                sPort: TORRETA_SPORT,
                msbPrimero: TORRETA_MSB,
                nombreExacto: colorNombre,
                soloPDOut: TORRETA_SOLO_PDOUT
            );
        }
        catch { }
    }

    private void ApagarTorreta()
    {
        try
        {
            TorretaIOLink.ApagarTorre(TORRETA_IP, TORRETA_SPORT, TORRETA_MSB);
        }
        catch { }
    }
}