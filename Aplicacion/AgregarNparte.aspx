<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="AgregarNparte.aspx.cs" Inherits="Aplicacion_AgregarNparte" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <!--columna 2 central-->
    <div class="col-md-8 alert alert-warning" style="height: 60%">
        <p>&nbsp;</p>
        <!--Titulo-->
        <div class="text-center fa-3x">
            Agregar este Número de Parte?
        </div>
        <!--Imagen-->
        <div class="text-center">
            <asp:Image ID="Image1" runat="server" CssClass="img-responsive" style="display:inline-block"
                ImageUrl="~/Aplicacion/recursos/wl.jpg" Width="500" Height="350" />
            <p></p>
        </div>
        <!--Campo de lectura-->
        <div class="col-md-12 text-center">
            <asp:Button ID="btnGuardar" runat="server" Text="Agregar" CssClass="btn btn-success fa-2x" OnClick="btnGuardar_Click" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnSalir" runat="server" Text="Regresar" CssClass="btn btn-danger fa-2x" OnClick="btnSalir_Click" />
            <br />
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <div class="pull-right">
                &nbsp;
            </div>
        </div>
    </div>
</asp:Content>