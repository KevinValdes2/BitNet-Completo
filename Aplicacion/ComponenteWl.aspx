<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="ComponenteWl.aspx.cs" Inherits="Aplicacion_ComponenteWl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
     <script>
        
        function CalidadHuella() {
            //mostramos la aplicacion de huella
            window.location.assign('appurl2://algo')
            //mostramos el modal del login de huella
            $("#myHuella").modal("show");
        }
        
        function CalidadQR() {
            //mostramos el modal del login de QR
            $("#ContentPlaceHolder1_TextQR").focus();
            $("#myQR").modal("show");


        }

        function mostrarAlerta(ruta) {
            $("#iframeAlert").attr('src', 'about:blank');
            setTimeout(function () {
                $("#iframeAlert").attr("src", ruta);
            }, 50);
            $("#myAlert").modal("show");
        }

     </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <!--columna 2 central-->
    <div class="col-md-8 alert alert-success">
        <p>&nbsp;</p>
        <!--Titulo-->
        <div class="text-center fa-3x">
            Anotar Componentes de Orden de Trabajo
        </div>
        <!--Imagen-->
        <div class="text-center">
            <asp:Image ID="Image1" runat="server" CssClass="img-responsive" style="display:inline-block"
                ImageUrl="~/Aplicacion/recursos/cantidad.jpg" Width="500" Height="350" />
            <p></p>
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente" CausesValidation="false" 
                CssClass="btn btn-success fa-2x" OnClick="btnSiguiente_Click" />
        </div>
        <!--Campo de lectura-->
        <div class="col-md-6">
            <asp:TextBox ID="txtComp" runat="server" CssClass="form-control" OnTextChanged="txtComp_TextChanged"
                AutoCompleteType="None" AutoPostBack="true" CausesValidation="false"></asp:TextBox>
            <br />
            <script>
                $(document).ready(function () {
                    $('#<%= txtComp.ClientID %>').on('keydown', function (e) {
                        if (e.key === 'Enter' || e.keyCode === 13) {
                            e.preventDefault();
                            $(this).blur();  // Remove focus to trigger the TextChanged event
                        } else if ((e.key === 'Tab' || e.keyCode === 9) && $(this).val().trim() === '') {
                            e.preventDefault();
                            $('#<%= btnSiguiente.ClientID %>').click();  // Trigger the next button click
                        }
                    });
                });
            </script>
        </div>
       
        <!--Botón-->
        <div class="col-md-3">
            <div class="pull-right">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-danger fa-2x" 
                    OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>
        </div>
         <!--Label de error-->
        <div class="col-md-6">
            <asp:Label ID="lblErrorComponente" CssClass="label label-danger fa-2x" runat="server"></asp:Label>
            <br />
        </div>
        <p>&nbsp;</p>
        <!--Componentes-->
        <div class="col-md-3">
            <p>&nbsp;</p>
        </div>
        <div class="col-md-6 text-center">
            <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                <LayoutTemplate>
                    <table class="table table-hover table-bordered table-condensed">
                        <tr style="background-color: #337ab7; color: white;">
                            <td>Componente</td>
                            <td>Eliminar</td>
                        </tr>
                        <tr id="itemPlaceholder" runat="server"></tr>
                    </table>
                </LayoutTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("Componente") %></td>
                        <td class="text-center">
                            <asp:LinkButton ID="LinkButton1" runat="server" CommandName="eliminar" CommandArgument='<%# Eval("id") %>'>
                                <i class="fas fa-times text-danger fa-2x"></i>
                            </asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>

            </asp:ListView>
        </div>
        <div class="col-md-3">
            <p>&nbsp;</p>
        </div>
    </div>

  
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <!-- INICIA REGION DE MODALES DE ACCESO DE CALIDAD-->
    <!--Modal Login Simple-->
    <div class="modal" id="myLogin" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2" aria-hidden="true" data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel2">Componente incorrecto requiere autorización</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnLogin" EventName="Click" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <div id="Div1" class="form-group">
                                <span class="fa-2x text-primary">Usuario</span>
                                <asp:TextBox ID="txtUsuario" CssClass="form-control" runat="server" ValidationGroup="usuario"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredUser" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir el Usuario !"
                                    ControlToValidate="txtUsuario" ForeColor="White">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div id="Div2" class="form-group">
                                <span class="fa-2x text-primary">Contraseña</span>
                                <asp:TextBox ID="txtPass" CssClass="form-control" runat="server" ValidationGroup="usuario" TextMode="Password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredPass" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir la Contraseña !"
                                    ControlToValidate="txtPass" ForeColor="White">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="lblErrorLogin" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnLogin" runat="server" Text="Acceder" CssClass="btn btn-success fa-3x" OnClick="btnLogin_Click" ValidationGroup="usuario" />
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button3" runat="server" onclick="focusParte()">Cancelar</button>
                        </div>
                        <asp:HiddenField ID="hdfCalidad" runat="server" />
                        <asp:HiddenField ID="hdfIdCalidad" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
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
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="Timer2" EventName="Tick" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body text-center">
                            <asp:Timer ID="Timer2" runat="server" OnTick="Timer2_Tick" Interval="3000" Enabled="false"></asp:Timer>
                            <!--Imagen-->
                            <img src="recursos/scan.gif" onclick="window.location.assign('appurl2://algo')" />
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button4"
                                onclick="focusParte()">
                                Cancelar</button>
                        </div>
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <asp:HiddenField ID="HiddenField2" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal Login QR-->
    <div class="modal fade" id="myQR" tabindex="-1" role="dialog" aria-labelledby="myModalLabelQR" aria-hidden="true" data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabelQR">Autorizacion QR</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel10" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="TextQR" EventName="TextChanged" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <!--Imagen-->
                            <img src="recursos/qr.gif" style="width: 600px; height: auto;" />
                            <img src="recursos/rfid-logo.jpg" style="width: 600px; height: auto;" />
                            <div id="DivQR" class="form-group">
                                <!--<span class="fa-2x text-primary">QR</span>-->
                                <!-- Text QR -->
                                <asp:TextBox ID="TextQR" runat="server" ValidationGroup="QR" OnTextChanged="btnQR_Click" AutoCompleteType="Disabled" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir el Usuario !"
                                    ControlToValidate="TextQR" ForeColor="White" ValidationGroup="QR">
                                </asp:RequiredFieldValidator>
                            </div>                            
                        </div>
                        <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="lblErrorQR" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer">
                           <!--<asp:Button ID="btnQR" runat="server" Text="Acceder" CssClass="btn btn-success fa-3x" OnClick="btnQR_Click" ValidationGroup="usuario" />-->
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button7" runat="server" onclick="focusParte()" validationgroup="QR">Cancelar</button>
                        </div>
                        <asp:HiddenField ID="HiddenField9" runat="server" />
                        <asp:HiddenField ID="HiddenField10" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
        
</asp:Content>