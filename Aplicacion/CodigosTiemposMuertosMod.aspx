<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CodigosTiemposMuertosMod.aspx.cs" Inherits="Aplicacion_CodigosTiemposMuertosMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Modificar Paquete</title>

    <!-- Bootstrap -->
    <link href="../css/bootstrap.min.css" rel="stylesheet" />
    <link href="../css/paginado.css" rel="stylesheet" />

    <!--Fontawesome-->
    <link href="../css/font-awesome.css" rel="stylesheet" />

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
    <style>
        .without_ampm::-webkit-datetime-edit-ampm-field {
           display: none;
         }
         input[type=time]::-webkit-clear-button {
           -webkit-appearance: none;
           -moz-appearance: none;
           -o-appearance: none;
           -ms-appearance:none;
           appearance: none;
           margin: -10px; 
         }
    </style></head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <h3 class="text-center">Modificar codigo</h3>
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <a href="CodigosTiemposMuertos.aspx?idTMuerto=<%= Request.QueryString["idTMuerto"] %>" class="btn btn-primary">Regresar
                        </a>
                    </div>
                </div>
                <p>&nbsp;</p>
                <div class="form-horizontal">
                    <!-- Codigo -->
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Codigo" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="txtCodigo" id="txtCodigo" runat="server" class="form-control" />
                            <asp:Label ID="lblError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                            <asp:RequiredFieldValidator ID="RequiredFieldtxtCodigo" CssClass="label label-danger" runat="server" 
                                    ForeColor="White" ErrorMessage="Falta el codigo!" ControlToValidate="txtCodigo"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <!-- Descripcion -->
                    <div class="form-group">
                        <asp:Label ID="Label31" runat="server" Text="Descripcion" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <textarea name="txtDescripcion" id="txtDescripcion" runat="server" class="form-control" rows="5"></textarea>
                            <asp:RequiredFieldValidator ID="RequiredFieldtxtDescripcion" CssClass="label label-danger" runat="server" 
                            ForeColor="White" ErrorMessage="Falta la descripcion !" ControlToValidate="txtDescripcion"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <!--Botones-->
                    <div class="form-group text-center">
                        <asp:Button ID="btnAgregar" runat="server" Text="Modificar" CssClass="btn btn-success"
                            OnClick="btnAgregar_Click" />
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" CssClass="btn btn-danger" OnClick="btnEliminar_Click" />
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
