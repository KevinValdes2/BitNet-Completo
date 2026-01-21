<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Imprimir.aspx.cs" Inherits="Aplicacion_Imprimir" %>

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
    <form id="form1" runat="server" style="height:100%;">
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
            <p>&nbsp;</p>
            <!--usuario-->
            <div class="col-md-12">
                <div class="fa-3x">
                    <i class="fas fa-fingerprint text-info"></i>
                    <div style="width: 90%; display:inline-block;" class="text-center"><%= Request.Cookies["app"]["usuario"] %></div>
                    <hr style="color:black; border-top:5px solid #d0d0d0;" />
                </div>
                <div class="text-center text-primary">
                    <span class="fa-2x" style="color: #d0d0d0;">1.- Usuario</span>
                </div>
                <p>&nbsp;</p>
                <p>&nbsp;</p>
                <p>&nbsp;</p>
                <p>&nbsp;</p>
                <div class="text-center">
                    <asp:Label ID="Label1" runat="server" Text="Imprimir Parcial?" CssClass="label label-success fa-2x"></asp:Label>
                    <p>&nbsp;</p>
                    <p>&nbsp;</p>
                    <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" CssClass="btn btn-success fa-2x" OnClick="btnImprimir_Click" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnSalir" runat="server" Text="Salir" CssClass="btn btn-danger fa-2x" OnClick="btnSalir_Click" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>