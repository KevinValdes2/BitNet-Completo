<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AdministracionLogin.aspx.cs" Inherits="Aplicacion_AdministracionLogin" %>

<!DOCTYPE html>

<html lang="es">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Login</title>

    <!-- Bootstrap -->
    <link href="../css/bootstrap.css" rel="stylesheet" />
    <!--Fontawesome-->
    <link href="css/all.css" rel="stylesheet" />

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
    <style>
        .center-page{
            width:300px;
            height:300px;
            position:relative;

            top:0;
            bottom:0;
            left:0;
            right:0;

            margin:auto;
        }
        body{
            padding-top:50px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="form-horizontal">
                <h2><i class="fas fa-sign-in-alt"></i>¡Bienvenido!</h2>
                <hr />
                <!--Campo usuaroio-->
                <div class="form-group">
                    <asp:Label ID="Label1" runat="server" Text="Usuario" CssClass="col-md-2 control-label"></asp:Label>
                    <div class="col-md-3">
                        <asp:TextBox ID="usuarioTxt" runat="server" CssClass="form-control" placeholder="Usuario"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredUser" runat="server" CssClass="label label-danger" ForeColor="White" ErrorMessage="Falta escribir el Usuario !" ControlToValidate="usuarioTxt"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <!--Campo Password-->
                <div class="form-group">
                    <asp:Label ID="Label2" runat="server" Text="Contraseña" CssClass="col-md-2 control-label"></asp:Label>
                    <div class="col-md-3">
                        <asp:TextBox ID="contrasenaTxt" runat="server" CssClass="form-control" TextMode="Password" placeholder="Contraseña"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredPass" runat="server" CssClass="label label-danger" ForeColor="White" ErrorMessage="Falta escribir la Contraseña !" ControlToValidate="contrasenaTxt"></asp:RequiredFieldValidator>
                    </div>
                </div>                
                <!--Botones-->
                <div class="form-group">
                    <div class="col-md-2"></div>
                    <div class="col-md-6">
                        <asp:Button ID="Enviar" runat="server" Text="Iniciar Sesion" CssClass="btn btn-primary" OnClick="Enviar_Click" />
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    </div>
                    <div class="col-md-4 pull-left">
                    </div>
                </div>
                <!--Error Login-->
                <div class="form-group">
                    <div class="col-md-2"></div>
                    <div class="col-md-6">
                        <asp:Label ID="lblError" runat="server" CssClass="label label-danger"></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="../js/jquery.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="../js/bootstrap.min.js"></script>
    <script src="js/all.js"></script>
</body>
</html>