<%@ Page Language="C#" AutoEventWireup="true" CodeFile="QR.aspx.cs" Inherits="Aplicacion_AdministracionQR" %>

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

            setTimeout("reloj()", 1000);
        }

    </script>
</head>
<!--<body onload="reloj(); window.location.assign('appurl3://algo')">-->
<body onload="reloj()">
    <form id="form1" runat="server" style="height:100%;">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="margen">
            <!--logo-->
            <div class="col-md-4">
                <asp:Image ID="Image1" runat="server" ImageUrl="~/images/logobitnet2.png" style="max-height: 84px;"/>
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
                <asp:Label ID="lblLinea" runat="server" Text="Label" CssClass="fa-3x"></asp:Label>
            </div>
            <p>&nbsp;</p>
            <p>&nbsp;</p>
            <h2 class="text-center">
                Esperando código QR o Autenticación RFID del Usuario</h2>
            <p>&nbsp;</p>
            <p>&nbsp;</p>
            <!--usuario-->
            <div class="text-center">
                <!--<img src="recursos/qr.gif" onclick="window.location.assign('appurl://algo')" />-->
                <img src="recursos/qr.gif" style="width: 600px; height: auto;" />
                <img src="recursos/rfid-logo.jpg" style="width: 600px; height: auto;" />
            </div>
            <div class="text-center">
                <asp:Label ID="lblError" runat="server" CssClass="label label-danger"></asp:Label>
            </div>
                <!--Caja de texto de lectura del QR-->
                <asp:TextBox ID="txtQR" runat="server" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"
                    OnTextChanged="txtQR_TextChanged" AutoCompleteType="Disabled"></asp:TextBox>
            <p>&nbsp;</p>
            <div class="text-center">
                <a href="PreguntarLoginQR.aspx?ln=<%= Request.QueryString["ln"] %>" class="fa-2x"><i class="fas fa-user-plus"></i> Agregar Usuario</a>
            </div>
        </div>
    </form>
</body>
</html>
