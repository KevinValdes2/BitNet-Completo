<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="Descripcion.aspx.cs" Inherits="Aplicacion_Descripcion" %>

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
            Escribir la Descripcion del N°. Parte
            <p>&nbsp;</p>
        </div>
        <!--Imagen-->
        <div class="text-center">
            <i class="fas fa-file-alt fa-10x"></i>
            <p>&nbsp;</p>
        </div>
        <!--Botón-->
        <div class="col-md-3">
            <div class="pull-right">
                <a href="Principal.aspx?ln=<%= Request.QueryString["ln"] %>" class="btn btn-danger fa-2x">Cancelar</a>
            </div>
        </div>
        <!--Campo de lectura-->
        <div class="col-md-6">
            <asp:TextBox ID="txtDesc" runat="server" CssClass="form-control"></asp:TextBox>
            <br />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtDesc" CssClass="label label-danger fa-2x" 
                ErrorMessage="Falta la Descripcion del N° de Parte" ForeColor="White"></asp:RequiredFieldValidator>
            <br />
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente" CssClass="btn btn-success fa-2x" OnClick="btnSiguiente_Click" />
        </div>
    </div>

</asp:Content>

