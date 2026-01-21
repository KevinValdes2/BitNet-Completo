<%@ Page Title="" Language="C#" MasterPageFile="~/Reporteo/Reporteo.master" AutoEventWireup="true" CodeFile="DashboardOrdenes.aspx.cs" Inherits="DashboardOrdenes" %>

<asp:Content ID="ContentStyles" ContentPlaceHolderID="StylesPlaceHolder" runat="server">
    <style>
/* === VARIABLES Y CONFIGURACIÓN GENERAL === */
:root {
  --primary:     #3a86ff;
  --info:        #4cc9f0;
  --success:     #2dc653;
  --danger:      #e63946;
  --warning:     #ffc300;
  --light:       #f8f9fa;
  --dark:        #212529;
  --gray:        #6c757d;
  --gray-light:  #e9ecef;
  --gray-dark:   #343a40;
  --border:      #dee2e6;
  --shadow:      rgba(0, 0, 0, 0.1);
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

/* === STATUS CARDS === */
.status-card {
  border-radius: 0.75rem;
  padding: 1.5rem;
  height: 100%;
  display: flex;
  align-items: center;
  position: relative;
  overflow: hidden;
  cursor: pointer;
  transition: all 0.3s cubic-bezier(0.175, 0.885, 0.32, 1.275);
  box-shadow: 0 0.25rem 0.75rem var(--shadow);
  transform: translateY(0);
  opacity: 0; /* Comenzar invisible para animación al cargar */
}

/* @keyframes pulse {
  0% { transform: scale(1); }
  50% { transform: scale(1.05); }
  100% { transform: scale(1); }
} */

.status-card:active {
  transform: scale(0.98);
}

/* .status-card.selected {
  animation: pulse 1.5s ease infinite;
} */

.status-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 0.5rem 1rem var(--shadow);
}

.status-card.selected {
  transform: translateY(-5px);
  box-shadow: 0 0.75rem 1.5rem rgba(0, 0, 0, 0.15);
  border: 2px solid white;
  position: relative;
}

.status-card.selected::after {
  content: '\f00c'; /* Checkmark icon from Font Awesome */
  font-family: 'Font Awesome 5 Free';
  font-weight: 900;
  position: absolute;
  top: 10px;
  right: 10px;
  background-color: white;
  color: var(--dark);
  border-radius: 50%;
  width: 24px;
  height: 24px;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
  z-index: 10;
  box-shadow: 0 2px 5px rgba(0, 0, 0, 0.2);
}

.status-card.dimmed {
  opacity: 0.45;
  filter: grayscale(70%);
}

.status-card::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 100%;
  background: linear-gradient(135deg, rgba(255,255,255,0.2) 0%, rgba(255,255,255,0) 100%);
  z-index: 1;
}

/* Colores de fondo según estado */
.status-card.released { background-color: var(--primary); }
.status-card.active   { background-color: var(--info); }
.status-card.completed{ background-color: var(--success); }
.status-card.partial  { background-color: var(--warning); }
.status-card.close    { background-color: var(--danger); }

/* Contenido de las tarjetas de estado */
.status-card .status-content {
  display: flex;
  flex-direction: row;
  justify-content: flex-start; /* Cambio: alinea elementos al inicio */
  align-items: center;
  z-index: 2;
  width: 100%;
  gap: 0.75rem; /* Espacio uniforme entre elementos */
}

.status-card .status-icon {
  font-size: 2.5rem;
  color: white;
  opacity: 0.9;
  flex-shrink: 0;
  margin: 0; /* Elimina margen para mayor compactación */
}

.status-card .status-number {
  font-size: 2.5rem;
  font-weight: 700;
  line-height: 1;
  color: white;
  flex-shrink: 0;
  margin: 0; /* Elimina margen para mayor compactación */
}

.status-card .status-text {
  color: white;
  font-weight: 600;
  font-size: 1rem;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  margin: 0; /* Elimina margen para mayor compactación */
}

