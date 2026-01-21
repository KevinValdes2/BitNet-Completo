<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Unidades.aspx.cs" Inherits="Unidades" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <script>
        function modificar() {
            var user = $("[id*='idUnidad']").val()

            if (user != "") {
                if (confirm("Deseas Modificar ésta Unidad?") == true) {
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

        function existeUnidad() {
            alert("Ya existe una Unidad con ese nombre !")
            return false
        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--Botones para el ABC de Perfiles-->
    <div class="operaciones">
        <asp:LinkButton ID="agregarLbtn" runat="server" OnClick="agregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp
        <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="eliminarLbtn" runat="server" OnClick="eliminarLbtn_Click" OnClientClick="return confirm('Eliminar Unidad?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('UnidadMod.aspx', 'Buscar Filtros')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>
    <!--Titulo de la Página-->
    <center><h3>Unidades</h3></center>
    <p>&nbsp;</p>
    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!--unidad-->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Unidad" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="unidadTxt" id="unidadTxt" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="label label-danger" runat="server" 
                         ForeColor="White" ErrorMessage="Falta el nombre de la Unidad !" ControlToValidate="unidadTxt"></asp:RequiredFieldValidator>
                    <input type="hidden" name="idUnidad" id="idUnidad" runat="server" />
                </div>
            </div>

        </div>
    </div>
</asp:Content>