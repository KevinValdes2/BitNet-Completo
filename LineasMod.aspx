<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LineasMod.aspx.cs" Inherits="LineasMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Buscar Linea</title>

    <!-- Bootstrap -->
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/paginado.css" rel="stylesheet" />

    <!--Fontawesome-->
    <link href="css/font-awesome.css" rel="stylesheet" />

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
    <script>
        function enviar(id)
        {
            window.opener.$("[id*='hdfLinea']").val(id).trigger("change")
            window.close()
        }

        //funcion para saber que parametros utilizar
        function parametros() {
            var parametro = "";
            //verificamos si los campos están vacios
            if ($("[id*='txtLinea']").val() != "") {
                parametro += " AND linea LIKE '%" + $("[id*='txtLinea']").val() + "%'"
            }
            //asignamos el valor de la variable a un input tipo hidden
            $("[id*='hdParametros']").val(parametro)
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <h3 class="text-center">Buscar Linea</h3>
            <div class="container">
                <!-- BUSCAR -->
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Nombre de la linea" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="txtLinea" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Button ID="enviarBtn" runat="server" CssClass="btn btn-primary" Text="Buscar" OnClick="enviarBtn_Click" OnClientClick="parametros()" />
                    </div>
                </div>
                <!-- BUSCAR -->
                <p>&nbsp;</p>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="10"
                    ShowFooter="false" CssClass="table table-hover table-bordered table-condensed" AllowSorting="true"
                    OnPageIndexChanging="GridView1_PageIndexChanging" OnSorting="GridView1_Sorting">
                    <Columns>
                        <asp:TemplateField HeaderText="Seleccionar" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <a href="javascript:enviar(<%# Eval("ID") %>)">
                                    <i class="fa fa-arrow-left"></i>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="id" HeaderText="Id de la linea" SortExpression="id" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="linea" HeaderText="Linea" SortExpression="linea" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:TemplateField HeaderText="Lado" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <%# string.IsNullOrEmpty(Eval("lado").ToString()) ? "Sin definir" : Eval("lado") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="machineName" HeaderText="Maquina" SortExpression="machineName" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:TemplateField HeaderText="Numero de la linea" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <%# string.IsNullOrEmpty(Eval("numero").ToString()) ? "Sin definir" : Eval("numero") %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Huella" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <i class="fa <%# clase(Eval("huella").ToString()) %> fa-2x"></i>                                
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="impresoraSingle" HeaderText="Impresora Individual" SortExpression="impresoraSingle" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="impresoraMaster" HeaderText="Impresora Master" SortExpression="impresoraMaster" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:TemplateField HeaderText="StdPack" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <i class="fa <%# clase(Eval("stdPack").ToString()) %> fa-2x"></i>
                                
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <PagerSettings Mode="Numeric" />
                    <PagerStyle CssClass="pagination-ys text-center" />
                </asp:GridView>
            </div>
            <asp:HiddenField ID="hdParametros" runat="server" />
            <asp:HiddenField ID="hdOrden" runat="server" Value="ASC" />
        </div>
    </form>
    <p>&nbsp;</p>
    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="js/jquery.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="js/bootstrap.min.js"></script>
</body>
</html>
