<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MensajeRol.aspx.cs" Inherits="Aplicacion_MensajeRol" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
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
</head>
<body onload="window.location.assign('appurl4://algo4')" class="margen">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div>
            <p>&nbsp;</p>
            <p>&nbsp;</p>
            <p>&nbsp;</p>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
                </Triggers>
                <ContentTemplate>
                    <asp:Timer ID="Timer1" runat="server" OnTick="Timer1_Tick" Interval="3000"></asp:Timer>
                    <div class="text-center" id="mensaje" runat="server">
                        <asp:Label ID="lblUser" runat="server" Text="" CssClass="label label-success fa-2x"></asp:Label>
                        <p>&nbsp;</p>
                        <asp:Label ID="Label1" runat="server" Text="fue enrolado correctamente, agregar otro?" CssClass="label label-success fa-2x"></asp:Label>
                        <p>&nbsp;</p>
                        <p>&nbsp;</p>
                        <p>&nbsp;</p>
                        <a href="Administracion.aspx?id=<%= Request.QueryString["id"] %>&user=<%= Request.QueryString["user"] %>&tipo=Usuario&ln=<%= Request.QueryString["ln"] %>"
                            class="btn btn-success">
                            <i class="fas fa-plus"></i>Otro
                        </a>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <a href="Administracion.aspx?id=<%= Request.QueryString["id"] %>&user=<%= Request.QueryString["user"] %>&ln=<%= Request.QueryString["ln"] %>"
                            class="btn btn-danger">
                            <i class="fas fa-plus"></i>Regresar
                        </a>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>
