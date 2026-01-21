<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ReporteProduccion.aspx.cs" Inherits="ReporteProduccion" %>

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
    <style>
    th, td {
        min-width: 25px;
        text-align: center;
    }
    .form-inline{
       font-size:large;
    }
    .tableContainer{
        padding: 0px 5% 5% 5%;
        font-family:Arial,sans-serif;
        font-size: large;
        font-weight: bolder;
    }
    </style>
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
    <div class="col-md-12 text-center"><h1>Reporte de Produccion</h1></div>
    <p>&nbsp;</p>
    <div class="tableContainer">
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
                &nbsp;&nbsp;&nbsp;
                <asp:Button ID="BtnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-primary fa-1x" OnClick="buscarLbtn_Click" CausesValidation="false" />
            </div>
        </div>
        <br />


<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
<asp:UpdatePanel ID="UpdatePanel1" runat="server">
    <ContentTemplate>
<asp:ListView ID="reporteLv" runat="server">
    <LayoutTemplate>
        <table class="table table-striped table-bordered table-hover table-sm">
            <tr runat="server" style="background-color:#337ab7;color:white;">
                <th runat="server">Parte</th>
                <th runat="server">pz/h</th>
                <th runat="server">Cliente</th>
                <th runat="server">Orden</th>
                <th runat="server">Maquina</th>
                <th runat="server" colspan="3" style="text-align: center;">7 a 8</th>
                <th runat="server" colspan="3" style="text-align: center;">8 a 9</th>
                <th runat="server" colspan="3" style="text-align: center;">9 a 10</th>
                <th runat="server" colspan="3" style="text-align: center;">10 a 11</th>
                <th runat="server" colspan="3" style="text-align: center;">11 a 12</th>
                <th runat="server" colspan="3" style="text-align: center;">12  1</th>
                <th runat="server" colspan="3" style="text-align: center;">1 a 2</th>
                <th runat="server" colspan="3" style="text-align: center;">2 a 3</th>
                <th runat="server" colspan="3" style="text-align: center;">3 a 4</th>
                <th runat="server" colspan="3" style="text-align: center;">4 a 5</th>
                <th runat="server" colspan="3" style="text-align: center;">5 a 6</th>
                <th runat="server" colspan="3" style="text-align: center;">6 a 7</th>
                <th runat="server" colspan="3" style="text-align: center;">7 a 8</th>
                <th runat="server" colspan="3" style="text-align: center;">Otra hr</th>
            </tr>
            <tr id="itemPlaceholder" runat="server"></tr>
        </table>
    </LayoutTemplate>
<EmptyDataTemplate>
    <div class="alert alert-warning text-center" role="alert">
        <i class="fa fa-exclamation-triangle"></i> No hay datos disponibles
    </div>
</EmptyDataTemplate>
    <ItemTemplate>
        <tr>
            <td style="text-align: left;"><%# Eval("nParte") %></td>
            <td><%# Eval("TotalRegistros") %></td>
            <td><%# Eval("ClienteDescripcion") %></td>
            <td style="text-align: left;"><%# Eval("orden") %></td>
            <td style="text-align: left;"><%# Eval("Linea") %></td>
            <td><%# Eval("Registros_Impresos_7AM") %></td>
            <td><%# Eval("Registros_Invalidos_7AM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_8AM") %></td>
            <td><%# Eval("Registros_Invalidos_8AM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_9AM") %></td>
            <td><%# Eval("Registros_Invalidos_9AM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_10AM") %></td>
            <td><%# Eval("Registros_Invalidos_10AM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_11AM") %></td>
            <td><%# Eval("Registros_Invalidos_11AM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_12PM") %></td>
            <td><%# Eval("Registros_Invalidos_12PM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_1PM") %></td>
            <td><%# Eval("Registros_Invalidos_1PM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_2PM") %></td>
            <td><%# Eval("Registros_Invalidos_2PM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_3PM") %></td>
            <td><%# Eval("Registros_Invalidos_3PM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_4PM") %></td>
            <td><%# Eval("Registros_Invalidos_4PM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_5PM") %></td>
            <td><%# Eval("Registros_Invalidos_5PM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_6PM") %></td>
            <td><%# Eval("Registros_Invalidos_6PM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_7PM") %></td>
            <td><%# Eval("Registros_Invalidos_7PM") %></td>
            <td style="background-color: #a8e6a1;">OK</td>
            <td><%# Eval("Registros_Impresos_FueraIntervalo") %></td>
            <td><%# Eval("Registros_Invalidos_FueraIntervalo") %></td>


        </tr>
    </ItemTemplate>
</asp:ListView>
    </ContentTemplate>
    <Triggers>
        <asp:AsyncPostBackTrigger ControlID="buscarLbtn" EventName="Click" />
        <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
    </Triggers>
</asp:UpdatePanel>













    </div>

</asp:Content>

