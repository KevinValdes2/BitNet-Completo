<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/AndonVirtual/Andon.master" AutoEventWireup="true" CodeFile="PantallaAndon.aspx.cs" Inherits="PantallaAndon" %>

<asp:Content ID="ContentStyles" ContentPlaceHolderID="StylesPlaceHolder" runat="server">
    <style>
        /* =========================================
           VARIABLES Y ESTILOS BASE
           ========================================= */
        :root {
            --primary: #3a86ff;
            --body-bg: #edf0f6;
            --border: #dee2e6;
            --success-light: #f0fff4;
            --success-border: #2dc653;
            --danger-color: #e63946;
        }

        body {
            background-color: var(--body-bg);
            font-family: 'Segoe UI', sans-serif;
        }

        /* Tipografía gigante para el Andon */
        .reloj-grande {
            padding:1rem;
            font-size: 10rem;
            font-weight: 700;
            line-height: 1;
        }
        .fs-titulo { font-size: 8rem; font-weight: 700; }
        .fs-sub { font-size: 2rem; }

        /* =========================================
           INPUT QR "INVISIBLE" (ESPEJO)
           ========================================= */
        /* El input real es invisible pero recibe el foco y el texto del lector */
        .qr-input-real {
            position: absolute;
            opacity: 0;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            cursor: text;
            z-index: 10;
        }

        /* El display bonito que ve el usuario */
        .qr-display-fake {
            min-width: 300px;
            padding: 15px 20px;
            background-color: #ffffff;
            border: 2px dashed var(--primary);
            border-radius: 10px;
            font-family: 'Consolas', 'Courier New', monospace;
            font-size: 1.5rem;
            color: #333;
            text-align: center;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            transition: all 0.2s ease-in-out;
        }

        /* Feedback visual cuando el input oculto tiene foco (Listo para leer) */
        .qr-input-real:focus + .qr-display-fake {
            border-color: var(--success-border);
            border-style: solid;
            background-color: var(--success-light);
            box-shadow: 0 0 15px rgba(45, 198, 83, 0.3);
            transform: scale(1.02);
        }

        /* =========================================
           ALERTAS Y MENSAJES
           ========================================= */
        .alert-andon {
            font-size: 1.5rem;
            font-weight: 600;
            padding: 1rem 0;
            border-radius: 1rem;
            border-left: 10px solid;
            text-align: center;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            margin-bottom: 1.5rem;
        }
        .alert-andon-error { background-color: #ffe5e5; color: #d8000c; border-color: #d8000c; }
        .alert-andon-info { background-color: #e7f3fe; color: #0c5460; border-color: #0c5460; }

        /* =========================================
           TARJETAS DE CÓDIGOS
           ========================================= */
        .card-code {
            transition: transform 0.2s ease, box-shadow 0.2s ease;
            cursor: pointer;
            border: 1px solid var(--border);
        }

        .card-code:hover {
            transform: translateY(-5px);
            box-shadow: 0 0.5rem 1rem rgba(0, 0, 0, 0.15) !important;
            border-color: var(--primary);
        }
    </style>
</asp:Content>

<asp:Content ID="ContentBody" ContentPlaceHolderID="ContentPlaceHolderMPR" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="container-fluid px-4">
        
        <div class="row align-items-center gy-2 py-2">
            <div class="col-3">
                <div class="d-flex align-items-center gap-5 flex-nowrap">
                    <img runat="server" id="imgLogoSistema" src="~/images/logobitnet2.png" alt="Logo Sistema" class="img-fluid" style="max-height: 84px;" />
                    <img runat="server" id="imgLogoEmpresa" src="/Linea/img/logoEmpresa.png" alt="Logo Empresa" class="img-fluid" style="max-height: 28px;" />
                </div>
            </div>
            <div class="col-6 text-center">
                <h1 class="fs-titulo text-uppercase text-dark mb-0">UBE 2750-RH</h1>
            </div>
            <div class="col-3 text-end">
                <span id="fechaHoraActual" class="fw-semibold fs-1">--/--/---- --:--:--</span>
            </div>
        </div>

        <div class="row">
            <div class="col-12 d-flex flex-column align-items-center justify-content-center text-center">

                <div class="fs-sub mb-2 text-muted">Tiempo en paro</div>
                <div class="reloj-grande text-danger" id="contadorParo">--:--:--</div>

                <div class="w-100">
                    <asp:UpdatePanel ID="upTm" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
                        <ContentTemplate>
                            
                            <asp:HiddenField ID="hfHoraInicioServer" runat="server" />

                            <asp:Timer ID="tmHuella" runat="server" Interval="3000" Enabled="false" OnTick="tmHuella_Tick" />
                            
                            <asp:Literal ID="litBoot" runat="server" />
                            <asp:HiddenField ID="hfAuthMethod" runat="server" />

                            <div class="row justify-content-center w-100 mb-3">
                                <div class="col-6">
                                    <asp:Panel ID="pnlMensaje" runat="server" Visible="false" CssClass="alert-andon alert-andon-info">
                                        <i class="fa fa-info-circle me-2"></i>
                                        <asp:Label ID="lblMensaje" runat="server" Text=""></asp:Label>
                                    </asp:Panel>
                                </div>
                            </div>

                            <asp:Panel ID="pnlControlados" runat="server" Visible="false" CssClass="w-100 animate__animated animate__fadeIn">
                                <div class="container px-0 pb-5">
                                    <div class="text-center mb-4">
                                        <h3 class="fw-bold text-dark mb-1">Seleccione Código</h3>
                                        <span class="badge bg-danger rounded-pill px-3">CONTROLADO</span>
                                    </div>

                                    <div class="row row-cols-2 row-cols-lg-4 row-cols-xl-5 g-3 justify-content-center">
                                        <asp:Repeater ID="rptControlados" runat="server" OnItemCommand="rptControlados_ItemCommand">
                                            <ItemTemplate>
                                                <div class="col">
                                                    <asp:LinkButton runat="server" CssClass="text-decoration-none text-reset h-100 d-block"
                                                        CommandName="SelectControlado"
                                                        CommandArgument='<%# Eval("id") + "|" + Eval("codigo") + "|" + Eval("descripcion") %>'>
                                                        
                                                        <div class="card h-100 border-0 shadow-sm card-code bg-white">
                                                            <div class="card-body d-flex align-items-center justify-content-center p-3">
                                                                <h2 class="fw-bold text-dark mb-0 text-truncate w-100" title='<%# Eval("codigo") %>'>
                                                                    <%# Eval("codigo") %>
                                                                </h2>
                                                            </div>
                                                        </div>

                                                    </asp:LinkButton>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlSeleccionControlado" runat="server" Visible="false" CssClass="mt-3 w-100">
                                <div class="col-3 mx-auto justify-content-center">
                                    <div class="alert alert-info text-center mb-2 shadow-sm">
                                        <strong>Seleccionado:</strong>
                                        <asp:Label ID="lblCodigoSel" runat="server" CssClass="fw-bold fs-4 ms-2"></asp:Label>
                                        <asp:Label ID="lblDescSel" runat="server" Visible="false"></asp:Label>
                                    </div>
                                    <div id="divReanudarTm" runat="server" class="col-12 mx-auto mt-4 text-center">
                                        <asp:Button ID="btnReanudarTm" runat="server" Text="Reanudar Tiempo Muerto"
                                            CssClass="btn btn-success btn-lg fw-bold px-5 py-3 shadow" CausesValidation="false"
                                            OnClick="btnReanudarTm_Click" />
                                    </div>
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlNoControlados" runat="server" Visible="false" CssClass="w-100 animate__animated animate__fadeIn">
                                <div class="container px-0 pb-5">
                                <div class="text-center mb-4">
                                    <h3 class="fw-bold text-dark mb-1">Seleccione Código</h3>
                                    <div class="d-flex align-items-center justify-content-center gap-2 mt-2">
                                        <span class="badge bg-secondary rounded-pill px-3">NO CONTROLADO</span>
                                        
                                        <span class="badge bg-primary rounded-pill px-3 shadow-sm">
                                            <asp:Label ID="lblNombreDepartamento" runat="server"></asp:Label>
                                        </span>
                                    </div>
                                </div>

                                    <div class="row row-cols-2 row-cols-lg-4 row-cols-xl-5 g-3 justify-content-center">
                                        <asp:Repeater ID="rptNoControlados" runat="server" OnItemCommand="rptNoControlados_ItemCommand">
                                            <ItemTemplate>
                                                <div class="col">
                                                    <asp:LinkButton runat="server" CssClass="text-decoration-none text-reset h-100 d-block"
                                                        CommandName="SelectNoControlado"
                                                        CommandArgument='<%# Eval("id") + "|" + Eval("codigo") + "|" + Eval("descripcion") %>'>
                                                        
                                                        <div class="card h-100 border-0 shadow-sm card-code bg-white">
                                                            <div class="card-body d-flex align-items-center justify-content-center p-3">
                                                                <h2 class="fw-bold text-dark mb-0 text-truncate w-100" title='<%# Eval("codigo") %>'>
                                                                    <%# Eval("codigo") %>
                                                                </h2>
                                                            </div>
                                                        </div>

                                                    </asp:LinkButton>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </div>
                                </div>
                            </asp:Panel>

                            <asp:Panel ID="pnlLoginFinalizar" runat="server" Visible="false" CssClass="mt-4 w-100">
                                <div class="col-12 col-md-8 col-lg-6 mx-auto">
                                    <div class="card border-0 shadow">
                                        <div class="card-body p-4 bg-white">
                                            <h5 class="card-title text-center mb-4 fw-bold text-primary">Autenticación Requerida</h5>
                                            <asp:Panel ID="pnlAuthUsuarioPass" runat="server" Visible="false">
                                                <div class="row g-3 justify-content-center">
                                                    <div class="col-10">
                                                        <label class="form-label fw-semibold">Usuario</label>
                                                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control form-control-lg" MaxLength="50" autocomplete="off" />
                                                        <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ControlToValidate="txtUsuario" CssClass="text-danger small fw-bold" ErrorMessage="* Requerido" Display="Dynamic" ValidationGroup="vgLogin" />
                                                    </div>
                                                    <div class="col-10">
                                                        <label class="form-label fw-semibold">Contraseña</label>
                                                        <asp:TextBox ID="txtPass" runat="server" CssClass="form-control form-control-lg" TextMode="Password" MaxLength="64" autocomplete="off" />
                                                        <asp:RequiredFieldValidator ID="rfvPass" runat="server" ControlToValidate="txtPass" CssClass="text-danger small fw-bold" ErrorMessage="* Requerido" Display="Dynamic" ValidationGroup="vgLogin" />
                                                    </div>
                                                    <div class="col-10">
                                                        <asp:Label ID="lblErrorLogin" runat="server" Visible="false" CssClass="alert alert-danger d-block mb-0 text-center" />
                                                    </div>
                                                    <div class="col-10 mt-4">
                                                        <asp:Button ID="btnAcceder" runat="server" Text="Acceder" CssClass="btn btn-primary w-100 btn-lg" UseSubmitBehavior="false" ValidationGroup="vgLogin" OnClick="btnAcceder_Click" />
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </div>
                                </div>
                            </asp:Panel>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>

                <div id="grpAuthQR" runat="server" class="d-none mt-4">
                    <img runat="server" id="imgRFID" src="~/images/RFID_SN.png" alt="RFID" class="img-fluid mb-3" style="max-height: 200px;" />
                    <div class="fs-sub text-dark fw-semibold mb-3">Escanee su identificador</div>
                    <div class="position-relative d-flex justify-content-center" onclick="focusQrField('<%= txtQr.ClientID %>')">
                        
                        <asp:TextBox ID="txtQr" runat="server" CssClass="qr-input-real" autocomplete="off" AutoPostBack="true" OnTextChanged="txtQr_TextChanged" />
                        
                        <div id="qrVisualDisplay" class="qr-display-fake">Esperando lectura...</div>

                    </div>
                </div>

                <div id="grpAuthHuella" runat="server" class="d-none text-center mt-4">
                    <img runat="server" id="imgHuella" src="~/Aplicacion/recursos/scan.gif" alt="Scan Huella" class="img-fluid mb-3" style="max-height: 200px;" onclick="window.location.assign('appurl2://algo')" />
                    <div class="fs-sub text-dark fw-semibold">Coloque su dedo en el lector</div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
    <script type="text/javascript">
        // Variable para controlar el intervalo del reloj de paro
        var _intervaloParo = null;

        // Carga inicial de la página
        window.onload = function () {
            iniciarRelojActual();
            checkAndStartTimer();
        };

        // [IMPORTANTE] Esta función es nativa de ASP.NET WebForms.
        // Se ejecuta automáticamente cada vez que termina un UpdatePanel (PostBack Parcial).
        // Aquí reconectamos el contador y los efectos visuales perdidos al actualizar el HTML.
        function pageLoad(sender, args) {
            setupQrMirror();
            checkAndStartTimer();
        }

        // Recupera la fecha de inicio del HiddenField y arranca el contador
        function checkAndStartTimer() {
            var hf = document.getElementById('<%= hfHoraInicioServer.ClientID %>');
            if (hf && hf.value) {
                // Reemplazamos espacio por T para formato compatible con Date
                var fechaStr = hf.value.replace(" ", "T"); 
                var fechaInicio = new Date(fechaStr);
                
                if (!isNaN(fechaInicio.getTime())) {
                    iniciarContadorDesde(fechaInicio);
                }
            }
        }

        // Lógica del contador de Tiempo Muerto (Rojo gigante)
        function iniciarContadorDesde(fechaInicio) {
            // Limpiamos intervalo previo para evitar duplicados
            if (_intervaloParo) clearInterval(_intervaloParo);

            actualizarUIParo(fechaInicio);

            _intervaloParo = setInterval(function () {
                actualizarUIParo(fechaInicio);
            }, 1000);
        }

        // Cálculo matemático del tiempo transcurrido
        function actualizarUIParo(fechaInicio) {
            var ahora = new Date();
            var diff = ahora - fechaInicio;

            if (diff < 0) diff = 0;

            var totalSeg = Math.floor(diff / 1000);
            var h = Math.floor(totalSeg / 3600);
            var m = Math.floor((totalSeg % 3600) / 60);
            var s = totalSeg % 60;

            // Formateo HH:MM:SS
            var texto = (h < 10 ? "0" : "") + h + ":" + (m < 10 ? "0" : "") + m + ":" + (s < 10 ? "0" : "") + s;
            
            var el = document.getElementById("contadorParo");
            if (el) el.textContent = texto;
        }

        // Reloj de la fecha actual (Esquina superior)
        function iniciarRelojActual() {
            setInterval(function () {
                var a = new Date();
                var dias = ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"];
                var nd = dias[a.getDay()];
                var h = a.getHours(), m = a.getMinutes(), s = a.getSeconds();
                var ampm = h >= 12 ? 'PM' : 'AM'; h = h % 12; h = h ? h : 12;
                var hh = (h < 10 ? "0" : "") + h, mm = (m < 10 ? "0" : "") + m, ss = (s < 10 ? "0" : "") + s;
                var dd = (a.getDate() < 10 ? "0" : "") + a.getDate();
                var mm2 = (a.getMonth() + 1 < 10 ? "0" : "") + (a.getMonth() + 1);
                var yyyy = a.getFullYear();
                var texto = nd + " " + dd + "/" + mm2 + "/" + yyyy + " " + hh + ":" + mm + ":" + ss + " " + ampm;
                var lbl = document.getElementById("fechaHoraActual");
                if (lbl) lbl.textContent = texto;
            }, 1000);
        }

        // Lógica del Espejo QR (Input oculto -> Display visual)
        function setupQrMirror() {
            var realInput = document.getElementById('<%= txtQr.ClientID %>');
            var fakeDisplay = document.getElementById('qrVisualDisplay');
            if (!realInput || !fakeDisplay) return;

            var updateHandler = function () {
                if (realInput.value.length > 0) {
                    fakeDisplay.innerText = realInput.value;
                    fakeDisplay.classList.add("fw-bold");
                    fakeDisplay.style.borderColor = "#2dc653";
                    fakeDisplay.style.backgroundColor = "#f0fff4";
                } else {
                    fakeDisplay.innerText = "Esperando lectura...";
                    fakeDisplay.classList.remove("fw-bold");
                    fakeDisplay.style.borderColor = "#3a86ff";
                    fakeDisplay.style.backgroundColor = "#ffffff";
                }
            };

            realInput.addEventListener('input', updateHandler);
            realInput.addEventListener('keyup', updateHandler);
            realInput.addEventListener('change', updateHandler);
            
            realInput.focus();
            fakeDisplay.onclick = function () { realInput.focus(); };
        }

        function focusQrField(txtId) {
            try {
                setTimeout(function () {
                    var el = document.getElementById(txtId);
                    if (el) { el.focus(); var val = el.value; el.value = ''; el.value = val; }
                }, 120);
            } catch (e) { }
        }
    </script>
</asp:Content>