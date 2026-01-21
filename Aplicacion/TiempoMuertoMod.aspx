<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TiempoMuertoMod.aspx.cs" Inherits="Aplicacion_TiempoMuertoMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Buscar Perfil</title>

    <!-- Bootstrap -->
    <link href="../css/bootstrap.min.css" rel="stylesheet" />

    <!--Fontawesome-->
    <link href="../css/font-awesome.css" rel="stylesheet" />

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
    <script>
        function enviar(id, perfil)
        {
            window.opener.$("[id*='hdfMuerto']").val(id)
            window.opener.$("[id*='descTMtxt']").val(perfil)
            
            window.close()
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <center>
               <h3>Buscar Tiempo Muerto</h3>
            </center>
            
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="T. Muerto" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="perfilTxt" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Button ID="enviarBtn" runat="server" CssClass="btn btn-primary" Text="Buscar" />
                    </div>
                </div>
                <p>&nbsp;</p>
                
                <asp:ListView runat="server" ID="perfilLv" DataKeyNames="ID" DataSourceID="gridDataSource">
                    
                    <LayoutTemplate>
                        <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                            <tr runat="server" style="background-color:#337ab7;color:white;">
                                <th style="width:50px;" runat="server">Seleccionar</th>
                                <th runat="server">Descripcion</th>
                                <th runat="server">Color</th>
                                <th runat="server">Sonido</th>
                                <th runat="server">Notificaciones</th>
                                <th runat="server">Codigos</th>
                            </tr>
                            <tr id="itemPlaceholder" runat="server"></tr>
                        </table>
                    </LayoutTemplate>

                    <ItemTemplate>
                        <tr>
                            <td align="center"><a href="javascript:enviar(<%# Eval("ID") %>, '<%# Eval("Descripcion") %>')"><i class="fa fa-arrow-left"></i></a></td>
                            <td><%# Eval("Descripcion") %></td>
                            <td><%# Eval("Color") %></td>
                            <td><i class="fa <%# clase(Eval("Alarma").ToString()) %> fa-2x"></i></td>
                            <td>
                                <a href="Notificaciones.aspx?idTMuerto=<%# Eval("ID") %>">
                                    <i class="fa fa-envelope fa-2x"></i>
                                </a>
                            </td>
                            <td>
                                <a href="CodigosTiemposMuertos.aspx?idTMuerto=<%# Eval("ID") %>">
                                    <i class="fa fa-bug fa-2x"></i>
                                </a>
                            </td>
                        </tr>
                    </ItemTemplate>

                    <EmptyDataTemplate>
                        <tr>
                            <td colspan="5"><label class="label label-danger"> ¡No hay Datos Registrados!</label></td>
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

                <asp:SqlDataSource ID="gridDataSource" runat="server" ConnectionString="<%$ ConnectionStrings:conexion %>" 
                    SelectCommand="SELECT * FROM Descansos ORDER BY ID DESC" 
                    FilterExpression="Descripcion LIKE '%{0}%'">
                    <FilterParameters>
                        <asp:ControlParameter Name="Descripcion" ControlID="perfilTxt" PropertyName="Text" Type="String" />
                    </FilterParameters>
                </asp:SqlDataSource>

            </div>

        </div>
    </form>
    <p>&nbsp;</p>
    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="../js/jquery.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="../js/bootstrap.min.js"></script>
</body>
</html>