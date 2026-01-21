<%@ Page Title="" Language="C#" MasterPageFile="~/Reporteo/Reporteo.master" AutoEventWireup="true" CodeFile="ReporteProduccion.aspx.cs" Inherits="ReporteProduccion" %>

<asp:Content ID="ContentStyles" ContentPlaceHolderID="StylesPlaceHolder" runat="server">
    <style>
/* === VARIABLES Y CONFIGURACIÓN GENERAL === */
:root {
  --primary:      #3a86ff;
  --primary-dark: #145dc4;
  --info:         #4cc9f0;
  --success:      #2dc653;
  --success-dark: #27ae60;
  --danger:       #e63946;
  --warning:      #ffc300;
  --light:        #f8f9fa;
  --dark:         #212529;
  --gray:         #6c757d;
  --gray-light:   #e9ecef;
  --gray-dark:    #343a40;
  --border:       #dee2e6;
  --shadow:       rgba(0, 0, 0, 0.1);
}

/* === ESTILOS BASE === */
body {
  font-family: 'Segoe UI', -apple-system, BlinkMacSystemFont, sans-serif;
  background-color: #f5f7fa;
}

/* === TÍTULOS === */
.page-title {
  color: var(--dark);
  font-weight: 700;
  /* margin-bottom: 1.5rem; */
  position: relative;
  padding-bottom: 0.75rem;
}

.page-title::after {
  content: '';
  position: absolute;
  left: 50%;
  bottom: 0;
  transform: translateX(-50%);
  width: 80px;
  height: 3px;
  background-color: var(--primary);
  border-radius: 2px;
}

/* === FILTROS === */
.panel-container {
  background-color: white;
  border-radius: 0.75rem;
  box-shadow: 0 0.25rem 0.75rem var(--shadow);
  padding: 1.5rem;
  margin-bottom: 2rem;
  border: none;
}

.panel-container .form-label {
  font-weight: 600;
  color: var(--gray-dark);
  margin-bottom: 0.5rem;
  font-size: 1rem;
  font-weight: bold;
}

.panel-container .form-control {
  border-radius: 0.5rem;
  border: 1px solid var(--gray-light);
  padding: 0.625rem 1rem;
  font-size: 0.95rem;
}

.panel-container .form-control:focus {
  border-color: var(--primary);
  box-shadow: 0 0 0 0.25rem rgba(13, 110, 253, 0.15);
}

/* === BOTONES === */
.btn {
  font-weight: bold;
  padding: 0.6rem 1.25rem;
  border-radius: 0.5rem;
  font-size: 1rem;
  transition: all 0.2s ease;
  box-shadow: 0 0.125rem 0.25rem rgba(0, 0, 0, 0.08);
}

.btn-primary {
  background-color: var(--primary);
  border-color: var(--primary);
}

.btn-primary:hover {
  background-color: var(--primary-dark);
  border-color: var(--primary-dark);
  transform: translateY(-2px);
  box-shadow: 0 0.25rem 0.5rem rgba(13, 110, 253, 0.2);
}

.btn-success {
  background-color: var(--success);
  border-color: var(--success);
}

.btn-success:hover {
  background-color: var(--success-dark);
  border-color: var(--success-dark);
  transform: translateY(-2px);
  box-shadow: 0 0.25rem 0.5rem rgba(25, 135, 84, 0.2);
}

.btn i {
  margin-right: 0.5rem;
}

/* === DATE PICKER MEJORADO === */
.input-group.date {
  position: relative;
  transition: all 0.3s ease;
}

.input-group.date .form-control {
  padding-right: 2.5rem;
  border-radius: 0.5rem !important;
  cursor: pointer;
  transition: border-color 0.2s ease, box-shadow 0.2s ease;
}

.input-group.date .form-control:focus {
  box-shadow: 0 0 0 0.25rem rgba(var(--primary-rgb), 0.25);
  border-color: var(--primary);
}

.input-group.date .input-group-text {
  position: absolute;
  right: 0;
  top: 0;
  bottom: 0;
  border: none;
  background: transparent;
  z-index: 4;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 2.5rem;
  color: var(--primary);
  transition: color 0.2s ease;
}

