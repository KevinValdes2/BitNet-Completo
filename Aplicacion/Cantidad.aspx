<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="Cantidad.aspx.cs" Inherits="Aplicacion_Cantidad" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <script>
        function aviso() {
            $('#modalAlert').modal('show');
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <!--columna 2 central-->
    <div class="col-md-8 alert alert-success" style="height: 60%">
        <p>&nbsp;</p>
        <!--Titulo-->
        <div class="text-center fa-3x">
            Anotar Cantidad de Orden de Trabajo
        </div>
        <!--Imagen-->
        <div class="text-center">
            <asp:Image ID="Image1" runat="server" CssClass="img-responsive" style="display:inline-block"
                ImageUrl="~/Aplicacion/recursos/cantidad.jpg" Width="500" Height="350" />
            <p></p>
        </div>
        <!--columna vacia-->
        <div class="col-md-3"></div>
        <!--Campo de lectura-->
        <div class="col-md-6">
            <asp:TextBox ID="txtCantidad" runat="server" CssClass="form-control" OnTextChanged="txtCantidad_TextChanged"
                AutoCompleteType="None" AutoPostBack="true" CausesValidation="true"></asp:TextBox>
            <br />
            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationExpression="^[0-9]*" ControlToValidate="txtCantidad"
                ErrorMessage="Solo Numeros!" CssClass="label label-danger fa-2x" ForeColor="White"></asp:RegularExpressionValidator>
            <asp:CustomValidator ID="CustomValidator1" runat="server" OnServerValidate="CustomValidator1_ServerValidate" ControlToValidate="txtCantidad"
                ErrorMessage="La Cantidad No Corresponde a la Guardada Anteriormente" CssClass="label label-danger fa-2x" ForeColor="White"></asp:CustomValidator>
            <script>
                $(document).ready(function () {
                    $('#<%= txtCantidad.ClientID %>').on('keydown', function (e) {
                        if (e.key === 'Enter' || e.keyCode === 13 || e.key === 'Tab' || e.keyCode === 9) {
                            e.preventDefault();
                            $(this).blur();
                        }
                    });
                });
            </script>
        </div>
        <!--Botón-->
        <div class="col-md-3">
            <div class="pull-right">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-danger fa-2x" OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>
        </div>
    </div>

    <!--Modal Alert-->
    <div class="modal fade" id="modalAlert" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true" data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header" style="color: #000;">
                    <h4 class="modal-title" id="myModalLabel1">Aviso</h4>
                </div>
                <div class="modal-body fa-2x text-center" style="color: #000;">
                    <asp:Label ID="lblMensaje" runat="server" Text="Label"></asp:Label>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSI" runat="server" Text="Cambiar" CssClass="btn btn-success" OnClick="btnSI_Click" />
                    <asp:Button ID="btnNO" runat="server" Text="No Cambiar" CssClass="btn btn-danger" OnClick="btnNO_Click" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>