<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Exportar.aspx.cs" Inherits="Aplicacion_Exportar" %>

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
    <script src="js/admin.js"></script>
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
<body class="margen">
    <form id="form1" runat="server">
        <div class="container">
            <p>&nbsp;</p>
            <h2 class="text-center">Exportando Datos</h2>
            <p>&nbsp;</p>
            <p>&nbsp;</p>
            <div class="text-center">
                <i class="fas fa-cog fa-spin fa-10x"></i>
            </div>
        </div>
    </form>
</body>
</html>