.input-group.date:hover .input-group-text {
  color: var(--primary-dark, #0056b3);
}

.input-group.date input::-webkit-calendar-picker-indicator {
  display: none !important;
}

/* === DROPDOWN MEJORADO === */
.form-group select.form-control,
.form-group .form-select {
  border-radius: 0.5rem !important;
  transition: border-color 0.2s ease, box-shadow 0.2s ease;
  background-image: url("data:image/svg+xml,%3csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 16 16'%3e%3cpath fill='none' stroke='%23343a40' stroke-linecap='round' stroke-linejoin='round' stroke-width='2' d='M2 5l6 6 6-6'/%3e%3c/svg%3e");
  background-repeat: no-repeat;
  background-position: right 0.75rem center;
  background-size: 16px 12px;
  padding-right: 2.5rem;
  appearance: none;
  -webkit-appearance: none;
  -moz-appearance: none;
}

.form-group select.form-control:focus,
.form-group .form-select:focus {
  box-shadow: 0 0 0 0.25rem rgba(var(--primary-rgb), 0.25);
  border-color: var(--primary);
  background-image: url("data:image/svg+xml,%3csvg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 16 16'%3e%3cpath fill='none' stroke='%23007bff' stroke-linecap='round' stroke-linejoin='round' stroke-width='2' d='M2 5l6 6 6-6'/%3e%3c/svg%3e");
}

/* Hover effect para dropdown */
.form-group select.form-control:hover,
.form-group .form-select:hover {
  border-color: var(--primary);
}

/* Datepicker estilos mejorados */
.datepicker-dropdown {
  z-index: 1060 !important;
  margin-top: 0.5rem;
  animation: fadeIn 0.2s ease-in-out;
}

@keyframes fadeIn {
  from { opacity: 0; transform: translateY(-10px); }
  to { opacity: 1; transform: translateY(0); }
}

.datepicker {
  border-radius: 0.75rem;
  padding: 0.75rem;
  box-shadow: 0 0.5rem 2rem rgba(0, 0, 0, 0.15);
  border: none !important;
  z-index: 1060 !important;
  background-color: #fff;
}

/* Cabecera del DatePicker */
.datepicker-days .table-condensed thead tr:first-child {
  margin-bottom: 0.5rem;
  border-bottom: 1px solid var(--gray-200, #e9ecef);
  padding-bottom: 0.5rem;
}

.datepicker table tr th.datepicker-switch {
  font-weight: 700;
  font-size: 1.1rem;
  color: var(--dark);
  padding: 0.5rem 0;
}

.datepicker table tr th.prev,
.datepicker table tr th.next {
  font-size: 1.2rem;
  color: var(--primary);
  border-radius: 50%;
  width: 2rem;
  height: 2rem;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  transition: background-color 0.2s ease;
}

.datepicker table tr th.prev:hover,
.datepicker table tr th.next:hover {
  background-color: var(--gray-100, #f8f9fa);
}

/* Días de la semana */
.datepicker table tr th.dow {
  background-color: transparent;
  color: var(--gray-600, #6c757d);
  font-weight: 600;
  text-transform: uppercase;
  font-size: 0.7rem;
  padding-top: 0.75rem;
  padding-bottom: 0.75rem;
}

/* Días del mes */
.datepicker table tr td.day {
  border-radius: 50%;
  transition: all 0.2s ease;
  width: 2.2rem;
  height: 2.2rem;
  line-height: 2.2rem;
  padding: 0;
  font-size: 0.9rem;
}

.datepicker table tr td.active,
.datepicker table tr td.active:hover {
  background-color: var(--primary) !important;
  background-image: none;
  font-weight: 600;
  color: white;
  box-shadow: 0 2px 5px rgba(var(--primary-rgb), 0.4);
}

.datepicker table tr td.today {
  background-color: rgba(var(--primary-rgb), 0.15) !important;
  color: var(--primary);
  font-weight: 600;
  position: relative;
}

.datepicker table tr td.day:hover {
  background-color: var(--gray-200, #e9ecef);
  cursor: pointer;
}

/* Meses y años */
.datepicker table tr td span.month,
.datepicker table tr td span.year {
  border-radius: 0.5rem;
  padding: 0.75rem;
  margin: 0.25rem;
  transition: all 0.2s ease;
}

.datepicker table tr td span.month:hover,
.datepicker table tr td span.year:hover {
  background-color: var(--gray-200, #e9ecef);
}

.datepicker table tr td span.month.active,
.datepicker table tr td span.year.active {
  background-color: var(--primary) !important;
  background-image: none;
  color: white;
}

/* Estilos para días deshabilitados */
.datepicker table tr td.disabled,
.datepicker table tr td.disabled:hover {
  color: var(--gray-400, #ced4da);
  cursor: not-allowed;
}

/* Accesibilidad - focus visible */
.datepicker table tr td.day:focus,
.datepicker table tr th.prev:focus,
.datepicker table tr th.next:focus {
  outline: 2px solid var(--primary);
  outline-offset: 2px;
}

/* === GRÁFICOS === */
.chart-container {
  height: 400px;
  position: relative;
  margin: 1rem 0;
  padding: 1rem;
  background-color: white;
  border-radius: 0.5rem;
}

/* === DATATABLES Y TABLAS === */
/* Mejorado: Estilos del encabezado DataTables */
.dataTables_wrapper .dataTables_length,
.dataTables_wrapper .dataTables_filter {
  margin-bottom: 1.25rem;
  font-size: 1rem;
}

/* Mejorado: Estilos del cuadro de búsqueda */
.dataTables_wrapper .dataTables_filter input {
  border-radius: 0.5rem;
  border: 1px solid var(--gray-light);
  padding: 0.5rem 1rem;
  width: 250px;
  transition: all 0.2s ease;
  box-shadow: 0 1px 2px rgba(0,0,0,0.05);
}

.dataTables_wrapper .dataTables_filter input:focus {
  border-color: var(--primary);
  box-shadow: 0 0 0 0.2rem rgba(58, 134, 255, 0.15);
  outline: none;
}

/* Mejorado: Etiqueta del selector de registros por página */
.dataTables_wrapper .dataTables_length label {
  font-weight: 500;
  color: var(--gray-dark);
  display: flex;
  align-items: center;
  gap: 0.5rem;
}

/* Mejorado: Selector de registros por página */
.dataTables_wrapper .dataTables_length select {
  border-radius: 0.5rem;
  border: 1px solid var(--gray-light);
  padding: 0.5rem;
  font-size: 0.95rem;
  background-color: white;
  cursor: pointer;
  margin: 0 0.5rem;
  min-width: 70px;
  box-shadow: 0 1px 2px rgba(0,0,0,0.05);
}

.dataTables_wrapper .dataTables_length select:focus {
  border-color: var(--primary);
  box-shadow: 0 0 0 0.2rem rgba(58, 134, 255, 0.15);
  outline: none;
}

/* Mejorado: Información de paginación */
.dataTables_wrapper .dataTables_info {
  margin-top: 1.25rem;
  padding-top: 0.75rem;
  color: var(--gray);
  font-size: 0.9rem;
  font-weight: 500;
}

/* Mejorado: Controles de paginación */
.dataTables_wrapper .dataTables_paginate {
  margin-top: 1.25rem;
  padding-top: 0.75rem;
}

/* Mejorado: Botones de paginación */
.dataTables_wrapper .dataTables_paginate .paginate_button {
  padding: 0.5rem 0.75rem;
  margin: 0 0.15rem;
  border-radius: 0.375rem;
  border: 1px solid var(--gray-light);
  background-color: white;
  transition: all 0.2s ease;
  font-size: 0.9rem;
  font-weight: 500;
}

.dataTables_wrapper .dataTables_paginate .paginate_button:hover:not(.disabled):not(.current) {
  background: var(--gray-light) !important;
  color: var(--dark) !important;
  border-color: var(--gray-light) !important;
  transform: translateY(-1px);
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.08);
}

/* Mejorado: Botón de página actual */
.dataTables_wrapper .dataTables_paginate .paginate_button.current {
  background: var(--primary) !important;
  color: white !important;
  border-color: var(--primary) !important;
  font-weight: 600;
  box-shadow: 0 2px 4px rgba(58, 134, 255, 0.25);
}

.dataTables_wrapper .dataTables_paginate .paginate_button.current:hover {
  background: #2b78fa !important;
  border-color: #2b78fa !important;
}

/* Mejorado: Botones de paginación deshabilitados */
.dataTables_wrapper .dataTables_paginate .paginate_button.disabled {
  color: var(--gray) !important;
  opacity: 0.5;
  cursor: not-allowed;
}

/* Mejorado: Estado sin registros */
.dataTables_wrapper .dataTables_empty {
  padding: 2rem 1rem;
  text-align: center;
  color: var(--gray);
  font-style: italic;
  font-size: 2rem;
  background-color: rgba(0, 0, 0, 0.02);
}

/* Encabezados de columna */
.table thead th {
  background-color: var(--primary);
  color: var(--light);
  font-weight: bold;
  border-bottom: none;
  padding: 0.85rem 1.25rem;
  font-size: 1rem;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  position: relative;
  transition: background-color 0.2s ease;
  vertical-align: middle;
}

/* Hover en encabezados */
.table thead th:hover {
  background-color: var(--primary-dark);
}

.table thead .sorting_asc:after,
.table thead .sorting_desc:after {
  color: var(--light);
}

/* Mejorado: Celdas de la tabla */
.table td {
  padding: 0.85rem 1.25rem;
  vertical-align: middle;
  border-top: 1px solid var(--gray-light);
  font-size: 0.95rem;
  color: var(--dark);
  line-height: 1.5;
}

/* === RESET de todos los radios en la fila de agrupación === */
.table thead tr.group-header th.shift1,
.table thead tr.group-header th.shift2 {
  border-radius: 0 !important;
}

/* === Sólo la esquina superior IZQUIERDA de “1er Turno” === */
.table thead tr.group-header th.shift1 {
  border-top-left-radius: 0.5rem !important;
}

/* === Sólo la esquina superior DERECHA de “2do Turno” === */
.table thead tr.group-header th.shift2 {
  border-top-right-radius: 0.5rem !important;
}

/* === Redondea la esquina superior IZQUIERDA de “Fecha” === */
/* (la 1ª celda de la 2ª fila de <thead>, justo debajo de group-header) */
.table thead tr.group-header + tr th:first-child {
  border-top-left-radius: 0.5rem !important;
}

/* === Centrado de texto en ambos turnos === */
.table thead tr.group-header th.shift1,
.table thead tr.group-header th.shift2 {
  text-align: center;
  vertical-align: middle;
}

/* 1er Turno: naranja */
.table thead tr.group-header th.shift1 {
  background-color:var(--dark) !important;
  color: #fff;                           
}

/* 2do Turno: morado */
.table thead tr.group-header th.shift2 {
  background-color: var(--gray-dark) !important;
  color: #fff;
}

/* Efecto de procesamiento de datos */
.dataTables_processing {
  background: rgba(255, 255, 255, 0.9);
  border-radius: 0.5rem;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  padding: 1rem;
  color: var(--primary);
  font-weight: 600;
  border-left: 4px solid var(--primary);
}

/* Tooltips para opciones de ordenación */
.table thead th[title]:hover:after {
  content: attr(title);
  position: absolute;
  top: 100%;
  left: 50%;
  transform: translateX(-50%);
  background-color: rgba(0, 0, 0, 0.8);
  color: white;
  padding: 0.5rem 0.75rem;
  border-radius: 0.25rem;
  font-size: 0.8rem;
  z-index: 100;
  white-space: nowrap;
  font-weight: normal;
  text-transform: none;
}

.table-container {
    background: white;
    border-radius: 10px;
    padding: 1.5rem;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
    overflow: auto;
  }

/* Contenedor del dropdown */
.multiselect-container.dropdown-menu {
  border: none;
  box-shadow: 0 .5rem 1rem rgba(0,0,0,0.15);
}

/* Cada ítem */
.multiselect-container .dropdown-item {
  padding: .4rem .75rem;
  transition: background .2s;
}
.multiselect-container .dropdown-item:hover {
  background-color: #f8f9fa;
}

/* Checkbox y label alineados */
.multiselect-container input[type="checkbox"] {
  margin: 0;
  transform: scale(1.1);
}
.multiselect-container label {
  flex: 1;
}

/* Filtro de búsqueda */
.multiselect-filter {
  margin: .5rem .75rem;
}
.multiselect-filter input {
  border-radius: .25rem;
}
.multiselect.dropdown-toggle {
  width: 100%;
  text-overflow: ellipsis;
  white-space: nowrap;
  overflow: hidden;
}
.checked-icon{
  color: var(--primary);
}
.rounded-pill{
  border-radius: 0.5rem !important;
  border-color: var(--gray-light);
  color: var(--dark);
}

/* 1) Contenedor general */
.multiselect-container .dropdown-menu {
  padding: 0.5rem;        /* más espacio alrededor */
}

/* 2) Cada opción */
.multiselect-container .dropdown-item {
  display: flex;
  align-items: center;
  padding: 0.4rem 0.75rem;   /* ajusta a tu gusto */
  border-radius: 0.25rem;
  margin-bottom: 0.25rem;    /* separación entre items */
  transition: background-color 0.15s ease;
}

/* Quita el margin-bottom en el último item */
.multiselect-container .dropdown-item:last-of-type {
  margin-bottom: 0;
}

/* 3) Hover suave */
.multiselect-container .dropdown-item:hover {
  background-color: #f1f1f1;
}

/* 4) Checkbox y label: más espaciado */
.multiselect-container .dropdown-item .form-check-input {
  margin-right: 0.5rem;
}
.multiselect-container .dropdown-item .form-check-label {
  flex-grow: 1;
}

/* 5) “Marcar todo” más destacado */
.multiselect-container .multiselect-all .form-check-label {
  font-weight: 600;
  color: #333;
}

/* 6) Opcional: añade un pequeño sombreado interno */
.multiselect-container .dropdown-item {
  box-shadow: inset 0 0.5px 0 rgba(0,0,0,0.05);
}

      </style>
<style>
        /* ... tus otros estilos ... */

        /* 1. Definimos la animación de rotación nosotros mismos */
        @keyframes forzar-giro-manual {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(359deg); }
        }

        /* 2. Clase maestra para forzar el giro */
        .forzar-spin {
            animation: forzar-giro-manual 1s infinite linear !important;
            display: inline-block !important; /* Vital para que pueda rotar */
            transform-origin: center center !important;
        }
    </style>
</asp:Content>

<asp:Content ID="ContentBody" ContentPlaceHolderID="ContentPlaceHolderMPR" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <!-- Contenedor principal con padding -->
    <div class="col-12">
        <!-- Título de la Página -->
        <div class="row my-4">
            <div class="col-12 text-center">
                <h1 runat="server" id="lblTitulo" class="page-title">Reporte de Produccion</h1>
            </div>
        </div>
        <asp:UpdatePanel ID="upDashboard" runat="server" UpdateMode="Conditional">
          <ContentTemplate>
    <!-- Filtros -->
    <asp:Panel ID="pnlFiltros" runat="server" CssClass="container-fluid mb-4 panel-container">
        <div class="row align-items-end">
            <div class="col-md-3">
                <div class="form-group">
                    <asp:Label runat="server" AssociatedControlID="txtFechaInicio" Text="Fecha Inicial:" CssClass="form-label" />
                    <div class="input-group date">
                        <asp:TextBox ID="txtFechaInicio" runat="server" CssClass="form-control" placeholder="DD/MM/AAAA" />
                        <div class="input-group-append">
                            <span class="input-group-text"><i class="fas fa-calendar-alt"></i></span>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="form-group">
                    <asp:Label runat="server" AssociatedControlID="txtFechaFin" Text="Fecha Final:" CssClass="form-label" />
                    <div class="input-group date">
                        <asp:TextBox ID="txtFechaFin" runat="server" CssClass="form-control" placeholder="DD/MM/AAAA" />
                        <div class="input-group-append">
                            <span class="input-group-text"><i class="fas fa-calendar-alt"></i></span>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-2">
                <div class="form-group">
                  <asp:Label runat="server"
                            AssociatedControlID="lstEstacion"
                            Text="Estaciones:"
                            CssClass="form-label" />
                    <asp:ListBox ID="lstEstacion" runat="server"
                                CssClass="form-control selectpicker"
                                SelectionMode="Multiple"
                                Rows="5"
                                data-container="body"
                                data-live-search="true" />
                </div>
            </div>
            <div class="col-md-2">
                <asp:LinkButton ID="btnFiltrar" runat="server" CssClass="btn btn-primary w-100" OnClick="btnFiltrar_Click">
                    <i class="fas fa-filter"></i> Filtrar
                </asp:LinkButton>
            </div>
        </div>
    </asp:Panel>

        <!-- Campos ocultos para Chart.js -->
        <asp:HiddenField ID="hfChartLabels" runat="server" />
        <asp:HiddenField ID="hfChartValues" runat="server" />

        <div class="row">

 <!-- GridView como DataTable -->
            <div class="col-12">
              <div class="table-container">
<asp:GridView
    ID="gvReporteProduccion"
    runat="server"
    ClientIDMode="Static"
    CssClass="table table-striped table-hover"
    AutoGenerateColumns="false"
    ShowHeaderWhenEmpty="true"
    UseAccessibleHeader="true"
    ShowFooter="true"
    HeaderStyle-HorizontalAlign="Center"
    GridLines="None"
    Style="table-layout: auto;">
  <Columns>
    <asp:BoundField
        DataField="FechaDia"
        HeaderText="Fecha"
        DataFormatString="{0:dd/MM/yyyy}"
        HeaderStyle-Wrap="False"
        HeaderStyle-CssClass="text-nowrap"
        ItemStyle-Wrap="False"
        ItemStyle-CssClass="text-nowrap"
        FooterText="" />

    <asp:BoundField
        DataField="Linea"
        HeaderText="Estación">
      <ItemStyle Wrap="False" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField
        DataField="orden"
        HeaderText="Orden">
      <ItemStyle Wrap="False" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField
        DataField="nParte"
        HeaderText="N° de Parte"
        HeaderStyle-Wrap="False"
        HeaderStyle-CssClass="text-nowrap"
        ItemStyle-Wrap="False"
        ItemStyle-CssClass="text-nowrap" />

    <asp:BoundField
        DataField="ClienteDescripcion"
        HeaderText="Cliente">
      <ItemStyle Wrap="False" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField
        DataField="ProductoPiezasXHora"
        HeaderText="Pz/Hora"
        FooterText="">
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField
        DataField="TotalTurno1"
        HeaderText="Turno 1"
        FooterText="">
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap fw-bold" BackColor="#f0f8ff" />
    </asp:BoundField>

    <asp:BoundField
        DataField="TotalTurno2"
        HeaderText="Turno 2"
        FooterText="">
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap fw-bold" BackColor="#f0f8ff" />
    </asp:BoundField>

    <asp:BoundField
        DataField="TotalImpresiones"
        HeaderText="Total"
        FooterText="">
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

        <asp:BoundField DataField="RegImp_7"  HeaderText="7" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_8"  HeaderText="8" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_9"  HeaderText="9" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_10" HeaderText="10" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_11" HeaderText="11" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_12" HeaderText="12" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_13" HeaderText="13" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_14" HeaderText="14" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_15" HeaderText="15" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_16" HeaderText="16" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_17" HeaderText="17" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_18" HeaderText="18" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_19" HeaderText="19" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_20" HeaderText="20" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_21" HeaderText="21" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_22" HeaderText="22" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_23" HeaderText="23" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_0"  HeaderText="24" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_1"  HeaderText="1" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_2"  HeaderText="2" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_3"  HeaderText="3" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_4"  HeaderText="4" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_5"  HeaderText="5" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>

    <asp:BoundField DataField="RegImp_6"  HeaderText="6" FooterText=""  >
      <HeaderStyle HorizontalAlign="Center" />
      <ItemStyle HorizontalAlign="Center" CssClass="text-nowrap" />
    </asp:BoundField>



  </Columns>
</asp:GridView>

                  </div>
            </div>


      </ContentTemplate>

      <Triggers>
          <asp:AsyncPostBackTrigger ControlID="btnFiltrar" EventName="Click" />
      </Triggers>
  </asp:UpdatePanel>
    </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
  <script type="text/javascript">
    // 0. Arranca al cargar la página y tras cada postback parcial
    document.addEventListener('DOMContentLoaded', initAll);
    if (typeof(Sys) !== 'undefined') {
      Sys.WebForms.PageRequestManager.getInstance().add_endRequest(initAll);
    }

    function initAll() {
      initDataTable();
      initDatePickers();
      bindActions();
      initMultiselect();

      var prm = Sys.WebForms.PageRequestManager.getInstance();
      if (!prm.get_isInAsyncPostBack()) {
          prm.add_beginRequest(onBeginRequest);
          prm.add_endRequest(onEndRequest);
      }

    }

function onBeginRequest(sender, args) {
    var btn = $('#<%= btnFiltrar.ClientID %>');
    
    // 1. Guardamos el texto original
    btn.data('original-text', btn.html()); 

    // 2. Deshabilitamos y cambiamos el HTML
    // IMPORTANTE: Usamos 'forzar-spin' para obligar al navegador a animar el icono
    btn.addClass('disabled')
       .prop('disabled', true)
       .html('<i class="fas fa-circle-notch forzar-spin"></i> Cargando...');
}

function onEndRequest(sender, args) {
    var btn = $('#<%= btnFiltrar.ClientID %>');
    
    // 3. Restauramos el botón a su estado original
    btn.removeClass('disabled')
       .prop('disabled', false)
       .html(btn.data('original-text') || '<i class="fas fa-filter"></i> Filtrar');
}


    // 2. Inicialización de DataTable (date-eu.js ya cargado en MasterPage)
function initDataTable() {
  var selector = '#gvReporteProduccion';
  var table = $(selector);
  if (!table.length || !table.find('thead').length) return;

  // Destruye instancia previa
  if ($.fn.DataTable.isDataTable(table)) {
    table.DataTable().destroy();
  }

  // ——————————————————————————————
// Agregado: función que convierte cadenas con comas o números a float
function toNum(i) {
  if (typeof i === 'string') {
    var v = i.replace(/,/g, '');
    return parseFloat(v) || 0;
  } else if (typeof i === 'number') {
    return i;
  }
  return 0;
}
// ——————————————————————————————


  // Inicializa DataTable con botón Excel y ordenación de fecha
  var dt = table
    .addClass('table-responsive-md')
    .DataTable({
      dom:
        "<'row'<'col-sm-2'B><'col-sm-10'f>>" +
        "<'row'<'col-sm-12'tr>>" +
        "<'row'<'col-sm-5'i><'col-sm-7'p>>",
      buttons: [
        {
          extend: 'excelHtml5',
          text: '<i class="fas fa-file-excel"></i> Exportar a Excel',
          className: 'btn btn-sm btn-success',
          filename: function(){
            var d = new Date(), 
                dd = String(d.getDate()).padStart(2,'0'),
                mm = String(d.getMonth()+1).padStart(2,'0'),
                yyyy = d.getFullYear();
            return 'ReporteProduccion_' + dd + mm + yyyy;
          },
          title: null,
          footer: true,
          exportOptions: { columns: ':visible' },
          autoFilter: true,

      customize: function(xlsx) {
          // Referencias a los XML principales
          var styles = xlsx.xl['styles.xml'];
          var sheet  = xlsx.xl.worksheets['sheet1.xml'];

          // === CONFIGURACIÓN DE COLORES Y ESTILOS ===
          var colors = {
            headerBg:      'FF1F497D',      // Azul corporativo
            headerText:    'FFFFFFFF',      // Blanco
            totalBg:       'FFD3D3D3',      // Gris totales
            totalText:     'FF000000',      // Negro
            alternateRow:  'FFF2F2F2',      // Gris claro filas
            titleBg:       'FF0F3B66',      // Azul título
            titleText:     'FFFFFFFF'       // Blanco título
          };

          // === AUXILIARES ===
          function colToNum(col) {
            var num = 0;
            for (var i = 0; i < col.length; i++) {
              num = num * 26 + (col.charCodeAt(i) - 64);
            }
            return num;
          }
          function numToCol(num) {
            var col = '';
            while (num > 0) {
              num--;
              col = String.fromCharCode(65 + (num % 26)) + col;
              num = Math.floor(num / 26);
            }
            return col;
          }

          // === 1. FILLS (RELLENOS) ===
          var $fills    = $('fills', styles);
          var fillCount = parseInt($fills.attr('count'), 10);

          // [0] Title Fill
          $fills.append('<fill><patternFill patternType="solid"><fgColor rgb="' + colors.titleBg + '"/><bgColor indexed="64"/></patternFill></fill>');
          var titleFillId = fillCount;

          // [1] Header Fill
          $fills.append('<fill><patternFill patternType="solid"><fgColor rgb="' + colors.headerBg + '"/><bgColor indexed="64"/></patternFill></fill>');
          var headerFillId = fillCount + 1;

          // [2] Total Fill
          $fills.append('<fill><patternFill patternType="solid"><fgColor rgb="' + colors.totalBg + '"/><bgColor indexed="64"/></patternFill></fill>');
          var totalFillId = fillCount + 2;

          // [3] Alternate Row Fill
          $fills.append('<fill><patternFill patternType="solid"><fgColor rgb="' + colors.alternateRow + '"/><bgColor indexed="64"/></patternFill></fill>');
          var alternateFillId = fillCount + 3;

          // --- NUEVOS FILLS PARA LÓGICA ---
          // [4] Amarillo (#fff3cd -> FFFFF3CD)
          $fills.append('<fill><patternFill patternType="solid"><fgColor rgb="FFFFF3CD"/><bgColor indexed="64"/></patternFill></fill>');
          var fillYellow = fillCount + 4;

          // [5] Verde (#90EE90 -> FF90EE90)
          $fills.append('<fill><patternFill patternType="solid"><fgColor rgb="FF90EE90"/><bgColor indexed="64"/></patternFill></fill>');
          var fillGreen = fillCount + 5;

          // [6] Rojo (#FFC0CB -> FFFFC0CB)
          $fills.append('<fill><patternFill patternType="solid"><fgColor rgb="FFFFC0CB"/><bgColor indexed="64"/></patternFill></fill>');
          var fillRed = fillCount + 6;

          // Actualizar contador total de fills
          $fills.attr('count', fillCount + 7);


          // === 2. FONTS (FUENTES) ===
          var $fonts    = $('fonts', styles);
          var fontCount = parseInt($fonts.attr('count'), 10);

          // [0] Título (18pt, Bold, White)
          $fonts.append('<font><b/><color rgb="' + colors.titleText + '"/><sz val="18"/><name val="Calibri"/></font>');
          var titleFontId = fontCount;

          // [1] Encabezados (12pt, Bold, White)
          $fonts.append('<font><b/><color rgb="' + colors.headerText + '"/><sz val="12"/><name val="Calibri"/></font>');
          var headerFontId = fontCount + 1;

          // [2] Totales (11pt, Bold, Negro)
          $fonts.append('<font><b/><color rgb="' + colors.totalText + '"/><sz val="11"/><name val="Calibri"/></font>');
          var totalFontId = fontCount + 2;

          // [3] Datos Negrita (10pt, Bold, Negro)
          $fonts.append('<font><b/><color rgb="FF000000"/><sz val="10"/><name val="Calibri"/></font>');
          var dataBoldFontId = fontCount + 3;

          // --- NUEVA FUENTE ---
          // [4] Marrón para el caso Amarillo (#856404 -> FF856404)
          $fonts.append('<font><sz val="10"/><name val="Calibri"/><color rgb="FF856404"/></font>');
          var fontBrown = fontCount + 4;

          // Actualizar contador
          $fonts.attr('count', fontCount + 5);


          // === NUMFMTS ===
          var $numFmts    = $('numFmts', styles);
          if (!$numFmts.length) {
            $numFmts = $('<numFmts count="0"></numFmts>');
            $('styleSheet', styles).prepend($numFmts);
          }
          var numFmtCount = parseInt($numFmts.attr('count'), 10);
          $numFmts.append('<numFmt numFmtId="49" formatCode="@"/>');
          var textFormatId = 49;
          $numFmts.attr('count', numFmtCount + 1);


          // === 3. CELL XFS (ESTILOS COMPUESTOS) ===
          var $xfs    = $('cellXfs', styles);
          var xfCount = parseInt($xfs.attr('count'), 10);

          // [0] Título
          $xfs.append('<xf numFmtId="0" fontId="' + titleFontId + '" fillId="' + titleFillId + '" borderId="0" applyFont="1" applyFill="1" applyAlignment="1"><alignment horizontal="center" vertical="center" wrapText="1"/></xf>');
          var titleStyleId = xfCount;

          // [1] Encabezados
          $xfs.append('<xf numFmtId="0" fontId="' + headerFontId + '" fillId="' + headerFillId + '" borderId="0" applyFont="1" applyFill="1" applyAlignment="1"><alignment horizontal="center" vertical="center" wrapText="1"/></xf>');
          var headerStyleId = xfCount + 1;

          // [2] Totales
          $xfs.append('<xf numFmtId="0" fontId="' + totalFontId + '" fillId="' + totalFillId + '" borderId="0" applyFont="1" applyFill="1" applyAlignment="1"><alignment horizontal="center" vertical="center"/></xf>');
          var totalStyleId = xfCount + 2;

          // [3] Centrado (Default)
          $xfs.append('<xf numFmtId="0" fontId="0" fillId="0" borderId="0" applyAlignment="1"><alignment horizontal="center" vertical="center"/></xf>');
          var centerStyleId = xfCount + 3;

          // [4] Izquierda
          $xfs.append('<xf numFmtId="0" fontId="0" fillId="0" borderId="0" applyAlignment="1"><alignment horizontal="left" vertical="center"/></xf>');
          var leftStyleId = xfCount + 4;

          // [5] Texto Izquierda
          $xfs.append('<xf numFmtId="' + textFormatId + '" fontId="0" fillId="0" borderId="0" applyAlignment="1" applyNumberFormat="1"><alignment horizontal="left" vertical="center"/></xf>');
          var leftTextStyleId = xfCount + 5;

          // [6] Alterno Centrado
          $xfs.append('<xf numFmtId="0" fontId="0" fillId="' + alternateFillId + '" borderId="0" applyFill="1" applyAlignment="1"><alignment horizontal="center" vertical="center"/></xf>');
          var alternateStyleId = xfCount + 6;

          // [7] Alterno Izquierda
          $xfs.append('<xf numFmtId="0" fontId="0" fillId="' + alternateFillId + '" borderId="0" applyFill="1" applyAlignment="1"><alignment horizontal="left" vertical="center"/></xf>');
          var alternateLeftStyleId = xfCount + 7;

          // [8] Alterno Texto
          $xfs.append('<xf numFmtId="' + textFormatId + '" fontId="0" fillId="' + alternateFillId + '" borderId="0" applyFill="1" applyAlignment="1" applyNumberFormat="1"><alignment horizontal="left" vertical="center"/></xf>');
          var alternateLeftTextStyleId = xfCount + 8;

          // --- NUEVOS ESTILOS LÓGICOS ---
          
          // [9] AMARILLO (Sin Meta): Texto Marrón + Fondo Amarillo
          $xfs.append('<xf numFmtId="0" fontId="' + fontBrown + '" fillId="' + fillYellow + '" borderId="0" applyFont="1" applyFill="1" applyAlignment="1"><alignment horizontal="center" vertical="center"/></xf>');
          var styleYellow = xfCount + 9;

          // [10] VERDE (Cumple): Texto Negro (0) + Fondo Verde
          $xfs.append('<xf numFmtId="0" fontId="0" fillId="' + fillGreen + '" borderId="0" applyFont="1" applyFill="1" applyAlignment="1"><alignment horizontal="center" vertical="center"/></xf>');
          var styleGreen = xfCount + 10;

          // [11] ROJO (No Cumple): Texto Negro (0) + Fondo Rojo
          $xfs.append('<xf numFmtId="0" fontId="0" fillId="' + fillRed + '" borderId="0" applyFont="1" applyFill="1" applyAlignment="1"><alignment horizontal="center" vertical="center"/></xf>');
          var styleRed = xfCount + 11;

          // [12] CLEAN (Cero con Meta): Texto Negro (0) + Fondo Default/Blanco (0)
          // Usamos fillId="0" para que sea transparente/blanco
          $xfs.append('<xf numFmtId="0" fontId="0" fillId="0" borderId="0" applyFont="1" applyAlignment="1"><alignment horizontal="center" vertical="center"/></xf>');
          var styleClean = xfCount + 12;

          // Actualizar contador Xfs
          $xfs.attr('count', xfCount + 13);


          // === INSERTAR TÍTULOS Y CABECERAS ===
          var $sheetData = $('sheetData', sheet);
          var $rows      = $sheetData.find('row');
          var numCols    = $rows.first().find('c').length;
          var lastCol    = numToCol(numCols);

          var titleRowsHtml = '';
          // Fila 1 Vacía
          titleRowsHtml += '<row r="1" spans="1:' + numCols + '">';
          for (var col = 1; col <= numCols; col++) titleRowsHtml += '<c r="' + numToCol(col) + '1" s="' + titleStyleId + '"/>';
          titleRowsHtml += '</row>';

          // Fila 2 Título
          titleRowsHtml += '<row r="2" spans="1:' + numCols + '"><c r="A2" s="' + titleStyleId + '" t="inlineStr"><is><t>REPORTE DE PRODUCCIÓN</t></is></c>';
          for (var col = 2; col <= numCols; col++) titleRowsHtml += '<c r="' + numToCol(col) + '2" s="' + titleStyleId + '"/>';
          titleRowsHtml += '</row>';

          // Fila 3 Vacía
          titleRowsHtml += '<row r="3" spans="1:' + numCols + '">';
          for (var col = 1; col <= numCols; col++) titleRowsHtml += '<c r="' + numToCol(col) + '3" s="' + titleStyleId + '"/>';
          titleRowsHtml += '</row>';

          // Fila 4 Turnos
          titleRowsHtml += '<row r="4" spans="1:' + numCols + '">';
          for (var col = 1; col <= 7; col++) titleRowsHtml += '<c r="' + numToCol(col) + '4"/>'; // Vacías A-G
          titleRowsHtml += '<c r="H4" s="' + headerStyleId + '" t="inlineStr"><is><t>1ER TURNO</t></is></c>';
          for (var col = 9; col <= 19; col++) titleRowsHtml += '<c r="' + numToCol(col) + '4"/>';
          titleRowsHtml += '<c r="T4" s="' + headerStyleId + '" t="inlineStr"><is><t>2DO TURNO</t></is></c>';
          for (var col = 21; col <= numCols; col++) titleRowsHtml += '<c r="' + numToCol(col) + '4"/>';
          titleRowsHtml += '</row>';

          // Desplazar filas
          $rows.each(function(index) {
              var newRowNum = index + 5;
              $(this).attr('r', newRowNum);
              $(this).find('c').each(function() {
                  var oldRef = $(this).attr('r'), col = oldRef.replace(/\d+/, ''), newRef = col + newRowNum;
                  $(this).attr('r', newRef);
              });
          });
          $sheetData.prepend(titleRowsHtml);

          // === APLICAR ESTILOS A FILAS ===
          var $allRows = $sheetData.find('row');
          
          // Encabezados (Ahora fila index 4)
          $allRows.eq(4).find('c').attr('s', headerStyleId);

          var colA       = colToNum('A');
          var minColBE   = colToNum('B');
          var maxColBE   = colToNum('E');
          var minNumCol  = colToNum('G'); // Sumas desde Turno 1
          var minHourCol = colToNum('J'); // Horas desde J
          var maxHourCol = colToNum(lastCol);

          // Datos
          for (var i = 5; i < $allRows.length - 1; i++) {
              var $row = $allRows.eq(i);
              var isAlternate = (i - 5) % 2 === 1;

              $row.find('c').each(function() {
                  var ref = this.getAttribute('r');
                  var col = ref.replace(/\d+/, '');
                  var colNum = colToNum(col);

                  if (colNum === colA) {
                      $(this).attr('s', isAlternate ? alternateLeftStyleId : leftStyleId);
                  } else if (colNum >= minColBE && colNum <= maxColBE) {
                      $(this).attr('s', isAlternate ? alternateLeftTextStyleId : leftTextStyleId);
                  } else if (colNum >= minNumCol) {
                      $(this).attr('s', isAlternate ? alternateStyleId : centerStyleId);
                  } else {
                      $(this).attr('s', centerStyleId);
                  }
              });
          }
          // Totales
          $allRows.last().find('c').attr('s', totalStyleId);

          // === 4. LÓGICA DE COLOREADO (JERARQUÍA EXACTA) ===
          for (var i = 5; i < $allRows.length - 1; i++) {
              var $row = $allRows.eq(i);
              var rowNum = parseInt($row.attr('r'), 10);
              var pzVal = parseFloat($row.find('c[r="F' + rowNum + '"] v').text()) || 0;

              for (var col = minHourCol; col <= maxHourCol; col++) {
                  var letter = numToCol(col);
                  var $cell  = $row.find('c[r="' + letter + rowNum + '"]');
                  var cellVal = parseFloat($cell.find('v').text()) || 0;

                  // Prioridad 1: No hay Meta -> Amarillo
                  if (pzVal === 0) {
                      $cell.attr('s', styleYellow);
                  } 
                  // Prioridad 2: Sí hay meta, valor 0 -> Clean (Transparente)
                  else if (cellVal === 0) {
                      $cell.attr('s', styleClean);
                  } 
                  // Prioridad 3: Cumplió -> Verde
                  else if (cellVal >= pzVal) {
                      $cell.attr('s', styleGreen);
                  } 
                  // Prioridad 4: No Cumplió -> Rojo
                  else {
                      $cell.attr('s', styleRed);
                  }
              }
          }

          // === MERGE Y AUTO FILTER ===
          var $worksheet  = $('worksheet', sheet);
          var $mergeCells = $worksheet.find('mergeCells');
          if (!$mergeCells.length) { $mergeCells = $('<mergeCells count="0"></mergeCells>'); $worksheet.append($mergeCells); }
          var mergeCount = parseInt($mergeCells.attr('count'), 10) || 0;

          $mergeCells.append('<mergeCell ref="A2:' + lastCol + '2"/>'); mergeCount++;
          $mergeCells.append('<mergeCell ref="H4:S4"/>'); mergeCount++;
          $mergeCells.append('<mergeCell ref="T4:' + lastCol + '4"/>'); mergeCount++;
          $mergeCells.attr('count', mergeCount);

          var totalRowIndex = $allRows.length;
          var dataEndRow    = totalRowIndex - 1;
          var filterRef     = 'A5:' + lastCol + dataEndRow;
          var $autoFilter   = $worksheet.find('autoFilter');
          if ($autoFilter.length) { $autoFilter.attr('ref', filterRef); } else { $worksheet.append('<autoFilter ref="' + filterRef + '"/>'); }

          // === SUBTOTALES ===
          function createSubtotalFormula(colLetter, startRow, endRow) { return 'SUBTOTAL(109,' + colLetter + startRow + ':' + colLetter + endRow + ')'; }
          var $totalRow = $allRows.last();
          $totalRow.find('c').each(function() {
              var ref = this.getAttribute('r'), col = ref.replace(/\d+/, ''), colNum = colToNum(col);
              
              if (colNum >= minNumCol) {
                  var formula = createSubtotalFormula(col, '6', dataEndRow);
                  $(this).empty().append('<f>' + formula + '</f>').attr('s', totalStyleId);
              } else if (colNum === colA) {
                  $(this).empty().attr('s', totalStyleId).attr('t', 'inlineStr').append('<is><t>TOTALES:</t></is>');
              } else {
                  $(this).empty().attr('s', totalStyleId);
              }
          });

          // === ANCHOS ===
          function calculateTextWidth(text) {
              var base=1.2, pad=3, norm=text.replace(/[A-Z]/g,'').length, upper=(text.match(/[A-Z]/g)||[]).length, nums=(text.match(/[0-9]/g)||[]).length, space=(text.match(/ /g)||[]).length;
              return norm*base + upper*base*1.3 + nums*base*0.9 + space*base*0.7 + pad;
          }
          function calculateColumnWidth(colIndex, sheet) {
              var maxWidth = 10;
              var $colCells = $('sheetData row', sheet).find('c[r^="' + numToCol(colIndex) + '"]');
              $colCells.each(function() {
                  var cellValue = '', $v=$(this).find('v'), $t=$(this).find('t'), $is=$(this).find('is t');
                  if ($v.length) cellValue = $v.text(); else if ($t.length) cellValue = $t.text(); else if ($is.length) cellValue = $is.text();
                  if (cellValue) { var est = calculateTextWidth(cellValue); maxWidth = Math.max(maxWidth, est); }
              });
              var limits = { 1: {min:9,max:11}, 2: {min:15,max:20}, 3: {min:9,max:11}, 4: {min:10,max:18}, 5: {min:10,max:12} };
              var lims = limits[colIndex] || { min:5, max:10 };
              return Math.max(lims.min, Math.min(maxWidth, lims.max));
          }

          var $cols = $('cols', $worksheet);
          if (!$cols.length) { $cols = $('<cols></cols>'); $worksheet.prepend($cols); }
          $cols.empty();

          for (var c = 1; c <= 5; c++) {
              var w = calculateColumnWidth(c, sheet);
              $cols.append('<col min="' + c + '" max="' + c + '" width="' + w + '" customWidth="1"/>');
          }
          $cols.append('<col min="6" max="7" width="12" customWidth="1"/>');
          for (var c = 10; c <= numCols; c++) {
              $cols.append('<col min="' + c + '" max="' + c + '" width="9" customWidth="1"/>');
          }

          // === SETUP PÁGINA ===
          var $sheetFormatPr = $('sheetFormatPr', $worksheet);
          if (!$sheetFormatPr.length) { $worksheet.prepend($('<sheetFormatPr/>')); }
          var $pageSetup = $('pageSetup', $worksheet);
          if (!$pageSetup.length) { $worksheet.append($('<pageSetup/>')); }
          $pageSetup.attr({ paperSize:'9', orientation:'landscape', horizontalDpi:'300', verticalDpi:'300', fitToWidth:'1', fitToHeight:'0' });
          var $pageMargins = $('pageMargins', $worksheet);
          if (!$pageMargins.length) { $worksheet.append($('<pageMargins/>')); }
          $pageMargins.attr({ left:'0.7', right:'0.7', top:'0.75', bottom:'0.75', header:'0.3', footer:'0.3' });
      }
              }
      ],
      language: {
        url: 'https://cdn.datatables.net/plug-ins/1.13.6/i18n/es-ES.json',
        lengthMenu: "Mostrar _MENU_ registros",
        zeroRecords: "No se encontraron resultados",
        info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
        infoEmpty: "Mostrando 0 registros",
        infoFiltered: "(filtrado de _MAX_ registros totales)",
        search: "Buscar:",
        processing: '<i class="fas fa-sync fa-spin mr-2"></i>Procesando...',
        paginate: {
          first: '<i class="fas fa-angle-double-left"></i>',
          previous: '<i class="fas fa-angle-left"></i>',
          next: '<i class="fas fa-angle-right"></i>',
          last: '<i class="fas fa-angle-double-right"></i>'
        }
      },
      lengthChange: false,
      paging: false, 
      responsive: true,
      stateSave: true,
      stateDuration: 86400,
      stateLoadParams: function(settings, data) {
        data.search.search = '';
      },
      processing: true,
columnDefs: [
  // Mantén tu definición para la fecha (índice 0)
  { type: 'date-eu', targets: 0 },

  // Sólo las columnas de horas: índices 7,8,9,… hasta 30 (0-based).
  {
    targets: Array.from({ length: 24 }, (_, i) => 9 + i),
createdCell: function(td, cellData, rowData, rowIndex, colIndex) {
    // rowData[5] es "PZ/HORA"
    var pzHora = parseFloat((rowData[5] + '').replace(/,/g, '')) || 0;
    var horaVal = parseFloat((cellData + '').replace(/,/g, '')) || 0;

    if (pzHora === 0) {
        // PRIORIDAD 1: No hay Meta configurada -> AMARILLO
        // Esto "gana" aunque el valor sea 0.
        $(td).css({
            'background-color': '#fff3cd',
            'color': '#856404'
        });
    } 
    else if (horaVal === 0) {
        // PRIORIDAD 2: Sí hay meta, pero el valor es 0 -> ATENUAR
        // Esto evita que se ponga rojo; se verá "limpio"
        
        $(td).css('background-color', 'transparent'); 
    } 
    else if (horaVal >= pzHora) {
        // PRIORIDAD 3: Cumplió la meta -> VERDE
        $(td).css({
            'background-color': '#90EE90',
            'color': '#000000'
        });
    } 
    else {
        // PRIORIDAD 4: No cumplió la meta -> ROJO
        $(td).css({
            'background-color': '#FFC0CB',
            'color': '#000000'
        });
    }
}
  }
],

footerCallback: function(row, data, start, end, display) {
  var api = this.api();
  $(api.table().footer()).find('td').css('text-align', 'center');

  // Función auxiliar para convertir a número
  var toNum = function(i) {
    var v = (typeof i === 'string') ? i.replace(/,/g, '') : i;
    return parseFloat(v) || 0;
  };

  // Etiqueta de Totales
  $(api.column(0).footer()).addClass('fw-bold').text('TOTALES:');

  // --- CORRECCIÓN DE ÍNDICES AQUÍ ---

  // 2. Total Turno 1 (Índice 6)
  var t1 = api.column(6, { search: 'applied' }).data().reduce((a, b) => toNum(a) + toNum(b), 0);
  $(api.column(6).footer()).addClass('fw-bold').text(t1.toLocaleString());

  // 3. Total Turno 2 (Índice 7)
  var t2 = api.column(7, { search: 'applied' }).data().reduce((a, b) => toNum(a) + toNum(b), 0);
  $(api.column(7).footer()).addClass('fw-bold').text(t2.toLocaleString());

  // 4. Total General (Índice 8) - ¡Asegúrate que este diga 8!
  var totalImpr = api.column(8, { search: 'applied' }).data().reduce((a, b) => toNum(a) + toNum(b), 0);
  $(api.column(8).footer()).addClass('fw-bold').text(totalImpr.toLocaleString());

  // 5. Horas (Del índice 9 en adelante)
  for (var h = 0; h < 24; h++) {
    var idx = 9 + h; // Ajustado para empezar después de las columnas nuevas
    var sumH = api.column(idx, { search: 'applied' }).data().reduce((a, b) => toNum(a) + toNum(b), 0);
    $(api.column(idx).footer()).addClass('fw-bold').text(sumH.toLocaleString());
  }
},

// Dentro de tu configuración de DataTable:
initComplete: function() {
  var api = this.api();
  var info = api.page.info();
  var btnContainer = table.closest('.dataTables_wrapper').find('.dt-buttons');

  // 1) Mostrar/ocultar botones si no hay datos
  btnContainer.toggle(info.recordsDisplay > 0);

  // 2) Columnas fijas y turnos
  var fixedCols  = 9;                       // Fecha, Estación, Orden, N° Parte, Cliente, Total
  var turno1Cols = 12;                      // Horas 7–18
  var totalCols  = api.columns().count();   // Total columnas
  var turno2Cols = totalCols - fixedCols - turno1Cols; // Horas 19–23 + 0–6

  // 3) Inserta la fila de agrupación SOLO para los turnos
  $(api.table().header()).prepend(
    '<tr class="group-header">' +
      // placeholder invisible para las 6 primeras columnas
      '<th colspan="' + fixedCols + '" style="background:transparent;border:none;padding:0"></th>' +
      // 1er Turno
      '<th colspan="' + turno1Cols + '" class="shift1">1er Turno</th>' +
      // 2do Turno
      '<th colspan="' + turno2Cols + '" class="shift2">2do Turno</th>' +
    '</tr>'
  );

  // 4) Tus estilos Bootstrap y tooltips siguen igual
  $('.dataTables_length select').addClass('form-select form-select-sm');
  $('.dataTables_filter input').addClass('form-control form-control-sm');
  $('.dataTables_filter label').prepend(
    '<i class="fas fa-search mr-2" ' +
      'style="color: var(--primary);margin-right:.5rem;"></i>'
  );
  $('.dataTables_length label').prepend(
    '<i class="fas fa-list-ol mr-2" ' +
      'style="color: var(--primary);margin-right:.5rem;"></i>'
  );
  table.find('thead th')
       .filter('.sorting, .sorting_asc, .sorting_desc')
       .attr('title', 'Haga clic para ordenar');
},

      drawCallback: function() {
        var api = this.api();
        $('.dataTables_paginate .paginate_button').addClass('btn btn-sm');
        var btnContainer = table.closest('.dataTables_wrapper').find('.dt-buttons');
        var info = api.page.info();
        btnContainer.toggle(info.recordsDisplay > 0);
      }
    });

  // Guarda la instancia global
  window.datatableInstance = dt;
}

// 3. Inicialización de los datepickers con botón “Hoy”
    function initDatePickers() {
      var opts = {
        format: 'dd/mm/yyyy',
        language: 'es',
        autoclose: true,
        todayHighlight: true,
        todayBtn: 'linked',
        clearBtn: false,
        orientation: 'bottom auto',
        forceParse: false,
        disableTouchKeyboard: true
      };
      $('.input-group.date')
        .datepicker('destroy')
        .datepicker(opts)
        .datepicker('hide');
      $('.input-group.date .input-group-text')
        .off('click')
        .on('click', function(e) {
          e.preventDefault();
          $(this).closest('.input-group.date').datepicker('show');
        });
    }

    // 4. Bind de Filtrar / Limpiar
    function bindActions() {
      $('#<%= btnFiltrar.ClientID %>')
        .off('click')
        .on('click', function(e) {
          e.preventDefault();
          __doPostBack('<%= btnFiltrar.UniqueID %>', '');
        });

    }

function initMultiselect() {
  var listBox = $('#<%= lstEstacion.ClientID %>');

  // Destruye instancia previa si existe
  if (listBox.data('multiselect')) {
    listBox.multiselect('destroy');
  }

  // ¿No hay opciones?
  var noData = listBox.find('option').length === 0;
  if (noData) {
    // 1) Insertamos una opción disabled
    listBox.append('<option disabled>Sin datos</option>');
    // 2) Marcamos el select como disabled
    listBox.prop('disabled', true);
  }

  // Inicializamos el multiselect
  listBox.multiselect({
    includeSelectAllOption: !noData,           // ocultar “Marcar todo” si no hay datos
    enableFiltering: !noData,                  // desactivar búsqueda si no hay datos
    enableCaseInsensitiveFiltering: true,
    filterBehavior: 'text',
    buttonWidth: '100%',
    buttonClass: 'btn btn-outline-primary btn-sm rounded-pill text-start',
    maxHeight: 500,
    nonSelectedText: noData ? 'Sin datos' : 'Seleccione',
    allSelectedText: 'Todas',
    selectAllText: 'Marcar todo',
    nSelectedText: ' estaciones marcadas',
    filterPlaceholder: 'Buscar…',
    dropRight: false,
    templates: {
      button:
        '<button type="button" class="multiselect dropdown-toggle btn btn-outline-primary btn-sm rounded-pill text-start" ' +
        'data-bs-toggle="dropdown" aria-expanded="false">' +
          '<span class="multiselect-selected-text"></span>' +
          '<i class="fas fa-chevron-down float-end"></i>' +
        '</button>',
      ul: '<ul class="multiselect-container dropdown-menu rounded shadow-sm p-2"></ul>'
    }
  });

  // 3) Si no hay datos, deshabilitamos la interacción
  if (noData) {
    listBox.multiselect('disable');
  }
}

  </script>
</asp:Content>
