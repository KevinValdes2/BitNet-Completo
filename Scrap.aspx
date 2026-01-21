<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Scrap.aspx.cs" Inherits="ScrapPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <script>
        function modificar() { // MODIFICAR ESTA FUNCION
            var user = $("[id*='idScrapMod']").val()

            if (user != "") {
                if (confirm("Deseas modificar este Scrap?") == true) {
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
                    url: "Scrapt.aspx/GetScrap",
                    data: "{ids: " + id + "}",
                    contentType: "application/json; charset=utf-8",
                    success: exitoScrap,
                    failure: function (response) {
                        alert('Failure:' + response.d + 'ID: ' + id)
                    },
                    error: function (response) {
                        alert('Error:' + response.d + 'ID: ' + id)
                    }
                })
            })
        }

        function exitoScrap(response) {
            var cliente = response.d
            $(cliente).each(function () {
                $("[id*='txtCodigo']").val(this.codigo)
                $("[id*='txtDescripcionScrap']").val(this.descripcion)
            });
        }

        function buscar(url, titulo) {
            window.open(url, titulo, "scrollbars=yes, height=550, width=1000");
        }
    </script>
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
        <asp:LinkButton ID="EliminarLbtn" runat="server" OnClick="EliminarLbtn_Click" OnClientClick="return confirm('Eliminar scrap?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('ScrapMod.aspx', 'Buscar Filtros')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>

    <!--Titulo de la Página-->
    <center><h3>Codigos de SCRAP</h3></center>
    <p>&nbsp;</p>

    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!-- Codigo QR -->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Codigo de scrap" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtCodigo" id="txtCodigo" runat="server" class="form-control" />
                    <asp:Label ID="lblError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldtxtCodigo" CssClass="label label-danger" runat="server" 
                         ForeColor="White" ErrorMessage="Falta el codigo QR!" ControlToValidate="txtCodigo"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Descripcion -->
            <div class="form-group">
                <asp:Label ID="Label31" runat="server" Text="Descripcion" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <textarea name="txtDescripcionScrap" id="txtDescripcionScrap" runat="server" class="form-control" rows="5"></textarea>
                    <asp:RequiredFieldValidator ID="RequiredFieldtxtDescripcion" CssClass="label label-danger" runat="server" 
                    ForeColor="White" ErrorMessage="Falta la descripcion !" ControlToValidate="txtDescripcionScrap"></asp:RequiredFieldValidator>
                </div>
            </div>

            <input type="hidden" name="idScrapMods" id="idScrapMod" runat="server" onchange="registroP(this.value)" />
        </div>
    </div>
</asp:Content>