/* Media query para pantallas pequeñas */
@media (max-width: 768px) {
  .status-card .status-content {
    flex-direction: column;
    text-align: center;
    gap: 0.5rem;
  }
  
  .status-card .status-icon,
  .status-card .status-number,
  .status-card .status-text {
    margin: 0;
    text-align: center;
  }
}

/* === FILTROS === */
.filtros-container {
  background-color: white;
  border-radius: 0.75rem;
  box-shadow: 0 0.25rem 0.75rem var(--shadow);
  padding: 1.5rem;
  margin-bottom: 2rem;
  border: none;
}

.filtros-container .form-label {
  font-weight: 600;
  color: var(--gray-dark);
  margin-bottom: 0.5rem;
  font-size: 1rem;
  font-weight: bold;
}

.filtros-container .form-control {
  border-radius: 0.5rem;
  border: 1px solid var(--gray-light);
  padding: 0.625rem 1rem;
  font-size: 0.95rem;
}

.filtros-container .form-control:focus {
  border-color: var(--primary);
  box-shadow: 0 0 0 0.25rem rgba(13, 110, 253, 0.15);
}

/* === BOTONES === */
.btn {
  font-weight: 500;
  padding: 0.6rem 1.25rem;
  border-radius: 0.5rem;
  font-size: 0.95rem;
  transition: all 0.2s ease;
  box-shadow: 0 0.125rem 0.25rem rgba(0, 0, 0, 0.08);
}

.btn-primary {
  background-color: var(--primary);
  border-color: var(--primary);
}

.btn-primary:hover {
  background-color: #2b78fa;
  border-color: #2b78fa;
  transform: translateY(-2px);
  box-shadow: 0 0.25rem 0.5rem rgba(13, 110, 253, 0.2);
}

.btn-secondary {
  background-color: var(--gray);
  border-color: var(--gray);
}

.btn-secondary:hover {
  background-color: #5a6268;
  border-color: #5a6268;
  transform: translateY(-2px);
  box-shadow: 0 0.25rem 0.5rem rgba(108, 117, 125, 0.2);
}

.btn-success {
  background-color: var(--success);
  border-color: var(--success);
}

.btn-success:hover {
  background-color: #27ae60;
  border-color: #27ae60;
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
  font-size: 0.95rem;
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
  font-size: 1rem;
  background-color: rgba(0, 0, 0, 0.02);
}

/* Tablas */
.table {
  border-collapse: separate;
  border-spacing: 0;
  width: 100%;
  border-radius: 0.5rem;
  overflow: hidden;
  margin-bottom: 0;
}

/* Mejorado: Encabezados de columna */
.table thead th {
  background-color: var(--gray-light);
  color: var(--gray-dark);
  font-weight: 600;
  border-bottom: none;
  padding: 0.85rem 1.25rem;
  font-size: 0.9rem;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  position: relative;
  transition: background-color 0.2s ease;
  vertical-align: middle;
}

/* Mejorado: Hover en encabezados */
.table thead th:hover {
  background-color: #dee2e6;
}

/* Mejorado: Iconos de ordenación en encabezados */
.table thead .sorting:after,
.table thead .sorting_asc:after,
.table thead .sorting_desc:after {
  position: absolute;
  right: 8px;
  top: 50%;
  transform: translateY(-50%);
  font-size: 0.8rem;
  opacity: 0.5;
}

.table thead .sorting_asc:after,
.table thead .sorting_desc:after {
  opacity: 1;
  color: var(--primary);
}

/* Mejorado: Filas de la tabla */
.table tbody tr {
  transition: all 0.15s ease;
  background-color: white;
}

.table tbody tr:hover {
  background-color: rgba(58, 134, 255, 0.05);
  transform: translateY(-1px);
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.05);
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

