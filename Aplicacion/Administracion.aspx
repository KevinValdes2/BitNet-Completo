<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Administracion.aspx.cs" Inherits="Aplicacion_Administracion" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <link href="../css/bootstrap.css" rel="stylesheet" />
    <link href="css/all.css" rel="stylesheet" />
    <title>Bit Net</title>
    <!--Scripts-->
    <script src="../js/jquery.min.js"></script>
    <script src="../js/bootstrap.js"></script>
    <script src="js/all.js"></script>
    <script src="js/admin.js"></script>
    <script>
        function salir() {
            window.opener.document.location.reload();
            window.close();
        }

        // funcion para activar o desactivar los checkbox
        // parametro: atributo del que se ligará el backend con el front
        // condicion: puede ser un SI o un NO (se pasa como string) o un true o false
        // id: id del checkbox (se pasa como string)
        function activarCheckbox(parametro, condicion, id) {
            if (parametro == condicion) {
                $("[id*='" + id + "']").prop("checked", "checked");
            }
            else {
                $("[id*='" + id + "']").prop("checked", "");
            }
        }

        function exitoP(response) {
            var cliente = response.d
            $(cliente).each(function () {
                $("[id*='claveTxt']").val(this.clave)
                $("[id*='descTxt']").val(this.descripcion)
                $("[id*='stdPackTxt']").val(this.stdPack)
                $("[id*='clienteSlct']").val(this.idCliente)
                $("[id*='claveCTxt']").val(this.claveCliente)
                $("[id*='claveC2Txt']").val(this.claveCliente2)
                $("[id*='campo1Txt']").val(this.campo1)
                $("[id*='campo2Txt']").val(this.campo2)
                $("[id*='campo3Txt']").val(this.campo3)
                $("[id*='idProducto']").val(this.id)
                $("[id*='pesoTxt']").val(this.peso)
                $("[id*='unidadSlct']").val(this.unidad)
                $("[id*='taraTxt']").val(this.taraContenedor)
                $("[id*='npTxt']").val(this.npContenedor)
                $("[id*='matH']").val(this.materialHandlingCode)
                $("[id*='stdBolsa']").val(this.bolsa)
                $("[id*='zplTxt']").val(this.zpl)

                $("[id*='impresora200dp']").val(this.impresora200dp)
                $("[id*='impresora600dp']").val(this.impresora600dp)

                if (this.activo == 'True') {
                    $("[id*='activoChk']").prop("checked", "checked")
                }
                else {
                    $("[id*='activoChk']").prop("checked", "")
                }

                if (this.impBolsa == 'SI') {
                    $("[id*='bolsaChk']").prop("checked", "checked")
                }
                else {
                    $("[id*='bolsaChk']").prop("checked", "")
                }
                if (this.alt == 'SI') {
                    $("[id*='altChk']").prop("checked", "checked")
                }
                else {
                    $("[id*='altChk']").prop("checked", "")
                }
                if (this.paquete == 'SI') {
                    $("[id*='paqueteChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='paqueteChk']").prop("checked", "");
                }
                if (this.noGage == 'SI') {
                    $("[id*='gageChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='gageChk']").prop("checked", "");
                }
                if (this.lectura == 'SI') {
                    $("[id*='lecturaChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='lecturaChk']").prop("checked", "");
                }
                if (this.validacionHU == 'SI') {
                    $("[id*='validacionHUChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='validacionHUChk']").prop("checked", "");
                }
                if (this.individualX2 == 'True') {
                    $("[id*='individualx2']").prop("checked", "checked");
                }
                else {
                    $("[id*='individualx2']").prop("checked", "");
                }
                if (this.qr == 'SI') {
                    $("[id*='chkQR']").prop("checked", "checked");
                }
                else {
                    $("[id*='chkQR']").prop("checked", "");
                }

                // Validacion presencia
                if (this.validacionPresencia == 'SI') {
                    $("[id*='chkPresencia']").prop("checked", "checked");
                }
                else {
                    $("[id*='chkPresencia']").prop("checked", "");
                }

                // Conteo PLC
                if (this.conteoPLC == 'SI') {
                    $("[id*='chkConteoPLC']").prop("checked", "checked");
                }
                else {
                    $("[id*='chkConteoPLC']").prop("checked", "");
                }

                // Anotar componentes
                if (this.anotarComponentes == 'SI') {
                    $("[id*='chkComponentes']").prop("checked", "checked");
                }
                else {
                    $("[id*='chkComponentes']").prop("checked", "");
                }

                // Anotar usuarios
                if (this.anotarUsuarios == 'SI') {
                    $("[id*='chkUsuarios']").prop("checked", "checked");
                }
                else {
                    $("[id*='chkUsuarios']").prop("checked", "");
                }

                // Configuraciones del sensor 1
                if (this.sensor1 == 'SI') {
                    $("[id*='chkSensor1']").prop("checked", "checked");
                }
                else {
                    $("[id*='chkSensor1']").prop("checked", "");
                }
                $("[id*='txtDireccionIp1']").val(this.IPSensor1);
                $("[id*='txtDistancia1']").val(this.distanciaSensor1);
                $("[id*='txtSegundosSensor1']").val(this.tiempoDeteccion1);

                // Configuraciones del sensor 2
                if (this.sensor2 == 'SI') {
                    $("[id*='chkSensor2']").prop("checked", "checked");
                }
                else {
                    $("[id*='chkSensor2']").prop("checked", "");
                }
                $("[id*='txtDireccionIp2']").val(this.IPSensor2);
                $("[id*='txtDistancia2']").val(this.distanciaSensor2);
                $("[id*='txtSegundosSensor2']").val(this.tiempoDeteccion2);

                // Lectura por escaner
                activarCheckbox(this.lecturaEscaner, true, "lecturaEscaner");

                // Incrementar +1
                activarCheckbox(this.incrementarAntes, true, "incrementarAntes");

                // Checkbox para cantidad de piezas correctas
                activarCheckbox(this.cantidadPiezasCorrectas, true, "cantidadPiezasCorrectas")

                // Lectura por escaner
                activarCheckbox(this.anotarFixure, true, "chkFixure");

                activarCheckbox(this.lecturaStdPack, true, "chblecturaStdPack");

                // lado
                $("[id*='txtlado']").val(this.lado);
            });
        }
    </script>
    <style>
        html, body {
            margin: 0px;
            height: 99%;
        }

        .margen {
            margin: 5px;
            border: 5px solid #337ab7;
            height: 99%;
            padding: 2px;
        }
    </style>
