<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaqueteMod.aspx.cs" Inherits="Aplicacion_PaqueteMod" %>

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
</head>

<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <h3 class="text-center">Modificar Kit</h3>
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <a href="Paquete.aspx?idP=<%= Request.QueryString["idP"] %>" class="btn btn-primary">
                            Regresar
                        </a>
                    </div>
                </div>
                <p>&nbsp;</p>
                <div class="form-horizontal">
                    <!--Clave VOSS-->
                    <div class="form-group">
                        <asp:Label ID="Label15" runat="server" Text="Clave Empresa" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="vossTxt" id="vossTxt" runat="server" class="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ControlToValidate="vossTxt"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta la Clave de Empresa !"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <!--Clave Cliente-->
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Clave Cliente" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="clienteTxt" id="clienteTxt" runat="server" class="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="clienteTxt"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta la Clave del Cliente !"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <!--Cantidad-->
                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server" Text="Cantidad" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="cantidadTxt" id="cantidadTxt" runat="server" class="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="cantidadTxt"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta la Cantidad !"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="cantidadTxt" ValidationExpression="^[0-9]*"
                            CssClass="label label-danger" ForeColor="White" ErrorMessage="Solo Numeros!"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <!--Zpl-->
                    <div class="form-group">
                        <asp:Label ID="Label4" runat="server" Text="Zpl" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <textarea name="zplTxt" id="zplTxt" cols="50" rows="5" runat="server" class="form-control"></textarea>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="zplTxt"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el Zpl !"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <!--Activo-->
                    <div class="form-group">
                        <asp:Label ID="Label3" runat="server" Text="Activo" CssClass="col-md-4 control-label"></asp:Label>
                        <asp:CheckBox ID="chkActivo" runat="server" Checked="true" />
                    </div>
                    <!--Botonoes-->
                    <div class="form-group text-center">
                        <asp:Button ID="btnAgregar" runat="server" Text="Modificar" CssClass="btn btn-success"
                            OnClick="btnAgregar_Click" />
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
</body>
</html>
