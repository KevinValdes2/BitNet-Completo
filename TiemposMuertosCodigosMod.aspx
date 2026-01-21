<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TiemposMuertosCodigosMod.aspx.cs" Inherits="TiemposMuertosCodigosMod" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <!-- Bootstrap -->
    <link href="css/bootstrap.min.css" rel="stylesheet" />

    <!-- Fontawesome -->
    <link href="css/font-awesome.css" rel="stylesheet" />

    <title>Buscar Código</title>

    <script type="text/javascript">
    "use strict";

    // Enviar el ID seleccionado al padre (usa el hidden idTiemposMuertosCodigos)
    function enviar(id) {
        try {
            var w = window.opener;
            if (!w || w.closed) {
                alert("No se encontró la ventana principal.");
                return;
            }

            if (typeof w.$ === "function") {
                w.$("[id*='idTiemposMuertosCodigos']").val(id).trigger("change");
            } else {
                var input = w.document.querySelector("[id$='idTiemposMuertosCodigos']");
                if (!input) {
                    alert("No se encontró el campo idTiemposMuertosCodigos en la ventana principal.");
                    return;
                }
                input.value = id;

                if (typeof input.onchange === "function") {
                    input.onchange();
                } else {
                    var evt = w.document.createEvent("HTMLEvents");
                    evt.initEvent("change", true, false);
                    input.dispatchEvent(evt);
                }
            }
            window.close();
        } catch (e) {
            console.error(e);
            alert("Ocurrió un error al enviar el registro a la ventana principal.");
        }
    }

    // Sanea texto de entrada simple
    function sanitizeLike(value) {
        if (value == null) return "";
        var v = ("" + value).trim();
        v = v.replace(/[';%]/g, ""); // remueve caracteres problemáticos para el filtro concatenado
        return v;
    }

    // Arma el filtro para el servidor
    function parametros() {
        var parametro = "";
        var codigo = sanitizeLike($("[id*='txtCodigo']").val());

        if (codigo !== "") {
            parametro += " AND codigo LIKE '%" + codigo + "%'";
        }
        $("[id*='hdParametros']").val(parametro);
        return true; // permitir el postback
    }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h3 class="text-center">Buscar Código de Tiempo Muerto</h3>

            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Código" CssClass="form-control-static"></asp:Label>
                        <asp:TextBox ID="txtCodigo" CssClass="form-control form-inline" runat="server"></asp:TextBox>
                    </div>

                    <div class="form-group">
                        <asp:Button ID="enviarBtn" runat="server" CssClass="btn btn-primary" Text="Buscar"
                                    OnClientClick="return parametros();"
                                    OnClick="enviarBtn_Click" />
                    </div>
                </div>

                <p>&nbsp;</p>

                <asp:GridView ID="GridView1" runat="server"
                    AutoGenerateColumns="false"
                    AllowPaging="true" PageSize="10"
                    AllowSorting="true"
                    CssClass="table table-hover table-bordered table-condensed"
                    ShowFooter="false"
                    OnPageIndexChanging="GridView1_PageIndexChanging"
                    OnSorting="GridView1_Sorting"
                    OnRowDataBound="GridView1_RowDataBound">

                    <Columns>
                        <asp:TemplateField HeaderText="Seleccionar"
                                           HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White"
                                           ItemStyle-CssClass="text-center" ItemStyle-Width="100">
                            <ItemTemplate>
                                <a href='javascript:enviar(<%# Eval("id") %>)' title="Seleccionar">
                                    <i class="fa fa-arrow-left"></i>
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="codigo" SortExpression="codigo"
                                        HeaderText="Código"
                                        HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />

                        <asp:BoundField DataField="descripcion" SortExpression="descripcion"
                                        HeaderText="Descripción"
                                        HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />

                        <asp:TemplateField HeaderText="Controlado" SortExpression="esControlado">
                            <HeaderStyle BackColor="#337ab7" ForeColor="White" />
                            <ItemStyle CssClass="text-center" />
                            <ItemTemplate>
                                <asp:Literal ID="litControlado" runat="server"></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Tolerancia (min)" SortExpression="toleranciaMin">
                            <HeaderStyle BackColor="#337ab7" ForeColor="White" />
                            <ItemStyle CssClass="text-center" />
                            <ItemTemplate>
                                <asp:Literal ID="litTolerancia" runat="server"></asp:Literal>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                    <PagerSettings Mode="Numeric" />
                    <PagerStyle CssClass="pagination-ys text-center" />
                </asp:GridView>
            </div>

            <!-- Hidden para pasar parámetros y recordar dirección -->
            <asp:HiddenField ID="hdParametros" runat="server" />
            <asp:HiddenField ID="hdOrden" runat="server" Value="DESC" />
            <asp:HiddenField ID="hdColumna" runat="server" Value="id" />
        </div>
    </form>

    <p>&nbsp;</p>

    <!-- jQuery -->
    <script src="js/jquery.min.js"></script>
    <!-- Bootstrap JS -->
    <script src="js/bootstrap.min.js"></script>
</body>
</html>