/* Mejorado: Filas alternadas (cebra) */
.table-striped tbody tr:nth-of-type(odd) {
  background-color: rgba(0, 0, 0, 0.01);
}

/* Mejorado: Bordes redondeados en las esquinas de la tabla */
.table thead tr:first-child th:first-child {
  border-top-left-radius: 0.5rem;
}

.table thead tr:first-child th:last-child {
  border-top-right-radius: 0.5rem;
}

.table tbody tr:last-child td:first-child {
  border-bottom-left-radius: 0.5rem;
}

.table tbody tr:last-child td:last-child {
  border-bottom-right-radius: 0.5rem;
}

/* Nuevo: Efecto de procesamiento de datos */
.dataTables_processing {
  background: rgba(255, 255, 255, 0.9);
  border-radius: 0.5rem;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  padding: 1rem;
  color: var(--primary);
  font-weight: 600;
  border-left: 4px solid var(--primary);
}

/* Nuevo: Tooltips para opciones de ordenación */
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

/* === MEDIA QUERIES RESPONSIVE === */
@media (max-width: 992px) {
  .status-card {
    margin-bottom: 1rem;
  }
  
  .status-card .status-icon {
    font-size: 2rem;
  }
  
  .status-card .status-number {
    font-size: 2rem;
  }
  
  .chart-container {
    height: 300px;
  }
  
  /* Mejorado: DataTables en dispositivos medianos */
  .dataTables_wrapper .dataTables_length,
  .dataTables_wrapper .dataTables_filter {
    text-align: left;
    margin-bottom: 1rem;
  }
  
  .dataTables_wrapper .dataTables_filter input {
    width: 100%;
    max-width: 250px;
  }
}

/* Nuevo: Tema oscuro para DataTables (opcional) */
.dark-mode .dataTables_wrapper .dataTables_length,
.dark-mode .dataTables_wrapper .dataTables_filter,
.dark-mode .dataTables_wrapper .dataTables_info {
  color: #e9ecef;
}

.dark-mode .dataTables_wrapper .dataTables_length select,
.dark-mode .dataTables_wrapper .dataTables_filter input {
  background-color: #343a40;
  color: #e9ecef;
  border-color: #495057;
}

.dark-mode .table {
  color: #e9ecef;
}

.dark-mode .table thead th {
  background-color: #343a40;
  color: #e9ecef;
}

.dark-mode .table tbody tr {
  background-color: #212529;
}

.dark-mode .table td {
  border-top: 1px solid #495057;
}

.dark-mode .table-striped tbody tr:nth-of-type(odd) {
  background-color: #2c3034;
}

.dark-mode .dataTables_wrapper .dataTables_paginate .paginate_button {
  background-color: #343a40;
  border-color: #495057;
  color: #e9ecef !important;
}

.dark-mode .dataTables_wrapper .dataTables_paginate .paginate_button.current,
.dark-mode .dataTables_wrapper .dataTables_paginate .paginate_button.current:hover {
  background: var(--primary) !important;
  color: white !important;
  border-color: var(--primary) !important;
}

.dark-mode .dataTables_wrapper .dataTables_paginate .paginate_button:hover {
  background: #495057 !important;
  color: white !important;
  border-color: #6c757d !important;
}

