<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Alertas.aspx.cs" Inherits="Aplicacion_Alertas" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link href="../css/bootstrap.css" rel="stylesheet" />
    <link href="css/all.css" rel="stylesheet" />
    <title>Bit Net</title>
    <!--Scripts-->
    <script src="../js/jquery.min.js"></script>
    <script src="../js/bootstrap.js"></script>
    <script src="js/all.js"></script>
    <style>
        html, body{
            margin: 0px;
            height: 99%;
        }
        .margen{
            margin: 5px;
            border:5px solid #337ab7;
            height: 99%;
            padding:2px;
        }
        iframe{
            height:73vh;
        }
    </style>
    <script>
        //funcion para mostrar la hora
        function reloj() {
            var momentoActual = new Date();
            var hora = momentoActual.getHours();
            var minuto = momentoActual.getMinutes();
            var segundo = momentoActual.getSeconds();

            var imprimir = hora + ":" + minuto + ":" + segundo;
            $("[id*='tiempo']").text(imprimir);

            setTimeout("reloj()", 1000)
        }
    </script>
</head>
<body onload="reloj()">
    <form id="form1" runat="server" style="height: 100%;">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="margen">
            <!--logo-->
            <div class="col-md-4">
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Aplicacion/recursos/logo.jpg" />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Image ID="Image2" runat="server" ImageUrl="~/images/log.png" Width="150" Height="50" />
            </div>
            <!--fecha y reloj-->
            <div class="col-md-4 text-center">
                <span class="fa-2x">
                    <%= DateTime.Today.ToShortDateString() %>
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <label id="tiempo"></label>
                </span>
            </div>
            <!--estacion-->
            <div class="col-md-4 text-center">
                <asp:Label ID="lblLinea" runat="server" Text="Label" CssClass="fa-2x"></asp:Label>
            </div>
            <p>&nbsp;</p>
            <div runat="server" id="tipo">
                <!--Titulo-->
                <div class="text-center fa-3x">
                    Alertas del Numero de Parte
                </div>
                <!--Imagen-->
                <section class="content" runat="server" id="visor">
                    <asp:Literal ID="ltHTML" runat="server"></asp:Literal>
                </section>
                <!--Mensaje-->
                <section class="content text-center" runat="server" id="mensaje" visible="false">
                    <p>&nbsp;</p>
                    <p>&nbsp;</p>
                    <p>&nbsp;</p>
                    <div class="alert alert-info fa-3x">
                        <asp:Literal ID="msjHTML" runat="server"></asp:Literal>
                    </div>
                </section>
                <p>&nbsp;</p>
                <!--Botón-->
                <div class="col-md-3">
                    <div class="pull-left">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                            <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
                            </Triggers>
                            <ContentTemplate>
                                <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente" CssClass="btn btn-success fa-2x"
                                    OnClick="btnSiguiente_Click" CausesValidation="false" Visible="false" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
                <!--columna vacia-->
                <div class="col-md-3"></div>
                <!--columna vacia-->
                <div class="col-md-3"></div>

                <div class="col-md-3">
                    <div class="pull-right">
                        <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-danger fa-2x" OnClick="btnCancelar_Click" />
                    </div>
                </div>
                <asp:Timer ID="Timer1" runat="server" Interval="1000" OnTick="Timer1_Tick"></asp:Timer>
            </div>
            <asp:HiddenField runat="server" ID="indiceHdf" />
        </div>
    </form>
</body>
</html>