<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ReporteMaquina.aspx.cs" Inherits="ReporteMaquina" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="Server">
    <link href="datepicker/css/datepicker.css" rel="stylesheet" />
    <script src="datepicker/js/bootstrap-datepicker.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.0"></script>
    <script src="https://cdn.jsdelivr.net/npm/chartjs-plugin-datalabels@2.0.0/dist/chartjs-plugin-datalabels.min.js"></script>
    <script>
        $(document).ready(function () {
            $("[id*='fechaITxt']")
                .datepicker();
        });
    </script>
    <style>
        .form-inline {
            font-size: medium;
            font-weight: bolder;
        }

            .form-inline .form-group {
                display: flex;
                align-items: center;
            }

        .mainContainer {
            display: flex;
            flex-direction: column;
            height: 90vh;
            padding: 0px 5% 5% 5%;
            font-family: Arial,sans-serif;
        }
        .row2-container {
            display: flex;
            /* height: 100%;
      width: 100%; */
        }

        .row3-container {
            display: flex;
            gap: 1%;
        }

        .midContainer {
            display: flex;
            justify-content: space-between; /* Ajusta el espacio entre las columnas */
            align-items: center; /* Alinea los elementos verticalmente al inicio */
            gap: 20px; /* Espaciado entre los contenedores */
        }

        .tableContainer {
            /* flex: 1; */
            display: flex;
            width: 40%; /* Asegura que ocupe todo el ancho */
            height: 100%;
            align-items: center;
            justify-content: center;
        }

        .graphContainer {
            /* flex: 2; */
            width: 100%;
        }

        .tableContainer .table {
            width: 100%; /* Asegura que la tabla ocupe todo el ancho del contenedor */
            table-layout: fixed; /* Fija el ancho de las columnas */
        }

            .tableContainer .table th,
            .tableContainer .table td {
                text-align: center;
            }

        @media screen and (max-width: 2000px) {
            .tableContainer .table th,
            .tableContainer .table td {
                height: 8px;
                line-height: 8px;
            }
        }


        .estadisticas-container {
            display: flex;
            gap: 15px;
        }

        .total-row {
            font-weight: bold;
            background-color: #f0f0f0; /* Color de fondo para resaltar */
            color: #000; /* Color de texto */
            font-size: 1.2em; /* Aumentar el tamaño de la fuente */
            text-align: right; /* Alinear el texto a la derecha */
            padding: 10px; /* Añadir relleno a las celdas */
            /*border: 2px solid #000;  Borde completo alrededor de la fila */
        }

        .tooltip-inner {
            background-color: #333;
            color: #fff;
            font-family: 'Arial', sans-serif;
            font-size: 18px; /* Tamaño de fuente más grande */
            font-weight: bold; /* Texto en negrita */
            text-align: center;
            padding: 10px;
            border-radius: 5px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            border: 1px solid #555;
            max-width: none; /* Permite que el tooltip se expanda libremente */
            white-space: normal; /* Permite que el texto largo se ajuste a varias líneas */
            word-wrap: break-word; /* Asegura que el texto se ajuste en la caja */
            word-break: break-all; /* Permite romper las palabras largas */
        }

        .tooltip-arrow {
            border-top-color: #333 !important;
            border-width: 10px;
        }

        .tooltip {
            opacity: 0;
            transition: opacity 0.3s ease-in-out;
        }

            .tooltip.show {
                opacity: 1;
            }

        .footer {
            display: none
        }
    </style>
    <script>
        $(document).ready(function () {
            function updateChart() {
                // Obtener datos de los hidden fields
                var labels = $("[id*='hdnLabels']").val().split(',');
                var metaValues = $("[id*='hdnMeta']").val().split(',').map(Number);
                var realValuesLH = $("[id*='hdnLH']").val().split(',').map(Number);
                var realValuesRH = $("[id*='hdnRH']").val().split(',').map(Number);

                var ctx = document.getElementById('lineChart').getContext('2d');
                if (window.myLineChart) {
                    window.myLineChart.destroy();
                }

                window.myLineChart = new Chart(ctx, {
                    type: 'line',
                    data: {
                        labels: labels,
                        datasets: [
                            {
                                label: 'Meta',
                                data: metaValues,
                                borderColor: 'rgba(54, 162, 235, 1)',
                                borderWidth: 4,
                                backgroundColor: 'rgba(54, 162, 235, 1)',
                                fill: false,
                                tension: 0.0,
                                pointRadius: 5,
                                pointHoverRadius: 7
                            },
                            {
                                label: 'Real LH',
                                data: realValuesLH,
                                borderColor: 'rgba(255, 99, 132, 1)',
                                borderWidth: 4,
                                backgroundColor: 'rgba(255, 99, 132, 1)',
                                fill: false,
                                tension: 0.0,
                                pointRadius: 5,
                                pointHoverRadius: 7
                            },
                            {
                                label: 'Real RH',
                                data: realValuesRH,
                                borderColor: 'rgba(75, 192, 192, 1)',
                                borderWidth: 4,
                                backgroundColor: 'rgba(75, 192, 192, 1)',
                                fill: false,
                                tension: 0.0,
                                pointRadius: 5,
                                pointHoverRadius: 7
                            }
                        ]
                    },
                    options: {
                        plugins: {
                            legend: {
                                labels: {
                                    font: {
                                        size: 20
                                    },
                                }
                            },
                            datalabels: {
                                display: true,
                                color: function (context) {
                                    return context.dataset.borderColor;
                                },
                                font: {
                                    weight: 'bold',
                                    size: 12
                                },
                                formatter: function (value, context) {
                                    return value;
                                },
                                anchor: 'end',
                                offset: 4
                            }
                        },
                        scales: {
                            x: {
                                title: {
                                    display: true,
                                    text: 'Hora',
                                    font: {
                                        size: 16
                                    }
                                },
                                ticks: {
                                    font: {
                                        size: 14
                                    }
                                }
                            },
                            y: {
                                title: {
                                    display: true,
                                    text: 'Valores',
                                    font: {
                                        size: 16
                                    }
                                },
                                ticks: {
                                    font: {
                                        size: 14
                                    }
                                },
                                suggestedMin: Math.min(...metaValues) - 2, // Ajusta el rango mínimo
                                suggestedMax: Math.max(...metaValues) + 2  // Ajusta el rango máximo
                            }
                        }
                    }
                });
            }

            // Actualizar el gráfico cuando se carga la página
            updateChart();

            function marcarFilaTotal() {
                $('tr').each(function () {
                    var horaDelDia = $(this).find('td').first().text();
                    if (horaDelDia === "Total") {
                        $(this).addClass('total-row');
                    }
                });
            }

            marcarFilaTotal();

            $(function () {
                $('[data-toggle="tooltip"]').tooltip()
            })

            setInterval(function () {
                document.getElementById('<%= BtnFiltrar.ClientID %>').click();
            }, intervalo); // Se usará el valor de 'intervalo' asignado desde C#

            // Actualizar funciones cuando hay un postback parcial
            function endRequestHandler() {
                updateChart();//
                marcarFilaTotal();
                $('[data-toggle="tooltip"]').tooltip();
            }

            if (typeof Sys !== 'undefined') {
                Sys.WebForms.PageRequestManager.getInstance().add_endRequest(endRequestHandler);
            }

        });
    </script>
    <style>
        /* Estilos generales del contenedor */
        .card-container {
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            align-items: center;
            /*padding: 20px;*/
            box-sizing: border-box;
            width: 100%; /* Asegura que el contenedor ocupe todo el ancho */
            /*gap:10px;*/
        }

        .card-group {
            display: flex;
            flex-direction: row;
            flex: 1;
            text-align: center;
            border: 2px solid black; /* Ejemplo de borde de 2px, estilo sólido y color negro */
        }

            .card-group h3 {
                margin-bottom: 20px;
                font-size: 1.8rem;
                color: #333;
            }
        /* Estilos para cada tarjeta */
        .card {
            flex: 1; /* Hace que cada tarjeta ocupe el mismo ancho */
            flex-basis: 0; /* Asegura que las tarjetas tengan el mismo tamaño inicial */
            /* border: 2px solid #ddd; */
            /* border-radius: 15px; */
            padding: 20px;
            text-align: center;
            /* box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1); */
            background-color: #fff;
        }
            /* Icono */
            .card .icon {
                font-size: 25px;
                color: #007bff;
            }
            /* Cantidad */
            .card .quantity {
                font-size: 2.5rem;
                font-weight: bold;
                margin-top: 10px;
            }
            /* Título */
            .card .title {
                font-size: 1.5rem;
                font-weight: 600;
                margin-top: 10px;
            }

        @media screen and (min-width: 1900px) {
            /* Icono */
            .card .icon {
                font-size: 25px;
                color: #007bff;
            }
            /* Cantidad */
            .card .quantity {
                font-size: 3.5rem;
                font-weight: bold;
                margin-top: 10px;
            }
            /* Título */
            .card .title {
                font-size: 2.5rem;
                font-weight: 600;
                margin-top: 10px;
            }
        }

        .resumen-value {
            font-size: 3.8rem;
            font-weight: 700;
        }

        .text-danger {
            font-size: 4rem;
            color: #dc3545;
        }

        .imageMolde-container {
            /* width: 300px; Ancho deseado */
            height: 80%; /* Alto deseado */
        }

            .imageMolde-container img {
                width: 100%;
                height: 100%;
                object-fit: cover; /* Mantiene proporción y cubre el contenedor */
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <!--Titulo de la Página-->
    <div class="col-md-12 text-center">
        <h1>Reporte de Maquina</h1>
    </div>
    <p>&nbsp;</p>
    <div class="mainContainer">
        <div class="row1-container">
            <div class="form-inline">
                <div class="form-group">
                    <!-- Fecha inicio -->
                    <asp:Label ID="Label5" runat="server" Text="Fecha:"></asp:Label>
                    <asp:TextBox CssClass="form-control form-inline" AutoPostBack="true" ReadOnly="false" ID="fechaITxt" runat="server" OnTextChanged="fechaITxt_TextChanged"></asp:TextBox>
                    &nbsp;&nbsp;&nbsp;
               <asp:Label ID="lblTurno" runat="server" Text="Turno:"></asp:Label>
                    <!-- UpdatePanel starts here -->
                    <asp:UpdatePanel ID="UpdatePanelTurno" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="dropDownListTurno" AutoPostBack="true" OnSelectedIndexChanged="dropDownListTurno_SelectedIndexChanged" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    &nbsp;&nbsp;&nbsp;
               <asp:Label ID="lblLinea" runat="server" Text="Linea:"></asp:Label>
                    <!-- UpdatePanel starts here -->
                    <asp:UpdatePanel ID="UpdatePanelLinea" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="dropDownListLineas" AutoPostBack="true" OnSelectedIndexChanged="dropDownListLineas_SelectedIndexChanged" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    &nbsp;&nbsp;&nbsp;
               <asp:Label ID="Label3" runat="server" Text="Molde:"></asp:Label>
                    <!-- UpdatePanel starts here -->
                    <asp:UpdatePanel ID="UpdatePanelMolde" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="dropDownListMolde" AutoPostBack="false" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    &nbsp;&nbsp;&nbsp;
               <asp:Button ID="BtnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-primary fa-1x" OnClick="BtnFiltrar_Click" CausesValidation="false" />
                </div>
            </div>
        </div>
        <div class="row2-container">
            <div class="tableContainer">
                <asp:UpdatePanel ID="UpdatePanelHoraXHora" runat="server">
                    <ContentTemplate>
                        <asp:ListView ID="reporteLv" runat="server">
                            <LayoutTemplate>
                                <table class="table table-striped table-bordered table-hover table-sm">
                                    <thead>
                                        <tr style="background-color: #337ab7; color: white;">
                                            <th rowspan="2">Hr</th>
                                            <!-- <th rowspan="2">Meta</th> -->
                                            <th colspan="2">LH</th>
                                            <th colspan="2">RH</th>
                                        </tr>
                                        <tr style="background-color: #337ab7; color: white;">
                                            <th>Real</th>
                                            <th>Calidad Acc</th>
                                            <th>Real</th>
                                            <th>Calidad Acc</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr id="itemPlaceholder" runat="server"></tr>
                                    </tbody>
                                </table>
                            </LayoutTemplate>
                            <EmptyDataTemplate>
                                <div class="alert alert-warning text-center" role="alert">
                                    <i class="fa fa-exclamation-triangle"></i>No hay datos disponibles
                                </div>
                            </EmptyDataTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("HoraDelDia") %></td>
                                    <!-- <td><%# Eval("Meta") %></td> -->
                                    <td><%# Eval("Registros_impresos_LH") %></td>
                                    <td><%# Eval("Registros_invalidos_LH") %></td>
                                    <td><%# Eval("Registros_impresos_RH") %></td>
                                    <td><%# Eval("Registros_invalidos_RH") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:ListView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
            <div class="graphContainer">
                <!-- CANVAS DE LA GRAFICA -->
                <asp:UpdatePanel ID="UpdatePanelGrafica" runat="server">
                    <ContentTemplate>
                        <asp:HiddenField ID="hdnLabels" runat="server" />
                        <asp:HiddenField ID="hdnMeta" runat="server" />
                        <asp:HiddenField ID="hdnLH" runat="server" />
                        <asp:HiddenField ID="hdnRH" runat="server" />
                        <canvas id="lineChart"></canvas>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
        <div class="row3-container">
            <asp:UpdatePanel ID="UpdatePanelDatosDelTurno" runat="server">
                <ContentTemplate>
                    <div class="estadisticas-container">
                        <div class="card-container">
                            <!-- Tarjetas LH -->
                            <h3>(LH)<asp:Label ID="lblNParteLH" runat="server" Text="-"></asp:Label></h3>
                            <div class="card-group">
                                <!-- Tarjeta Performance LH -->
                                <div class="card" data-toggle="tooltip" id="tooltipPerformanceLH" data-placement="top" title="-" runat="server">
                                    <div class="icon">⚡</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblPerformanceLH" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="title">Performance</div>
                                </div>
                                <!-- Tarjeta Calidad LH -->
                                <div class="card" data-toggle="tooltip" id="tooltipCalidadLH" data-placement="top" title="-" runat="server">
                                    <div class="icon">🌟</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblCalidadLH" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="title">Calidad</div>
                                </div>
                                <!-- Tarjeta Disponibilidad LH -->
                                <div class="card" data-toggle="tooltip" id="tooltipDisponibilidadLH" data-placement="top" title="-" runat="server">
                                    <div class="icon">📈</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblDisponibilidadLH" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="title">Disponibilidad</div>
                                </div>
                                <!-- Tarjeta OEE LH -->
                                <div class="card" data-toggle="tooltip" id="tooltipOEELH" data-placement="top" title="-" runat="server">
                                    <div class="icon">⚙️</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblOEELH" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="title">OEE</div>
                                </div>
                            </div>
                        </div>
                        <div class="card-container">
                            <!-- Tarjetas RH -->
                            <h3>(RH)<asp:Label ID="lblNParteRH" runat="server" Text="-"></asp:Label></h3>
                            <div class="card-group">
                                <!-- Tarjeta Performance RH -->
                                <div class="card" data-toggle="tooltip" id="tooltipPerformanceRH" data-placement="top" title="-" runat="server">
                                    <div class="icon">⚡</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblPerformanceRH" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="title">Performance</div>
                                </div>
                                <!-- Tarjeta Calidad RH -->
                                <div class="card" data-toggle="tooltip" id="tooltipCalidadRH" data-placement="top" title="-" runat="server">
                                    <div class="icon">🌟</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblCalidadRH" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="title">Calidad</div>
                                </div>
                                <!-- Tarjeta Disponibilidad RH -->
                                <div class="card" data-toggle="tooltip" id="tooltipDisponibilidadRH" data-placement="top" title="-" runat="server">
                                    <div class="icon">📈</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblDisponibilidadRH" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="title">Disponibilidad</div>
                                </div>
                                <!-- Tarjeta OEE RH -->
                                <div class="card" data-toggle="tooltip" id="tooltipOEERH" data-placement="top" title="-" runat="server">
                                    <div class="icon">⚙️</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblOEERH" runat="server" Text="-"></asp:Label>
                                    </div>
                                    <div class="title">OEE</div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <div class="estadisticas-container">
                        <div class="card-container">
                            <!-- TOTAL PIEZAS PANEL -->
                            <h3>Total partes</h3>
                            <div class="card-group">
                                <!-- Tarjeta  LH -->
                                <div class="card" data-toggle="tooltip" id="Div1" data-placement="top" title="-" runat="server">
                                    <div class="icon">⚡</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblTotalPartesLH" runat="server" Text="?" />
                                    </div>
                                    <div class="title">LH</div>
                                </div>
                                <!-- Tarjeta  RH -->
                                <div class="card" data-toggle="tooltip" id="Div2" data-placement="top" title="-" runat="server">
                                    <div class="icon">⚡</div>
                                    <div class="quantity">
                                        <asp:Label ID="lblTotalPartesRH" runat="server" Text="?" />
                                    </div>
                                    <div class="title">RH</div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>


            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                <ContentTemplate>
                    <div class="estadisticas-container">
                        <div class="card-container">
                            <!-- Tiempo muerto PANEL -->
                            <h3>Tiempo muerto</h3>
                            <div class="">
                                <!-- Tarjeta tiempo muerto -->
                                <div class="card" data-toggle="tooltip" id="Div3" data-placement="top" title="-" runat="server">
                                    <div class="quantity" style="padding-top: 30px;">
                                        <asp:Label ID="lblTiempoMuerto" runat="server" Text="-" CssClass="resumen-value text-danger" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>





            <asp:UpdatePanel ID="UpdatePanelImageMolde" runat="server">
                <ContentTemplate>
                    <div class="imageMolde-container">
                        <asp:Image ID="ImgMolde" runat="server" />
                    </div>
                </ContentTemplate>
                <Triggers>
                    <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
                </Triggers>
            </asp:UpdatePanel>
        </div>
    </div>
</asp:Content>
