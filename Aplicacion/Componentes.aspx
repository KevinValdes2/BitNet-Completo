<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Componentes.aspx.cs" Inherits="Aplicacion_Componentes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>CenterBlocks</title>

    <!-- Bootstrap -->
    <link href="../css/bootstrap.min.css" rel="stylesheet" />
    <link href="../css/paginado.css" rel="stylesheet" />
      <!--Fontawesome-->
    <link href="../css/font-awesome.css" rel="stylesheet" />

    <script src="../js/jquery.min.js"></script>
    <script src="../js/bootstrap.js"></script>
  
    

  

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
    <script>
        function carga() {
            alert("Datos cargados");
            location.href = "Paquete.aspx?idP=" + <%= Request.QueryString["idP"] %>;
        }
    </script>

    
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <h3 class="text-center">Componentes</h3>
            <div class="container">
                <div class="form-inline">
                    <div class="col-md-2">
                        <a href="../ProductosMod.aspx" class="btn btn-primary">
                            <i class="fa fa-arrow-left"></i> Regresar
                        </a>
                    </div>
                    <div class="col-md-7 text-center">
                        <br />
                        <asp:Label Text="" runat="server" ID="lblParte" />
                    </div>
                    <div class="col-md-3">
                        <%--<button type="button" class="btn btn-success" onclick="abrirModal()">
                            <i class="fa fa-upload"></i> Masiva
                        </button>--%>
                        &nbsp;
                        <a href="ComponenteAdd.aspx?idP=<%= Request.QueryString["idP"] %>" class="btn btn-success">
                            <i class="fa fa-plus"></i> Agregar
                        </a>
                    </div>
                </div>
                <p>&nbsp;</p>
                <asp:ListView runat="server" ID="CenterBlockLv">                    
                    <LayoutTemplate>
                        <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                            <tr runat="server" style="background-color:#337ab7;color:white;">
                                <%--<th style="width:50px;" runat="server">ID</th>--%>
                                <%--<th runat="server">Id Numero Parte</th>--%>
                                <th runat="server">Componente</th>
                                <th runat="server">Descripción</th>
                                <%--<th style="width:50px;" runat="server">Activo</th>--%>
                                <th runat="server">Mod</th>
                                <th runat="server">Eliminar</th>

                            </tr>
                            <tr id="itemPlaceholder" runat="server"></tr>
                        </table>
                    </LayoutTemplate>

                    <ItemTemplate>
                        <tr>
                            <%--<td><%# Eval("id") %></td>--%>
                            <%--<td><%# Eval("idnumeroparte") %></td>--%>
                            <td><%# Eval("componente") %></td>
                            <td><%# Eval("descripcion") %></td>
                            <td class="text-center">
                                <a href="ComponenteMod.aspx?idP=<%= Request.QueryString["idP"] %>&id=<%# Eval("id") %>">
                                    <i class="fa fa-clipboard fa-2x"></i>
                                </a>
                            </td>
                            <td class="text-center">
                            <asp:LinkButton ID="btnEliminarCB"  OnCommand="btnEliminarCB_Command" CommandArgument='<%# Eval("id").ToString() + ";" + Eval("componente").ToString()%>' runat="server">
                                <i class="fa fa-close text-danger fa-2x"></i>     
                            </asp:LinkButton>                                    
                            </td>
                            
                        </tr>
                    </ItemTemplate>

                    <EmptyDataTemplate>
                        <table runat="server" id="Table1" border="0" class="table table-hover table-bordered table-condensed">
                            <tr runat="server" style="background-color: #337ab7; color: white;">
                                <th style="width: 50px;" runat="server">ID</th>
                                 <%--<th runat="server">Id Numero Parte</th>--%>
                                <th runat="server">Componente</th>
                                <th runat="server">Descripción</th>
                                <%--<th style="width: 50px;" runat="server">Activo</th>
                                <th runat="server">Mod</th>--%>
                            </tr>
                            <tr>
                                <td colspan="6">
                                    <label class="label label-danger">¡No hay Componentes Registrados!</label></td>
                            </tr>
                        </table>
                    </EmptyDataTemplate>
                </asp:ListView>
            </div>
            <asp:HiddenField ID="hdParametros" runat="server" />
            <asp:HiddenField ID="hdOrden" runat="server" Value="ASC" />
        </div>
        <!--Modal para la carga masiva-->
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
            <div class="modal-dialog" role="document">
                <div class="modal-content" style="border: 3px solid #FFF; border: 5px solid #fff; color: #000;">
                    <div class="modal-header" style="background-color: #fff;">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                        <h4 class="modal-title" id="myModalLabel">Eliminar Componente</h4>
                    </div>
                    <div class="modal-body">
                       
                        <p style="color: #000;" id="lblCB" runat="server">
                        </p>
                        <asp:HiddenField runat="server" ID="ubicacionCB" />
                        <asp:HiddenField runat="server" ID="idCB" />
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="subirBtn" runat="server" Text="Aceptar" CssClass="btn btn-primary" CausesValidation="false" OnClick="subirBtn_Click" />
                        <button type="button" class="mb-xs mt-xs mr-xs btn btn-warning" data-dismiss="modal">Cancelar</button>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <p>&nbsp;</p>
    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="../js/jquery.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="../js/bootstrap.min.js"></script>
    <script>
        function abrirModal() {
            $("#myModal").modal();
        }
    </script>
</body>
</html>