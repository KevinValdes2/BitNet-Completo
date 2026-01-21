<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ClientesMod.aspx.cs" Inherits="ClientesMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Buscar Clientes</title>

    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <link href="css/paginado.css" rel="stylesheet" />

    <link href="css/font-awesome.css" rel="stylesheet" />

    <script>
        // --- FUNCIÓN CORREGIDA PARA INTEGRACIÓN ---
        function enviar(id) {
            // Verificar que la ventana padre (Clientes.aspx) esté abierta
            if (window.opener && !window.opener.closed) {
                
                // 1. Asignar el ID al campo oculto 'idCliente' en la ventana padre.
                // Esto es CRÍTICO: le dice al botón "Guardar" del padre que estamos editando un registro existente.
                window.opener.$("[id*='idCliente']").val(id);

                // 2. Ejecutar la función 'registro(id)' definida en Clientes.aspx
                // Esta función se encarga de hacer la llamada AJAX y llenar todos los campos del formulario.
                if (typeof window.opener.registro === 'function') {
                    window.opener.registro(id);
                } else {
                    alert("No se encontró la función de carga en la ventana principal.");
                }

                // 3. Cerrar esta ventana modal
                window.close();
            } else {
                alert("La ventana principal ya no está disponible.");
            }
        }

        // Función para construir los filtros de búsqueda SQL
        function parametros() {
            var parametro = "";
            
            // Verificamos si los campos tienen texto para armar el query
            // Nota: Asegúrate de que tu backend maneje la inyección SQL si concatenas strings directamente
            if ($("[id*='claveTxt']").val() != "") {
                parametro += " AND clave LIKE '%" + $("[id*='claveTxt']").val() + "%'"
            }

            if ($("[id*='descTxt']").val() != "") {
                parametro += " AND Descripcion LIKE '%" + $("[id*='descTxt']").val() + "%'"
            }

            // Asignamos el string generado al HiddenField para que el CodeBehind lo use
            $("[id*='hdParametros']").val(parametro);
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h3 class="text-center">Buscar Clientes</h3>
            
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Clave" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="claveTxt" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server" Text="Descripción" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="descTxt" CssClass="form-control form-inline" runat="server"></asp:TextBox>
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
                        <asp:TemplateField HeaderText="Seleccionar" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <a href="javascript:enviar(<%# Eval("ID") %>)" title="Seleccionar este cliente">
                                    <i class="fa fa-arrow-left"></i>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Clave" HeaderText="Clave" SortExpression="Clave" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        <asp:BoundField DataField="Descripcion" HeaderText="Descripción" SortExpression="Descripcion" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                        
                        <asp:TemplateField HeaderText="Activo" HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                            <ItemTemplate>
                                <i class="fa <%# clase(Eval("Activo")) %> fa-2x"></i>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    
                    <PagerSettings Mode="Numeric" />
                    <PagerStyle CssClass="pagination-ys" />
                </asp:GridView>
            </div>

            <asp:HiddenField ID="hdParametros" runat="server" />
            <asp:HiddenField ID="hdOrden" runat="server" Value="ASC" />
        </div>
    </form>
    
    <p>&nbsp;</p>
    
    <script src="js/jquery.min.js"></script>
    <script src="js/bootstrap.min.js"></script>
</body>
</html>