<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Alerta.aspx.cs" Inherits="Alerta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--Botones para el ABC de Productos-->
    <div class="operaciones">
        <asp:LinkButton ID="agregarLbtn" runat="server" OnClick="agregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp
        <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('AlertaMod.aspx', 'Buscar Alertas')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>
    <!--Titulo de la Página-->
    <h3 class="text-center">Alertas</h3>
    <br />
    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!--parte voss-->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="No. Pate de Empresa" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="claveTxt" id="claveTxt" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="label label-danger" runat="server" ForeColor="White" 
                        ErrorMessage="Falta la Clave del Producto !" ControlToValidate="claveTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--tipo-->
            <div class="form-group">
                <asp:Label ID="Label2" runat="server" Text="Tipo Alerta" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList runat="server" ID="tipoDdl" CssClass="form-control">
                        <asp:ListItem Value="">Seleccionar</asp:ListItem>
                        <asp:ListItem Value="Interna">Interna</asp:ListItem>
                        <asp:ListItem Value="Externa">Externa</asp:ListItem>
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="label label-danger" runat="server" ForeColor="White" 
                        ErrorMessage="Falta la Clave del Producto !" ControlToValidate="claveTxt"></asp:RequiredFieldValidator>
                </div>
             </div>
            <!--Carga Archivo-->
            <div class="form-group">
                <asp:Label ID="Label3" runat="server" Text="Seleccionar Archivo" CssClass="col-md-4 control-label"></asp:Label>
                <asp:FileUpload ID="archivoFU" runat="server" />
            </div>
        </div>
    </div>
</asp:Content>

