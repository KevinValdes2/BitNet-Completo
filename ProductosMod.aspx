<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductosMod.aspx.cs" Inherits="ProductosMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8"/>
    <meta http-equiv="X-UA-Compatible" content="IE=edge"/>
    <meta name="viewport" content="width=device-width, initial-scale=1"/>
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Buscar Producto</title>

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
        function enviar(id) {
            window.opener.$("[id*='idProducto']").val(id).trigger("change");
            window.close();
        }

        //funcion para saber que parametros utilizar
        function parametros() {
            var parametro = "";
            //verificamos si los campos están vacios
            var clave = $("[id*='claveTxt']").val().trim(); // Trim para eliminar espacios
            var cliente = $("[id*='clienteTxt']").val().trim(); // Trim para eliminar espacios

            if (clave != "") {
                parametro += " AND Producto.clave LIKE '%" + clave + "%'"
            }

            if (cliente != "") {
                parametro += " AND Producto.ClaveCliente LIKE '%" + cliente + "%'"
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
            <h3 class="text-center">Buscar Producto</h3>
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Clave" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="claveTxt" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server" Text="Clave Cliente" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="clienteTxt" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Button ID="enviarBtn" runat="server" CssClass="btn btn-primary" Text="Buscar" OnClick="enviarBtn_Click"
                            OnClientClick="parametros()" />
                    </div>
                </div>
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
                        <asp:BoundField DataField="Clave" HeaderText="No. Producto" SortExpression="Clave" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="Descripcion" HeaderText="Descripción" SortExpression="Descripcion" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="StdPack" HeaderText="Piezas por Caja" SortExpression="StdPack" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="Peso" HeaderText="Peso" SortExpression="Peso" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="Unidad" HeaderText="Unidad" SortExpression="Unidad" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        
                        <asp:BoundField DataField="metaPieza" HeaderText="metaPieza" SortExpression="metaPieza" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="molde" HeaderText="molde" SortExpression="molde" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="machineName" HeaderText="machineName" SortExpression="machineName" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />

                        <asp:BoundField DataField="taraContenedor" HeaderText="Tara Cont." SortExpression="taraContenedor" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="NpContenedor" HeaderText="NP Cont." SortExpression="NpContenedor" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="cliente" HeaderText="Cliente" SortExpression="cliente" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="ClaveCliente" HeaderText="No. Cliente" SortExpression="ClaveCliente" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:TemplateField HeaderText="Paquete" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <%# paquete(Eval("paquete").ToString(), long.Parse(Eval("ID").ToString())) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Campo2" HeaderText="Campo Ad. 2" SortExpression="Campo2" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="Campo3" HeaderText="Campo Ad. 3" SortExpression="Campo3" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:TemplateField HeaderText="Center Block" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <%# centerblock(long.Parse(Eval("ID").ToString())) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Componentes" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <%# componentes(long.Parse(Eval("ID").ToString())) %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Activo" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <i class="fa <%# clase(Eval("Activo")) %> fa-2x"></i>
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