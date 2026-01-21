<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="Principal.aspx.cs" Inherits="Aplicacion_Principal" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .custom-modal .modal-dialog {
            position: fixed;
            top: 5%; /* Ajusta el valor según la posición deseada */
            left: 41.5%;
            transform: translate(-50%, -20%); /* Ajuste horizontal y vertical para centrar */
            width: 450px; /* Asegúrate de que coincida con el ancho definido inline */
            height: auto; /* Ajusta la altura según sea necesario */
        }

        .oculto {
            display: none;
        }

        .letraGrande {
            font-size: 20px;
        }

        .colorRojo:focus {
            border-color: red; /* Cambia el color del borde cuando está en foco */
            box-shadow: 0 0 5px red; /* Añade una sombra para un efecto más visible */
        }

        .btn-medium {
            font-size: 2.5rem; /* Ajusta el tamaño de fuente según sea necesario */
            padding: 3px 6px; /* Ajusta el relleno para el tamaño deseado */
        }
    </style>
<style>
    .plc-dot {
        display: inline-block;
        width: 15px;
        height: 15px;
        border-radius: 50%;
        margin-right: 6px;
    }
    .plc-dot-ok {
        background-color: #5cb85c; /* verde */
    }
    .plc-dot-error {
        background-color: #d9534f; /* rojo */
    }
</style>

<style>
/* ========================================
   LABELS Y TEXTO
   ======================================== */

/* Estilos para los labels principales con ancho completo */
.label-wl {
    width: 90%;
    display: inline-block;
}

/* Títulos de secciones con color gris */
.section-title {
    color: #646464;
}

/* Línea separadora horizontal */
.separator {
    color: black;
    border-top: 5px solid #646464;
}
</style>


    <script>
        function CalidadHuella() {
            //mostramos la aplicacion de huella
            window.location.assign('appurl2://algo')
            //mostramos el modal del login de huella
            $("#myHuella").modal("show");
        }
        function CalidadHuella1() {
            //mostramos la aplicacion de huella
            window.location.assign('appurl2://algo')
            //mostramos el modal del login de huella
            $("#myHuella1").modal("show");
        }
        function CalidadQR() {
            //mostramos el modal del login de QR
            $("#ContentPlaceHolder1_TextQR").focus();
            $("#myQR").modal("show");


        }
        function CalidadQR1() {
            //mostramos el modal del login de QR
            $("#ContentPlaceHolder1_TextQR1").focus();
            $("#myQR1").modal("show");


        }
        function CalidadHuellaHU() {
            //mostramos la aplicacion de huella
            window.location.assign('appurl2://algo')
            //mostramos el modal del login de huella
            $("#myHuellaHU").modal("show");
        }

        function mostrarAlerta(ruta) {
            $("#iframeAlert").attr('src', 'about:blank');
            setTimeout(function () {
                $("#iframeAlert").attr("src", ruta);
            }, 50);
            $("#myAlert").modal("show");
        }

        function limpiarLectura() {
            //limpiamos los campos del modal
            $("#<%= ErrorLecturaLbl.ClientID %>").html('');
            $("#<%= botonesLectura.ClientID %>").css('display', 'none');
            $("#<%= lecturaTxt.ClientID%>").val('');
            $('#myLectura').modal('show');
            $("#<%= lecturaTxt.ClientID %>").val('');
            $("#<%= lecturaTxt.ClientID %>").focus();
        }

        function lostPaccar() {
            $("#lblLectura").css('display', 'none');
            $('#myFoco').modal('show');
        }

        function focusPaccar() {
            $("#myFoco").modal("hide");
            $("#<%= lecturaTxt.ClientID %>").focus();
            $("#lblLectura").attr('style', '');
        }
        function cerrarQR() {
            //cerramos el modal de QR
            $("#myQR2").modal("hide");
        }
        //funcion que mandamos llamar dentro de la modal leercodigo
        function focusLectura() {

            $("#<%= txtLeerCodigo.ClientID %>").focus();
        }

        //funcion que mandamos llamar dentro de la modal leercodigo
        function focusLecturaStdPack() {

            $("#<%= txtEscanearStdPack.ClientID %>").focus();
        }

        //funcion que mandamos llamar dentro de la modal 
        function focusLecturaEscaneado() {
            $("#<%= txtimpresoEscaneado.ClientID %>").focus();
        }

        //funcion que mandamos llamar dentro de la modal 
        function focusEtiquetaScrap() {
            $("#<%= txtimpresoEscaneado.ClientID %>").focus();
        }



    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <p>&nbsp;</p>

    <!-- ========================================
     CAMPOS OCULTOS / HIDDEN FIELDS
     ======================================== -->

<!-- Datos del cliente -->
<asp:HiddenField runat="server" ID="hdCCliente" />
<asp:HiddenField runat="server" ID="hdCliente" />
<asp:HiddenField ID="hdBolsa" runat="server" />
<asp:HiddenField ID="hdPaquete" runat="server" />
<asp:HiddenField ID="hdDireccion" runat="server" />
<asp:HiddenField ID="hdStdPack" runat="server" />
<asp:HiddenField ID="hdOprimioCalidad" runat="server" />

<!-- Sensores IO-Link -->
<asp:HiddenField ID="hdSensor1" runat="server" />
<asp:HiddenField ID="hdSensor2" runat="server" />

<!-- Configuración de sensores -->
<asp:HiddenField ID="hdPresencia" runat="server" />
<asp:HiddenField ID="hdSensor1Activo" runat="server" />
<asp:HiddenField ID="hdSensor2Activo" runat="server" />

<!-- Distancias de sensores -->
<asp:HiddenField ID="distanciaSensor1" runat="server" />
<asp:HiddenField ID="distanciaSensor2" runat="server" />

<!-- Tiempos de detección -->
<asp:HiddenField ID="tiempoDeteccion1" runat="server" />
<asp:HiddenField ID="tiempoDeteccion2" runat="server" />

<!-- Control de calidad -->
<asp:HiddenField ID="auxftq" runat="server" />

<!-- Scrap y modal -->
<asp:HiddenField ID="codigoScrapEscaneado" runat="server" />
<asp:HiddenField ID="modalMostrado" runat="server" />

<!-- Notificaciones -->
<asp:HiddenField ID="hdTiempoCorreo" runat="server" />
<asp:HiddenField ID="hdCorreosEnviar" runat="server" />
<asp:HiddenField ID="hdIdFilas" runat="server" />

<!-- Mensajes y perfil -->
<asp:HiddenField ID="MensajePrueba" runat="server" />
<asp:HiddenField ID="PerfilUsuarioDescanso" runat="server" />
<asp:HiddenField ID="hdTiempoTranscurrido" runat="server" />

<!-- Control de proceso -->
<asp:HiddenField ID="finHU" runat="server" Value="" />
<asp:HiddenField ID="valueSuceso" runat="server" Value="" />
<asp:HiddenField ID="attempt" runat="server" Value="0" />
<asp:HiddenField ID="attemptStdPack" runat="server" Value="0" />
    <!--Area de los campos-->
