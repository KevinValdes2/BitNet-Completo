<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="ClaveCliente.aspx.cs" Inherits="Aplicacion_ClaveCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <!--columna 2 central-->
    <div class="col-md-8 alert" style="height: 60%; background-color:#C39CCD">
        <p>&nbsp;</p>
        <!--Titulo-->
        <div class="text-center fa-3x" style="text-shadow:-4px;">
            Escanear Clave del Fixure o Escribirlo en el campo de texto
        </div>
        <!--Imagen-->
        <div class="text-center">
            <asp:Image ID="Image1" runat="server" CssClass="img-responsive" style="display:inline-block"
                ImageUrl="~/Aplicacion/recursos/fixur.jpg" Width="500" Height="350" />
            <asp:HiddenField ID="hdfRfid" runat="server" />
            <p></p>
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <div class="pull-right">
                <a href="Principal.aspx?ln=<%= Request.QueryString["ln"] %>" class="btn btn-danger fa-2x">Cancelar</a>
            </div>
        </div>
        <!--Campo de lectura-->
        <div class="col-md-6">
            <asp:TextBox ID="txtWl" runat="server" CssClass="form-control" AutoCompleteType="None" CausesValidation="true"></asp:TextBox>
            <br />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtWl" CssClass="label label-danger fa-2x" 
                ErrorMessage="Falta Agregar la Clave de Cliente" ForeColor="White"></asp:RequiredFieldValidator>
            <asp:CustomValidator ID="CustomValidator1" runat="server" CssClass="label label-danger fa-2x" OnServerValidate="CustomValidator1_ServerValidate"
                ControlToValidate="txtWl" ForeColor="White" ErrorMessage="La Clave de Cliente no puede ser Igual a la Clave de Empresa"></asp:CustomValidator>
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <div class="pull-right">
                <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente" CssClass="btn btn-success fa-2x"
                    OnClick="btnSiguiente_Click" CausesValidation="true" />
            </div>
        </div>
    </div>
</asp:Content>

