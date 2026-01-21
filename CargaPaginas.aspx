<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CargaPaginas.aspx.cs" Inherits="CargaPaginas" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <script src="js/jquery.min.js"></script>
    <title>Cargar Archivo</title>
</head>
<body>
    <form id="form1" runat="server" name="form1">
        <table align="center">
            <tr>
                <td>Subir Archivos</td>
            </tr>
             <tr>
                <td><asp:RadioButton ID="RadioButton9" GroupName="carpeta" runat="server" Text="Carpeta Raiz" /></td>
            </tr>
            <tr>
                <td><asp:RadioButton ID="RadioButton1" GroupName="carpeta" runat="server" Text="Carpeta App_Code" /></td>
            </tr>
            <tr>
                <td><asp:RadioButton ID="RadioButton2" GroupName="carpeta" runat="server" Text="Carpeta Archivos" /></td>
            </tr>
            <tr>
                <td><asp:RadioButton ID="RadioButton3" GroupName="carpeta" runat="server" Text="Carpeta css" /></td>
            </tr>
            <tr>
                <td><asp:RadioButton ID="RadioButton4" GroupName="carpeta" runat="server" Text="Carpeta datepicker" /></td>
            </tr>
            <tr>
                <td><asp:RadioButton ID="RadioButton5" GroupName="carpeta" runat="server" Text="Carpeta fonts" /></td>
            </tr>
            <tr>
                <td><asp:RadioButton ID="RadioButton6" GroupName="carpeta" runat="server" Text="Carpeta HandHeld" /></td>
            </tr>
            <tr>
                <td><asp:RadioButton ID="RadioButton7" GroupName="carpeta" runat="server" Text="Carpeta images" /></td>
            </tr>
            <tr>
                <td><asp:RadioButton ID="RadioButton8" GroupName="carpeta" runat="server" Text="Carpeta js" /></td>
            </tr>
            <tr>
                <td><asp:FileUpload ID="FileUpload1" runat="server" /></td>
            </tr>
            <tr>
                <td><asp:Button ID="Button1" runat="server" Text="Subir" OnClick="Button1_Click" /></td>
            </tr>
        </table>
    </form>
</body>
</html>
