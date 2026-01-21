<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ReportesLineas.aspx.cs" Inherits="ReportesLineas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <link rel="stylesheet" href="css/styles.css" />
    <title>Pantalla de Producción</title>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- BOTONES PARA EL REPORTE -->
    <div class="operaciones">
        <asp:LinkButton ID="buscarLbtn" runat="server" OnClick="buscarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Buscar">
            <i class='fa fa-search fa-2x'></i>
        </asp:LinkButton>    
    </div>
    <!-- BOTONES PARA EL REPORTE -->

    <div class="container-fluid px-5">
        <div class="col-md-12 text-center"><h3>Reporte Estaciones</h3></div>
        <p>&nbsp;</p>
        <!-- FORMULARIO PARA FILTRACIONES -->
            <div class="form-inline">
                <div class="form-group">
                &nbsp;
                <!-- Estacion -->
                <asp:Label ID="Label2" runat="server" Text="Estacion:"></asp:Label>
                <asp:DropDownList ID="dropEstacion" AutoPostBack="false" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                &nbsp;&nbsp;&nbsp;
                <!-- Ordenes FILTRAR POR LAS DE ESE DIA -->
                    <!--
                <asp:Label ID="lblOrden" runat="server" Text="Orden de trabajo:"></asp:Label>
                <asp:DropDownList ID="dropOrdenes" AutoPostBack="false" runat="server" CssClass="form-control form-inline">
                    <asp:ListItem Text="Seleccionar" Value=""></asp:ListItem>
                </asp:DropDownList>
                        -->
                &nbsp;&nbsp;&nbsp;
                <!--fecha fin-->
                <asp:Label ID="Label1" runat="server" Text="Fecha:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" TextMode="Date" readonly="false" id="txtFecha" runat="server"></asp:TextBox>
            </div>
        </div>
        <!-- FORMULARIO PARA FILTRACIONES -->

        <div class="header-container">
            <!-- Encabezado -->
            <div class="text-left">
                <!-- Logo y etiqueta "en ciclo" -->
                <img src="img/logoCVG.png" alt="Logo" style="max-width: 200px; max-height: 150px;" />
                <!--
                <span class="green-box ml-2">En Ciclo</span>    CICLO
                    -->
            </div>
            <div class="text-center gray-background">
                <!-- Inyectora IMP508 - Turno 1 -->
                <div class="panel-heading" runat="server">
                    <p id="estacionNombre" runat="server" style="font-size: 22px;"></p> 
                    <!--
                    <div>Turno 1</div>      TURNO
                    -->
                </div>
            </div>
            <div class="text-right custom-background">
                <!-- Datos de hora, fecha y turno -->
                <p style="font-size: 20px;"><strong>Hora:</strong> <span id="hora"></span></p>
                <p style="font-size: 20px;"><strong>Fecha:</strong> <span id="fecha"></span></p>
                <!--
                <p style="font-size: 20px;"><strong>Turno:</strong> 1</p>       TURNO
                    -->
            </div>
        </div>

        <!--- tabla piezas --->
        <div class="header-spacer"></div>
        <div class="row mt-1">
            <div class="col-md-3">
                <div class="gray-background p-2">
                    <p style="font-size: 20px;"><strong>PZS TOTALES: </strong> <span id="piezasTotales" runat="server"></span></p>
                    <p style="font-size: 20px;"><strong>EFICIENCIA:</strong> <span id="eficienciaTotales" runat="server"></span></p>
                    <p style="font-size: 20px;"><strong>TIEMPO CICLO: </strong><span id="tiempoCicloTotales" runat="server"></span></p>
                </div>
            </div>

            <!-- Tabla Mantenimiento -->
            <div class="col-md-8 maintenance-table-container">
                <div class="gray-background p-2 maintenance-table">
                    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                    <asp:ListView ID="mantenimientoTable" runat="server">
                        <LayoutTemplate>
                            <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-bordered table-responsive">
                                <tr runat="server" style="background-color:#337ab7;color:white;font-size:22px;">
                                    <th runat="server">MANTENIMIENTO</th>
                                    <th runat="server">CALIDAD</th>
                                    <th runat="server">INGENIERIA</th>
                                    <th runat="server">PRODUCCION</th>
                                </tr>
                                <tr id="itemPlaceholder" runat="server"></tr>
                            </table>
                        </LayoutTemplate>
                        <EmptyDataTemplate>
                            <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-bordered table-condensed">
                                <tr runat="server" style="background-color:#337ab7;color:white;font-size:22px;">
                                    <th runat="server">MANTENIMIENTO</th>
                                    <th runat="server">CALIDAD</th>
                                    <th runat="server">INGENIERIA</th>
                                    <th runat="server">PRODUCCION</th>
                                </tr>
                                <tr>
                                    <td colspan="14" align="center"><label class="label label-danger fa-1x"> ¡Sin registros!</label></td>
                                </tr>
                            </table>
                        </EmptyDataTemplate>
                        <ItemTemplate>
                            <tr style="font-size:22px;">
                                <td><%# Eval("mantenimiento") %>s</td>
                                <td><%# Eval("calidad") %>s</td>
                                <td><%# Eval("ingenieria") %>s</td>
                                <td><%# Eval("produccion") %>s</td>
                            </tr>
                        </ItemTemplate>
                    </asp:ListView>
                    <asp:Timer ID="Timer1" runat="server" Enabled="false" Interval="5000" OnTick="Timer1_Tick"></asp:Timer>
                </div>
            </div>
        </div>

            <!-- Tabla de producción -->
            <div class="row">
                <div class="col-md-12">
                    <asp:ListView ID="tablaProduccion" runat="server">
                        <LayoutTemplate>
                            <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed gray-table">
                                <tr runat="server" style="background-color:#337ab7;color:white; font-size: 22px;">
                                    <th>PRODUCCIÓN</th>
                                    <th>Hora 7:00 - 8:00</th>
                                    <th>Hora 8:00 - 9:00</th>
                                    <th>Hora 9:00 - 10:00</th>
                                    <th>Hora 10:00 - 11:00</th>
                                    <th>Hora 11:00 - 12:00</th>
                                    <th>Hora 12:00 - 13:00</th>
                                    <th>Hora 13:00 - 14:00</th>
                                    <th>Hora 14:00 - 15:00</th>
                                    <th>Hora 15:00 - 16:00</th>
                                    <th>Hora 16:00 - 17:00</th>
                                    <th>Hora 17:00 - 18:00</th>
                                    <th>Hora 18:00 - 19:00</th>
                                </tr>
                                <tr id="itemPlaceholder" runat="server"></tr>
                            </table>
                        </LayoutTemplate>
                        <ItemTemplate>
                            <tr style="font-size: 20px;">
                                <td><%# Eval("tipo") %></td>
                                <th><%# Eval("primera") %></th>
                                <th><%# Eval("segunda") %></th>
                                <th><%# Eval("tercera") %></th>
                                <th><%# Eval("cuarta") %></th>
                                <th><%# Eval("quinta") %></th>
                                <th><%# Eval("sexta") %></th>
                                <th><%# Eval("septima") %></th>
                                <th><%# Eval("octava") %></th>
                                <th><%# Eval("novena") %></th>
                                <th><%# Eval("decima") %></th>
                                <th><%# Eval("onceava") %></th>
                                <th><%# Eval("doceava") %></th>
                            </tr>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed">
                                <tr runat="server" style="background-color:#337ab7;color:white;">
                                    <th>PRODUCCIÓN</th>
                                    <th>Hora 7:00 - 8:00</th>
                                    <th>Hora 8:00 - 9:00</th>
                                    <th>Hora 9:00 - 10:00</th>
                                    <th>Hora 10:00 - 11:00</th>
                                    <th>Hora 11:00 - 12:00</th>
                                    <th>Hora 12:00 - 13:00</th>
                                    <th>Hora 13:00 - 14:00</th>
                                    <th>Hora 14:00 - 15:00</th>
                                    <th>Hora 15:00 - 16:00</th>
                                    <th>Hora 16:00 - 17:00</th>
                                    <th>Hora 17:00 - 18:00</th>
                                    <th>Hora 18:00 - 19:00</th>
                                </tr>
                                <tr>
                                    <td colspan="13" align="center"><label class="label label-danger fa-1x"> ¡Sin registros!</label></td>
                                </tr>
                            </table>
                        </EmptyDataTemplate>
                    </asp:ListView>
                </div>
            </div>
        </div>
        <script>
            $(document).ready(function () {
                tiempo();
                setInterval(tiempo, 1000);
            });

            function tiempo() {
                var fechaActual = new Date();

                // Fecha
                var dia = String(fechaActual.getDate()).padStart(2, '0');
                var mes = String(fechaActual.getMonth() + 1).padStart(2, '0');
                var año = fechaActual.getFullYear();

                var fechaFormateada = dia + '/' + mes + '/' + año;

                $('#fecha').text(fechaFormateada);

                // Hora
                var horas = String(fechaActual.getHours()).padStart(2, '0');
                var minutos = String(fechaActual.getMinutes()).padStart(2, '0');

                var horaFormateada = horas + ':' + minutos;

                $('#hora').text(horaFormateada);
            }
            
    </script>
</asp:Content>

