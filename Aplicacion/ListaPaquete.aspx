<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ListaPaquete.aspx.cs" Inherits="Aplicacion_ListaPaquete" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Lista de Paquete</title>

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
        <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="../js/jquery.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="../js/bootstrap.min.js"></script>
    <script src="js/all.js"></script>
</head>
<body>
    <form id="form1" runat="server">
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div class="container">
            <h1 class="text-center">Seleccionar uno de los kit para Imprimir</h1>
            <p>&nbsp;</p>
            <p>&nbsp;</p>
            <!--Tabla con los paquetes-->
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <!--Label Auxiliar-->
                    <asp:Label ID="lblAux" runat="server" Text="No" Visible="false"></asp:Label>
                    <!--Caja de texto de lectura de pieza-->
                    <asp:TextBox ID="txtParte" runat="server" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"
                        OnTextChanged="txtParte_TextChanged" AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:TextBox ID="TextBox1" runat="server" AutoPostBack="true" Style="border: 0px; color: white; outline: none;"
                        AutoCompleteType="Disabled"></asp:TextBox>
                    <asp:ListView ID="lvPaquete" runat="server" OnItemCommand="lvPaquete_ItemCommand">
                        <LayoutTemplate>
                            <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                                <tr runat="server" style="background-color: #337ab7; color: white;">
                                    <th style="width: 50px;" runat="server">Cantidad</th>
                                    <th runat="server">Parte Empresa</th>
                                    <th runat="server">Parte Cliente</th>
                                    <th runat="server">Total x Orden</th>
                                    <th runat="server">Impresos</th>
                                    <%--<th runat="server">Imprimir</th>--%>
                                </tr>
                                <tr id="itemPlaceholder" runat="server"></tr>
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("cantidad") %></td>
                                <td><%# Eval("parteVoss") %></td>
                                <td><%# Eval("parteCliente") %></td>
                                <td><%# totalOrden(int.Parse(Eval("cantidad").ToString())) %></td>
                                <td><%# totalImpresas(int.Parse(Request.QueryString["id"]), Eval("parteVoss").ToString()) %></td>
                                <%--<td class="text-center">
                                    <asp:LinkButton runat="server" ID="btnImprimir" CommandName="imprimir" CommandArgument='<%# Eval("id") %>' 
                                        Visible='<%# activo(int.Parse(Eval("cantidad").ToString()), totalOrden(int.Parse(Eval("cantidad").ToString())), totalImpresas(int.Parse(Request.QueryString["id"]), Eval("parteVoss").ToString()), Eval("parteVoss").ToString()) %>' >
                                        <i class="fa fa-print fa-2x"></i>
                                    </asp:LinkButton>
                                </td>--%>
                            </tr>
                        </ItemTemplate>
                    </asp:ListView>
                </ContentTemplate>
            </asp:UpdatePanel>
            <asp:HiddenField ID="hdfProducto" runat="server" />
            <asp:HiddenField ID="hfWL" runat="server" />

            <!--Modal de impresion-->
            <div class="modal fade" id="modalImprimir" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true" data-backdrop="static">
                <div class="modal-dialog" role="document">
                    <div class="modal-content" style="border: 3px solid #6DBB43; border: 5px solid #6DBB43;">
                        <div class="modal-header" style="background-color: #6DBB43; color: #fff;">
                            <h4 class="modal-title" id="myModalLabel1">Imprimiendo</h4>
                        </div>
                        <div class="modal-body fa-3x text-center">
                            Imprimiendo etiquetas
                    <br />
                            <asp:Label ID="lblTiempo" runat="server" CssClass="label label-success"></asp:Label>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                            <Triggers></Triggers>
                            <ContentTemplate>
                                <asp:Timer ID="Timer1" runat="server" OnTick="Timer1_Tick" Enabled="false"></asp:Timer>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>


            <!--Modal Mensaje Terminado-->
            <div class="modal fade" id="modalMensaje" tabindex="-1" role="dialog" aria-labelledby="myModalLabel4" aria-hidden="true" data-backdrop="static">
                <div class="modal-dialog" role="document">
                    <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                        <div class="modal-header" style="background-color: #337ab7;">
                            <h3 class="modal-title" id="myModalLabel4">!!!ATENCIÓN!!!</h3>
                        </div>
                                <div class="modal-body text-center">
                                    <asp:Label ID="Label2" runat="server" Font-Bold="False" Font-Size="X-Large" ForeColor="Black">Se han impreso todas las etiquetas, favor de dirigirse a la estación TigerCat para proceder con el embolsado de KITs</asp:Label>
                                </div>
                                <div class="modal-footer">
                                    <asp:Button ID="btnAceptar" class="btn btn-info fa-3x" runat="server" Text="OK" OnClick="btnAceptar_Click" />
                                   <%-- <button type="button"  data-dismiss="modal" id="Button4"
                                        onclick="focusParte()">
                                        Cancelar</button>--%>
                                </div>
                    </div>
                </div>
            </div>

             <!--Modal Mensaje Todas las etiquetas ya se han impreso-->
            <div class="modal fade" id="modalMensaje2" tabindex="-1" role="dialog" aria-labelledby="myModalLabel5" aria-hidden="true" data-backdrop="static">
                <div class="modal-dialog" role="document">
                    <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                        <div class="modal-header" style="background-color: #337ab7;">
                            <h3 class="modal-title" id="myModalLabel5">!!!ATENCIÓN!!!</h3>
                        </div>
                                <div class="modal-body text-center">
                                    <asp:Label ID="Label1" runat="server" Font-Bold="False" Font-Size="X-Large" ForeColor="Black">Se han impreso todas las etiquetas de este número de parte, continuar con el siguiente</asp:Label>
                                </div>
                                <div class="modal-footer">
                                    <asp:Button ID="btnAceptar2" class="btn btn-info fa-3x" runat="server" Text="OK" OnClick="btnAceptar2_Click1" />
                                   <%-- <button type="button"  data-dismiss="modal" id="Button4"
                                        onclick="focusParte()">
                                        Cancelar</button>--%>
                                </div>
                    </div>
                </div>
            </div>

             <!--Modal Mensaje Todas las etiquetas ya se han impreso-->
            <div class="modal fade" id="modalMensaje3" tabindex="-1" role="dialog" aria-labelledby="myModalLabel5" aria-hidden="true" data-backdrop="static">
                <div class="modal-dialog" role="document">
                    <div class="modal-content" style="border: 3px solid #337ab7; border: 5px solid #337ab7; color: #fff;">
                        <div class="modal-header" style="background-color: #337ab7;">
                            <h3 class="modal-title" id="myModalLabel5">!!!ATENCIÓN!!!</h3>
                        </div>
                                <div class="modal-body text-center">
                                    <asp:Label ID="Label3" runat="server" Font-Bold="False" Font-Size="X-Large" ForeColor="Black">No se han encontrado coincidencias, favor de intentar nuevamente</asp:Label>
                                </div>
                                <div class="modal-footer">
                                    <asp:Button ID="Button1" class="btn btn-info fa-3x" runat="server" Text="OK" OnClick="btnAceptar2_Click" />
                                   <%-- <button type="button"  data-dismiss="modal" id="Button4"
                                        onclick="focusParte()">
                                        Cancelar</button>--%>
                                </div>
                    </div>
                </div>
            </div>

        </div>
    </form>
    <p>&nbsp;</p>

    <script>
        function imp() {
            $('#modalImprimir').modal('show');
        }
    </script>
</body>
</html>
