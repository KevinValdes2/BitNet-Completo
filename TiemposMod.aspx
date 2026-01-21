<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TiemposMod.aspx.cs" Inherits="TiemposMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/font-awesome.css" rel="stylesheet" />
<script>
function enviar(idSeleccionado) {
  try {
    var w = window.opener;
    if (!w || w.closed) {
      alert("No se encontró la ventana principal (opener). Ábrela desde el botón de búsqueda.");
      return;
    }

    // Preferimos el flujo original: setear el hidden y disparar el onchange
    // 1) Con jQuery en el padre
    if (typeof w.$ === "function") {
      w.$("[id$='idTiemposMod']").val(idSeleccionado).trigger("change");
    } else {
      // 2) Fallback nativo si no hay jQuery en el padre
      var input = w.document.querySelector("[id$='idTiemposMod']");
      if (!input) {
        alert("No se encontró el campo idTiemposMod en la ventana principal.");
        return;
      }
      input.value = idSeleccionado;

      // Dispara el onchange (para que se ejecute registroTiempos(this.value))
      if (typeof input.onchange === "function") {
        input.onchange();
      } else {
        var evt = w.document.createEvent("HTMLEvents");
        evt.initEvent("change", true, false);
        input.dispatchEvent(evt);
      }
    }

    // Opcional: cerrar el popup
    window.close();
  } catch (e) {
    console.error(e);
    alert("Ocurrió un error al enviar el registro a la ventana principal.");
  }
}
</script>

    <title>Buscar Scrap</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <h3 class="text-center">Buscar Tiempos Muertos</h3>            
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Descripcion" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="txtDescripcion" CssClass="form-control form-inline" runat="server"></asp:TextBox>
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
                        <asp:BoundField DataField="descripcion" SortExpression="Descripcion" HeaderText="Descripcion" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="color" SortExpression="Color" HeaderText="Color" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="alarma" SortExpression="Alarma" HeaderText="Alarma" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:TemplateField HeaderText="Seleccionar" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center" ItemStyle-Width="100">
                            <ItemTemplate>
                                <a href="javascript:enviar(<%# Eval("id") %>)">
                                    <i class="fa fa-arrow-left"></i>
                                </a>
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
