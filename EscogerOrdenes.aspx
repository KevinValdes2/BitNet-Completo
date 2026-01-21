<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="EscogerOrdenes.aspx.cs" Inherits="Aplicacion_EscogerOrdenes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link href="../css/paginado.css" rel="stylesheet" />
    <script>
        function CalidadHuella() {
            //mostramos la aplicacion de huella
            window.location.assign('appurl2://algo')
            //mostramos el modal del login de huella
            $("#myHuella").modal("show");
        }
        function CalidadQR() {
            //mostramos el modal del login de QR
            $("#myQR").modal("show");
            $("#ContentPlaceHolder1_TextQR").focus();
        }
        function cerrarQR() {
            //cerramos el modal del login de QR
            $("#myQR").modal("hide");
            $("#ContentPlaceHolder1_txtWl").focus();
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <asp:HiddenField ID="hdfLeido" runat="server" />
    <asp:HiddenField ID="hdfCliente" runat="server" />
    <asp:HiddenField ID="hdfIdWl" runat="server" />
    <asp:HiddenField ID="hdfIdParcial" runat="server" />
    <asp:HiddenField ID="hdfPack" runat="server" />
    <asp:HiddenField ID="hdfOrden" runat="server" />
    <asp:HiddenField ID="hdfRespuesta" runat="server" />
    <asp:HiddenField ID="hdfWorklist" runat="server" />
    <!--columna 2 central-->
    <div class="col-md-8 alert" style="height: 60%">
        <h3 class="text-center">Seleccionar orden</h3>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="10"
            ShowFooter="false" CssClass="table table-hover table-bordered table-condensed" AllowSorting="true"
            OnPageIndexChanging="GridView1_PageIndexChanging" OnSorting="GridView1_Sorting">
            <Columns>
                <asp:BoundField DataField="orden" SortExpression="Orden" HeaderText="Orden" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                <asp:BoundField DataField="nombreNParte" SortExpression="Numero de parte" HeaderText="Numero de parte" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                <asp:BoundField DataField="cantidad" SortExpression="Cantidad" HeaderText="Cantidad" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                <asp:BoundField DataField="nombreLinea" SortExpression="nombreLinea" HeaderText="Linea" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                <asp:BoundField DataField="fechaAlta" SortExpression="Fecha de alta" HeaderText="Fecha de alta" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                <asp:BoundField DataField="estatus" SortExpression="Estatus" HeaderText="Estatus" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                <asp:TemplateField HeaderText="Seleccionar" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center" ItemStyle-Width="100">
                    <ItemTemplate>
                        <asp:LinkButton ID="btnSinScrap" runat="server" CssClass="btn btn-primary" 
                            CommandArgument='<%# Eval("id") %>' OnClick="Empezar_Click" ValidationGroup="inexistente" CausesValidation="false">
                            <i class="fa fa-arrow-left"></i>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <PagerSettings Mode="Numeric" />
            <PagerStyle CssClass="pagination-ys text-center" />
        </asp:GridView>

        <asp:HiddenField ID="hdParametros" runat="server" />
        <asp:HiddenField ID="hdOrden" runat="server" Value="ASC" />
    </div>

    <!--Modal Login Simple-->
    <div class="modal" id="myLogin" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2" aria-hidden="true" data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel2">Autorizacion</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnLogin" EventName="Click" />
                    </triggers>
                    <contenttemplate>
                        <div class="modal-body">
                            <div id="Div1" class="form-group">
                                <span class="fa-2x text-primary">Usuario</span>
                                <asp:TextBox ID="txtUsuario" CssClass="form-control" runat="server" ValidationGroup="usuario"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredUser" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir el Usuario !"
                                    ControlToValidate="txtUsuario" ForeColor="White" ValidationGroup="usuario"></asp:RequiredFieldValidator>
                            </div>
                            <div id="Div2" class="form-group">
                                <span class="fa-2x text-primary">Contraseña</span>
                                <asp:TextBox ID="txtPass" CssClass="form-control" runat="server" ValidationGroup="usuario" TextMode="Password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredPass" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir la Contraseña !"
                                    ControlToValidate="txtPass" ForeColor="White" ValidationGroup="usuario"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="lblErrorLogin" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnLogin" runat="server" Text="Acceder" CssClass="btn btn-success fa-3x" OnClick="btnLogin_Click" ValidationGroup="usuario" />
                        </div>
                    </contenttemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal para probar QR-->
    <div class="modal fade" id="myQR" tabindex="-1" role="dialog" aria-labelledby="myModalLabelQR" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #000;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabelQR">Autorización QR</h3>
                </div>
                <div class="modal-body">
                            <!--Imagen-->
                            <img src="recursos/qr.gif" style="width: 600px; height: auto;" />
                            <img src="recursos/rfid-logo.jpg" style="width: 600px; height: auto;" />
                            <div id="DivQR" class="form-group">
                                <!--<span class="fa-2x text-primary">QR</span>-->
                                <!-- Text QR -->
                                <asp:TextBox ID="TextQR" runat="server" ValidationGroup="QR" OnTextChanged="btnQR_Click" AutoPostBack="true" AutoCompleteType="Disabled" Style="border: 0px; color: white; outline: none;"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidatorQR" runat="server" CssClass="label label-danger" ErrorMessage="Falta leer QR !"
                                    ControlToValidate="TextQR" ForeColor="White" ValidationGroup="QR"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                 <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="lblErrorQR" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button7" runat="server" onclick="cerrarQR()">Cancelar</button>
                        </div>
                <div class="modal-footer">

                </div>
            </div>
        </div>
    </div>

    <!--Modal Login Huella-->
    <div class="modal fade" id="myHuella" tabindex="-1" role="dialog" aria-labelledby="myModalLabel4" aria-hidden="true" data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel4">Autorizacion Huella</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                    <triggers>
                        <asp:AsyncPostBackTrigger ControlID="Timer2" EventName="Tick" />
                    </triggers>
                    <contenttemplate>
                        <div class="modal-body text-center">
                            <asp:Timer ID="Timer2" runat="server" OnTick="Timer2_Tick" Interval="3000" Enabled="false"></asp:Timer>
                            <!--Imagen-->
                            <img src="recursos/scan.gif" onclick="window.location.assign('appurl2://algo')" />
                        </div>
                    </contenttemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal para Preguntar si se tiene con los materiales disponibles-->
    <div class="modal fade" id="modalCantidad" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #000;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel5">Fractal</h3>
                </div>
                <div class="modal-body text-center fa-2x">
                    Confirmar las piezas que se tienen para continuar
                    <p>&nbsp;</p>
                    <asp:TextBox ID="txtCantidad" runat="server" CssClass="form-control" Text="0" ValidationGroup="canti"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir la Cantidad !"
                        ControlToValidate="txtCantidad" ForeColor="White" ValidationGroup="canti"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ValidationExpression="^[0-9]*"
                        ControlToValidate="txtCantidad" ForeColor="White" ErrorMessage="Solo Numeros!" CssClass="label label-danger fa-2x"
                        ValidationGroup="canti"></asp:RegularExpressionValidator>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnAceptar" runat="server" Text="Continuar" OnClick="btnAceptar_Click" CssClass="btn btn-success fa-2x" ValidationGroup="canti" />
                </div>
            </div>
        </div>
    </div>

    <!--Modal para Preguntar si se tiene con los materiales disponibles-->
    <div class="modal fade" id="modalDisponible" tabindex="-1" role="dialog" aria-labelledby="myModalLabel0" aria-hidden="true">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #000;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel0">Fractal</h3>
                </div>
                <div class="modal-body">
                    <p id="preguntaMod" class="fa-2x" runat="server">
                    </p>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSi" runat="server" Text="SI" OnClick="btnSi_Click" CausesValidation="false" CssClass="btn btn-success fa-2x" />
                    <asp:Button ID="btnNo" runat="server" Text="NO" OnClick="btnNo_Click" CausesValidation="false" CssClass="btn btn-danger fa-2x" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

