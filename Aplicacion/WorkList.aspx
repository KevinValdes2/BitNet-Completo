<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="WorkList.aspx.cs" Inherits="Aplicacion_WorkList" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <!--columna 2 central-->
    <div class="col-md-8 alert alert-warning" style="height: 60%">
        <p>&nbsp;</p>
        <!--Titulo-->
        <div class="text-center fa-3x">
            Escanear WorkList
        </div>
        <!--Imagen-->
        <div class="text-center">
            <asp:Image ID="Image1" runat="server" CssClass="img-responsive" style="display:inline-block"
                ImageUrl="~/Aplicacion/recursos/wl.jpg" Width="500" Height="350" />
            <p></p>
        </div>
        <!--columna vacia-->
        <div class="col-md-3"></div>
        <!--Campo de lectura-->
        <div class="col-md-6">
            <asp:TextBox ID="txtWl" runat="server" CssClass="form-control" OnTextChanged="txtWl_TextChanged" AutoCompleteType="None"
                AutoPostBack="true" CausesValidation="true"></asp:TextBox>
            <br />
            <asp:CustomValidator ID="CustomValidator1" runat="server" ControlToValidate="txtWl" CssClass="label label-danger fa-2x" 
                OnServerValidate="CustomValidator1_ServerValidate" ForeColor="White" ErrorMessage="El Código no corresponde a un Producto"></asp:CustomValidator>
            <asp:HiddenField ID="hdfStdp" runat="server" />
            <asp:HiddenField ID="hdfBolsa" runat="server" />
            <script>
                $(document).ready(function () {
                    $('#<%= txtWl.ClientID %>').on('keydown', function (e) {
                        if (e.key === 'Enter' || e.keyCode === 13 || e.key === 'Tab' || e.keyCode === 9) {
                            e.preventDefault();
                            $(this).blur();  // Remove focus to trigger the TextChanged event
                        }
                    });
                });
            </script>
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <div class="pull-right">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-danger fa-2x" OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <div class="pull-right">
                <asp:Button ID="btnOracle" runat="server" Text="ORACLE" CssClass="btn btn-danger fa-2x" OnClick="btnOracle_Click" CausesValidation="false" />
            </div>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>