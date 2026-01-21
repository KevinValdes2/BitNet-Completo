<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ComponenteAdd.aspx.cs" Inherits="Aplicacion_ComponenteAdd" %>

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
            <h3 class="text-center">Agregar Componente</h3>
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <a href="Componentes.aspx?idP=<%= Request.QueryString["idP"] %>" class="btn btn-primary">
                            Regresar
                        </a>
                    </div>
                </div>
                <p>&nbsp;</p>
                <div class="form-horizontal">
                    <!--Clave VOSS-->
                    <div class="form-group">
                        <asp:Label ID="Label15" runat="server" Text="Componente" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="vossTxt" id="vossTxt" runat="server" class="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" ControlToValidate="vossTxt"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el componente !"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                   
                    <!--Cantidad-->
                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server" Text="Descripcion" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="cantidadTxt" id="cantidadTxt" runat="server" class="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="cantidadTxt"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta la Descripcion !"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="lblArchivo" runat="server" Text="Imagen de componente" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <asp:FileUpload ID="fuImagen" runat="server" CssClass="form-control"  />
                            <asp:RequiredFieldValidator ID="rqfFile" ControlToValidate="fuImagen" CssClass="label label-danger" ForeColor="White" runat="server" ErrorMessage="Falta la imagen!"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                   
                    <!--Botones-->
                    <div class="form-group text-center">
                        <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-success"
                            OnClick="btnAgregar_Click" />
                    </div>
                </div>
                <center><asp:Label ID="LabelAlerta" runat="server" Text="" class="label label-danger"></asp:Label></center>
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