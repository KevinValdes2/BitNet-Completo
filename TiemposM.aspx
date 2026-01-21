<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="TiemposM.aspx.cs" Inherits="TiemposM" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Botones para el ABC de Perfiles -->
    <div class="operaciones">
        <asp:LinkButton ID="AgregarLbtn" runat="server" OnClick="AgregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp
        <asp:LinkButton ID="GuardarLbtn" runat="server" OnClick="GuardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="EliminarLbtn" runat="server" OnClick="EliminarLbtn_Click" OnClientClick="return confirm('Eliminar tiempo muerto?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('TiemposMod.aspx', 'Buscar Filtros')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>

    <!-- 🔒 Botón oculto para el postback intermedio -->
    <asp:LinkButton ID="btnCargarSeleccion"
                    runat="server"
                    OnClick="btnCargarSeleccion_Click"
                    CausesValidation="false"
                    UseSubmitBehavior="false"
                    Style="display:none" />

    <!-- Titulo de la Página -->
    <center><h3>Tiempos Muertos</h3></center>
    <p>&nbsp;</p>

    <!-- Formulario -->
    <div class="container">
        <div class="form-horizontal">
            <div class="form-group">
                <asp:Label ID="Label21" runat="server" Text="Departamento" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="ddlDepartamento" runat="server" CssClass="form-control" ValidationGroup="tm"></asp:DropDownList>

                    <asp:Label ID="lblError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>

                    <asp:RequiredFieldValidator ID="RequiredFieldValidator13" CssClass="label label-danger" ForeColor="White" runat="server"
                        ErrorMessage="Falta el Departamento !" ControlToValidate="ddlDepartamento" InitialValue="" ValidationGroup="tm">
                    </asp:RequiredFieldValidator>

                    <!-- Se conserva por compatibilidad -->
                    <asp:HiddenField ID="hdfMuerto" runat="server" />
                </div>
            </div>

            <!-- Color mostrado = Amarillo; valor = #FFFF00 -->
            <div class="form-group">
                <asp:Label ID="Label57" runat="server" Text="Color" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                <asp:DropDownList runat="server" ID="ddlColorTMuerto" CssClass="form-control">
                    <asp:ListItem Text="Rojo"     Value="#FF0000"></asp:ListItem>
                    <asp:ListItem Text="Amarillo" Value="#FFB000"></asp:ListItem> 
                    <asp:ListItem Text="Azul"     Value="#0000FF"></asp:ListItem> 
                    <asp:ListItem Text="Verde"    Value="#008000"></asp:ListItem> 
                    <asp:ListItem Text="Morado"   Value="#800080"></asp:ListItem>
                    <asp:ListItem Text="Cian"     Value="#00FFFF"></asp:ListItem> 
                    <asp:ListItem Text="Blanco"   Value="#FFFFFF"></asp:ListItem> 
                    <asp:ListItem Text="Limon"    Value="#D6FF33"></asp:ListItem> 
                </asp:DropDownList>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label58" runat="server" Text="" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:CheckBox ID="chAlarma" runat="server" /> Alarma activada
                </div>
            </div>

            <!-- Hidden que recibe el ID seleccionado en el popup -->
            <input type="hidden" name="idTiemposMod" id="idTiemposMod" runat="server" onchange="registroTiempos(this.value)" />
        </div>
    </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="scripts" runat="server">
    <script type="text/javascript">
    "use strict";

    function $byIdEnds(suffix) { return $("[id$='" + suffix + "']"); }
    function setVal(idSuffix, value) { $byIdEnds(idSuffix).val(value); }

    function showAlert(type, text) {
        if (window.Swal && Swal.fire) {
            Swal.fire({ icon: type || "info", text: text || "", confirmButtonText: "OK" });
        } else { alert(text || ""); }
    }
    function safeAlert(msg){ showAlert("warning", msg); }

    function modificar() {
        var idActual = $byIdEnds("idTiemposMod").val();
        if (idActual && idActual.trim() !== "") {
            return confirm("¿Deseas modificar este Tiempo muerto?");
        }
        return true;
    }

    function existeScrapt() {
        showAlert("warning", "Ya existe un Tiempo muerto para el departamento seleccionado.");
        return false;
    }

    function registroTiempos(id) {
        if (id === null || id === undefined || isNaN(Number(id))) {
            console.error("registroTiempos: ID inválido ->", id);
            showAlert("error", "No se pudo cargar el registro (ID inválido).");
            return;
        }
        setVal("idTiemposMod", Number(id));
        __doPostBack('<%= btnCargarSeleccion.UniqueID %>', '');
    }

    function buscar(url, titulo) { window.open(url, (titulo || "_blank"), "scrollbars=yes,height=550,width=1000"); }

    function guardar(){ showAlert("success", "Tiempo muerto creado correctamente."); }
    function actualizar(){ showAlert("success", "Tiempo muerto actualizado correctamente."); }
    function eliminar(){ showAlert("success", "Tiempo muerto eliminado correctamente."); }
    </script>
</asp:Content>
