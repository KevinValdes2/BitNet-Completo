<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="StdPack.aspx.cs" Inherits="Aplicacion_StdPack" %>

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
            Anotar StdPack del N° de Parte
            <p>&nbsp;</p>
        </div>
        <!--Imagen-->
        <div class="text-center">
            <i class="fas fa-cubes fa-10x"></i>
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
            <asp:TextBox ID="txtCantidad" runat="server" CssClass="form-control"
                AutoCompleteType="None" AutoPostBack="true" CausesValidation="true"></asp:TextBox>
            <br />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCantidad" CssClass="label label-danger fa-2x" 
                ErrorMessage="Falta el StdPack del N° de Parte"></asp:RequiredFieldValidator>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationExpression="^[0-9]*" ControlToValidate="txtCantidad"
                ErrorMessage="Solo Numeros!" ForeColor="White" CssClass="label label-danger fa-2x"></asp:RegularExpressionValidator>
        </div>
        <!--Botón-->
        <div class="col-md-3">
            <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente" CssClass="btn btn-success fa-2x" OnClick="btnSiguiente_Click" CausesValidation="true" />
        </div>
    </div>

    <!--Modal de mensaje-->
    <div class="modal fade" id="modalOk" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true" data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #6DBB43; border: 5px solid #6DBB43;">
                <div class="modal-header" style="background-color: #6DBB43; color: #fff;">
                    <h4 class="modal-title" id="myModalLabel1">Fractal</h4>
                </div>
                <div class="modal-body fa-3x text-center">
                    <asp:Label ID="lblTiempo" runat="server" CssClass="label label-success"
                         Text="Producto Guardado Correctamente"></asp:Label>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnGuardar" runat="server" Text="Continuar" CssClass="btn btn-success fa-2x" OnClick="btnGuardar_Click" />
                </div>
            </div>
        </div>
    </div>

</asp:Content>

