<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true"
    CodeFile="TiemposMuertosCodigos.aspx.cs" Inherits="TiemposMuertosCodigos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <!-- Si tu Master ya incluye jQuery/Bootstrap, no repitas importaciones aquí. -->
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--Botones para el ABC de Perfiles-->
    <div class="operaciones">
        <asp:LinkButton ID="AgregarLbtn" runat="server" OnClick="AgregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp
        <asp:LinkButton ID="GuardarLbtn" runat="server" OnClick="GuardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="EliminarLbtn" runat="server" OnClick="EliminarLbtn_Click" OnClientClick="return confirm('Eliminar Código?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('TiemposMuertosCodigosMod.aspx', 'Buscar Filtros')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>

    <center><h3>Códigos de Tiempos Muertos</h3></center>
    <p>&nbsp;</p>

    <div class="container">
        <div class="form-horizontal">
            <!-- Código -->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Código" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtCodigo" id="txtCodigo" runat="server" class="form-control" />
                    <asp:Label ID="lblError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldtxtCodigo" CssClass="label label-danger" runat="server" 
                         ForeColor="White" ErrorMessage="Falta el código!" ControlToValidate="txtCodigo"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Descripción -->
            <div class="form-group">
                <asp:Label ID="Label31" runat="server" Text="Descripción" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <textarea name="txtDescripcion" id="txtDescripcion" runat="server" class="form-control" rows="5"></textarea>
                    <asp:RequiredFieldValidator ID="RequiredFieldtxtDescripcion" CssClass="label label-danger" runat="server" 
                    ForeColor="White" ErrorMessage="Falta la descripción!" ControlToValidate="txtDescripcion"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Dropdown: CONTROLADO o Tiempo Muerto -->
            <div class="form-group">
                <asp:Label ID="Label5" runat="server" Text="Asignar a Tiempo Muerto (o CONTROLADO)" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="ddlTiempoMuerto" AutoPostBack="false" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="label label-danger" runat="server" ForeColor="White" 
                    ErrorMessage="Selecciona una opción." ControlToValidate="ddlTiempoMuerto" InitialValue=""></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Info de estado (título + descripción) -->
            <div class="form-group">
                <asp:Label ID="LabelModo" runat="server" Text="Modo de control" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <div id="stateInfo" class="alert alert-info" style="margin-bottom:16px;">
                        <strong id="stateTitle">Controlado</strong>
                        <div id="stateDesc" class="small">
                            Este código se marcará como <b>CONTROLADO</b>: podrá desbloquearse por operador o supervisor;
                            si supera la tolerancia, quedará bloqueado y solo el supervisor podrá desbloquearlo.
                        </div>
                    </div>

                    <!-- Tiempo de tolerancia (minutos) -->
                    <div id="grpTolerancia" class="mb-3">
                        <label for="<%= txtTolerancia.ClientID %>" class="form-label fw-semibold">Tiempo de tolerancia</label>
                        <div class="input-group">
                            <input id="txtTolerancia" runat="server" type="number" class="form-control" min="0" step="1" />
                            <span class="input-group-addon">minutos</span>
                        </div>
                        <asp:Label ID="lblErrorTol" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                        <div class="form-text" style="margin-top:6px;">
                            Define, en minutos, cuánto tiempo transcurre antes de que el sistema se bloquee y requiera desbloqueo por parte del supervisor.
                        </div>
                    </div>
                </div>
            </div>

            <!-- Hidden para popup -->
            <input type="hidden" name="idTiemposMuertosCodigos" id="idTiemposMuertosCodigos" runat="server" onchange="registroP(this.value)" />
        </div>
    </div>

    <script type="text/javascript">
        "use strict";

        var CONTROLADO_VAL = "CONTROLADO";

        function modificar() {
            var id = $("[id*='idTiemposMuertosCodigos']").val();
            if (id && id.trim() !== "") return confirm("¿Deseas modificar este código?");
            return true;
        }

        function existeScrapt(){ alert("El código ya existe."); return false; }
        function hideTolError(){
            var el = document.getElementById('<%= lblErrorTol.ClientID %>');
            if(el){ el.style.display = 'none'; el.innerHTML = ''; }
        }

        function applyModeByDropdown() {
            var ddl = document.getElementById('<%= ddlTiempoMuerto.ClientID %>');
            var val = ddl ? ddl.value : "";
            var grpTol = document.getElementById('grpTolerancia');
            var title  = document.getElementById('stateTitle');
            var desc   = document.getElementById('stateDesc');

            if (val === CONTROLADO_VAL) {
                if (grpTol) grpTol.style.display = '';
                if (title)  title.innerHTML = 'Controlado';
                if (desc)   desc.innerHTML  = 'Este código se marcará como <b>CONTROLADO</b>: podrá desbloquearse por operador o supervisor; si supera la tolerancia, quedará bloqueado y solo el supervisor podrá desbloquearlo.';
            } else {
                if (grpTol) { grpTol.style.display = 'none'; hideTolError(); }
                if (title)  title.innerHTML = 'No controlado';
                if (desc)   desc.innerHTML  = 'Este código se marcará como <b>NO CONTROLADO</b>: se desbloqueará únicamente por personal con un departamento asignado que no sea operador.';
            }
        }

        // --- Ajax: cargar registro desde id (popup) ---
        function registroP(id) {
            if (id === null || id === undefined || isNaN(Number(id))) { alert("ID inválido."); return; }
            $.ajax({
                type: "POST",
                url: "<%= ResolveUrl("~/TiemposMuertosCodigos.aspx/GetTiempoMuertoCodigo") %>",
                data: JSON.stringify({ ids: Number(id) }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: exitoCodigo,
                error: function (xhr, status, err) { alert('Error: ' + (xhr && xhr.responseText ? xhr.responseText : err)); }
            });
        }

        function exitoCodigo(response) {
            var lista = (response && response.d) ? response.d : [];
            if (!Array.isArray(lista) || lista.length === 0) {
                alert("No se encontró el registro.");
                applyModeByDropdown();
                return;
            }
            var it = lista[0];

            $("[id*='txtCodigo']").val(it.Codigo);
            $("[id*='txtDescripcion']").val(it.Descripcion);

            if (it.EsControlado === true) {
                $("[id*='ddlTiempoMuerto']").val(CONTROLADO_VAL);
            } else {
                if (it.IdTiempoMuerto != null) $("[id*='ddlTiempoMuerto']").val(String(it.IdTiempoMuerto));
            }

            var tol = document.getElementById('<%= txtTolerancia.ClientID %>');
            if (tol) tol.value = (it.ToleranciaMin != null ? it.ToleranciaMin : '');

            applyModeByDropdown();
            hideTolError();
        }

        function buscar(url, titulo) { window.open(url, (titulo || "_blank"), "scrollbars=yes, height=550, width=1000"); }
        function guardar(){ alert("Código creado correctamente."); }
        function actualizar(){ alert("Código actualizado correctamente."); }
        function eliminar(){ alert("Código eliminado correctamente."); }

        document.addEventListener('DOMContentLoaded', function(){
            var ddl = document.getElementById('<%= ddlTiempoMuerto.ClientID %>');
            if (ddl) ddl.addEventListener('change', applyModeByDropdown);
            applyModeByDropdown();

            var h = document.getElementById('<%= idTiemposMuertosCodigos.ClientID %>');
            if (h && h.value) registroP(h.value);
        });
    </script>
</asp:Content>