</head>
<body class="margen">
    <form id="form1" runat="server">
        <div class="container">
            <ul class="nav nav-tabs">
                <li class="active"><a href="#Linea" data-toggle="tab">Linea</a></li>
                <li id="clnte"><a href="#Cliente" data-toggle="tab">Clientes</a></li>
                <li><a href="#Producto" data-toggle="tab">Producto</a></li>
                <li><a href="#Usuario" data-toggle="tab">Enrolamiento</a></li>
                <li id="tm"><a href="#Muerto" data-toggle="tab">T. Muerto</a></li>
                <li id="exp"><a href="#Exp" data-toggle="tab">Exportar Inf.</a></li>
                <li><a href="#" data-toggle="tab" onclick="salir()">Salir</a></li>
            </ul>
            <p>&nbsp;</p>
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
            <div class="tab-content">
                <!--Linea-->
                <div class="tab-pane fade in active" id="Linea" style="overflow-y: scroll; height: 88vh; width: 99%;">
                    <h4 class="text-center">Datos de la Linea</h4>
                    <p>&nbsp;</p>
                    <!--Linea-->
                    <div class="form-group">
                        Nombre de Linea
                        <asp:TextBox ID="txtLinea" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtLinea" CssClass="label label-danger" ForeColor="White"
                            ErrorMessage="Falta agregar el nombre de la Linea!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                    </div>
                     <!--Linea-->
                    <div class="form-group">
                        Número de Linea
                                <asp:TextBox ID="txtNum" runat="server" CssClass="form-control" ValidationGroup="linea" TextMode="Number"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ControlToValidate="txtNum" CssClass="label label-danger" ForeColor="White"
                            ErrorMessage="Falta agregar el número de la Linea!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                    </div>
                    <!-- Lista desplegable para escoger el lado de la línea -->
                    <div class="form-group">
                        Escoger lado de la línea
                        <asp:DropDownList ID="txtlado" runat="server" CssClass="form-control" ValidationGroup="linea">
                            <asp:ListItem Text="Derecho o único" Value="derecho" Selected="True"></asp:ListItem>
                            <asp:ListItem Text="Izquierdo" Value="izquierdo"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <!--Tiempo-->
                    <div class="form-group">
                        Tiempo de espera entre impresiones
                        <asp:TextBox ID="txtSegundos" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtSegundos" CssClass="label label-danger" ForeColor="White"
                            ErrorMessage="Falta agregar el tiempo de espera de la Linea!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtSegundos" ValidationExpression="^[0-9]*"
                            CssClass="label label-danger" ForeColor="White" ErrorMessage="Solo Numeros!" ValidationGroup="linea"></asp:RegularExpressionValidator>
                    </div>
                    <!--Impresora Single-->
                    <div class="form-group">
                        Impresora para etiqueta individual
                        <asp:TextBox ID="txtSingle" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtSingle" CssClass="label label-danger" ForeColor="White"
                            ErrorMessage="Falta agregar la Impresora Individual!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                    </div>
                    <div class="form-group">
                        Impresora 200dp
                        <asp:TextBox ID="impresora200dp" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txtSingle" CssClass="label label-danger" ForeColor="White"
                            ErrorMessage="Falta agregar la Impresora Individual 200dp!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                    </div>
                    <div class="form-group">
                        Impresora 600dp
                        <asp:TextBox ID="impresora600dp" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator18" runat="server" ControlToValidate="txtSingle" CssClass="label label-danger" ForeColor="White"
                            ErrorMessage="Falta agregar la Impresora Individual!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                    </div>
                    <div class="form-group">
                        Imprimir en 600dpi Impresora Individual
                        <asp:CheckBox ID="chkI600" runat="server" />
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label28" runat="server" Text="ZPL Individual 600" CssClass="control-label"></asp:Label>
                        <textarea name="zplTxt" id="txtZplSingle600" runat="server" class="form-control" rows="5"></textarea>
                        <br />
                    </div>
                    <!--Impresora Master-->
                    <div class="form-group">
                        Impresora para etiqueta de Standar Pack
                        <asp:TextBox ID="txtMaster" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtMaster" CssClass="label label-danger" ForeColor="White"
                            ErrorMessage="Falta agregar la impresora de Standar Pack!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                    </div>
                    <div class="form-group">
                        Imprimir en 600dpi Impresora Master
                        <asp:CheckBox ID="chkM600" runat="server" />
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label29" runat="server" Text="ZPL Masterl 600" CssClass="control-label"></asp:Label>
                        <textarea name="zplTxt" id="txtZplMaster600" runat="server" class="form-control" rows="5"></textarea>
                        <br />
                    </div>
                    <!--Impresora3-->
                    <div class="form-group">
                        Impresora para etiqueta individual(diseño alterno)
                        <asp:TextBox ID="txtImp3" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        Imprimir en 600dpi Impresora individual(diseño alterno)
                        <asp:CheckBox ID="chkimp3600" runat="server" />
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label30" runat="server" Text="ZPL Alterno 600" CssClass="control-label"></asp:Label>
                        <textarea name="zplTxt" id="txtZplImp3600" runat="server" class="form-control" rows="5"></textarea>
                        <br />
                    </div>
                    <!--Impresora4-->
                    <div class="form-group">
                        Impresora 4
                        <asp:TextBox ID="txtImp4" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        Imprimir en 600dpi Impresora 4
                        <asp:CheckBox ID="chkimp4600" runat="server" />
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label31" runat="server" Text="ZPL Impresora 4 600" CssClass="control-label"></asp:Label>
                        <textarea name="zplTxt" id="txtZplImp4600" runat="server" class="form-control" rows="5"></textarea>
                        <br />
                    </div>
                    <!--Alerta de Calidad-->
                    <div class="form-group">
                        <asp:Label ID="Label35" runat="server" Text="Alertas de Calidad" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkAlerta" runat="server" />
                    </div>
                    <!--Mensaje Alerta-->
                    <div class="form-group">
                        <asp:Label ID="Label36" runat="server" Text="Mensaje de Alerta de Calidad" CssClass="control-label"></asp:Label>
                        <textarea name="txtMensaje" id="txtMensaje" runat="server" class="form-control" rows="3"></textarea>
                    </div>
                    <!--Mensaje No Alerta-->
                    <div class="form-group">
                        <asp:Label ID="Label39" runat="server" Text="Mensaje sin Alerta de Calidad" CssClass="control-label"></asp:Label>
                        <textarea name="txtMensajeNo" id="txtMensajeNo" runat="server" class="form-control" rows="3"></textarea>
                    </div>
                    <!--Tiempo-->
                    <div class="form-group">
                        <asp:Label ID="Label37" runat="server" Text="Tiempo de Alerta de Calidad" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtTiempo" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <!--Zoom-->
                    <div class="form-group">
                        <asp:Label ID="Label41" runat="server" Text="Zoom de Alertas (%)" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtZoom" runat="server" CssClass="form-control" Text="100"></asp:TextBox>
                    </div>
                    <!-- Subtitulo de configuraciones de arranque -->
                    <div class="col-md-12 bg-primary" style="padding: 1px; margin-bottom: 17px;">
                        <h4 class="text-center">Configuraciones de arranque</h4>
                    </div>
                    <!-- Subtitulo de configuraciones de arranque -->
                    <!--Ftq-->
                    <div class="form-group">
                        <asp:Label ID="Label38" runat="server" Text="FTQ" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkFtq" runat="server" />
                    </div>
                    <!--QR-->
                     <div class="form-group">
                     Login con QR
                        <asp:CheckBox ID="chkQR" runat="server" AutoPostBack="True" OnCheckedChanged="chkQR_CheckedChanged" />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </div>
                    <!--Huella-->
                    <div class="form-group">
                        Login con Huella
                        <asp:CheckBox ID="chkHuella" AutoPostBack="True" OnCheckedChanged="chkHuella_CheckedChanged" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        No Imprimir Etiqueta StdPack
                        <asp:CheckBox ID="chkStdp" runat="server" />
                    </div>
                    <div class="form-group">
                        Autorización Primera Pieza
                        <asp:CheckBox ID="chkAutorizacionPP" runat="server" AutoPostBack="true" OnCheckedChanged="chkAutorizacionPP_CheckedChanged" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        Autorización Orden Parcial
                        <asp:CheckBox ID="chkAutorizacionOP" runat="server" AutoPostBack="true" OnCheckedChanged="chkAutorizacionOP_CheckedChanged" />
                    </div>

                    <!-- Subtitulo Opciones -->
                    <div class="col-md-14 bg-primary" style="padding: 1px; margin-bottom: 17px;">
                        <h4 class="text-center">Opciones</h4>
                    </div>
                    <!-- Subtitulo Opciones -->

                    <!--Activar conteo con PLC-->
                    <div class="form-group">
                        <asp:Label ID="Label61" runat="server" Text="Anotar Fixure" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkFixure" runat="server" />
                    </div>

                    <!--Activar conteo con PLC-->
                    <div class="form-group">
                        <asp:Label ID="Label46" runat="server" Text="Conteo de piezas mediante PLC" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkConteoPLC" runat="server" AutoPostBack="true" OnCheckedChanged="chkConteoPLC_CheckedChanged" />
                    </div>

                    <!-- Lectura por escaner -->
                    <div class="form-group">
                        <asp:Label ID="Label59" runat="server" Text="Lectura por escaner" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="lecturaEscaner" runat="server" />
                    </div>

                    <!-- Incrementar +1 antes o despues de la lectura por escaner -->
                    <div class="form-group" id="incrementarAntesDiv">
                        <asp:Label ID="Label60" runat="server" Text="Incrementar despues de imprimir" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="incrementarDespues" runat="server"/>
                    </div>

                    <div class="form-group">
                        <!-- Habilitar modalos para anotar componentes -->
                        <asp:Label ID="Label47" runat="server" Text="Anotar componentes" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkComponentes" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <!-- Habilitar modalos para anotar usuarios -->
                        <asp:Label ID="Label48" runat="server" Text="Anotar usuarios" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkUsuarios" runat="server" />
                    </div>

                    <!-- Anotar cantidad de piezas correctas -->
                    <div class="form-group">
                        <asp:CheckBox ID="cantidadPiezasCorrectas" runat="server" />
                        <asp:Label ID="Label63" runat="server" Text="Cantidad de piezas correctas en una orden iniciada" CssClass="control-label"></asp:Label>
                        <div class="col-md-4"></div>
                    </div>

                    <!-- Lectura de std pack -->
                    <div class="form-group">
                        <asp:CheckBox ID="chblecturaStdPack" runat="server" />
                        <asp:Label ID="Label64" runat="server" Text="Habilitar lectura de Std Pack" CssClass="control-label"></asp:Label>
                        <div class="col-md-4"></div>
                    </div>

                    <!-- Subtitulo Opciones -->
                    <div class="col-md-14 bg-primary" style="padding: 1px; margin-bottom: 17px;">
                        <h4 class="text-center">Sensores</h4>
                    </div>
                    <!-- Subtitulo Opciones -->

                    <div class="form-group">
                        <asp:Label ID="Label62" runat="server" Text="Validación de Presencia en Línea" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkPresencia" runat="server" AutoPostBack="true" OnCheckedChanged="chkValidacionPresencia_CheckedChanged" />
                    </div>

                     <div class="form-group">
                        <!-- Habilitar sensor 1 de deteccion -->
                        <asp:Label ID="Label49" runat="server" Text="Habilitar sensor 1 de deteccion" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkSensor1" runat="server" />
                    </div>

                    <!-- Configuraciones para el sensor 1 -->
                    <div class="form-group">
                        <asp:Label ID="Label50" runat="server" Text="Direccion IP del sensor 1" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtDireccionIp1" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label51" runat="server" Text="Distancia del sensor 1 (mm)" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtDistancia1" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label52" runat="server" Text="Tiempo en segundos del sensor 1" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtSegundosSensor1" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                        <!-- Habilitar sensor 2 de deteccion -->
                    <div class="form-group">
                        <asp:Label ID="Label53" runat="server" Text="Habilitar sensor 2 de deteccion" CssClass="control-label"></asp:Label>
                        <asp:CheckBox ID="chkSensor2" runat="server" />
                    </div>

                    <!-- Configuraciones para el sensor 2 -->
                    <div class="form-group">
                        <asp:Label ID="Label54" runat="server" Text="Direccion IP del sensor 2" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtDireccionIp2" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label55" runat="server" Text="Distancia del sensor 2 (mm)" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtDistancia2" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label56" runat="server" Text="Tiempo en segundos del sensor 2" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtSegundosSensor2" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <!--PLC-->
                    <!-- Subtitulo PLC -->
                    <div class="col-md-14 bg-primary" style="padding: 1px; margin-bottom: 17px;">
                        <h4 class="text-center">PLC</h4>
                    </div>
                    <!-- Subtitulo PLC -->
                    <div class="form-group">
                        <asp:Label ID="Label43" runat="server" Text="IP de envío del PLC" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtIPPLC" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label44" runat="server" Text="Puerto de envío del PLC" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtPuertoPLC" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label45" runat="server" Text="Variable del PLC" CssClass="control-label"></asp:Label>
                        <asp:TextBox ID="txtVarPLC" runat="server" CssClass="form-control" ValidationGroup="LineaConfig"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txtVarPLC" ValidationExpression="^[0-1]*"
                                    CssClass="label label-danger" ForeColor="White" ErrorMessage="Solo Numeros!" ValidationGroup="LineaConfig">
                                </asp:RegularExpressionValidator>
                    </div>

                    <!--Botonoes-->
                    <div class="form-group text-center">
                        <asp:Button ID="btnModificar" runat="server" Text="Modificar" ValidationGroup="linea" CssClass="btn btn-success"
                            OnClick="btnModificar_Click" />
                    </div>
                </div>
                <!--Orden-->
                <div class="tab-pane fade" id="Orden">
                </div>
                <!--Cliente-->
                <div class="tab-pane fade" id="Cliente">
                    <!--Botones para el ABC de Productos-->
                    <div>
                        <a class="enlaze" title="Nuevo Registro">
                            <i class='fas fa-plus-square fa-2x' onclick="limpiarClnt()"></i>
                        </a>
                        &nbsp;&nbsp
                        <asp:LinkButton ID="lkbGuardarClnt" runat="server" OnClick="lkbGuardarClnt_Click" OnClientClick="return modificarClnt()"
                            CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro" ValidationGroup="clnte">
                            <i class="fas fa-save fa-2x"></i>
                        </asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="lkbEliminarClnt" runat="server" OnClick="lkbEliminarClnt_Click" ValidationGroup="clnte"
                            OnClientClick="return confirm('Eliminar Cliente?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
                            <i class="fas fa-minus-square fa-2x"></i>
                        </asp:LinkButton>
                        &nbsp;&nbsp;
                        <a href="javascript:buscar('../ClientesMod.aspx', 'Buscar Productos')" class="enlaze" title="Buscar Registro">
                            <i class="fas fa-search fa-2x"></i>
                        </a>
                    </div>
                    <h4 class="text-center">Clientes</h4>
                    <p>&nbsp;</p>
                    <!--Clave-->
                    <div class="form-group">
                        Clave
                        <asp:TextBox ID="txtClaveCliente" CssClass="form-control" runat="server" ValidationGroup="clnte"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator16" runat="server" ErrorMessage="Falta la Clave del Cliente!"
                            CssClass="label label-danger" ForeColor="White" ControlToValidate="txtClaveCliente" ValidationGroup="clnte"></asp:RequiredFieldValidator>
                    </div>
                    <!--Descripcion-->
                    <div class="form-group">
                        Descripcion
                        <asp:TextBox ID="txtDescCliente" runat="server" CssClass="form-control" ValidationGroup="clnte"></asp:TextBox>
                        <input type="hidden" runat="server" id="idCliente" name="idCliente" onchange="registro(this.value)" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator17" runat="server" ErrorMessage="Falta la Descripcion del Cliente!"
                            CssClass="label label-danger" ForeColor="White" ControlToValidate="txtDescCliente" ValidationGroup="clnte"></asp:RequiredFieldValidator>
                    </div>
                    <!--activo-->
                    <div>
                        <div class="col-md-4"></div>
                        <div class="col-md-4">
                            <asp:CheckBox ID="activoClntChk" runat="server" ValidationGroup="clnte" Checked="true" Text="Activo" />
                        </div>
                    </div>
                    <!--Alterno-->
                    <div class="form-group">
                        Etiqueta Individual Alterna
                        <asp:TextBox ID="txtAlterno" runat="server" CssClass="form-control" ValidationGroup="clnte"
                            TextMode="MultiLine" Rows="5"></asp:TextBox>
                    </div>
                </div>
                <!--Producto-->
                <div class="tab-pane fade" id="Producto" style="overflow-y: scroll; height: 88vh; width: 99%;" runat="server">
                    <!--Botones para el ABC de Productos-->
                    <div>
                        <a class="enlaze" title="Nuevo Registro">
                            <i class='fas fa-plus-square fa-2x' onclick="limpiarProd()"></i>
                        </a>
                        &nbsp;&nbsp
                        <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click" OnClientClick="return modificarProd()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
                            <i class="fas fa-save fa-2x"></i>
                        </asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="eliminarLbtn" runat="server" OnClick="eliminarLbtn_Click" OnClientClick="return confirm('Eliminar Producto?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
                            <i class="fas fa-minus-square fa-2x"></i>
                        </asp:LinkButton>
                        &nbsp;&nbsp;
                        <a href="javascript:buscar('../ProductosMod.aspx?ln=<%= Request.QueryString["ln"] %>', 'Buscar Productos')" class="enlaze" title="Buscar Registro">
                            <i class="fas fa-search fa-2x"></i>
                        </a>
                        <asp:LinkButton ID="imprimirLbtn" runat="server" OnClick="imprimirLbtn_Click" CausesValidation="false" ToolTip="Imprimir Gage">
                            <i class="fas fa-print fa-2x"></i>
                        </asp:LinkButton>
                    </div>
                    <h4 class="text-center">Productos</h4>
                    <p>&nbsp;</p>
                    <div class="form-horizontal">
                        <!--clave-->
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="No. Producto" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="claveTxt" id="claveTxt" runat="server" class="form-control" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" CssClass="label label-danger" ForeColor="White" runat="server"
                                    ErrorMessage="Falta la Clave del Producto !" ControlToValidate="claveTxt"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--descripcion-->
                        <div class="form-group">
                            <asp:Label ID="Label2" runat="server" Text="Descripcion" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="descTxt" id="descTxt" runat="server" class="form-control" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" CssClass="label label-danger" ForeColor="White" runat="server" ErrorMessage="Falta la Descripcion del Producto !" ControlToValidate="descTxt"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--cliente-->
                        <div class="form-group">
                            <asp:Label ID="Label3" runat="server" Text="Cliente" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <select name="clienteSlct" id="clienteSlct" runat="server" class="form-control"></select>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" CssClass="label label-danger" ForeColor="White" runat="server" ErrorMessage="Falta el Cliente del Producto !" ControlToValidate="clienteSlct"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--claveCliente-->
                        <div class="form-group">
                            <asp:Label ID="Label4" runat="server" Text="Clave Cliente" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="claveCTxt" id="claveCTxt" runat="server" class="form-control" />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" CssClass="label label-danger" ForeColor="White" runat="server" ErrorMessage="Falta la Clave del Cliente !" ControlToValidate="claveCTxt"></asp:RequiredFieldValidator>
                            </div>
                        </div>
                        <!--claveCliente2-->
                        <div class="form-group">
                            <asp:Label ID="Label27" runat="server" Text="Clave Cliente 2" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="claveC2Txt" id="claveC2Txt" runat="server" class="form-control" />
                            </div>
                        </div>
                        <!--stdPack-->
                        <div class="form-group">
                            <asp:Label ID="Label6" runat="server" Text="Piezas por Caja" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="stdPackTxt" id="stdPackTxt" runat="server" class="form-control" value="2" />
                                <br />
                            </div>
                        </div>
                        <!--Peso-->
                        <div class="form-group">
                            <asp:Label ID="Label10" runat="server" Text="Peso" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="pesoTxt" id="pesoTxt" runat="server" class="form-control" value="0" />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="Solo Numeros!"
                                    ControlToValidate="pesoTxt" ValidationExpression="^[0-9]*" CssClass="label label-danger" ForeColor="White"></asp:RegularExpressionValidator>
                                <br />
                            </div>
                        </div>
                        <!--Unidad de Peso-->
                        <div class="form-group">
                            <asp:Label ID="Label13" runat="server" Text="Unidad" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <asp:DropDownList ID="unidadSlct" runat="server" CssClass="form-control"></asp:DropDownList>
                                <br />
                            </div>
                        </div>
                        <!--tara-->
                        <div class="form-group">
                            <asp:Label ID="Label11" runat="server" Text="Tara de Contenedor (Kg)" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="taraTxt" id="taraTxt" runat="server" class="form-control" value="0" />
                                <br />
                            </div>
                        </div>
                        <!--np-->
                        <div class="form-group">
                            <asp:Label ID="Label12" runat="server" Text="NP Contenedor" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="npTxt" id="npTxt" runat="server" class="form-control" />
                                <br />
                            </div>
                        </div>
                        <!--campo1-->
                        <div class="form-group">
                            <asp:Label ID="Label7" runat="server" Text="Diseño" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="campo1Txt" id="campo1Txt" runat="server" class="form-control" />
                                <br />
                            </div>
                        </div>
                        <!--campo2-->
                        <div class="form-group">
                            <asp:Label ID="Label8" runat="server" Text="Campo Ad. 2" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="campo2Txt" id="campo2Txt" runat="server" class="form-control" />
                                <br />
                            </div>
                        </div>
                        <!--campo3-->
                        <div class="form-group">
                            <asp:Label ID="Label9" runat="server" Text="Campo Ad. 3" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="campo3Txt" id="campo3Txt" runat="server" class="form-control" />
                                <br />
                            </div>
                        </div>
                        <!--material handling-->
                        <div class="form-group">
                            <asp:Label ID="Label14" runat="server" Text="Material Handling Code" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="matH" id="matH" runat="server" class="form-control" />
                                <br />
                            </div>
                        </div>
                        <!--zpl-->
                        <div class="form-group">
                            <asp:Label ID="Label24" runat="server" Text="ZPL Etiqueta" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <textarea name="zplTxt" id="zplTxt" runat="server" class="form-control" rows="5"></textarea>
                                <br />
                            </div>
                        </div>
                        <!--bolsa-->
                        <div class="form-group">
                            <asp:Label ID="Label20" runat="server" Text="Standar Pack Bolsa" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <input type="text" name="stdBolsa" id="stdBolsa" runat="server" class="form-control" />
                                <br />
                            </div>
                        </div>
                        <!--zplBolsa-->
                        <div class="form-group">
                            <asp:Label ID="Label34" runat="server" Text="ZPL Bolsa" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <textarea name="bolsaTxt" id="bolsaTxt" runat="server" class="form-control" rows="5"></textarea>
                                <br />
                            </div>
                        </div>
                        <div>
                            <div class="col-md-4"></div>
                            <div class="col-md-4">
                                <asp:CheckBox ID="bolsaChk" runat="server" />
                                <asp:Label ID="Label22" runat="server" CssClass="control-label" Text="Imprimir Stp. Bolsa"></asp:Label>
                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:CheckBox ID="lecturaChk" runat="server" />
                                <asp:Label ID="Label40" runat="server" CssClass="control-label" Text="Lectura de Etiqueta"></asp:Label>
                            </div>
                        </div>
                        <!--Paquete-->
                        <div class="col-md-4">
                            <asp:CheckBox ID="paqueteChk" runat="server" />
                            <asp:Label ID="Label25" runat="server" CssClass="control-label" Text="Paquete"></asp:Label>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:CheckBox ID="individualx2" runat="server" />
                            <asp:Label ID="Label42" runat="server" CssClass="control-label" Text="Etiqueta individual x2"></asp:Label>
                        </div>
                        <!--Activo-->
                        <div class="col-md-4">
                            <asp:CheckBox ID="activoChk" runat="server" />
                            <asp:Label ID="Label5" runat="server" CssClass="control-label" Text="Activo"></asp:Label>
                        </div>
                        <!--Sin gage-->
                        <div class="col-md-4">
                            <asp:CheckBox ID="gageChk" runat="server" />
                            <asp:Label ID="Label26" runat="server" CssClass="control-label" Text="Sin Gage"></asp:Label>
                        </div>
                        <div class="col-md-4">
                            <asp:CheckBox ID="validacionHUChk" runat="server" />
                            <asp:Label ID="label500" runat="server" CssClass="control-label" Text="Validación HU"></asp:Label>
                            <p>&nbsp;</p>
                        </div>
                        <!--separador-->
                        <div style="width: 100%; color: #ffffff" class="label-primary text-center">Excepciones </div>
                        <br />
                        <!---->
                        <!--Impresora individual-->
                        <div class="form-group">
                            <asp:Label ID="Label33" runat="server" Text="Impresora Individual" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <asp:DropDownList runat="server" ID="ddlImpresoraInd" CssClass="form-control"></asp:DropDownList>
                                <br />
                            </div>
                        </div>
                        <!--Impresora stdpBolsa-->
                        <div class="form-group">
                            <asp:Label ID="Label32" runat="server" Text="Impresora Standar Pack" CssClass="col-md-4 control-label"></asp:Label>
                            <div class="col-md-4">
                                <asp:DropDownList runat="server" ID="ddlImpresoraBolsa" CssClass="form-control"></asp:DropDownList>
                                <br />
                            </div>
                        </div>
                        <!--CheckBoxes-->
                        <div>
                            <!--otra Impresora-->
                            <div class="col-md-4" style="display: none;">
                                <asp:CheckBox ID="altChk" runat="server" />
                                <asp:Label ID="Label23" runat="server" CssClass="control-label" Text="Imprimir en Otra Impresora"></asp:Label>
                            </div>

                        </div>
                    </div>
                    <input type="hidden" runat="server" id="idProducto" name="idProducto" onchange="registroP(this.value)" />
                    <input type="hidden" runat="server" id="lineaHF" name="lineaHF" />
                    <p>&nbsp;</p>
                </div>
                <!--Usuario-->
                <div class="tab-pane fade" id="Usuario">
                    <!--Titulo de la Página-->
                    <h4 class="text-center">Enrolamiento</h4>
                    <p>&nbsp;</p>
                    <!--Formulario-->
                    <div class="container">
                        <div class="form-horizontal">
                            <!--nombre-->
                            <div class="form-group">
                                <asp:Label ID="Label15" runat="server" Text="Nombre" CssClass="col-md-4 control-label"></asp:Label>
                                <div class="col-md-4">
                                    <input type="text" name="nombreTxt" id="nombreTxt" runat="server" class="form-control" validationgroup="rol" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ValidationGroup="rol"
                                        CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el nombre del Usuario !" ControlToValidate="nombreTxt"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <!--usuario-->
                            <div class="form-group">
                                <asp:Label ID="Label16" runat="server" Text="Usuario" CssClass="col-md-4 control-label"></asp:Label>
                                <div class="col-md-4">
                                    <input type="text" name="usuarioTxt" id="usuarioTxt" runat="server" class="form-control" validationgroup="rol" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" CssClass="label label-danger" ForeColor="White"
                                        runat="server" ErrorMessage="Falta el Usuario !" ControlToValidate="usuarioTxt" ValidationGroup="rol"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <!--usuario-->
                            <div class="form-group">
                                <asp:Label ID="Label17" runat="server" Text="Contraseña" CssClass="col-md-4 control-label"></asp:Label>
                                <div class="col-md-4">
                                    <input type="password" name="passTxt" id="passTxt" runat="server" class="form-control" validationgroup="rol" />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" CssClass="label label-danger" ForeColor="White"
                                        runat="server" ErrorMessage="Falta la contraseña del Usuario !" ControlToValidate="passTxt" ValidationGroup="rol"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <!--perfil-->
                            <div class="form-group">
                                <asp:Label ID="Label18" runat="server" Text="Perfil" CssClass="col-md-4 control-label"></asp:Label>
                                <div class="col-md-4">
                                    <select runat="server" id="perfilDdl" class="form-control" validationgroup="rol"></select>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator12" CssClass="label label-danger" ForeColor="White" runat="server" ErrorMessage="Falta el Perfil del Usuario !" ControlToValidate="perfilDdl"
                                        ValidationGroup="rol"></asp:RequiredFieldValidator>
                                    <input type="hidden" runat="server" id="idUser" name="idUser" />
                                </div>
                            </div>
                            <!--activo-->
                            <div>
                                <div class="col-md-4"></div>
                                <div class="col-md-4">
                                    <asp:CheckBox ID="CheckBox1" runat="server" ValidationGroup="rol" Checked="true" />
                                    <asp:Label ID="Label19" runat="server" CssClass="control-label" Text="Activo" ValidationGroup="rol"></asp:Label>
                                </div>
                            </div>
                            <!--Botonoes-->
                            <div class="form-group text-center">
                                <asp:Button ID="btnAgregar" runat="server" Text="Agregar" ValidationGroup="rol" CssClass="btn btn-success"
                                    OnClick="btnAgregar_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- TIEMPOS MUERTOS -->
                <div id="Muerto" class="tab-pane fade">
                    <!--Botones para el ABC de T. Muerto-->
                    <div>
                        <a class="enlaze" title="Nuevo Registro">
                            <i class='fas fa-plus-square fa-2x' onclick="limpiarTM()"></i>
                        </a>
                        &nbsp;&nbsp
                        <asp:LinkButton ID="guardarTMLbtn" runat="server" OnClick="guardarTMLbtn_Click" OnClientClick="return modificarTM()"
                            CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro" ValidationGroup="tm">
                            <i class="fas fa-save fa-2x"></i>
                        </asp:LinkButton>
                        &nbsp;&nbsp;
                        <asp:LinkButton ID="eliminarTMLbtn" runat="server" OnClick="eliminarTMLbtn_Click" OnClientClick="return confirm('Eliminar Tiempo Muerto?')"
                            CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro" ValidationGroup="tm">
                            <i class="fas fa-minus-square fa-2x"></i>
                        </asp:LinkButton>
                        &nbsp;&nbsp;
                        <a href="javascript:buscar('TiempoMuertoMod.aspx', 'Buscar Tiempo Muerto')" class="enlaze" title="Buscar Registro">
                            <i class="fas fa-search fa-2x"></i>
                        </a>
                    </div>
                    <h4 class="text-center">Tiempo Muerto</h4>
                    <p>&nbsp;</p>
                    <div class="form-group">
                        <asp:Label ID="Label21" runat="server" Text="Descripción" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <asp:TextBox ID="descTMtxt" runat="server" CssClass="form-control" ValidationGroup="tm"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" CssClass="label label-danger" ForeColor="White" runat="server"
                                ErrorMessage="Falta el Tiempo Muerto !" ControlToValidate="descTMtxt" ValidationGroup="tm"></asp:RequiredFieldValidator>
                            <asp:HiddenField ID="hdfMuerto" runat="server" />
                        </div>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label57" runat="server" Text="Color" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <asp:DropDownList runat="server" ID="ddlColorTMuerto" CssClass="form-control">
                                <asp:ListItem Selected="True" Value="Amarillo"> Amarillo </asp:ListItem>
                                <asp:ListItem Value="Verde"> Verde </asp:ListItem>
                                <asp:ListItem Value="Rojo"> Rojo </asp:ListItem>
                                <asp:ListItem Value="Azul"> Azul </asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label58" runat="server" Text="" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <asp:CheckBox ID="chAlarma" runat="server" /> Alarma activada
                        </div>
                    </div>
                </div>
                <!-- TIEMPOS MUERTOS -->

                <!--Exportar-->
                <div id="Exp" class="tab-pane fade">
                    <h4 class="text-center">Exportar información de la Linea</h4>
                    <p>&nbsp;</p>
                    <p>&nbsp;</p>
                    <div class="text-center">
                        <a href="Exportar.aspx?id=<%= Request.QueryString["id"] %>&user=<%= Request.QueryString["user"] %>&ln=<%= Request.QueryString["ln"] %>"
                            class="btn btn-primary fa-2x"><i class="fas fa-clone"></i>Comenzar con la Exportación</a>
                    </div>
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
                        <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-success fa-2x" data-dismiss="modal" id="Button3">Aceptar</button>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script>
        // Obtiene el valor del campo oculto por su ID
        var hiddenFieldValue = document.getElementById('<%= hdfMuerto.ClientID %>').value;
        // Imprime el valor en la consola
        console.log(hiddenFieldValue);
    </script>
</body>
</html>