/* Badges para la columna Estado */
.badge {
  display: inline-block;
  padding: 0.35em 0.65em;
  font-size: 0.85rem;
  font-weight: 600;
  /* text-transform: uppercase; */
  border-radius: 0.5rem;
  line-height: 1;
}
.badge-released  { background-color: var(--primary);   color: #fff; }
.badge-active    { background-color: var(--info);      color: #fff; }
.badge-completed { background-color: var(--success);   color: #fff; }
.badge-partial   { background-color: var(--warning);   color: #212529; }
.badge-close     { background-color: var(--danger);    color: #fff; }
.badge-secondary { background-color: var(--dark);      color: #fff; }

      </style>
      
      
</asp:Content>

<asp:Content ID="ContentBody" ContentPlaceHolderID="ContentPlaceHolderMPR" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <!-- Contenedor principal con padding -->
    <div class="col-10">
        <!-- Título de la Página -->
        <div class="row my-4">
            <div class="col-12 text-center">
                <h1 runat="server" id="lblTitulo" class="page-title">Reporte de Órdenes</h1>
            </div>
        </div>
        <asp:UpdatePanel ID="upDashboard" runat="server" UpdateMode="Conditional">
          <ContentTemplate>
    <!-- Filtros -->
    <asp:Panel ID="pnlFiltros" runat="server" CssClass="container-fluid mb-4 filtros-container">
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
                      <asp:Label runat="server" AssociatedControlID="ddlPlanta" Text="Planta:" CssClass="form-label" />
                      <asp:DropDownList ID="ddlPlanta" runat="server" CssClass="form-control" />
                </div>
            </div>
            <div class="col-md-2">
                <asp:LinkButton ID="btnFiltrar" runat="server" CssClass="btn btn-primary w-100" OnClick="btnFiltrar_Click">
                    <i class="fas fa-filter"></i> Filtrar
                </asp:LinkButton>
            </div>
            <div class="col-md-2">
                <asp:LinkButton ID="btnHistorial" runat="server" CssClass="btn btn-secondary w-100" OnClick="btnHistorial_Click">
                    <i class="fas fa-globe-americas"></i> Historico Global
                </asp:LinkButton>
            </div>
        </div>
    </asp:Panel>

        <!-- Campos ocultos para Chart.js -->
        <asp:HiddenField ID="hfChartLabels" runat="server" />
        <asp:HiddenField ID="hfChartValues" runat="server" />
        
        <!-- Cards de estado -->
        <div class="row mt-4">
          <!-- Released -->
          <div class="col-12 col-sm-6 col-lg mb-3">
              <div class="status-card released" data-status="Released" title="Haga clic para filtrar por estado Released">
                  <div class="status-content">
                      <div class="status-icon">
                          <i class="fas fa-file-export"></i>
                      </div>
                      <div class="status-number">
                          <asp:Literal ID="lblReleasedCount" runat="server" />
                      </div>
                      <div class="status-text">Released</div>
                  </div>
              </div>
          </div>
          
          <!-- Active -->
          <div class="col-12 col-sm-6 col-lg mb-3">
              <div class="status-card active" data-status="Active" title="Haga clic para filtrar por estado Active">
                  <div class="status-content">
                      <div class="status-icon">
                          <i class="fas fa-play-circle"></i>
                      </div>
                      <div class="status-number">
                          <asp:Literal ID="lblActiveCount" runat="server" />
                      </div>
                      <div class="status-text">Active</div>
                  </div>
              </div>
          </div>
          
          <!-- Completed -->
          <div class="col-12 col-sm-6 col-lg mb-3">
              <div class="status-card completed" data-status="Completed" title="Haga clic para filtrar por estado Completed">
                  <div class="status-content">
                      <div class="status-icon">
                          <i class="fas fa-check-circle"></i>
                      </div>
                      <div class="status-number">
                          <asp:Literal ID="lblCompletedCount" runat="server" />
                      </div>
                      <div class="status-text">Completed</div>
                  </div>
              </div>
          </div>
          
          <!-- Partial -->
          <div class="col-12 col-sm-6 col-lg mb-3"> <div class="status-card partial" data-status="Partial" title="Haga clic para filtrar por estado Partial">
                  <div class="status-content">
                      <div class="status-icon">
                          <i class="fas fa-exclamation-circle"></i>
                      </div>
                      <div class="status-number">
                          <asp:Literal ID="lblPartialCount" runat="server" />
                      </div>
                      <div class="status-text">Partial</div>
                  </div>
              </div>
          </div>
          
          <!-- Close -->
          <div class="col-12 col-sm-6 col-lg mb-3">
              <div class="status-card close" data-status="Close" title="Haga clic para filtrar por estado Close">
                  <div class="status-content">
                      <div class="status-icon">
                          <i class="fas fa-times-circle"></i>
                      </div>
                      <div class="status-number">
                          <asp:Literal ID="lblCloseCount" runat="server" />
                      </div>
                      <div class="status-text">Close</div>
                  </div>
              </div>
          </div>
        </div>

        <!-- Gráfica -->
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h5 class="card-title mb-0">Estado de Órdenes</h5>
                    </div>
                    <div class="card-body">
                        <div class="chart-container">
                            <canvas id="barChart"></canvas>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- GridView como DataTable -->
        <div class="row mt-4">
            <div class="col-12">
                <div class="card">
                    <div class="card-header">
                        <h5 class="card-title mb-0">Listado de Órdenes</h5>
                    </div>
                    <div class="card-body">
                      <asp:GridView ID="gvOrdenes" runat="server" ClientIDMode="Static"
                      CssClass="table table-striped table-hover"
                      AutoGenerateColumns="false"
                      ShowHeaderWhenEmpty="true"
                      UseAccessibleHeader="true">
<Columns>
  <asp:BoundField DataField="OrdenNumero"       HeaderText="N° de Orden" />
  <asp:BoundField DataField="ParteNumero"       HeaderText="N° de Parte" />

  <asp:BoundField DataField="nombreLinea"       HeaderText="Línea" />

  <asp:BoundField DataField="CantidadRequerida" HeaderText="Cantidad requerida" />

  <asp:BoundField DataField="cantidadImpresion" HeaderText="Escaneadas" />
  <asp:BoundField DataField="cantidadInvalida"  HeaderText="SCRAP" />

  <asp:BoundField DataField="CantidadEntregada" HeaderText="BAAN Delivery QTY" />

  <asp:BoundField DataField="FechaAlta"         HeaderText="Fecha de alta"
                  DataFormatString="{0:dd/MM/yyyy}" HtmlEncode="False" />

  <asp:TemplateField HeaderText="Estado">
    <ItemTemplate>
      <span class="badge <%# GetBadgeClass(Eval("Estatus")) %>">
        <%# Eval("Estatus") %>
      </span>
    </ItemTemplate>
  </asp:TemplateField>
</Columns>

                  </asp:GridView>
                  
                    </div>
                </div>
            </div>
        </div>
      </ContentTemplate>

      <Triggers>
          <asp:AsyncPostBackTrigger ControlID="btnFiltrar" EventName="Click" />
          <asp:AsyncPostBackTrigger ControlID="btnHistorial" EventName="Click" />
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
      initChart();
      initDataTable();
      initDatePickers();
      bindActions();
      bindStatusCards();
    }

    // 1. Inicialización del gráfico (Chart.js)
    function initChart() {
      var ctx = document.getElementById('barChart');
      if (window.barChartInstance) {
        window.barChartInstance.destroy();
      }
      var labels, values;
      try {
        labels = JSON.parse(document.getElementById('<%= hfChartLabels.ClientID %>').value);
      } catch (e) {
        labels = ['Released','Active','Completed','Partial','Close'];
      }
      try {
        values = JSON.parse(document.getElementById('<%= hfChartValues.ClientID %>').value);
      } catch (e) {
        values = [0,0,0,0,0];
      }
      window.barChartInstance = new Chart(ctx, {
        type: 'bar',
        data: {
          labels: labels,
          datasets: [{
            label: 'Estado de Órdenes',
            data: values,
            backgroundColor: [
              'rgba(58, 134, 255, 0.8)',
              'rgba(76, 201, 240, 0.8)',
              'rgba(45, 198, 83, 0.8)',
              'rgba(255, 195, 0, 0.8)',
              'rgba(230, 57, 70, 0.8)'
            ],
            borderColor: [
              'rgb(58, 134, 255)',
              'rgb(76, 201, 240)',
              'rgb(45, 198, 83)',
              'rgb(255, 195, 0)',
              'rgb(230, 57, 70)'
            ],
            borderWidth: 2,
            borderRadius: 6
          }]
        },
        options: {
          responsive: true,
          maintainAspectRatio: false,
          animation: { duration: 1000, easing: 'easeOutQuart' },
          scales: {
            y: {
              beginAtZero: true,
              grid: { drawBorder: false, color: 'rgba(0, 0, 0, 0.05)' },
              ticks: { font: { size: 12 } }
            },
            x: {
              grid: { display: false },
              ticks: { font: { size: 12, weight: 'bold' } }
            }
          },
          plugins: {
            legend: { display: false },
            tooltip: {
              backgroundColor: 'rgba(0, 0, 0, 0.7)',
              padding: 10,
              titleFont: { size: 14, weight: 'bold' },
              bodyFont: { size: 13 },
              displayColors: false
            }
          }
        }
      });
    }

    // 2. Inicialización de DataTable (date-eu.js ya cargado en MasterPage)
    function initDataTable() {
      var selector = '#gvOrdenes';

      // Destruye instancia previa
      if (window.datatableInstance) {
        window.datatableInstance.destroy();
      }

      // Crea nueva instancia y la guarda en global
      window.datatableInstance = $(selector)
        .addClass('table-responsive-md')
        .DataTable({
          language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json',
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
          autoFilter: true

    
        }
      ],
          columnDefs: [
            { type: 'date-eu', targets: 8 }
          ],
          initComplete: function() {
            $('.dataTables_length select').addClass('form-select form-select-sm');
            $('.dataTables_filter input').addClass('form-control form-control-sm');
            $('.dataTables_filter label').prepend(
              '<i class="fas fa-search mr-2" style="color: var(--primary); margin-right:.5rem;"></i>'
            );
            $('.dataTables_length label').prepend(
              '<i class="fas fa-list-ol mr-2" style="color: var(--primary); margin-right:.5rem;"></i>'
            );
            $(selector).find('thead th')
              .filter('.sorting, .sorting_asc, .sorting_desc')
              .attr('title', 'Haga clic para ordenar');
          },
          drawCallback: function() {
            $('.dataTables_paginate .paginate_button').addClass('btn btn-sm');
          }
        });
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
      $('#<%= btnHistorial.ClientID %>')
        .off('click')
        .on('click', function(e) {
          e.preventDefault();
          __doPostBack('<%= btnHistorial.UniqueID %>', '');
        });
    }

    // 5. Filtrar por tarjeta de estado y ocultar/mostrar gráfica
    function bindStatusCards() {
      var table = window.datatableInstance;
      var chartRow = $('#barChart').closest('.row');

      // Índice de la columna "Estado"
      var estadoIndex = $('#gvOrdenes thead th').filter(function() {
        return $(this).text().trim() === 'Estado';
      }).index();

      $('.status-card')
        .off('click')
        .on('click', function() {
          var $card = $(this);
          var status = $card.find('.status-text').text().trim();
          var isSelected = $card.hasClass('selected');

          // Deselecciona todo
          $('.status-card').removeClass('selected').removeClass('dimmed');

          if (isSelected) {
            // Si ya estaba seleccionada, quitamos filtro y mostramos gráfica
            chartRow.show();
            table.column(estadoIndex).search('').draw();
          } else {
            // Aplicar filtro y ocultar gráfica
            $card.addClass('selected');
            $('.status-card').not($card).addClass('dimmed');
            chartRow.hide();
            table.column(estadoIndex).search(status, false, true).draw();
          }
        });

      // Animación inicial de las tarjetas
      setTimeout(function() {
        $('.status-card').each(function(index) {
          $(this).delay(index * 100).animate({opacity: 1}, 500);
        });
      }, 300);
    }
  </script>
</asp:Content>
