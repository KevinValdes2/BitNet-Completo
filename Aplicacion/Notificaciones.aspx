﻿<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Notificaciones.aspx.cs" Inherits="Aplicacion_Notificaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Notificaciones</title>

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
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <center>
               <h3>Notificaciones de Tiempo Muerto</h3>
            </center>
    
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <a href="TiempoMuertoMod.aspx" class="btn btn-primary">
                            <i class="fa fa-arrow-left"></i> Regresar
                        </a>
                        <asp:Label ID="Label1" runat="server" Text="Responsable" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="perfilTxt" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Button ID="enviarBtn" runat="server" CssClass="btn btn-primary" Text="Buscar" OnClick="enviarBtn_Click"/>
                    </div>
                    <div class="form-group">
                        <asp:Button ID="agregarBtn" runat="server" CssClass="btn btn-secondary" Text="Agregar" OnClick="agregarBtn_Click" />
                    </div>
                </div>
                <p>&nbsp;</p>
        
                <asp:ListView runat="server" ID="perfilLv" DataKeyNames="ID">
            
                    <LayoutTemplate>
                        <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                            <tr runat="server" style="background-color:#337ab7;color:white;">
                                <th runat="server">Responsable</th>
                                <th runat="server">Departamento</th>
                                <th runat="server">Tipo</th>
                                <th runat="server">Medio</th>
                                <th runat="server">Tiempo Retraso</th>
                                <th runat="server">Modificar</th>
                            </tr>
                            <tr id="itemPlaceholder" runat="server"></tr>
                        </table>
                    </LayoutTemplate>

                    <ItemTemplate>
                        <tr>
                            <td><%# Eval("NombreReceptor") %></td>
                            <td><%# Eval("Departamento") %></td>
                            <td><%# Eval("TipoNotificacion") %></td>
                            <td><%# Eval("MedioNotificacion") %></td>
                            <td><%# Eval("TiempoRetraso") %></td>
                            <td>
                                <a href="NotificacionesMod.aspx?id=<%# Eval("ID") %>&idTMuerto=<%# Eval("IdTMuerto") %>">
                                    <i class="fa fa-clipboard fa-2x"></i>
                                </a>
                            </td>
                        </tr>
                    </ItemTemplate>

                    <EmptyDataTemplate>
                        <tr>
                            <td colspan="5"><label class="label label-danger"> ¡No hay Datos Registrados!</label></td>
                        </tr>
                        <br />
                        <br />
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
                    SelectCommand="SELECT * FROM Notificaciones ORDER BY ID DESC" 
                    FilterExpression="nombreReceptor LIKE '%{0}%'">
                    <FilterParameters>
                        <asp:ControlParameter Name="nombreReceptor" ControlID="perfilTxt" PropertyName="Text" Type="String" />
                    </FilterParameters>
                </asp:SqlDataSource>
            </div>
        </div>
    </form>
</body>
</html>