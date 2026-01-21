<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ReporteFTQ.aspx.cs" Inherits="ReporteFTQ" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <link href="datepicker/css/datepicker.css" rel="stylesheet" />
    <script src="datepicker/js/bootstrap-datepicker.js"></script>
    <style>
        .chart-container {
            position: relative;
            height: 10px; /* Ajusta esta altura según sea necesario */
            width: 50px; /* Ajusta este ancho según sea necesario */
        }
    </style>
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
    <div class="col-md-12 text-center"><h3>Reporte FTQ</h3></div>
    <p>&nbsp;</p>
    <div class="container">
        <div class="form-inline">
            <div class="form-group">
                &nbsp;
                <!--id tarima-->
                <asp:Label ID="Label3" runat="server" Text="Estación:"></asp:Label>
                <asp:DropDownList ID="lineaDdl" AutoPostBack="false" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                &nbsp;
                <!--no. parte-->
                <asp:Label ID="Label1" runat="server" Text="Operador:"></asp:Label>
                <asp:DropDownList ID="usuarioDdl" AutoPostBack="false" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <!--hu-->
                <asp:Label ID="Label2" runat="server" Text="N° Orden:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" id="ordeTxt" runat="server"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;
                <!--clave cliente-->
                <asp:Label ID="Label4" runat="server" Text="Clave Empresa:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" id="claveTxt" runat="server"></asp:TextBox>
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
                        <th runat="server">Estación</th>
                        <th runat="server">Operador</th>
                        <th runat="server">Fecha</th>
                        <th runat="server">N° Orden</th>
                        <th runat="server">Clave Producto</th>
                        <th runat="server">Estatus</th>
                        <th runat="server">Total Orden</th>
                        <th runat="server">Piezas OK</th>
                        <th runat="server">Scrap</th>
                        <th runat="server">FTQ</th>
                    </tr>
                    <tr id="itemPlaceholder" runat="server"></tr>
                </table>
            </LayoutTemplate>
            <EmptyDataTemplate>
                <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                    <tr runat="server" style="background-color:#337ab7;color:white;">
                        <th runat="server">Estación</th>
                        <th runat="server">Operador</th>
                        <th runat="server">Fecha</th>
                        <th runat="server">N° Orden</th>
                        <th runat="server">Clave Producto</th>
                        <th runat="server">Estatus</th>
                        <th runat="server">Total Orden</th>
                        <th runat="server">Piezas OK</th>
                        <th runat="server">Scrap</th>
                        <th runat="server">FTQ</th>
                    </tr>
                    <tr>
                        <td colspan="14" align="center"><label class="label label-danger fa-1x"> ¡No hay Ordenes Registradas!</label></td>
                    </tr>
                </table>
                
            </EmptyDataTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Estacion") %></td>
                    <td><%# usuario(int.Parse(Eval("idusuario").ToString())) %></td>
                    <td><%# Eval("fechaInicio") %></td>
                    <td><%# Eval("Orden") %></td>
                    <td><%# Eval("workList") %></td>
                    <td><%# estatus(int.Parse(Eval("Estacion").ToString()), int.Parse(Eval("idusuario").ToString()), long.Parse(Eval("id").ToString())) %></td>
                    <td><%# totalPiezasOrden(int.Parse(Eval("Estacion").ToString()), long.Parse(Eval("id").ToString())) %></td>
                    <%--<td><%# totalPiezasTrabajadas(int.Parse(Eval("Estacion").ToString()), int.Parse(Eval("idusuario").ToString()), long.Parse(Eval("id").ToString())) %></td>--%>
                    <td><%# totalPiezasOK(int.Parse(Eval("Estacion").ToString()), int.Parse(Eval("idusuario").ToString()), long.Parse(Eval("id").ToString())) %></td>
                    <td><%# totalPiezasScrap(int.Parse(Eval("Estacion").ToString()), int.Parse(Eval("idusuario").ToString()), long.Parse(Eval("id").ToString())) %></td>
                    <td><%# ftq(int.Parse(Eval("Estacion").ToString()), int.Parse(Eval("idusuario").ToString()), long.Parse(Eval("id").ToString())) %> %</td>
                </tr>
            </ItemTemplate>
        </asp:ListView>
    </div>
    <div class="container">
    <div class="form-inline">
            <div class="form-group">
                <div style="width: 600px; height: 400px;">
                <canvas id="scrapPorEstacion"></canvas>
            </div>
            <div class="form-group">
                <div style="width: 600px; height: 400px;">
                <canvas id="scrapPorUsuario"></canvas>
            </div>
                <div style="width: 600px; height: 400px;">
                <canvas id="scrapPorNParte"></canvas>
            </div>
            </div>
        </div>
        </div>

    <script type="text/javascript">
        window.onload = function () {

            // Gráfica de barras - Scrap por estación
            var dataEstacion = '<%= obtenerDatosGraficaEstacion(GenerarParametrosConsulta()) %>';
            var chartDataEstacion = JSON.parse(dataEstacion);
            var ctxEstacion = document.getElementById('scrapPorEstacion').getContext('2d');
            var myChartEstacion = new Chart(ctxEstacion, {
                type: 'bar',
                data: {
                    labels: chartDataEstacion.labels,
                    datasets: [{
                        label: 'Cantidad',
                        data: chartDataEstacion.data,
                        backgroundColor: 'rgba(75, 192, 192, 0.2)',
                        borderColor: 'rgba(75, 192, 192, 1)',
                        borderWidth: 1
                    }]
                },
                options: {
                    title: {
                        display: true,
                        text: 'Scrap Por Estación'
                    },
                    scales: {
                        yAxes: [{
                            ticks: {
                                beginAtZero: true
                            }
                        }]
                    }
                }
            });
            // Gráfica de barras - Scrap por usuario
            var dataEstacion = '<%= obtenerDatosGraficaUsuario(GenerarParametrosConsulta()) %>';
            var chartDataEstacion = JSON.parse(dataEstacion);
            var ctxEstacion = document.getElementById('scrapPorUsuario').getContext('2d');
            var myChartEstacion = new Chart(ctxEstacion, {
                type: 'bar',
                data: {
                    labels: chartDataEstacion.labels,
                    datasets: [{
                        label: 'Cantidad',
                        data: chartDataEstacion.data,
                        backgroundColor: 'rgba(75, 192, 192, 0.2)',
                        borderColor: 'rgba(75, 192, 192, 1)',
                        borderWidth: 1
                    }]
                },
                options: {
                    title: {
                        display: true,
                        text: 'Scrap Por Usuario'
                    },
                    scales: {
                        yAxes: [{
                            ticks: {
                                beginAtZero: true
                            }
                        }]
                    }
                }
            });
            // Gráfica de pastel - Scrap por NParte
            var dataNParte = '<%= obtenerDatosGraficaNParte(GenerarParametrosConsulta()) %>';
            var chartDataNParte = JSON.parse(dataNParte);
            var ctxNParte = document.getElementById('scrapPorNParte').getContext('2d');
            var myPieChart = new Chart(ctxNParte, {
                type: 'pie',
                data: {
                    labels: chartDataNParte.labels,
                    datasets: [{
                        data: chartDataNParte.data,
                        backgroundColor: [
                            'rgba(255, 99, 132, 0.2)',
                            'rgba(54, 162, 235, 0.2)',
                            'rgba(255, 206, 86, 0.2)',
                            'rgba(75, 192, 192, 0.2)',
                            'rgba(153, 102, 255, 0.2)',
                            'rgba(255, 159, 64, 0.2)'
                        ],
                        borderColor: [
                            'rgba(255, 99, 132, 1)',
                            'rgba(54, 162, 235, 1)',
                            'rgba(255, 206, 86, 1)',
                            'rgba(75, 192, 192, 1)',
                            'rgba(153, 102, 255, 1)',
                            'rgba(255, 159, 64, 1)'
                        ],
                        borderWidth: 1
                    }]
                },
                options: {
                    title: {
                        display: true,
                        text: 'Scrap Por Número de Parte'
                    },
                    responsive: true,
                    maintainAspectRatio: false,
                    tooltips: {
                        callbacks: {
                            label: function (tooltipItem, data) {
                                var label = data.labels[tooltipItem.index] || '';
                                if (label) {
                                    label += ': ';
                                }
                                var value = data.datasets[tooltipItem.datasetIndex].data[tooltipItem.index];
                                label += value.toFixed(2) + '%';
                                return label;
                            }
                        }
                    }
                }
            });
        };
    </script>
</asp:Content>

