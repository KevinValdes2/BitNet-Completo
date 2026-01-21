<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CodigoDescansoMod.aspx.cs" Inherits="CodigoDescansoMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->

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
    <script>
    function enviar(id)
    {
        window.opener.$("[id*='idCodigosDescansos']").val(id).trigger("change")
        window.close()
    }

    //funcion para saber que parametros utilizar
    function parametros() {
        var parametro = "";
        //verificamos si los campos están vacios
        if ($("[id*='txtCodigo']").val() != "") {
            parametro += " AND codigo LIKE '%" + $("[id*='txtCodigo']").val() + "%'"
        }
        //asignamos el valor de la variable a un input tipo hidden
        $("[id*='hdParametros']").val(parametro)
    }

    </script>
    <title>Buscar Codigo</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <h3 class="text-center">Buscar Codigo de Tiempo Muerto</h3>            
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Codigo de Tiempo muerto" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="txtCodigo" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Button ID="enviarBtn" runat="server" CssClass="btn btn-primary" Text="Buscar" OnClick="enviarBtn_Click" OnClientClick="parametros()" />
                    </div>
                </div>
                <p>&nbsp;</p>
                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="10"
                    ShowFooter="false" CssClass="table table-hover table-bordered table-condensed" AllowSorting="true"
                    OnPageIndexChanging="GridView1_PageIndexChanging" OnSorting="GridView1_Sorting">
                    <Columns>
                        <asp:TemplateField HeaderText="Seleccionar" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center" ItemStyle-Width="100">
                            <ItemTemplate>
                                <a href="javascript:enviar(<%# Eval("id") %>)">
                                    <i class="fa fa-arrow-left"></i>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Codigo" SortExpression="Codigo" HeaderText="Codigo" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="Descripcion" SortExpression="Descripcion" HeaderText="Descripcion" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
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
