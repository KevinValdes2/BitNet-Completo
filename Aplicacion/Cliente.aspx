<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="Cliente.aspx.cs" Inherits="Aplicacion_Cliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <!--columna 2 central-->
    <div class="col-md-8 alert alert-success">
        <p>&nbsp;</p>
        <!--Titulo-->
        <div class="text-center fa-3x">
            Seleccionar el cliente del N°. Parte
        </div>
        <!--Imagen-->
        <div class="text-center">
            <i class="fas fa-user-alt fa-10x"></i>
            <p></p>
        </div>
        <!--columna vacia-->
        <!--Botón-->
        <div class="col-md-3">
            <div class="pull-right">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-danger fa-2x" 
                    OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>
        </div>        
        <!--Campo de lectura-->
        <div class="col-md-6">
            <asp:DropDownList ID="ddlCliente" runat="server" CssClass="form-control"></asp:DropDownList>
            <br />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlCliente" CssClass="label label-danger fa-2x" 
                 ForeColor="White" ErrorMessage="Falta seleccionar el Cliente"></asp:RequiredFieldValidator>
            <br />
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <asp:Button ID="Button1" runat="server" Text="Siguiente" CssClass="btn btn-success fa-2x" OnClick="btnSiguiente_Click" />
        </div>
    </div>
</asp:Content>

