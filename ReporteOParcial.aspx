<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ReporteOParcial.aspx.cs" Inherits="ReporteOParcial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <link href="datepicker/css/datepicker.css" rel="stylesheet" />
    <script src="datepicker/js/bootstrap-datepicker.js"></script>
    <script>
        $(document).ready(function () {
            var hoy = new Date();
            var dd = hoy.getDate();
            var mm = hoy.getMonth() + 1; //hoy es 0!
            var yyyy = hoy.getFullYear();

            if (dd < 10) {
                dd = '0' + dd
            }

            if (mm < 10) {
                mm = '0' + mm
            }

            hoy = dd + '/' + mm + '/' + yyyy;

            $("[id*='fechaITxt']").datepicker()
            $("[id*='fechaITxt']").val(hoy)
            $("[id*='fechaFTxt']").datepicker()
            $("[id*='fechaFTxt']").val(hoy)
        })

        function datos() {
            alert("No se puede importar información a Excel sin datos. Favor de corregir")
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--Botones para el reporte-->
    <div class="operaciones">
        <asp:LinkButton ID="buscarLbtn" runat="server" OnClick="buscarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Buscar">
            <i class='fa fa-search fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="exportarLbtn" runat="server" OnClick="exportarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Exportar a Excel">
            <i class="fa fa-file-excel-o fa-2x"></i>
        </asp:LinkButton>        
    </div>
    <!--Titulo de la Página-->
    <div class="col-md-12 text-center"><h3>Reporte Ordenes Parciales</h3></div>
    <p>&nbsp;</p>
    <div class="container">
        <div class="form-inline">
            <div class="form-group">
                &nbsp;
                <!--clave cliente-->
                <asp:Label ID="Label4" runat="server" Text="Clave Empresa:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" id="claveTxt" runat="server"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;
                <!--hu-->
                <asp:Label ID="Label2" runat="server" Text="N° Orden:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" id="ordeTxt" runat="server"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <!--id tarima-->
                <asp:Label ID="Label3" runat="server" Text="Estación:"></asp:Label>
                <asp:DropDownList ID="lineaDdl" AutoPostBack="false" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                &nbsp;
                <!--no. parte-->
                <asp:Label ID="Label1" runat="server" Text="Operador:"></asp:Label>
                <asp:DropDownList ID="usuarioDdl" AutoPostBack="false" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
            </div>
        </div>
        <br />
        <div class="form-inline">
            <div class="form-group">
                <!--fecha inicio-->
                <asp:Label ID="Label5" runat="server" Text="F. Inicio:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" AutoPostBack="true" readonly="false" id="fechaITxt" runat="server"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;
                <!--fecha fin-->
                <asp:Label ID="Label6" runat="server" Text="F. Fin:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" AutoPostBack="true" readonly="false" id="fechaFTxt" runat="server"></asp:TextBox>
            </div>
        </div>
        <br />
        <asp:ListView ID="reporteLv" runat="server">
             <LayoutTemplate>
                <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                    <tr runat="server" style="background-color:#337ab7;color:white;">
                        <th runat="server">N&uacute;mero de Parte</th>
                        <th runat="server">No. Orden</th>
                        <th runat="server">Clave Cliente</th>
                        <th runat="server">Cantidad Disponible</th>
                        <th runat="server">Cantidad Total</th>
                        <th runat="server">Autoriz&oacute;</th>                        
                        <th runat="server">Fecha/Hora</th>
                        <th runat="server">Usuario</th>
                        <th runat="server">Linea</th>
                        <th runat="server">Material Disponible</th>
                    </tr>
                    <tr id="itemPlaceholder" runat="server"></tr>
                </table>
            </LayoutTemplate>
            <EmptyDataTemplate>
                <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                    <tr runat="server" style="background-color:#337ab7;color:white;">
                        <th runat="server">N&uacute;mero de Parte</th>
                        <th runat="server">No. Orden</th>
                        <th runat="server">Clave Cliente</th>
                        <th runat="server">Cantidad Disponible</th>
                        <th runat="server">Cantidad Total</th>
                        <th runat="server">Autoriz&oacute;</th>                        
                        <th runat="server">Fecha/Hora</th>
                        <th runat="server">Usuario</th>
                        <th runat="server">Linea</th>
                        <th runat="server">Material Disponible</th>
                    </tr>
                    <tr>
                        <td colspan="14" align="center"><label class="label label-danger fa-1x"> ¡No hay Etiquetas Registradas!</label></td>
                    </tr>
                </table>
            </EmptyDataTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("workList") %></td>
                    <td><%# Eval("Orden") %></td>
                    <td><%# Eval("rfid") %></td>
                    <td><%# Eval("CantidadLeida") %></td>
                    <td><%# Eval("CantidadDisponible") %></td>
                    <td><%# usuario(Eval("usuarioCalidad")) %></td>
                    <td><%# Eval("fecha") %></td>
                    <td><%# usuario(Eval("usuarioLinea")) %></td>
                    <td><%# Eval("linea") %></td>
                    <td class="text-center"><%# clase(Eval("CantidadDisponible").ToString()) %></td>                    
                </tr>
            </ItemTemplate>
        </asp:ListView>
    </div>
</asp:Content>

