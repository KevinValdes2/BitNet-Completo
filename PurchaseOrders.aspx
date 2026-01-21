<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="PurchaseOrders.aspx.cs" Inherits="PurchaseOrders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <script src="js/jquery-ui.min.js"></script>
    <link href="css/jquery-ui.min.css" rel="stylesheet" />
    <script>
        $(document).ready(function () {           
            $("[id*='clienteTxt']").autocomplete({
                source: 'ClientesHandler.ashx'
            });
            $("[id*='prodTxt']").autocomplete({
                source: 'ProductosHandler.ashx'
            });

        });

        function abrirModal() {
            $("#myModal").modal();
        }

        function modificar() {
            var user = $("[id*='id']").val()

            if (user != "") {
                if (confirm("Deseas Modificar éste Registro?") == true) {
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
    </script>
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
        <asp:LinkButton ID="eliminarLbtn" runat="server" OnClick="eliminarLbtn_Click" OnClientClick="return confirm('Eliminar Producto?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('PurcahseMod.aspx', 'Buscar Purchase Order')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>
    <!--Titulo de la Página-->
    <h3 class="text-center">Purchase Order</h3>
    <br />
    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!--Producto-->
            <div class="form-group">
                <asp:Label ID="Label2" runat="server" Text="Producto Voss" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="prodTxt" id="prodTxt" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="label label-danger" runat="server" 
                        ErrorMessage="Falta el Producto !" ControlToValidate="prodTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--Destino-->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Clave" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="clienteTxt" runat="server" CssClass="form-control" OnTextChanged="clienteTxt_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="label label-danger" runat="server" 
                        ErrorMessage="Falta el Destino !" ControlToValidate="clienteTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--po-->
            <div class="form-group">
                <asp:Label ID="Label4" runat="server" Text="PO" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="poTxt" id="poTxt" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="label label-danger" runat="server" 
                        ErrorMessage="Falta PO !" ControlToValidate="poTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
        </div>
    </div>
    <br />
    <input type="hidden" runat="server" id="idPo" name="idPo" />

    <!-- Modal para la captura de imagenes-->
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #FFF; border: 5px solid #fff; color: #000;">
                <div class="modal-header" style="background-color: #fff;">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="myModalLabel">Cargar Archivo Excel</h4>
                </div>
                <div class="modal-body">
                    <h4 style="color: #000;">Subir Carga Masiva de Productos</h4>
                    <p style="color: #000;">
                        <asp:FileUpload ID="fuImagen" accept=".xls, .xlsx" runat="server" />
                    </p>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="subirBtn" runat="server" Text="Cargar" CssClass="btn btn-primary" CausesValidation="false" OnClick="subirBtn_Click"/>
                    <button type="button" class="mb-xs mt-xs mr-xs btn btn-warning" data-dismiss="modal">Cancelar</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

