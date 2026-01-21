<%@ Page Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="CenterBlockApp.aspx.cs" Inherits="Aplicacion_CenterBlockApp" %>
<asp:Content ID="ContentAlert" ContentPlaceHolderID="head" Runat="Server">
    <script>
        function aviso() {
            $('#modalAlertCB').modal('show');
        }
    </script>
</asp:Content>
<asp:Content ID="ejemplo" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <!--columna 2 central-->
    <div class="col-md-8 alert" style="height: 60%; background-color:#5DADE2">
        <p>&nbsp;</p>
        <!--Titulo-->
        <div class="text-center fa-3x">
            Escanear Center Block
        </div>
        <!--Imagen-->
        <div class="text-center">
            <asp:Image ID="Image1" runat="server" CssClass="img-responsive" Style="display: inline-block"
                ImageUrl="~/Aplicacion/recursos/Centerblock.jpg" Width="250" Height="250" /> 
            <p></p>
        </div>
        <!--columna vacia-->
        <div class="col-md-3"></div>
        <!--Campo de lectura-->
        <div class="col-md-6">
            <asp:TextBox ID="txtCB" runat="server" CssClass="form-control" AutoCompleteType="None" autocomplete="off"
                OnTextChanged="txtCB_TextChanged" AutoPostBack="true" CausesValidation="true"></asp:TextBox>  
            
            
           <%-- <asp:CustomValidator ID="CustomValidator1" runat="server" ControlToValidate="txtWL" CssClass="label label-danger fa-2x"
                OnServerValidate="CustomValidator1_ServerValidate" ForeColor="White" ErrorMessage=""></asp:CustomValidator>--%>
            <br />
            <br /> 
            <center><asp:Label ID="Label1" runat="server" CssClass="label label-danger fa-lg"></asp:Label></center>
            <br />
            <asp:Label ID="Label2" CssClass="table" runat="server" Text=""></asp:Label>
        </div>
        
        
        <!--Botón-->
        <div class="col-md-3">
            <div class="pull-right">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-danger fa-2x" OnClick="btnCancelar_Click" CausesValidation="false" />
                <asp:HiddenField ID="hdfLeido" runat="server" />
                <asp:HiddenField ID="hdfCliente" runat="server" />
                <asp:HiddenField ID="hdfIdWl" runat="server" />
                <asp:HiddenField ID="hdfIdParcial" runat="server" />
                <asp:HiddenField ID="hdfPack" runat="server" />
                <asp:HiddenField ID="hdfOrden" runat="server" />
                <asp:HiddenField ID="hdfRespuesta" runat="server" />
            </div>
        </div>
    </div>

    <!--Modal Alert-->
    <div class="modal fade" id="modalAlertCB" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true" data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="color: #000;">
                    <h4 class="modal-title" id="myModalLabel1">Aviso</h4>
                </div>
                <div class="modal-body fa-2x text-center" style="color: #000;">
                    <asp:Label ID="lblMensaje" runat="server" Text="Center Block terminado, continua con el siguiente Centerblock de la lista"></asp:Label>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnModalAceptar" runat="server" Text="Aceptar" CssClass="btn btn-success" OnClick="btnModalAceptar_Click" />
                    
                </div>
            </div>
        </div>
    </div>
</asp:Content>
