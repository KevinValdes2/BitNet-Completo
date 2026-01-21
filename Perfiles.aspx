<%@ Page Title="Perfiles" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Perfiles.aspx.cs" Inherits="Perfiles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <script>
        function modificar() {
            var user = $("[id*='idPerfil']").val()

            if (user != "") {
                if (confirm("Deseas Modificar éste Perfil?") == true) {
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

        function existePerfil() {
            alert("Ya existe un Perfil con ese nombre !")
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
        <asp:LinkButton ID="eliminarLbtn" runat="server" OnClick="eliminarLbtn_Click" OnClientClick="return confirm('Eliminar Usuario?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('PerfilesMod.aspx', 'Buscar Filtros')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>
    <!--Titulo de la Página-->
    <center><h3>Perfiles</h3></center>
    <p>&nbsp;</p>
    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!--perfil-->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Perfil" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="perfilTxt" id="perfilTxt" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="label label-danger" runat="server" ForeColor="White" 
                        ErrorMessage="Falta el nombre del Perfil !" ControlToValidate="perfilTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--activo-->
            <div>
                <div class="col-md-4"></div>
                <div class="col-md-4">
                    <asp:CheckBox ID="activoChk" runat="server" />
                    <asp:Label ID="Label5" runat="server" CssClass="control-label" Text="Activo"></asp:Label>
                    <input type="hidden" name="idPerfil" id="idPerfil" runat="server" />
                </div>
            </div>

        </div>
    </div>
</asp:Content>