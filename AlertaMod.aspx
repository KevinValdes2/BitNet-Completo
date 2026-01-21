<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AlertaMod.aspx.cs" Inherits="AlertaMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Buscar Perfil</title>

    <!-- Bootstrap -->
    <link href="css/bootstrap.min.css" rel="stylesheet" />

    <!--Fontawesome-->
    <link href="css/font-awesome.css" rel="stylesheet" />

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
            <h3 class="text-center">Alertas Cargadas</h3>
            <p>&nbsp;</p>
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Clave Empresa" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="claveTxt" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Button ID="enviarBtn" runat="server" CssClass="btn btn-primary" Text="Buscar" OnClick="enviarBtn_Click" />
                    </div>
                </div>
                <p>&nbsp;</p>
                <asp:ListView runat="server" ID="perfilLv" OnItemCommand="perfilLv_ItemCommand">
                    <LayoutTemplate>
                        <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                            <tr runat="server" style="background-color: #337ab7; color: white;">
                                <th runat="server">Parte Empresa</th>
                                <th runat="server">Tipo</th>
                                <th runat="server">Archivo</th>
                                <th runat="server">Extensión</th>
                                <th style="width: 50px;">Eliminar</th>
                            </tr>
                            <tr id="itemPlaceholder" runat="server"></tr>
                        </table>
                    </LayoutTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><%# parte(Container.DataItem.ToString()) %></td>
                            <td>
                                <span ID="lblTipo" class='<%# clase(tipo(Container.DataItem.ToString())) %>'><%# tipo(Container.DataItem.ToString()) %></span>
                            </td>
                            <td><%# archivo(Container.DataItem.ToString()) %></td>
                            <td><%# extension(Container.DataItem.ToString()) %></td>
                            <td class="text-center">
                                <asp:LinkButton ID="lnbEliminar" runat="server" CommandName="eliminar"
                                    CommandArgument='<%# Container.DataItem.ToString() %>'>
                                    <i class="fa fa-close text-danger fa-2x"></i>
                                </asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <EmptyDataTemplate>
                        <tr>
                            <td colspan="5">
                                <label class="label label-danger">¡No hay Alertas Registradas!</label></td>
                        </tr>
                    </EmptyDataTemplate>
                </asp:ListView>
                <asp:DataPager ID="paginado" runat="server" PagedControlID="perfilLv">
                    <Fields>
                        <asp:NextPreviousPagerField ButtonType="Link" FirstPageText="Inicio" ShowFirstPageButton="true" 
                            ShowNextPageButton="false" ShowPreviousPageButton="true" RenderDisabledButtonsAsLabels="true" ButtonCssClass="btn btn-default" />
                        <asp:NumericPagerField ButtonCount="10" CurrentPageLabelCssClass="label label-primary" />
                        <asp:NextPreviousPagerField ButtonType="Link" LastPageText="Fin" ShowLastPageButton="true" 
                            ShowNextPageButton="true" ShowPreviousPageButton="false" ButtonCssClass="btn btn-default" />

                        <asp:TemplatePagerField>
                            <PagerTemplate>
                                <span style="float:right">
                                    Filas: <span class="label label-warning" style="font-size:15px;"><asp:Literal runat="server" Text="<%# Container.StartRowIndex + 1 %>"></asp:Literal></span> 
                                    a <span class="label label-warning" style="font-size:15px;">
                                        <asp:Literal runat="server" Text="<%# ((Container.StartRowIndex + Container.PageSize) > Container.TotalRowCount ? Container.TotalRowCount : (Container.StartRowIndex + Container.PageSize))%>"></asp:Literal>
                                    
                                     </span>
                                    &nbsp;-
                                    <b>Total registros:</b> <span class="label label-warning" style="font-size:15px;"> <asp:Literal runat="server" Text="<%# Container.TotalRowCount %>"></asp:Literal></span>
                                </span>
                            </PagerTemplate>                            
                        </asp:TemplatePagerField>

                    </Fields>
                </asp:DataPager>
            </div>
        </div>
    </form>
    <p>&nbsp;</p>
    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="js/jquery.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="js/bootstrap.min.js"></script>
</body>
</html>