<div class="col-md-8">
        
        <div class="row" style="margin:0; padding:0;">
            <div class="col-md-10">
                <div class="fa-3x">
                    <i class="fas fa-clipboard-list text-primary"></i>
                    <asp:Label ID="lblWL" runat="server" Text="S/N" CssClass="text-center label-wl"></asp:Label>
                    <hr class="separator" />
                </div>
                <div class="text-center text-primary">
                    <span class="fa-2x section-title">2.- N° Orden/WorkList (# de Parte)</span>
                </div>
            </div>
            
            <div class="col-md-2"></div>
        </div>

        <p>&nbsp;</p>
        <p>&nbsp;</p>
        
        <div class="row" style="margin:0; padding:0;">
            <div class="col-md-10">
                <div class="fa-3x">
                    <i class="fas fa-draw-polygon text-primary"></i>
                    <asp:Label ID="lblMoldePRD" runat="server" Text="S/N" CssClass="text-center label-wl"></asp:Label>
                    <asp:Label ID="lblGage" runat="server" Visible="false" Text="S/N" CssClass="text-center label-wl"></asp:Label>
                    <hr class="separator" />
                </div>
                <div class="text-center text-primary">
                    <span class="fa-2x section-title">3.- Molde</span>
                </div>
            </div>

            <div class="col-md-2">
                <div class="fa-3x text-center">
                    <asp:Label ID="lblSp" runat="server" Text="0"></asp:Label>
                    <hr class="separator" />
                </div>
                <div class="text-center text-primary">
                    <span class="fa-2x section-title">Standar Pack</span>
                </div>
            </div>
        </div>

        <div class="col-md-2 oculto">
            <div class="fa-3x text-center">
                <asp:Label ID="lblBolsa" runat="server" Text="0"></asp:Label>
                <hr class="separator" />
            </div>
            <div class="text-center text-primary">
                <span class="fa-2x section-title">StdPack Bolsa</span>
            </div>
        </div>
        
        <div class="clearfix"></div>
        <p>&nbsp;</p>
        <br />

        <div class="col-md-4">
            <div class="fa-3x">
                <asp:Label ID="lblPieza" runat="server" Text="0" CssClass="text-center label-wl"></asp:Label>
                <hr class="separator" />
            </div>
            <div class="text-center text-primary">
                <span class="fa-2x section-title">4.- Piezas</span>
            </div>
        </div>

        <div class="col-md-2">
            <div class="fa-3x text-center">
                <asp:Label ID="lblCaja" runat="server" Text="0"></asp:Label>
                <asp:Label runat="server" Text="/"></asp:Label>
                <asp:Label ID="lblStdPack" runat="server" Text="0"></asp:Label>
                <hr class="separator" />
            </div>
            <div class="text-center text-primary">
                <span class="fa-2x section-title">Cajas</span>
            </div>
        </div>

        <div class="col-md-1 oculto">
            <div class="fa-3x text-center">
                <asp:Label ID="lblPiezaBolsa" runat="server" Text="0"></asp:Label>
                <hr class="separator" />
            </div>
            <div class="text-center text-primary">
                <span class="fa-2x section-title">Bolsa</span>
            </div>
        </div>

        <div class="col-md-4">
            <div class="fa-3x text-center">
                <asp:Label ID="lblTotal" runat="server" Visible="false" Text="0"></asp:Label>
                <asp:Label ID="lblPiezasBuenasPrincipal" runat="server" Text="0"></asp:Label>
                <asp:Label runat="server" Text="/"></asp:Label>
                <asp:Label ID="lblTotalOrden" runat="server" Text="/ 0"></asp:Label>
                <hr class="separator" />
            </div>
            <div class="text-center text-primary">
                <span class="fa-2x section-title">Buenas / Objetivo</span>
            </div>
        </div>

        <div class="col-md-1">
            <div class="fa-3x text-center">
                <asp:Label ID="lblScrap" runat="server" Text="0"></asp:Label>
                <hr class="separator" />
            </div>
            <div class="text-center text-primary">
                <span class="fa-2x section-title">Scrap</span>
            </div>
        </div>

        <div class="col-md-1">
            <div class="fa-3x text-center">
                <asp:Label ID="lblTodasLasPiezas" runat="server" Text="0"></asp:Label>
                <hr class="separator" />
            </div>
            <div class="text-center text-primary">
                <span class="fa-2x section-title">Total</span>
            </div>
        </div>

        <br />
        <asp:Label ID="lblError" CssClass="label label-danger fa-2x" runat="server"></asp:Label>
        <br />
    </div>
    <p>&nbsp;</p>

    <!--Botones-->
    <div class="col-md-8">
        <asp:LinkButton ID="lkbWL" runat="server" CssClass="btn btn-primary fa-2x" OnClick="lkbWL_Click" CausesValidation="false">
            <i class="fas fa-clipboard-list"></i>Iniciar WorkList
     
        </asp:LinkButton>

        <asp:LinkButton ID="cambiarImpresora" runat="server" CssClass="btn btn-primary fa-2x" OnClick="cambiarImpresora_Click" CausesValidation="false">
           <i class="fas fa-print"></i>
        </asp:LinkButton>
        <asp:Label ID="tipoImpresora" runat="server" Font-Bold="True" Font-Size="15pt" Text="0"></asp:Label>
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <%--&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>

        <asp:LinkButton ID="btnMostrarPLC" runat="server" CssClass="btn btn-success fa-2x" OnClick="mostrarPLC_Click" CausesValidation="false" Visible="false">
           <i class="fas fa-exclamation"></i>
           <span id="btnText"></span>
        </asp:LinkButton>

        <div class="pull-right">
            <asp:LinkButton ID="lkbTerminar" runat="server" CssClass="btn btn-primary fa-2x" OnClick="lkbTerminar_Click" CausesValidation="false">
                <i class="fas fa-sign-out-alt"></i>Terminar
            </asp:LinkButton>
        </div>
    </div>
    <!--Caja de texto de lectura de pieza-->
    <asp:TextBox ID="txtParte" runat="server" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"
        OnTextChanged="txtParte_TextChanged" AutoCompleteType="Disabled">
    </asp:TextBox>

    <!--botones de calidad y administracion-->
    <div class="text-center" style="position: absolute; bottom: 70px; width: 100%;">
        <div class="col-md-8"></div>
        <div class="col-md-2">
            <asp:LinkButton ID="btnCalidad" runat="server" Visible="false" OnClick="btnCalidad_Click" CssClass="btn btn-primary" CausesValidation="false">
                <i class=" fas fa-qrcode fa-3x"></i>
            </asp:LinkButton>
        </div>
        <div class="col-md-2">
            <button id="btnAdmin" type="button" class="btn btn-primary" onclick="administracion()">
                <i class="fas fa-cog fa-3x"></i>
            </button>
        </div>
    </div>

    <!--Modal de impresion-->
    <div class="modal fade" id="modalImprimir" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #6DBB43; border: 5px solid #6DBB43;">
                <div class="modal-header" style="background-color: #6DBB43; color: #fff;">
                    <h4 class="modal-title" id="myModalLabel1">Imprimiendo</h4>
                </div>
                <div class="modal-body fa-3x text-center">
                    Imprimiendo etiquetas

                    <br />
                    <asp:Label ID="lblTiempo" runat="server" CssClass="label label-success"></asp:Label>
                </div>
                <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                    <Triggers></Triggers>
                    <ContentTemplate>
                        <asp:Timer ID="Timer1" runat="server" OnTick="Timer1_Tick" Enabled="false"></asp:Timer>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal Login Simple-->
    <div class="modal" id="myLogin" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel2">Autorizacion</h3>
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
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button3" runat="server" onclick="hideModalFront(myLogin)">Cancelar</button>
                        </div>
                        <asp:HiddenField ID="hdfCalidad" runat="server" />
                        <asp:HiddenField ID="hdfIdCalidad" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal Login Simple 1-->
    <div class="modal" id="myLogin1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel5"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel5">Autorizacion 1</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel13" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnLogin1" EventName="Click" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <div id="Div1us" class="form-group">
                                <span class="fa-2x text-primary">Usuario</span>
                                <asp:TextBox ID="txtUsuario1" CssClass="form-control" runat="server" ValidationGroup="user1" CausesValidation="false"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredUser1" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir el Usuario !"
                                    ControlToValidate="txtUsuario1" ForeColor="White">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div id="Div2pass" class="form-group">
                                <span class="fa-2x text-primary">Contraseña</span>
                                <asp:TextBox ID="txtPass1" CssClass="form-control" runat="server" ValidationGroup="user1" TextMode="Password" CausesValidation="false"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredPass1" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir la Contraseña !"
                                    ControlToValidate="txtPass1" ForeColor="White">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="lblErrorLogin1" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="btnLogin1" runat="server" Text="Acceder" CssClass="btn btn-success fa-3x" OnClick="btnLogin1_Click" ValidationGroup="user1" CausesValidation="false" />
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button15" runat="server" onclick="focusParte()">Cancelar</button>
                        </div>
                        <asp:HiddenField ID="hdfCalidad1" runat="server" />
                        <asp:HiddenField ID="hdfIdCalidad1" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal Login Huella-->
    <div class="modal fade" id="myHuella" tabindex="-1" role="dialog" aria-labelledby="myModalLabel4"  data-backdrop="static">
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
                                onclick="hideModalFront(myHuella)">
                                Cancelar</button>
                        </div>
                        <asp:HiddenField ID="HiddenField1" runat="server" />
                        <asp:HiddenField ID="HiddenField2" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal Login Huella 1-->
    <div class="modal fade" id="myHuella1" tabindex="-1" role="dialog" aria-labelledby="myModalLabel4"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel6">Autorizacion Huella 1</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel14" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="Timer2" EventName="Tick" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body text-center">
                            <asp:Timer ID="Timer4" runat="server" OnTick="Timer2_Tick1" Interval="3000" Enabled="false"></asp:Timer>
                            <!--Imagen-->
                            <img src="recursos/scan.gif" onclick="window.location.assign('appurl2://algo')" />
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button4-4"
                                onclick="focusParte()">
                                Cancelar</button>
                        </div>
                        <asp:HiddenField ID="HiddenField13" runat="server" />
                        <asp:HiddenField ID="HiddenField14" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal Login QR-->
    <div class="modal fade" id="myQR" tabindex="-1" role="dialog" aria-labelledby="myModalLabelQR"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabelQR">Autorizacion QR - RFID</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel10" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="TextQR" EventName="TextChanged" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <!--Imagen-->
                            <img src="recursos/qr.gif" style="width: 550px; height: auto;" />
                            <img src="recursos/rfid-logo.jpg" style="width: 550px; height: auto;" />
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
                            <!-- <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button7777" runat="server" onclick="hideModalFront(myQR)" validationgroup="QR">Cancelar</button> -->
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button7" runat="server" onclick="hideModalFront('myQR')" validationgroup="QR">Cancelar</button>
                        </div>
                        <asp:HiddenField ID="HiddenField9" runat="server" />
                        <asp:HiddenField ID="HiddenField10" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal Login QR 1-->
    <div class="modal fade" id="myQR1" tabindex="-1" role="dialog" aria-labelledby="myModalLabelQR1"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabelQR1">Autorizacion QR 1 - RFID</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel12" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="TextQR" EventName="TextChanged" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <!--Imagen-->
                            <img src="recursos/qr.gif" style="width: 600px; height: auto;" />
                            <img src="recursos/rfid-logo.jpg" style="width: 600px; height: auto;" />
                            <div id="DivQR1" class="form-group">
                                <!--<span class="fa-2x text-primary">QR</span>-->
                                <!-- Text QR -->
                                <asp:TextBox ID="TextQR1" runat="server" ValidationGroup="QR" OnTextChanged="btnQR_Click1" AutoCompleteType="Disabled" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir el Usuario !"
                                    ControlToValidate="TextQR" ForeColor="White" ValidationGroup="QR">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="lblErrorQR1" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer">
                            <%--<asp:Button ID="btnQR" runat="server" Text="Acceder" CssClass="btn btn-success fa-3x" OnClick="btnQR_Click" ValidationGroup="usuario" />--%>
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button10" runat="server" onclick="focusParte()" validationgroup="QR">Cancelar</button>
                        </div>
                        <asp:HiddenField ID="HiddenField11" runat="server" />
                        <asp:HiddenField ID="HiddenField12" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal para QR primera pza-->
    <div class="modal" id="myQR2" tabindex="-1" role="dialog" aria-labelledby="myModalLabelQR2"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabelQR2">Autorizacion QR - RFID</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel11" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="TextBox1" EventName="TextChanged" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <!--Imagen-->
                            <img src="recursos/qr.gif" style="width: 600px; height: auto;" />
                            <img src="recursos/rfid-logo.jpg" style="width: 600px; height: auto;" />
                            <div id="DivQR2" class="form-group">
                                <!-- Text QR -->
                                <asp:TextBox ID="TextBox1" CssClass="form-control" runat="server" ValidationGroup="QR2" OnTextChanged="btnQR_Click2" AutoCompleteType="Disabled" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"></asp:TextBox>

                            </div>
                        </div>
                        <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal" id="Button5" runat="server" onclick="focusParte()" validationgroup="QR">Cancelar</button>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal para continuar con HU numero de parte erroneo-->
    <div class="modal" id="modalContinuar" tabindex="-1" role="dialog" aria-label="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #338ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myContinuar">La falla fue la siguiente</h3>
                </div>
                <div class="modal-body" style="background-color: #fff; color: #000;">
                    <div class="text-center fa-md">
                        <asp:Label ID="Label2" runat="server" CssClass="label label-danger fa-lg">Error escaneo de etiqueta HU</asp:Label>
                    </div>
                    <p></p>
                    <p></p>
                    <div class="form-group text-center">
                        <span class="h3">Se esperaba: </span>
                        <asp:Label ID="HUcorrecto" runat="server" CssClass="label label-success fa-lg"></asp:Label>
                        <p></p>
                        <span class="h3">Se escaneó:</span>
                        <asp:Label ID="HUincorrecto" runat="server" CssClass="label label-danger fa-lg"></asp:Label>
                    </div>
                    <div class="modal-footer" style="align-content: center; text-align: center;">
                        <asp:Button ID="ContinuarSi" runat="server" Text="Aceptar" CssClass="btn btn-success fa-lg" ValidationGroup="HUerror" OnClick="btnAceptarHU_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--Modal para continuar con HU numero de parte erroneo-->
    <div class="modal" id="modalContinuarStdPack" tabindex="-1" role="dialog" aria-label="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #338ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myContinuarStdPack">La falla fue la siguiente</h3>
                </div>
                <div class="modal-body" style="background-color: #fff; color: #000;">
                    <div class="text-center fa-md">
                        <asp:Label ID="Label22" runat="server" CssClass="label label-danger fa-lg">Error escaneo de etiqueta HU</asp:Label>
                    </div>
                    <p></p>
                    <p></p>
                    <div class="form-group text-center">
                        <span class="h3">Se esperaba: </span>
                        <asp:Label ID="HUcorrectoStdPack" runat="server" CssClass="label label-success fa-lg"></asp:Label>
                        <p></p>
                        <span class="h3">Se escaneó:</span>
                        <asp:Label ID="HUincorrectoStdPack" runat="server" CssClass="label label-danger fa-lg"></asp:Label>
                    </div>
                    <div class="modal-footer" style="align-content: center; text-align: center;">
                        <asp:Button ID="ContinuarSi2" runat="server" Text="Aceptar" CssClass="btn btn-success fa-lg" ValidationGroup="HUerror" OnClick="btnAceptarHUStdPack_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--Modal para continuar con HU numero de parte erroneo-->
    <div class="modal" id="modalContinuarFinHU" tabindex="-1" role="dialog" aria-label="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #338ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myContinuarFinHU">La falla fue la siguiente</h3>
                </div>
                <div class="modal-body" style="background-color: #fff; color: #000;">
                    <div class="text-center fa-md">
                        <asp:Label ID="Label29" runat="server" CssClass="label label-danger fa-lg">Error escaneo de etiqueta HU</asp:Label>
                    </div>
                    <p></p>
                    <p></p>
                    <div class="form-group text-center">
                        <span class="h3">Se esperaba: </span>
                        <asp:Label ID="HUcorrectoFin" runat="server" CssClass="label label-success fa-lg"></asp:Label>
                        <p></p>
                        <span class="h3">Se escaneó:</span>
                        <asp:Label ID="HUincorrectoFin" runat="server" CssClass="label label-danger fa-lg"></asp:Label>
                    </div>
                    <div class="modal-footer" style="align-content: center; text-align: center;">
                        <asp:Button ID="Button11" runat="server" Text="Aceptar" CssClass="btn btn-success fa-lg" ValidationGroup="HUerror" OnClick="btnAceptarFinHU_Click" />
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--Modal Login HuellaHU-->
    <div class="modal fade" id="myHuellaHU" tabindex="-1" role="dialog" aria-labelledby="myModalLabel4"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myHUHuella">Autorizacion Huella</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel8" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="Timer2" EventName="Tick" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body text-center">
                            <asp:Timer ID="Timer3" runat="server" OnTick="Timer3_Tick" Interval="3000" Enabled="false"></asp:Timer>
                            <!--Imagen-->
                            <img src="recursos/scan.gif" onclick="window.location.assign('appurl2://algo')" />
                        </div>
                        <asp:HiddenField ID="HiddenField5" runat="server" />
                        <asp:HiddenField ID="HiddenField6" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal Lote y Usuarios-->
    <!-- Hidden para mostrarlo sin autorización-->
    <asp:HiddenField ID="HiddenFieldLote" runat="server" Value="False" />
    <div class="modal fade" id="myLote" tabindex="-1" role="dialog" aria-labelledby="myModalLabel3"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel3">LOTE</h3>
                </div>
                <div class="modal-body">
                    <div class="form-group">
                        <div class="form-group">
                            <span class="fa-2x text-primary">Standar Pack</span>
                            <asp:TextBox ID="txtPack" CssClass="form-control" runat="server" ValidationGroup="lotes"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ValidationExpression="^[0-9]*"
                                ControlToValidate="txtPack" ForeColor="White" ErrorMessage="Solo Numeros!" CssClass="label label-danger fa-2x">
                            </asp:RegularExpressionValidator>
                        </div>
                        <div class="form-group" runat="server" id="vistaBolsa">
                            <span class="fa-2x text-primary">Bolsa</span>
                            <asp:TextBox ID="txtBolsa" CssClass="form-control" runat="server" ValidationGroup="lotes"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ValidationExpression="^[0-9]*"
                                ControlToValidate="txtBolsa" ForeColor="White" ErrorMessage="Solo Numeros!" CssClass="label label-danger fa-2x">
                            </asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="btnLote" runat="server" Text="Autorizar" CssClass="btn btn-success fa-2x" OnClick="btnLote_Click" ValidationGroup="lotes" />
                        <button type="button" class="btn btn-warning fa-2x" data-toggle="modal" data-target="#myReImp">Imprimir</button>
                        <button type="button" class="btn btn-danger fa-2x" data-dismiss="modal" id="Button2" runat="server" onclick="focusParte()">Cancelar</button>
                    </div>
                    <asp:HiddenField ID="hdfLote" runat="server" />
                    <hr />
                    <div class="form-group">
                    <asp:HyperLink ID="lnkRecuperarGolpes" runat="server"
                        CssClass="btn btn-info btn-block fa-2x"
                        Visible="false">
                        <i class="fa fa-history"></i> Recuperar Golpes Perdidos
                    </asp:HyperLink>

                    </div>
<div class="form-group">
    <asp:LinkButton ID="btnSwichModoLectura" runat="server"
        CssClass="btn btn-warning btn-block fa-2x"
        OnClick="btnSwichModoLectura_Click"
        CausesValidation="false"
        UseSubmitBehavior="false">
        <i class="fas fa-exchange-alt"></i> Cambiar Modo de Lectura
    </asp:LinkButton>
</div>

                </div>
            </div>
        </div>
    </div>

    <!--Modal de reimpresion-->
    <div class="modal fade" id="modalReimprimir" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #6DBB43; border: 5px solid #6DBB43;">
                <div class="modal-header" style="background-color: #6DBB43; color: #fff;">
                    <h4 class="modal-title" id="tituloModalReimprimir">Imprimiendo</h4>
                </div>
                <div class="modal-body fa-3x text-center">
                    Reimprimiendo etiquetas

                    <br />
                    <asp:Label ID="Label8" runat="server" CssClass="label label-success"></asp:Label>
                </div>
                <asp:UpdatePanel ID="UpdatePanel20" runat="server">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="Timer7" EventName="Tick" />
                    </Triggers>
                    <ContentTemplate>
                        <asp:Timer ID="Timer7" runat="server" OnTick="Timer7_Tick" Enabled="false" Interval="2000"></asp:Timer>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!-- Modal para la Reimpresión de Etiquetas -->
    <div class="modal" id="myReImp" tabindex="-1" role="dialog" aria-labelledby="myModalLabel8"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #000000;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel8">Re Impresión Etiquetas</h3>
                </div>
                <div class="modal-body">
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlEtiqueta" EventName="SelectedIndexChanged" />
                        </Triggers>

                        <ContentTemplate>
                            <!-- Tipo de etiqueta -->
                            <div class="form-group">
                                Tipo de etiqueta
                                <asp:DropDownList ID="ddlEtiqueta" runat="server" CssClass="form-control"
                                    ValidationGroup="etiqueta" AutoPostBack="true">
                                    <asp:ListItem Selected Value="individual">Individual</asp:ListItem>
                                    <asp:ListItem Value="stdPack">Standar Pack</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <!-- Etiqueta a reimprimir -->
                            <div class="form-group">
                                <asp:Label ID="lblEtiqueta" runat="server" Text="Etiqueta a reimprimir"></asp:Label>
                                <asp:TextBox ID="txtEtiquetaReimprimir" runat="server" CssClass="form-control" ValidationGroup="etiqueta"></asp:TextBox>
                            </div>

                            <!-- kit -->
                            <div class="form-group">
                                <asp:Label ID="lblKit" runat="server" Text="Kit"></asp:Label>
                                <asp:DropDownList ID="ddlKit" runat="server" CssClass="form-control" Enabled="false" ValidationGroup="etiqueta">
                                    <asp:ListItem Value="0" Text="Seleccionar"></asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator runat="server" ID="errorKit" ControlToValidate="ddlKit"
                                    ErrorMessage="Falta seleccionar el Kit" CssClass="label label-danger" ForeColor="white">
                                </asp:RequiredFieldValidator>
                            </div>

                            <!-- Cantidad -->
                            <div class="form-group">
                                Cantidad
                                <asp:TextBox ID="txtCantidad" Enabled="false" runat="server" CssClass="form-control" ValidationGroup="etiqueta" Text="1"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtCantidad" ValidationExpression="^[0-9]*"
                                    CssClass="label label-danger" ForeColor="White" ErrorMessage="Solo Números 1-0 !" ValidationGroup="etiqueta">
                                </asp:RegularExpressionValidator>
                            </div>

                            <!-- Observaciones -->
                            <div class="form-group">
                                Observaciones / Motivo de la reimpresión
                                <asp:TextBox ID="txtObs" runat="server" CssClass="form-control" ValidationGroup="etiqueta" Text=""
                                    Rows="5" TextMode="MultiLine">
                                </asp:TextBox>
                                <asp:RequiredFieldValidator runat="server" ID="errorObs" ControlToValidate="txtObs"
                                    ErrorMessage="Por favor ingrese observaciones / Motivo de la reimpresión" CssClass="label label-danger" ForeColor="white" ValidationGroup="etiqueta">
                                </asp:RequiredFieldValidator>
                            </div>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <asp:Label ID="lblErrorMotivo" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                </div>
                <div class="modal-footer">
                    <div class="form-group text-center">
                        <asp:Button ID="btnImp" runat="server" Text="Reimprimir" ValidationGroup="etiqueta" CssClass="btn btn-success fa-3x"
                            OnClick="btnImp_Click" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    
                        <button type="button" class="btn btn-danger fa-3x" data-dismiss="modal">Cancelar</button>
                    </div>
                </div>
            </div>
        </div>
    </div>



    <!--Modal para TIGERCAT-->
    <div class="modal" id="myTiger" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog modal-lg modal-dialog-centered" role="document" style="width: 50%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close" style="background-color: red">
                        <span >&times;</span></button>
                    <h3 class="modal-title" id="myTigerLabel">TigerCat</h3>
                </div>
                <div class="modal-body">
                    <iframe src="ListaPaquete.aspx?id=<%= Request.QueryString["id"] %>&ln=<%= Request.QueryString["ln"] %>"
                        frameborder="0" width="100%" height="600"></iframe>
                </div>
                <center>
                    <asp:LinkButton ID="btnCalidad1" runat="server" Visible="true" OnClick="btnCalidad1_Click" CssClass="btn btn-primary" CausesValidation="false">
                        <i class=" fas fa-qrcode fa-3x"></i>
                    </asp:LinkButton>
                </center>
                &nbsp;&nbsp

            </div>
        </div>
    </div>

    <!--Modal para las Secciones-->
    <div class="modal" id="mySeccion" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog modal-lg modal-dialog-centered" role="document" style="width: 50%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: black;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="mySeccionLabel">Secciones</h3>
                </div>
                <div class="modal-body">
                    <h2 class="text-center">Escanea la Seccion del Producto
                    </h2>
                    <div class="text-center">
                        <i class="fa fa-qrcode fa-5x"></i>
                    </div>
                    <p>&nbsp;</p>
                    <div class="text-center">
                        <asp:Label ID="lblErrorSec" CssClass="label label-danger fa-2x" runat="server"></asp:Label>
                    </div>
                    <asp:TextBox ID="txtSeccion" runat="server" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"
                        OnTextChanged="txtSeccion_TextChanged">
                    </asp:TextBox>
                    <asp:HiddenField runat="server" ID="hdfidSeccion" />

                </div>
            </div>
        </div>
    </div>

    <!--Modal para Scrap-->
    <div class="modal" id="myScrap" tabindex="-1" role="dialog" aria-labelledby="myModalLabelX"  data-backdrop="static">
        <div class="modal-dialog modal-lg modal-dialog-centered" role="document" style="width: 45%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #c27925; border: 5px solid #c27925; color: black;">
                <div class="modal-header" style="background-color: #c27925;">
                    <h3 class="modal-title" id="myScrapLabel">Scrap</h3>
                </div>
                <div class="modal-body">
                    <h2 class="text-center">Ingresa la Cantidad de Piezas de Scrap</h2>
                    <br />
                    <div class="text-center">
                        <asp:Label ID="lblTotalScrap" runat="server" CssClass="label label-info fa-1x"></asp:Label>
                        <div style="width: 20%; float: left;">&nbsp;</div>
                        <div style="width: 50%; float: left;">
                            <asp:TextBox ID="txtScrap" runat="server" CssClass="form-control" ValidationGroup="scrap" Text="0"></asp:TextBox>
                            <br />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Falta llenar el campo"
                                CssClass="label label-danger fa-2x" ForeColor="White" ControlToValidate="txtScrap"
                                ValidationGroup="scrap">
                            </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ValidationExpression="^[0-9]*"
                                ControlToValidate="txtScrap" ForeColor="White" ErrorMessage="Solo Numeros!" CssClass="label label-danger fa-2x"
                                ValidationGroup="scrap">
                            </asp:RegularExpressionValidator>
                        </div>
                        <div style="width: 20%;">&nbsp;</div>
                    </div>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="btnSinScrap" OnClick="btnSinScrap_Click" CssClass="btn btn-success fa-2x" runat="server" Text="Sin Scrap"
                        ValidationGroup="scrap" CausesValidation="false" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                    <asp:Button ID="btnScrap" OnClick="btnScrap_Click" CssClass="btn btn-primary fa-2x" runat="server" Text="Continuar"
                        ValidationGroup="scrap" CausesValidation="true" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;

                    <asp:Button ID="btnCerrarScrap" OnClick="btnCerrarScrap_Click" CssClass="btn btn-danger fa-2x" runat="server" Text="Cerrar"
                        ValidationGroup="scrap" CausesValidation="false" />
                </div>
            </div>
        </div>
    </div>

    <!--Modal para alertas-->
    <div class="modal" id="myAlert" tabindex="-1" role="dialog" aria-labelledby="myModalLabelX"  data-backdrop="static">
        <div class="modal-dialog modal-lg modal-dialog-centered" role="document" style="width: 50%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #c27925; border: 5px solid #c27925; color: black;">
                <div class="modal-header" style="background-color: #c27925;">
                    <h3 class="modal-title" id="myAlertLabel">Alerta</h3>
                </div>
                <div class="modal-body">
                    <h2 class="text-center">Alerta</h2>
                    <br />
                    <iframe width='100%' height='600px' id="iframeAlert"></iframe>
                </div>
                <div class="modal-footer">
                    <a href="Principal.aspx?id=<%= Request.QueryString["id"] %>&ln=<%= Request.QueryString["ln"] %>">
                        <button type="button" class="btn btn-danger fa-3x">Cerrar</button>
                    </a>
                </div>
            </div>
        </div>
    </div>

    <!--Modal para lectura de Etiqueta-->
    <div class="modal" id="myLectura" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: black;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myLecturaLabel2">Validación Etiquetas</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="lecturaTxt" EventName="TextChanged" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <div class="text-center fa-2x">
                                Escanear la etiqueta para validar que corresponda con el numero de parte de la Work List
                                
                                <br />
                                <i class="fa fa-barcode fa-2x"></i><i class="fa fa-barcode fa-2x"></i>
                            </div>
                            <!--Caja de texto de lectura de pieza-->
                            <asp:TextBox ID="lecturaTxt" runat="server" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"
                                OnTextChanged="lecturaTxt_TextChanged" AutoCompleteType="Disabled" onblur="lostPaccar();">
                            </asp:TextBox>
                        </div>
                        <!--Error Login-->
                        <div class="form-group text-center">
                            <label id="lblLectura" class="label label-success text-center fa-2x">Listo para Continuar</label>
                            <br />
                            <br />
                            <asp:Label ID="ErrorLecturaLbl" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer" runat="server" id="botonesLectura" visible="false">
                            <asp:Button ID="btnLecturaContinuar" runat="server" Text="Continuar" CssClass="btn btn-success fa-2x"
                                OnClick="btnLecturaContinuar_Click" ValidationGroup="usuario" />
                        </div>
                        <asp:HiddenField ID="hdLectura" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal para mensaje lectura de Etiqueta-->
    <div class="modal" id="myFoco" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: black;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myLecturaLabel23">Factal</h3>
                </div>
                <div class="modal-body">
                    <div class="text-center fa-2x">
                        Para Continuar, da clic en aceptar

                    </div>
                </div>
                <div class="modal-footer" runat="server">
                    <button type="button" class="btn btn-success" onclick="focusPaccar();">Aceptar</button>
                </div>
            </div>
        </div>
    </div>

    <!--Modal para lectura de HU-->
    <div class="modal" id="HU" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #FFF;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myLecturaHU">Escanear HU</h3>
                </div>
                <div class="modal-body" style="background-color: #E7E6E6;">
                    <div class="text-center fa-2x">
                        <div id="imagenHU" class="form-group">
                            <asp:Image ID="Image1" runat="server" CssClass="img-responsive" Style="display: inline-block"
                                ImageUrl="~/Aplicacion/recursos/hu.jpg" Width="500" Height="350" />
                        </div>

                        <div id="DivHU" class="form-group">
                            <asp:TextBox ID="txtHU" runat="server" OnTextChanged="txtHU_TextChanged" CssClass="form-control" AutoCompleteType="None"
                                AutoPostBack="true" CausesValidation="true" ValidationGroup="HU">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidatorHU" runat="server" CssClass="label label-danger" ErrorMessage="Falta escanear HU!"
                                ControlToValidate="txtHU" ForeColor="White">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="form-group">
                            <asp:Label ID="lblErrorHU" runat="server" CssClass="label label-danger fa-md"></asp:Label>
                            <asp:Label ID="lblAttemptsQty" runat="server" CssClass="label label-danger fa-md"></asp:Label>
                        </div>

                        <div class="modal-footer" style="align-content: center; text-align: center;">
                            <asp:Button ID="Button6" runat="server" Text="Aceptar" CssClass="btn btn-success fa-lg" ValidationGroup="HU" OnClick="btnHU_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!--Modal para lectura confirmacion de stdpack-->
    <div class="modal" id="confirmacionStdPack" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #FFF;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myLecturastdp">Escanear etiqueta Std Pack</h3>
                </div>
                <div class="modal-body" style="background-color: #E7E6E6;">
                    <div class="text-center fa-2x">
                        <div id="imagenHUpk" class="form-group">
                            <asp:Image ID="Image4" runat="server" CssClass="img-responsive" Style="display: inline-block"
                                ImageUrl="~/Aplicacion/recursos/hu.jpg" Width="500" Height="350" />
                        </div>

                        <div id="DivHU" class="form-group">
                            <asp:TextBox ID="txtEscanearStdPack" CssClass="form-control" runat="server" ValidationGroup="lotes"></asp:TextBox>
                            <%--<asp:TextBox ID="" runat="server" ValidationGroup="" 
                                onkeydown="if(event.key === 'Enter' || event.key === 'Tab') { enviarStdpackHu(); return false; }" 
                                OnTextChanged="txtEscanearStdPack_TextChanged" CausesValidation="true" CssClass="form-control">--%>
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" CssClass="label label-danger" ErrorMessage="Falta escanear etiqueta Std Pack!"
                                ControlToValidate="txtEscanearStdPack" ForeColor="White">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="form-group">
                            <asp:Label ID="lblErrorStdPack" Visible="false" runat="server" CssClass="label label-danger fa-md"></asp:Label>
                        </div>

                        <div class="modal-footer" style="align-content: center; text-align: center;">
                            <asp:RadioButtonList ID="ocultostdpack" runat="server" CssClass="fa-3x oculto" AutoPostBack="true"
                                OnSelectedIndexChanged="ocultostdpack_SelectedIndexChanged">
                                <asp:ListItem Text="Opción 1" Value="1" />
                            </asp:RadioButtonList>
                        </div>
                    </div>
                    <script>
                        //Hacer que la modal se muestre y el enter haga lo mismo que el button, y a partele damos delay al focus para que lo agarre bien
                        $(document).ready(function () {
                            $('#confirmacionStdPack').on('shown.bs.modal', function () {
                                $('#<%= lblErrorStdPack.ClientID %>').text('');
                            });
                            setTimeout(focusLecturaStdPack(), 500);
                            $('#confirmacionStdPack').on('keydown', function (e) {
                                if (e.key === 'Enter' || e.keyCode === 13 || e.key === 'Tab' || e.keyCode === 9) {
                                    e.preventDefault();
                                    // Desmarcar el primer radio button
                                    $('#<%= ocultostdpack.ClientID %> input[type="radio"]').first().removeAttr('checked');

                                        // Volver a hacer clic en el primer radio button
                                        $('#<%= ocultostdpack.ClientID %> input[type="radio"]').first().click();

                                        // Alternativamente, si quieres asegurarte de que el radio button esté seleccionado:
                                        $('#<%= ocultostdpack.ClientID %> input[type="radio"]').first().prop('checked', true);
                                }
                            });
                        });
                    </script>
                </div>
            </div>
        </div>
    </div>

    <!--Login para continuar con HU erroneo-->
    <div class="modal" id="loginErrorHU" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myLoginError">Autorizacion</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnLogin" EventName="Click" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <div id="Div1" class="form-group">
                                <span class="fa-2x text-primary">Usuario</span>
                                <asp:TextBox ID="txtUsuarioHU" CssClass="form-control" runat="server" ValidationGroup="usuarioHU"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredUserHU" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir el Usuario !"
                                    ControlToValidate="txtUsuarioHU" ForeColor="White">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div id="Div2" class="form-group">
                                <span class="fa-2x text-primary">Contraseña</span>
                                <asp:TextBox ID="txtPassHU" CssClass="form-control" runat="server" ValidationGroup="usuarioHU" TextMode="Password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredPassHU" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir la Contraseña !"
                                    ControlToValidate="txtPassHU" ForeColor="White">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="lblErrorUserHU" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="Button12" runat="server" Text="Acceder" CssClass="btn btn-success fa-3x" OnClick="btnLoginHU_Click" ValidationGroup="usuarioHU" />
                        </div>
                        <asp:HiddenField ID="HiddenField3" runat="server" />
                        <asp:HiddenField ID="HiddenField4" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <div class="modal" id="loginErrorHUStdPack" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myLoginErrorstdHU">Autorizacion</h3>
                </div>
                <asp:UpdatePanel ID="UpdatePanel9" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnLogin" EventName="Click" />
                    </Triggers>
                    <ContentTemplate>
                        <div class="modal-body">
                            <div id="Div1" class="form-group">
                                <span class="fa-2x text-primary">Usuario</span>
                                <asp:TextBox ID="txtUsuarioHUStdPack" CssClass="form-control" runat="server" ValidationGroup="usuarioHUStdPack"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredUserHUStdPack" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir el Usuario !"
                                    ControlToValidate="txtUsuarioHUStdPack" ForeColor="White">
                                </asp:RequiredFieldValidator>
                            </div>
                            <div id="Div2" class="form-group">
                                <span class="fa-2x text-primary">Contraseña</span>
                                <asp:TextBox ID="txtPassHUStdPack" CssClass="form-control" runat="server" ValidationGroup="usuarioHUStdPack" TextMode="Password"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredPassHUStdPack" runat="server" CssClass="label label-danger" ErrorMessage="Falta escribir la Contraseña !"
                                    ControlToValidate="txtPassHUStdPack" ForeColor="White">
                                </asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--Error Login-->
                        <div class="form-group">
                            <asp:Label ID="lblErrorHUStdPack" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>
                        <div class="modal-footer">
                            <asp:Button ID="Button14" runat="server" Text="Acceder" CssClass="btn btn-success fa-3x" OnClick="btnLoginHUStdPack_Click" ValidationGroup="usuarioHUStdPack" />
                        </div>
                        <asp:HiddenField ID="HiddenField7" runat="server" />
                        <asp:HiddenField ID="HiddenField8" runat="server" />
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

    <!--Modal para lectura de standar pack-->
    <div class="modal" id="standarPack" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myLecturaStandarPack">Escanear etiqueta Standar Pack</h3>
                </div>
                <div class="modal-body" style="background-color: #E7E6E6;">
                    <div class="text-center fa-2x">
                        <div id="StandarPackImagen" class="form-group">
                            <asp:Image ID="Image2" runat="server" CssClass="img-responsive" Style="display: inline-block"
                                ImageUrl="~/Aplicacion/recursos/HUstdpack.jpg" Width="500" Height="350" />
                        </div>
                    </div>

                    <div id="divStandarPack" class="form-group">
                        <asp:TextBox ID="txtStandarPack" runat="server" OnTextChanged="txtStandarPack_TextChanged" CssClass="form-control" AutoCompleteType="None"
                            AutoPostBack="true" ValidationGroup="StandarPackHU">
                        </asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidatorStandarPack" runat="server" CssClass="label label-danger" ErrorMessage="Falta escanear standar pack!"
                            ControlToValidate="txtStandarPack" ForeColor="White">
                        </asp:RequiredFieldValidator>
                    </div>

                    <div class="form-group text-center">
                        <asp:Label ID="lblErrorStandarPackHU" runat="server" CssClass="label label-danger fa-lg"></asp:Label>
                        <asp:Label ID="lblAttemptStdPack" runat="server" CssClass="label label-danger fa-lg"></asp:Label>
                    </div>

                    <div class="modal-footer" style="align-content: center; text-align: center;">
                        <asp:Button ID="Button1" runat="server" Text="Aceptar" CssClass="btn btn-success fa-lg" ValidationGroup="StandarPackHU" OnClick="btnStandarPack_Click" />
                    </div>

                </div>
            </div>

        </div>

    </div>

    <!--Modal para lectura de HU FINAL-->
    <div class="modal" id="finalHU" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #FFF;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myFinLecturaHU">Escanear HU</h3>
                </div>
                <div class="modal-body" style="background-color: #E7E6E6;">
                    <div class="text-center fa-2x">
                        <div id="imagenFinHU" class="form-group">
                            <asp:Image ID="Image3" runat="server" CssClass="img-responsive" Style="display: inline-block"
                                ImageUrl="~/Aplicacion/recursos/hu.jpg" Width="500" Height="350" />
                        </div>

                        <div id="DivFinHU" class="form-group">
                            <asp:TextBox ID="txtFinHU" runat="server" OnTextChanged="txtFinHU_TextChanged" CssClass="form-control" AutoCompleteType="None"
                                AutoPostBack="true" CausesValidation="true" ValidationGroup="finHU">
                            </asp:TextBox>
                            <asp:RequiredFieldValidator ID="finHUValidator" runat="server" CssClass="label label-danger" ErrorMessage="Falta escanear HU!"
                                ControlToValidate="txtFinHU" ForeColor="White">
                            </asp:RequiredFieldValidator>
                        </div>

                        <div class="form-group">
                            <asp:Label ID="lblErrorFinHU" runat="server" CssClass="label label-danger fa-lg"></asp:Label>
                        </div>

                        <div class="modal-footer" style="align-content: center; text-align: center;">
                            <asp:Button ID="Button8" runat="server" Text="Aceptar" CssClass="btn btn-success fa-lg" ValidationGroup="finHU" OnClick="btnFinHU_Click" />
                            <button type="button" class="btn btn-danger fa-lg" data-dismiss="modal" id="Button9" runat="server" onclick="focusParte()">Cancelar</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!----------------------------------------Modal Leer codigo----------------------------------->
    <div class="modal fade custom-modal" id="myLeerCodigo" tabindex="-1" role="dialog" aria-labelledby="myModalLabel3"  data-backdrop="false">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel15">Lectura por escaner</h3>
                </div>
                <div class="modal-body">
                    <div class="form-group">
                        <div class="form-group">
                            <span class="fa-2x text-primary">Escanee el numero de parte</span>
                            <asp:TextBox ID="txtLeerCodigo" CssClass="form-control" runat="server" ValidationGroup="lotes"></asp:TextBox>


                        </div>
                        <div class="form-group">
                            <asp:Label ID="LabelErrorLeerCodigo" runat="server" CssClass="label label-danger fa-lg"></asp:Label>
                        </div>

                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="Button17" runat="server" Text="Validar" CssClass="btn btn-success btn-medium" OnClick="LeerCodigo" ValidationGroup="lotes" UseSubmitBehavior="false" />
                        <asp:Button ID="Button27" runat="server" Text="CERRAR" CssClass="btn btn-danger btn-medium boton-centrado mt-2"
                            OnClick="cerrarModalPLC_Click" ValidationGroup="usuario" />
                        <%--<button type="button" class="btn btn-danger fa-2x" data-dismiss="modal" id="Button18" runat="server">Cancelar</button>--%>
                    </div>
                    <script>
                        //Hacer que la modal se muestre y el enter haga lo mismo que el button, y a partele damos delay al focus para que lo agarre bien
                        $(document).ready(function () {
                            $('#myLeerCodigo').on('shown.bs.modal', function () {
                                $('#<%= LabelErrorLeerCodigo.ClientID %>').text('');
                            });
                            setTimeout(focusLectura(), 500);
                            $('#myLeerCodigo').on('keydown', function (e) {
                                if (e.key === 'Enter' || e.keyCode === 13 || e.key === 'Tab' || e.keyCode === 9) {
                                    e.preventDefault();
                                    $('#<%= Button17.ClientID %>').click();
                                }
                            });
                        });


                    </script>
                    <asp:HiddenField ID="HiddenField18" runat="server" />
                </div>
            </div>
        </div>
    </div>

    <!--Modal para detectar presencia-->
    <div class="modal" id="myPresencia" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2"  data-backdrop="static">
        <div class="modal-dialog" role="document" style="width: 30%; height: 50%;">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: black;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myPresenciaH3">Validación Presencia</h3>
                </div>

                <!---->
                <%--<div class="contenedor-modalp">
                    <asp:Button ID="Button13" runat="server" Text="CERRAR" CssClass="btn btn-success fa-2x boton-centrado"
                        OnClick="btnLecturaContinuar_Click" ValidationGroup="usuario" />
                </div>

                <style>
                    .contenedor-modalp {
                        background-image: url('recursos/fondopresencia1.png');
                        background-size: 100% 100%; /* Ajusta el tamaño de la imagen para que ocupe todo el contenedor */
                        background-repeat: no-repeat;
                        display: flex;
                        flex-direction: column;
                        align-items: center;
                        justify-content: flex-end; /* Coloca el botón al final del contenedor */
                        height: 45vh; /* Establece una altura específica */
                        width: 100%; /* Utiliza el 100% del ancho del contenedor padre */
                        max-height: 45vh; /* Establece un tamaño máximo de altura */
                        max-width: 100%; /* Establece un tamaño máximo de ancho */
                        margin: auto; /* Centra el contenedor */
                    }
                </style>--%>
                <!--------------------->
                <div class="contenedor-modalp">
                    <asp:TextBox ID="TextPresencia" runat="server" OnTextChanged="lecturaPresencia_TextChanged" Style="display: none" CssClass="form-control" AutoCompleteType="None" AutoPostBack="true" CausesValidation="true" ValidationGroup="usuario">
                    </asp:TextBox>
                    <asp:Button ID="Button13" runat="server" Text="TEST" CssClass="btn btn-danger fa-2x boton-centrado mt-2"
                        OnClick="presencia_Click" ValidationGroup="usuario" Style="display: none" />
                    <asp:Button ID="Button16" runat="server" Text="CERRAR" CssClass="btn btn-danger fa-2x boton-centrado mt-2"
                        OnClick="cerrarPresencia_Click" ValidationGroup="usuario" />
                    <asp:Button ID="btnVerificarPresencia" runat="server" Text="VALIDAR PRESENCIA" CssClass="btn btn-danger fa-2x boton-centrado mt-2"
                        OnClick="verificarPresencia_Click" ValidationGroup="usuario" />
                    <asp:Label ID="Label3" runat="server" Text=""></asp:Label>
                    <asp:Label ID="Label4" runat="server" Text=""></asp:Label>
                    <asp:Label ID="Label5" runat="server" Text=""></asp:Label>
                </div>

                <style>
                    .contenedor-modalp {
                        background-image: url('recursos/fondopresencia1.png');
                        background-size: 100% 100%; /* Ajusta el tamaño de la imagen para que ocupe todo el contenedor */
                        background-repeat: no-repeat;
                        display: flex;
                        flex-direction: column;
                        align-items: center;
                        justify-content: flex-end; /* Coloca el botón al final del contenedor */
                        height: 45vh; /* Establece una altura específica */
                        width: 100%; /* Utiliza el 100% del ancho del contenedor padre */
                        max-height: 45vh; /* Establece un tamaño máximo de altura */
                        max-width: 100%; /* Establece un tamaño máximo de ancho */
                        margin: auto; /* Centra el contenedor */
                    }

                    .btn-danger {
                        background-color: red; /* Cambia el color de fondo a rojo */
                        margin-bottom: 10px; /* Agrega un margen inferior de 10px al botón */
                    }



                    .contenedor-modalp input,
                    .contenedor-modalp label {
                        margin-bottom: 10px; /* Ajusta el valor de acuerdo a tu preferencia para el espacio entre elementos */
                    }

                    .label-alerta {
                        color: #fff; /* Color del texto */
                        background-color: #d9534f; /* Color de fondo de alerta */
                        padding: 5px 10px; /* Espacio interno (arriba/abajo - izquierda/derecha) */
                        border-radius: 4px; /* Bordes redondeados */
                        font-weight: bold; /* Texto en negrita */
                    }
                </style>
                <!--------------------->
                <asp:UpdatePanel ID="UpdatePanel15" runat="server" UpdateMode="Conditional">
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="lecturaPresencia" EventName="TextChanged" />
                    </Triggers>
                    <ContentTemplate>
                        <%--<div class="modal-body">
                            <div class="text-center fa-2x">--%>
                        <%--Escanear la etiqueta para validar que corresponda con el numero de parte de la Work List--%>
                        <%-- <br />--%>
                        <%-- <i class="fa fa-barcode fa-2x"></i><i class="fa fa-barcode fa-2x"></i>--%>
                        <%-- </div>--%>
                        <!--Caja de texto de lectura de pieza-->
                        <asp:TextBox ID="lecturaPresencia" runat="server" Style="display: none; border: 0px; color: white; outline: none;"
                            AutoPostBack="true" OnTextChanged="lecturaPresencia_TextChanged" AutoCompleteType="Disabled" onblur="lostPaccar();">
                        </asp:TextBox>

                        <%--</div>--%>
                        <!--Error Login-->
                        <%--<div class="form-group text-center">--%>
                        <%-- <label id="lblLecturaPresencia" class="label label-success text-center fa-2x">Listo para Continuar</label>--%>
                        <%-- <br />
                            <br />
                            <asp:Label ID="Label3" runat="server" CssClass="label label-danger fa-2x"></asp:Label>
                        </div>--%>
                        <%--<asp:Button ID="Button16" runat="server" Text="Continuar" CssClass="btn btn-success fa-2x boton-centrado"
                            OnClick="btnLecturaContinuar_Click" ValidationGroup="usuario" />--%>
                        <%-- <asp:HiddenField ID="HiddenField15" runat="server" />--%>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>

<!-- MODAL para conteo de piezas por PLC -->
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
        <div class="modal custom-modal" id="modalPLC" tabindex="-1" role="dialog" aria-labelledby="myModalLabel2" data-backdrop="false">
            <div class="modal-dialog" role="document" style="width: 400px; height: 300px;">
                <div class="modal-content" style="border: 3px solid #337ab7; color: black;">
                    <div class="modal-header" style="background-color: #337ab7; color: white;">
                        <h3 class="modal-title" id="modalPLCh1">Comunicación con el PLC...</h3>
                    </div>

                    <div class="modal-body text-center">
                        <!-- Mensaje principal -->
                        <div class="text-primary" style="font-size: 2em; font-weight: bold;">
                            Conteo Automático.
                        </div>

                        <hr style="margin: 20px 0;" />

                        <!-- Imagen -->
                        <!-- <img src="recursos/imgTranfiriendoPLC.png" alt="Imagen 1" class="img-responsive center-block" style="width: 100px;" /> -->

                        <!-- <br /> -->

                        <!-- Panel de datos -->
                        <div id="panelPLC" class="well" style="background-color: #e6f7ff; border-radius: 8px; padding: 16px; margin-top: 10px; box-shadow: 0 2px 5px rgba(0,0,0,0.1);">
                            <!-- Spinner -->
                            <div id="spinnerPLC" runat="server" class="text-center" style="margin-bottom: 10px;">
                                <i class="fa fa-spinner fa-spin fa-3x text-primary"></i>
                            </div>

                            <!-- Mensaje de información -->
                            <h3 id="infoModalPLC" runat="server" style="font-weight: bold; font-size: 1.5em; color: darkblue;">
                                Obteniendo datos...
                            </h3>

                            <div class="row" style="margin-top: 8px;">
                                <div class="col-xs-12">
                                    <p style="font-size: 1.3em; font-weight: bold; margin: 0;">
                                        <i class="fa fa-exclamation-circle text-danger"></i>
                                        Golpes perdidos: 
                                        <asp:Label ID="lblConteoErrores" runat="server" Text="0"></asp:Label>
                                    </p>
                                </div>
                            </div>

                            <!-- Secciones existentes -->
                            <div class="row" style="margin-top: 10px;">
                                <div class="col-xs-12">
                                    <p id="pPLC" style="font-weight: normal; display: none; font-size: 2em;">
                                        <span class="text-warning">Número de piezas:</span>
                                        <span id="distanceReading1s3">Esperando datos...</span>
                                    </p>

                                    <p id="pMensajeError" style="display: none; color: white; font-weight: bold; font-size: 2em; background-color: #d9534f; padding: 10px; border-radius: 6px;">
                                        <i class="fa fa-times-circle"></i> No se ha detectado señal del PLC
                                    </p>

                                    <p id="pMensajeExitoso" style="display: none; color: white; font-weight: bold; font-size: 2em; background-color: #5cb85c; padding: 10px; border-radius: 6px;">
                                        <i class="fa fa-check-circle"></i> ¡Se ha detectado una señal!
                                    </p>
                                </div>
                            </div>

                            <div id="contador1s3" style="font-weight: bold; display: none; font-size: 2em; margin-top: 10px;">
                                0
                            </div>

                            <asp:Timer ID="Timer5" runat="server" OnTick="Timer5_Tick" Interval="1000" Enabled="false" />
                        </div>

                        <!-- NUEVO PANEL: estado de conexiones PLC -->
                        <div class="panel panel-default text-left" id="panelPLCConexiones" runat="server" style="margin-top: 10px;">
                            <div class="panel-heading" style="padding: 6px 12px;">
                                <strong>Estado de conexiones</strong>
                                <!-- <div class="small">
                                    Estas conexiones se verifican periódicamente mientras el conteo automático está activo.
                                </div> -->
                            </div>
                            <div class="panel-body" style="padding: 8px 12px;">
                                <asp:Repeater ID="rptPLCConexiones" runat="server">
                                    <HeaderTemplate>
                                        <ul class="list-unstyled" style="margin-bottom: 0;">
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <li style="margin-bottom: 4px;">
                                            <span class="plc-dot <%# (bool)Eval("Exito") ? "plc-dot-ok" : "plc-dot-error" %>"></span>
                                            <span><%# Eval("Nombre") %></span>
                                        </li>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </ul>
                                    </FooterTemplate>
                                </asp:Repeater>

                                <asp:Label ID="lblSinConexiones" runat="server"
                                           Text="No hay conexiones configuradas para esta línea."
                                           CssClass="text-muted"
                                           Visible="false" />
                            </div>
                        </div>

                        <br />



                        <asp:Button ID="btnInvisiblePLC" runat="server" Visible="true" CssClass="oculto" Text="NONE" CausesValidation="false" OnClick="btnInvisiblePLC_Click" />
                        <asp:Button ID="Buttoncp" runat="server" Text="CERRAR" CssClass="btn btn-danger fa-2x boton-centrado mt-2"
                            OnClick="cerrarModalPLC_Click" ValidationGroup="usuario" />
                    </div>
                </div>
            </div>
        </div>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="Timer5" EventName="Tick" />
    </Triggers>
</asp:UpdatePanel>


    <!--Modal de Reporteo para ERP-->
    <div class="modal fade" id="modalReporteoERP" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1"  data-backdrop="static">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #6DBB43; border: 5px solid #6DBB43;">
                <div class="modal-header" style="background-color: #6DBB43; color: #fff;">
                    <h4 class="modal-title" id="H4ReporteoERP">Enviando...</h4>
                </div>
                <div class="modal-body fa-3x text-center">
                    <img src="recursos/ERP-transfer.png" alt="Imagen 1" style="width: 300px; height: auto; margin-right: 20px; float: center;">
                    <br />
                    Enviando Información a ERP

                    <br />
                    <asp:Label ID="LabeReporteoERP" runat="server" CssClass="label label-success"></asp:Label>

                </div>
                <asp:Timer ID="Timer6" runat="server" OnTick="Timer6_Tick" Interval="1000" Enabled="false"></asp:Timer>
            </div>
        </div>
    </div>

    <!-- Modal para deteccion de presencia-->
    <div class="modal custom-modal" id="modalSensor2" tabindex="-1" role="dialog" data-backdrop="false" aria-labelledby="myModalLabel2" >
        <div class="modal-dialog" role="document" style="width: 500px;">
            <div class="modal-content" style="border: 3px solid #337ab7; color: black;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="modalSensor2h1">Detección de presencia
                    </h3>
                </div>
                <!-- Contenido de la modal -->
                <div class="modal-body text-center">
                    <!-- Paso 1 -->
                    <div style="display: inline-block; vertical-align: middle; font-size: 2em; font-weight: bold; color: #337ab7;">
                        Ajuste los sensores.
                    </div>
                    <div style="clear: both;"></div>
                    <!-- Clear floats -->
                    <br />
                    <br />
                    <img src="recursos/sensor Izq.png" alt="Imagen 1" style="width: 200px; height: auto; margin-right: 20px; float: center;">
                    <img src="recursos/sensor Der.png" alt="Imagen 1" style="width: 200px; height: auto; margin-right: 20px; float: center;">
                    <br />
                    <br />
                    <div style="display: flex; justify-content: space-between; gap: 7px">
                        <!-- Panel del Sensor 1 -->
                        <div class="container" id="panelSensor3" style="padding: 13px; background-color: #e6f7ff; border-radius: 8px; box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);">
                            <h3 style="font-weight: bold; font-size: 2em; color: darkblue;">Sensor 1 <i class="fas fa-question-circle" style="font-size: 0.8em; color: #ffc107;"></i></h3>
                            <div style="display: flex; align-items: center;">
                                <p id="distanceValue1s3" style="font-weight: normal; display: none; font-size: 2em; margin-right: 8px;">
                                    <span style="color: #ffc107;">Distancia:</span> <span id="distanceReading1s4">Esperando datos...</span>
                                </p>
                                <div style="flex: 1; text-align: center;">
                                    <p id="materialMessage1s3" style="display: none; color: white; font-weight: bold; font-size: 2em;">
                                        <i class="fas fa-times-circle" style="font-size: 7px; color: white;"></i>No se ha detectado ningún objeto
                                    </p>
                                    <p id="correctMessage1s3" style="display: none; color: white; font-weight: bold; font-size: 2em;">
                                        <i class="fas fa-check-circle" style="font-size: 7px; color: white;"></i>¡Objeto detectado!
                                    </p>
                                    <!-- Distancia y tiempo del sensor 1 -->
                                    <p id="correctDistancia1s3" style="display: none; color: white; font-weight: bold; font-size: 2em;"></p>
                                </div>
                            </div>
                            <div id="contador1s4" style="font-weight: bold; display: none; font-size: 2em;">0</div>
                        </div>
                        <!-- Panel del Sensor 2 -->
                        <div class="container" id="panelSensor2" style="padding: 13px; background-color: #e6f7ff; border-radius: 8px; box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);">
                            <h3 style="font-weight: bold; font-size: 2em; color: darkblue;">Sensor 2 <i class="fas fa-question-circle" style="font-size: 0.8em; color: #ffc107;"></i></h3>
                            <div style="display: flex; align-items: center;">
                                <p id="distanceValue1s2" style="font-weight: normal; display: none; font-size: 2em; margin-right: 8px;">
                                    <span style="color: #ffc107;">Distancia:</span> <span id="distanceReading1s2">Esperando datos...</span>
                                </p>
                                <div style="flex: 1; text-align: center;">
                                    <p id="materialMessage1s2" style="display: none; color: white; font-weight: bold; font-size: 2em;">
                                        <i class="fas fa-times-circle" style="font-size: 7px; color: white;"></i>No se ha detectado ningún objeto
                                    </p>
                                    <p id="correctMessage1s2" style="display: none; color: white; font-weight: bold; font-size: 2em;">
                                        <i class="fas fa-check-circle" style="font-size: 7px; color: white;"></i>¡Objeto detectado!
                                    </p>
                                    <!-- Distancia y tiempo del sensor 2 -->
                                    <p id="correctDistancia1s2" style="display: none; color: white; font-weight: bold; font-size: 2em;"></p>
                                </div>
                            </div>
                            <div id="contador1s2" style="font-weight: bold; display: none; font-size: 2em;">0</div>
                        </div>
                    </div>
                    <br />

                    <asp:Button ID="Button21" runat="server" Text="CERRAR" CssClass="btn btn-danger fa-2x boton-centrado mt-2"
                        OnClick="cerrarPresencia_Click" ValidationGroup="usuario" />

                    <!-- Boton obligatorio para imprimir oculto -->
                    <asp:Button ID="Button22" runat="server" Text="NONE" CssClass="btn btn-danger fa-2x boton-centrado mt-2 oculto"
                        OnClick="BtnImprimir_Click" ValidationGroup="usuario" />
                </div>
            </div>
        </div>
    </div>

    <!-- Modal que pide etiqueta impresa o codigo de scrap incrementar despues de imprimir -->
    <div class="modal fade custom-modal" id="modallLecturaEtiqueta" tabindex="-1" role="dialog"   data-backdrop="false">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                <div class="modal-header" style="background-color: #337ab7;">
                    <h3 class="modal-title" id="myModalLabel16">Lectura de codigo</h3>
                </div>
                <div class="modal-body">
                    <div class="form-group">
                        <div class="form-group">
                            <span class="fa-2x text-primary"><%= auxftq.Value == "True" ? "Codigo de etiqueta impresa" : "Codigo de etiqueta impresa o codigo de SCRAP" %></span>
                            <asp:TextBox ID="txtimpresoEscaneado" CssClass="form-control" ValidationGroup="incrementos" runat="server"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="lblErrorEscaneado" runat="server" CssClass="label label-danger fa-lg"></asp:Label>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <div class="row">
                            <div class="col-xs-6">
                                <asp:Button ID="Button28" runat="server" Text="Cerrar" 
                                    CssClass="btn btn-danger btn-medium btn-block"
                                    OnClick="cerrarPresencia_Click" ValidationGroup="usuario" />
                            </div>
                            
                            <div class="col-xs-6">
                                <asp:Button ID="Button25" runat="server" Text="Validar" 
                                    CssClass="btn btn-success btn-medium btn-block" 
                                    OnClick="LeerCodigoEscaneado" ValidationGroup="incrementos" UseSubmitBehavior="false" />
                            </div>
                        </div>
                    </div>
                    <script>
                        $(document).ready(function () {
                            $('#modallLecturaEtiqueta').on('shown.bs.modal', function () {
                                $('#<%= lblErrorEscaneado.ClientID %>').text('');
                                setTimeout(function () {
                                    $('#<%= txtimpresoEscaneado.ClientID %>').focus();
                            }, 1000);
                            });
                            $('#<%= txtimpresoEscaneado.ClientID %>').on('keydown', function (e) {
                                if (e.key === 'Enter' || e.keyCode === 13 || e.key === 'Tab' || e.keyCode === 9) {
                                    e.preventDefault();
                                    $('#<%= Button25.ClientID %>').click();
                            }
                        });
                        });
                    </script>
                    <asp:HiddenField ID="HiddenField21" runat="server" />
                </div>
            </div>
        </div>
    </div>
    <!-- Modal que pide etiqueta impresa o codigo de scrap incrementar despues de imprimir -->

    <!-- Modal para asignar a una etiqueta como scrap -->
    <div class="modal fade custom-modal" id="modalEtiquetaScrap" tabindex="-1" role="dialog"   data-backdrop="false">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #f00; border: 5px solid #f00; color: #fff;">
                <div class="modal-header" style="background-color: #f00;">
                    <h3 class="modal-title" id="myModalLabel17">Etiqueta a scrap - <%= codigoScrapEscaneado.Value%></h3>
                </div>
                <div class="modal-body">
                    <div class="form-group">
                        <div class="form-group">
                            <span class="fa-2x text-danger" id="etiquetaTexto">Etiqueta a marcar como scrap</span>
                            <asp:TextBox ID="txtEtiquetaAScrap" CssClass="form-control colorRojo" ValidationGroup="etiquetaScrap" runat="server"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <asp:Label ID="lblErrorEtiquetaAScrap" runat="server" 
                                CssClass="alert alert-danger fa-lg" 
                                Style="display:block; word-wrap:break-word; line-height: 1.5; margin-top: 10px;">
                            </asp:Label>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="Button29" runat="server" Text="CERRAR" CssClass="btn btn-danger btn-medium boton-centrado mt-2"
                            OnClick="cerrarModalPLC_Click" ValidationGroup="usuario" />
                        <asp:Button ID="Button26" runat="server" Text="Validar" CssClass="btn btn-success btn-medium" OnClick="EtiquetaComoScrap" ValidationGroup="etiquetaScrap" UseSubmitBehavior="false" />
                    </div>
                    <script>
                        $(document).ready(function () {
                            $('#modalEtiquetaScrap').on('shown.bs.modal', function () {
                                $('#<%= lblErrorEtiquetaAScrap.ClientID %>').text('');
                        });

                        $('#modalEtiquetaScrap').on('keydown', function (e) {
                            if (e.key === 'Enter' || e.keyCode === 13 || e.key === 'Tab' || e.keyCode === 9) {
                                e.preventDefault();
                                $('#<%= Button26.ClientID %>').click();
                            }
                        });
                    });
                    </script>
                </div>
            </div>
        </div>
    </div>

    <script>





 


        function enviarStdpackHu() {
            // Desmarcar el primer radio button
            $('#<%= ocultostdpack.ClientID %> input[type="radio"]').first().removeAttr('checked');

              // Volver a hacer clic en el primer radio button
              $('#<%= ocultostdpack.ClientID %> input[type="radio"]').first().click();

              // Alternativamente, si quieres asegurarte de que el radio button esté seleccionado:
              $('#<%= ocultostdpack.ClientID %> input[type="radio"]').first().prop('checked', true);
        }


        function hideModalFront(idModal) {
    // Si el parámetro es 'myQR', realiza una acción específica
    if (idModal === 'myQR') {
        console.log('El modal myQR será ocultado');

        // Limpia el texto del Label con ID 'lblErrorQR'
        const lblErrorQR = document.getElementById('<%= lblErrorQR.ClientID %>');
        if (lblErrorQR) {
            lblErrorQR.innerText = ''; // Limpia el texto del label
        }
    }

    // Oculta el modal con el ID pasado
    $('#' + idModal).modal('hide');
    
    // Llama a la función focusParte si es necesario
    focusParte();
}



        function lecturaComienzo() {
            setTimeout(function () {
                $('#<%= txtimpresoEscaneado.ClientID %>').focus();
              }, 1000);
        }

        function lecturaComienzoScrap() {
            setTimeout(function () {
                $('#<%= txtEtiquetaAScrap.ClientID %>').focus();
              }, 1000);
        }

        function lecturaStdPackFront() {
            setTimeout(function () {
                $('#<%= txtEscanearStdPack.ClientID %>').focus();
              }, 1000);
        }


        function ocultarPLC() {
            $('#<%= btnInvisiblePLC.ClientID %>').click();
        }

document.addEventListener('DOMContentLoaded', function () {
    var modalMostrado = document.getElementById('<%= modalMostrado.ClientID %>').value;
    var btnText = document.getElementById('btnText');

    var textosPorModal = {
        "modalPLC": "PLC",
        "modalSensor2": "Sensores",
        "myLeerCodigo": "Escanear",
        "modallLecturaEtiqueta": "Lectura",
        "modalEtiquetaScrap": "Scrap"
    };

    if (textosPorModal.hasOwnProperty(modalMostrado)) {
        btnText.textContent = textosPorModal[modalMostrado];
    }
});


        $('#modalSensor2').on('shown.bs.modal', function (e) {
            let contadorSensor3 = 0; // Contador del sensor 1
            let contadorSensor2 = 0;
            let intervalId;

            // Distancia de ambos sensores
            const distanciaSensor1 = parseFloat(document.getElementById('<%= distanciaSensor1.ClientID %>').value);
              const distanciaSensor2 = parseFloat(document.getElementById('<%= distanciaSensor2.ClientID %>').value);

              // Tiempo de deteccion de ambos sensores
              const tiempoDeteccion1 = parseInt(document.getElementById('<%= tiempoDeteccion1.ClientID %>').value);
              const tiempoDeteccion2 = parseInt(document.getElementById('<%= tiempoDeteccion2.ClientID %>').value);

              // Se verifican que los dos sensores esten activos
              let sensor1Habilitado = document.getElementById('<%= hdSensor1Activo.ClientID %>').value;
              let sensor2Habilitado = document.getElementById('<%= hdSensor2Activo.ClientID %>').value;

              // Validacion de la presencia
              let validacionPresencia = document.getElementById('<%= hdPresencia.ClientID %>').value;
              if (validacionPresencia == "False") {
                  validacionPresencia = false;
              }

              if (validacionPresencia == "True") {
                  validacionPresencia = true;
              }

              if (sensor1Habilitado == "SI") {
                  sensor1Habilitado = true;
              } else {
                  sensor1Habilitado = false;
              }

              if (sensor2Habilitado == "SI") {
                  sensor2Habilitado = true;
              } else {
                  sensor2Habilitado = false;
              }

              function getData2() {
                  //const apiUrl        = 'http://192.168.1.1/iolink/v1/devices/master1port1/processdata/value?format=iodd';
                  //const sensor2Url = 'http://192.168.1.1/iolink/v1/devices/master1port2/processdata/value?format=iodd';
                  const apiUrl = document.getElementById('<%= hdSensor1.ClientID %>').value;
                  const sensor2Url = document.getElementById('<%= hdSensor2.ClientID %>').value;
                  console.log(apiUrl);
                  console.log(sensor2Url);

                  fetch(sensor2Url)
                      .then(response => {
                          if (!response.ok) {
                              throw new Error('La solicitud no fue exitosa');
                          }
                          return response.json();
                      })
                      .then(data => {

                          updateSensor2Data(data);
                      })
                      .catch(error => {
                          console.error('Error al obtener los datos del sensor 2:', error);
                      });

                  fetch(apiUrl)
                      .then(response => {
                          if (!response.ok) {
                              throw new Error('La solicitud no fue exitosa');
                          }
                          return response.json();
                      })
                      .then(data => {
                          updateSensor1Data(data);

                      })
                      .catch(error => {
                          console.error('Error al obtener los datos del sensor 1:', error);
                      });

              }

              function updateSensor1Data(data) {
                  if (!sensor1Habilitado) return;

                  const ql1Value = data.getData.iolink.value.QL1.value;
                  const distanceValue = data.getData.iolink.value.Distance_to_Object_in__mm_.value;
                  const distanceElement3 = document.getElementById('distanceValue1s3');
                  distanceElement3.innerText = `Presencia detectada por Sensor 1: ${distanceValue} cm detectados`;

                  const materialMessageElement3 = document.getElementById('materialMessage1s3');
                  const correctMessageElement3 = document.getElementById('correctMessage1s3');
                  const correctDistancia1s3 = document.getElementById('correctDistancia1s3');
                  const panelSensor3 = document.getElementById('panelSensor3');

                  if (ql1Value === true && distanceValue <= distanciaSensor1) { // El true podria cambiar si es sig350 o sig200
                      correctMessageElement3.style.display = 'block';
                      materialMessageElement3.style.display = 'none';
                      panelSensor3.style.backgroundColor = 'green';
                      correctDistancia1s3.style.display = 'block';
                      correctDistancia1s3.innerText = 'MM: ' + distanceValue;
                      contadorSensor3++;
                  } else {
                      materialMessageElement3.style.display = 'block';
                      correctMessageElement3.style.display = 'none';
                      panelSensor3.style.backgroundColor = 'red';
                      correctDistancia1s3.style.display = 'block';
                      correctDistancia1s3.innerText = 'MM: ' + distanceValue;
                      contadorSensor3 = 0;
                  }

                  console.log('Contador del sensor 1: ' + contadorSensor3);
                  document.getElementById('contador1s4').innerText = `Contador Sensor 1: ${contadorSensor3}`;
                  verificarContadoress1y2();
              }

              function updateSensor2Data(data) {
                  if (!sensor2Habilitado) return;

                  const ql1Value2 = data.getData.iolink.value.QL1.value;
                  const distanceValue2 = data.getData.iolink.value.Distance_to_Object_in__mm_.value;
                  const distanceElement2 = document.getElementById('distanceValue1s2');
                  distanceElement2.innerText = `Presencia detectada por Sensor 2: ${distanceValue2} cm detectados`;

                  const materialMessageElement2 = document.getElementById('materialMessage1s2');
                  const correctMessageElement2 = document.getElementById('correctMessage1s2');
                  const correctDistancia1s2 = document.getElementById('correctDistancia1s2');
                  const panelSensor2 = document.getElementById('panelSensor2');

                  if (ql1Value2 === true && distanceValue2 <= distanciaSensor2) { // El true podria cambiar si es sig350o sig200
                      correctMessageElement2.style.display = 'block';
                      materialMessageElement2.style.display = 'none';
                      panelSensor2.style.backgroundColor = 'green';
                      correctDistancia1s2.style.display = 'block';
                      correctDistancia1s2.innerText = 'MM: ' + distanceValue2;
                      contadorSensor2++;
                  } else {
                      materialMessageElement2.style.display = 'block';
                      correctMessageElement2.style.display = 'none';
                      panelSensor2.style.backgroundColor = 'red';
                      correctDistancia1s2.style.display = 'block';
                      correctDistancia1s2.innerText = 'MM: ' + distanceValue2;
                      contadorSensor2 = 0;
                  }

                  console.log('Contador del sensor 2: ' + contadorSensor2);
                  document.getElementById('contador1s2').innerText = `Contador Sensor 2: ${contadorSensor2}`;
                  verificarContadoress1y2();
              }

              function verificarContadoress1y2() {
                  // FALTA VERIFICACION DE SI PRESENCIA ESTA HABILITADA
                  if (validacionPresencia) {
                      console.log("Validacion de presencia: ", validacionPresencia)
                      if (sensor1Habilitado && sensor2Habilitado) { // Si los dos sensores estan habilitados
                          console.log("Dos sensores activos");
                          if (contadorSensor3 >= tiempoDeteccion1 && contadorSensor2 >= tiempoDeteccion2) {
                              $('#modalSensor2').modal('hide');
                              $('#<%= Button22.ClientID %>').click();
                            clearInterval(intervalId);
                        }
                    } else if (sensor1Habilitado) { // Si el sensor 1 estan habilitados
                        console.log("Sensor 1 activo");
                        if (contadorSensor3 >= tiempoDeteccion1) {
                            $('#modalSensor2').modal('hide');
                            $('#<%= Button22.ClientID %>').click();
                            clearInterval(intervalId);
                        }
                    } else if (sensor2Habilitado) { // Si el sensor 2 estan habilitados
                        console.log("Sensor 2 activo");
                        if (contadorSensor2 >= tiempoDeteccion2) {
                            $('#modalSensor2').modal('hide');
                            $('#<%= Button22.ClientID %>').click();
                              clearInterval(intervalId);
                          }
                      }
                  }
              }

              function mostrarPanelYIniciarLecturas1y2() {
                  intervalId = setInterval(getData2, 1000); // Intervalo de 500 ms
              }
              mostrarPanelYIniciarLecturas1y2();
          });
    </script>


</asp:Content>

