<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AgregarUsuarioQR.aspx.cs" Inherits="Aplicacion_AgregarUsuarioQR" %>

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

        function existeNombre() {
            alert("Ya existe un Usuario con ese nombre !")
            return false
        }
    </script>
</head>
<body onload="reloj();">
    <form id="form1" runat="server" style="height:100%;">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="margen">
            <!--logo-->
            <div class="col-md-4">
                <asp:Image ID="Image1" runat="server" ImageUrl="~/Aplicacion/recursos/logo.jpg" />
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
            <h2 class="text-center">
                Agregar Usuario</h2>
            

            <!--Columna vacia-->
            <div class="col-md-4"></div>
            <div class="col-md-4">
                <div class="form-group">
                    Nombre
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtNombre"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Falta el Nombre!"></asp:RequiredFieldValidator>
                    <asp:CustomValidator ID="CustomValidator0" runat="server" ControlToValidate="txtUsuario" OnServerValidate="CustomValidator0_ServerValidate"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Ya existe el Nombre de Usuario!"></asp:CustomValidator>
                </div>
                <div class="form-group">
                    Usuario
                    <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtUsuario"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Falta el Usuario"></asp:RequiredFieldValidator>
                    <asp:CustomValidator ID="CustomValidator1" runat="server" ControlToValidate="txtUsuario" OnServerValidate="CustomValidator1_ServerValidate"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Ya existe el usuario!"></asp:CustomValidator>
                </div>
                <div class="form-group">
                    Contraseña
                    <asp:TextBox ID="txtPass" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtPass"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Falta la Contraseña!"></asp:RequiredFieldValidator>
                </div>
                <div class="form-group">
                    QR Núm. Empleado
                    <asp:TextBox ID="NumUsuarioTxt" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="NumUsuarioTxt"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Falta QR Núm. Empleado"></asp:RequiredFieldValidator>
                    <asp:CustomValidator ID="CustomValidator2" runat="server" ControlToValidate="NumUsuarioTxt" OnServerValidate="CustomValidator1_ServerValidate"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Ya existe el QR Núm. Empleado!"></asp:CustomValidator>
                </div>
                <div class="form-group">
                    Tipo
                    <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-control"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlTipo"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Falta el Tipo de Usuario!"></asp:RequiredFieldValidator>
                </div>
                <div class="form-group text-center">
                    <p>&nbsp;</p>
                    <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-success fa-2x" OnClick="btnAgregar_Click" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <a href="Login.aspx?ln=<%= Request.QueryString["ln"] %>" class="btn btn-danger fa-2x">Regresar</a>
                </div>
            </div>

            <div class="col-md-4"></div>
            
        </div>
         <!--Modal para agregar otro usuairo-->
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" data-backdrop="static">
            <div class="modal-dialog" role="document">
                <div class="modal-content" style="border: 3px solid #FFF; border: 5px solid #fff; color: #000;">
                    <div class="modal-header" style="background-color: #fff;">
                        <%--<button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>--%>
                        <h4 class="modal-title" id="myModalLabel"></h4>
                    </div>
                    <div class="modal-body">

                        <ContentTemplate>
                    
                    <div class="text-center" id="mensaje" runat="server">
                        <asp:Label ID="lblUser" runat="server" Text="" CssClass="label label-success fa-2x"></asp:Label>
                        <p>&nbsp;</p>

                        <h3>¿Desea Agregar Otro Usuario?</h3>

                        <a href="QrAgregar.aspx?ln=<%= Request.QueryString["ln"] %>" class="btn btn-success">
                            Otro
                        </a>
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <a href="Login.aspx?ln=<%= Request.QueryString["ln"] %>" class="btn btn-danger">
                            No
                        </a>
                    </div>
                </ContentTemplate>
                    </div>
                    <div class="modal-footer">
                        
                        <%--<button type="button" class="mb-xs mt-xs mr-xs btn btn-warning" data-dismiss="modal">Cancelar</button>--%>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script>
        function abrirModal() {
            $("#myModal").modal();
        }
    </script>
</body>
</html>