<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CodigosDescansos.aspx.cs" Inherits="CodigosDescansos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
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
        <asp:LinkButton ID="EliminarLbtn" runat="server" OnClick="EliminarLbtn_Click" OnClientClick="return confirm('Eliminar Codigo?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('CodigoDescansoMod.aspx', 'Buscar Filtros')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>

    <!--Titulo de la Página-->
    <center><h3>Codigos de Tiempos Muertos</h3></center>
    <p>&nbsp;</p>

    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!-- Codigo -->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Codigo" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtCodigo" id="txtCodigo" runat="server" class="form-control" />
                    <asp:Label ID="lblError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldtxtCodigo" CssClass="label label-danger" runat="server" 
                         ForeColor="White" ErrorMessage="Falta el codigo!" ControlToValidate="txtCodigo"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Descripcion -->
            <div class="form-group">
                <asp:Label ID="Label31" runat="server" Text="Descripcion" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <textarea name="txtDescripcion" id="txtDescripcion" runat="server" class="form-control" rows="5"></textarea>
                    <asp:RequiredFieldValidator ID="RequiredFieldtxtDescripcion" CssClass="label label-danger" runat="server" 
                    ForeColor="White" ErrorMessage="Falta la descripcion !" ControlToValidate="txtDescripcion"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- No de parte dropdownlist -->
            <div class="form-group">
                <asp:Label ID="Label5" runat="server" Text="Asignar a tipo de tiempo muerto" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="ddlTiempoMuerto" AutoPostBack="true" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="label label-danger" runat="server" ForeColor="White" 
                    ErrorMessage="Falta el codigo de scrap!" ControlToValidate="ddlTiempoMuerto"></asp:RequiredFieldValidator>
                </div>
            </div>

            <input type="hidden" name="idCodigosDescansos" id="idCodigosDescansos" runat="server" onchange="registroP(this.value)" />
        </div>
    </div>

    <script>
        function modificar() { // MODIFICAR ESTA FUNCION
            var user = $("[id*='idCodigosDescansos']").val()

            if (user != "") {
                if (confirm("Deseas modificar esta orden?") == true) {
                    return true
                }
                else {
                    return false
                }
            }
            else {
                return true
            }
        }

        function existeScrapt() { // MODIFICAR ESTA FUNCION
            alert("Ya existe un Scrap con ese nombre !")
            return false
        }

        function registroP(id) {
            $(function () {
                $.ajax({
                    type: "POST",
                    url: "CodigosDescansos.aspx/GetCodigoDescanso",
                    data: "{ids: " + id + "}",
                    contentType: "application/json; charset=utf-8",
                    success: exitoCodigoDescanso,
                    failure: function (response) {
                        alert('Failure:' + response.d + 'ID: ' + id)
                    },
                    error: function (response) {
                        alert('Error:' + response.d + 'ID: ' + id)
                    }
                })
            })
        }

        function exitoCodigoDescanso(response) {
            var cliente = response.d
            $(cliente).each(function () {
                $("[id*='txtCodigo']").val(this.Codigo)
                $("[id*='txtDescripcion']").val(this.Descripcion)
                $("[id*='ddlTiempoMuerto']").val(this.IdTiempoMuerto)
                $("[id*='dropDownEstacion']").val(this.linea)
            });
        }

        function buscar(url, titulo) {
            window.open(url, titulo, "scrollbars=yes, height=550, width=1000");
        }
    </script>
</asp:Content>

