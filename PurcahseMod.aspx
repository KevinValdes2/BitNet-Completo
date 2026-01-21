<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PurcahseMod.aspx.cs" Inherits="PurcahseMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Buscar Purchase Order</title>

    <!-- Bootstrap -->
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/paginado.css" rel="stylesheet" />
    <link href="css/jquery-ui.min.css" rel="stylesheet" />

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
            <h3 class="text-center">Buscar Purchase Order</h3>
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Clave" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="claveTxt" CssClass="form-control form-inline" runat="server" 
                            OnTextChanged="claveTxt_TextChanged" AutoPostBack="true"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server" Text="Destino" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="clienteTxt" CssClass="form-control form-inline" runat="server" 
                            OnTextChanged="clienteTxt_TextChanged" AutoPostBack="true"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label3" runat="server" Text="PO" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="poTxt" CssClass="form-control form-inline" runat="server" 
                            AutoPostBack="true"></asp:TextBox>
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
                                <a href="javascript:enviar(<%# Eval("ID") %>, '<%# Eval("nParte") %>', '<%# Eval("Destino") %>', '<%# Eval("po") %>')">
                                    <i class="fa fa-arrow-left"></i>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="nParte" HeaderText="Clave Voss" SortExpression="nParte" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="ClaveCliente" HeaderText="Clave Cliente" SortExpression="ClaveCliente" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="destino" HeaderText="Destino" SortExpression="destino" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />                        
                        <asp:BoundField DataField="Descripcion" HeaderText="Cliente" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="Direccion1" HeaderText="Dirección" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="po" HeaderText="PO" SortExpression="po" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                    </Columns>
                    <PagerSettings Mode="Numeric" />
                    <PagerStyle CssClass="pagination-ys text-center" />
                </asp:GridView>
            </div>
            <asp:HiddenField ID="hdParametros" runat="server" />
            <asp:HiddenField ID="hdOrden" runat="server" Value="ASC" />
        </div>
    </form>
    <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
    <script src="js/jquery.min.js"></script>
    <!-- Include all compiled plugins (below), or include individual files as needed -->
    <script src="js/bootstrap.min.js"></script>
    <script src="js/jquery-ui.min.js"></script>
    <script>
        $(document).ready(function () {           
            $("[id*='clienteTxt']").autocomplete({
                source: 'ClientesHandler.ashx'
            });
            $("[id*='claveTxt']").autocomplete({
                source: 'ProductosHandler.ashx'
            });
        });

        //funcion para saber que parametros utilizar
        function parametros() {
            var parametro = "";
            //verificamos si los campos están vacios
            if ($("[id*='claveTxt']").val() != "") {
                parametro += " AND A.nParte LIKE '%" + $("[id*='claveTxt']").val() + "%'"
            }

            if ($("[id*='clienteTxt']").val() != "") {
                parametro += " AND A.destino LIKE '%" + $("[id*='clienteTxt']").val() + "%'"
            }

            if ($("[id*='poTxt']").val() != "") {
                parametro += " AND A.po LIKE '%" + $("[id*='poTxt']").val() + "%'"
            }
            //asignamos el valor de la variable a un input tipo hidden
            $("[id*='hdParametros']").val(parametro)
        }

        function enviar(id, nparte, destino, po) {
            window.opener.$("[id*='idPo']").val(id);
            window.opener.$("[id*='prodTxt']").val(nparte);
            window.opener.$("[id*='clienteTxt']").val(destino);
            window.opener.$("[id*='poTxt']").val(po);

            window.close();
        }
    </script>

</body>
</html>
