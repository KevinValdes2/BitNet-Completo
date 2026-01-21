<%@ Page Title="" Language="C#" MasterPageFile="~/Reporteo/Reporteo.master" AutoEventWireup="true" CodeFile="ReporteHoraXHora.aspx.cs" Inherits="ReporteHoraXHora" %>

<asp:Content ID="ContentStyles" ContentPlaceHolderID="StylesPlaceHolder" runat="server">
  
    <style>
        :root {
          --primary-color: #0d6efd;
          --secondary-color: #6c757d;
          --success-color: #198754;
          --danger-color: #dc3545;
          --warning-color: #ffc107;
          --info-color: #0dcaf0;
          --light-color: #f8f9fa;
          --dark-color: #212529;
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
        
        
        body {
          font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
          background-color: #f5f8fa;
          color: #333;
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
        
        .main-container {
          padding: 2rem;
          max-width: max-content;
          margin: 0 auto;
        }

        .containerContentPlaceHolderMPR{
            max-width: max-content;
        }
        
        .controls-row {
          display: flex;
          flex-wrap: wrap;
          gap: 1rem;
          align-items: center;
        }
        
        .control-group {
          display: flex;
          align-items: center;
          gap: 0.5rem;
        }
        
        .control-group label {
          font-weight: 600;
          margin-bottom: 0;
          white-space: nowrap;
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
        
        .alert-notification {
          background-color: var(--warning-color);
          border-radius: 8px;
          padding: 0.5rem 1rem;
          display: flex;
          align-items: center;
          justify-content: center;
          gap: 0.5rem;
          cursor: pointer;
          transition: transform 0.2s ease, box-shadow 0.2s ease;
          color: #000;
          font-weight: 500;
        }
        
        .alert-notification:hover {
          transform: scale(1.05);
          box-shadow: 0 4px 10px rgba(0, 0, 0, 0.1);
        }
        
        .alert-icon {
          font-size: 1.2rem;
        }
        
.table-container {
  background: white;
  border-radius: 10px;
  /* padding: 1.5rem; */
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
  overflow: auto;
}

.table-responsive {
  overflow-x: auto;
}

.data-table {
  width: 100%;
  border-collapse: separate;
  border-spacing: 0;
}

.data-table th,
.data-table td {
  text-align: center;
  padding: 0.4rem;
  font-size: 1.2rem;
}

/* Estilos para los encabezados en general */
.data-table thead th {
  background-color: var(--primary-color);
  color: white;
  border: none;
  font-weight: 600;
  padding: 0.4rem 0.3rem;
}

/* Bordes redondeados específicos para la estructura de tabla actual */
.data-table thead tr:first-child th:first-child {
  border-top-left-radius: 8px;
}

.data-table thead tr:first-child th:last-child {
  border-top-right-radius: 8px;
}

/* Ajuste de espaciado para los encabezados con colspan */
.data-table thead tr:first-child th {
  padding-top: 0.5rem;
  padding-bottom: 0.3rem;
}

.data-table thead tr:last-child th {
  padding-top: 0.3rem;
  padding-bottom: 0.5rem;
}

/* Para distinguir visualmente los grupos de columnas */
.data-table thead tr:first-child th[colspan="2"] {
  border-bottom: 1px solid rgba(255, 255, 255, 0.2);
}

/* Estilos para las filas del cuerpo de la tabla */
.data-table tbody tr:nth-child(even) {
  background-color: rgba(13, 110, 253, 0.05);
}

.data-table tbody tr:hover {
  background-color: rgba(13, 110, 253, 0.1);
}

/* Asegurando que las celdas del cuerpo estén bien alineadas */
.data-table tbody td {
  border-top: 1px solid #f0f0f0;
}
        
        .graph-container {
          background: white;
          border-radius: 10px;
          padding: 1.5rem;
          box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
          height: 100%;
          display: flex;
          flex-direction: column;
        }
        
        .chart-wrapper {
          flex: 1;
          position: relative;
        }
        
        .metrics-container {
          display: grid;
          grid-template-columns: 28fr 28fr 14fr 30fr; 
          gap: 0.8rem;
          margin-bottom: 2rem;
          width: 100%;          
          align-items: stretch; 
        }
        
        .metrics-card {
          background: white;
          border-radius: 10px;
          box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
          overflow: hidden;
          height: 100%; 
          display: flex;
          flex-direction: column;
        }

        .compact-metrics-container {
          display: flex;
          flex-direction: column;
          gap: 1rem;
          grid-column: 3 / 4;
          margin-bottom: 2rem;
        }

        .compact-metrics-card {
          background: white;
          border-radius: 10px;
          box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
          overflow: hidden;
        }

        .compact-metrics-header {
          background-color: var(--primary-color);
          color: white;
          padding: 1rem;
          font-weight: 600;
          font-size: 1.25rem;
          text-align: center;
        }

        .compact-metrics-body {
          padding: 0.75rem;
        }
        
        .metrics-header {
          background-color: var(--primary-color);
          color: white;
          height: 3.5rem; 
          display: flex;
          align-items: center;
          justify-content: center;
          padding: 0 1rem;
          font-weight: 600;
          font-size: 1.25rem;
          text-align: center;
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }
        
        .metrics-body {
          flex: 1; 
          display: flex;
          flex-direction: column;
          justify-content: center; 
          padding: 0.5rem; 
        }
        
        .stats-grid {
          display: grid;
          grid-template-columns: repeat(4, 1fr);
          gap: 0.25rem;
        }
        
        .stat-card {
          padding: 0.5rem 0.2rem;
          text-align: center;
          border-radius: 6px;
          overflow: hidden; 
        }
        
        .stat-card:hover {
          transform: translateY(-5px);
          box-shadow: 0 8px 15px rgba(0, 0, 0, 0.1);
        }

        .total-parts-container {
          display: flex;
          justify-content: center;
          align-items: center;
          height: 100%;
          padding: 0.5em 0;
        }

        .total-parts-grid {
          display: flex;
          justify-content: space-around;
          width: 100%;
        }

        .total-part-item {
          text-align: center;
          padding: 0.25rem;
        }

        .total-part-value {
          font-size: 1.75rem;
          font-weight: 700;
          color: #333;
        }

        .total-part-label {
          font-size: 0.8rem;
          color: var(--secondary-color);
          margin-top: 0.15rem;
        }

        .downtime-container {
          display: flex;
          justify-content: center;
          align-items: center;
          height: 100%;
          padding: 0.5rem 0;
        }

        .downtime-value {
          font-size: 1.75rem;
          font-weight: 700;
          color: var(--danger-color);
          text-align: center;
        }

        .stat-icon {
          font-size: 1.5rem;
          margin-bottom: 0.2rem;
          color: var(--primary-color);
        }
        
        .stat-value {
          font-size: 2.2rem;
          font-weight: 700;
          margin-bottom: 0;
          color: #333;
          line-height: 1.2;
        }
        
        .stat-label {
          font-size: 1rem;
          color: var(--secondary-color);
          font-weight: 600;
          white-space: nowrap;
          overflow: hidden;
          text-overflow: ellipsis;
        }

        .downtime-sub-container {
            height: 100%;
            display: flex;
            flex-direction: column;
            justify-content: center;
        }
        
        .summary-container {
          display: grid;
          grid-template-columns: 1fr 1fr;
          gap: 1rem;
        }

        .summary-metrics .summary-container {
        padding: 0;
        }

        .summary-metrics .summary-card {
        box-shadow: none;
        padding: 0.5rem;
        }
        
        .summary-card {
          background: white;
          border-radius: 10px;
          box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
          padding: 1.5rem;
          display: flex;
          flex-direction: column;
        }
        
        .summary-title {
          font-size: 1.25rem;
          font-weight: 600;
          margin-bottom: 1rem;
          color: var(--primary-color);
          border-bottom: 2px solid #f0f0f0;
          padding-bottom: 0.5rem;
        }
        
        .summary-stats {
          display: flex;
          justify-content: space-around;
          flex: 1;
        }
        
        .summary-stat {
          text-align: center;
          padding: 1rem;
        }
        
        .summary-value {
          font-size: 3rem;
          font-weight: 700;
          color: #333;
        }
        
        .summary-label {
          font-size: 1rem;
          color: var(--secondary-color);
          margin-top: 0.5rem;
        }
        
        .downtime-value {
          font-size: 3.5rem;
          font-weight: 700;
          color: var(--danger-color);
          text-align: center;
          line-height: 1;
          margin: 1.5rem 0;
        }
        
        .image-container {
          background: white;
          border-radius: 10px;
          box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
          padding: 1.5rem;
          text-align: center;
          display: flex;
          align-items: center;
          justify-content: center;
        }
        
        .image-container img {
          max-width: 100%;
          max-height: 250px;
          object-fit: contain;
        }
        
        .tooltip-custom {
          background-color: rgba(0, 0, 0, 0.8);
          color: white;
          padding: 0.75rem;
          border-radius: 5px;
          font-size: 0.9rem;
          max-width: 300px;
          z-index: 9999;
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

 /* CSS adicional para los elementos de la lista */
  .list-group-item {
    display: flex;
    align-items: center;
    padding: 0.75rem 1rem;
    border-left: none;
    border-right: none;
  }
  
  .list-group-item:before {
    content: "\f111";  /* Código del ícono de círculo de Font Awesome */
    font-family: "Font Awesome 5 Free";
    font-weight: 900;
    margin-right: 0.75rem;
    color: #fd7e14;  /* Color warning de Bootstrap */
    font-size: 0.5rem;
  }
      </style>

</asp:Content>

<asp:Content ID="ContentBody" ContentPlaceHolderID="ContentPlaceHolderMPR" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    
    <div class="col-12">
              <div class="row my-4">
            <div class="col-12 text-center">
                <h1 runat="server" id="lblTitulo" class="page-title">Reporte Hora por Hora</h1>
            </div>
        </div>
        <asp:UpdatePanel ID="upReporteHoraXHora" runat="server" UpdateMode="Conditional">
          <ContentTemplate>
                <!-- Filtros -->
    <asp:Panel ID="pnlFiltros" runat="server" CssClass="container-fluid mb-4 filtros-container">
        <div class="row align-items-end">
            <div class="col-md-2">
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
            <div class="col-md-2">
                <div class="form-group">
                    <asp:Label ID="lblTurno" runat="server" Text="Turno:" CssClass="form-label"></asp:Label>
                    <asp:DropDownList ID="dropDownListTurno" AutoPostBack="true" OnSelectedIndexChanged="dropDownListTurno_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                </div>
            </div>
            <!-- <div class="col-md-1">
                <div class="form-group">
                    <asp:Label ID="lblPlanta" runat="server" Text="Planta:" CssClass="form-label"></asp:Label>
                    <asp:DropDownList ID="dropDownListPlanta" AutoPostBack="true" OnSelectedIndexChanged="dropDownListPlanta_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                </div>
            </div> -->
            <div class="col-md-2">
                <div class="form-group">
                    <asp:Label ID="lblLinea" runat="server" Text="Linea:" CssClass="form-label"></asp:Label>
                    <asp:DropDownList ID="dropDownListLineas" AutoPostBack="true" OnSelectedIndexChanged="dropDownListLineas_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
   
                </div>
            </div>
            <div class="col-md-2">
                <div class="form-group">
                    <asp:Label ID="lblMolde" runat="server" Text="Molde:" CssClass="form-label"></asp:Label>
                    <asp:DropDownList ID="dropDownListMolde" AutoPostBack="true" OnSelectedIndexChanged="dropDownListMoldes_SelectedIndexChanged" runat="server" CssClass="form-control"></asp:DropDownList>
                </div>
            </div>
            <div class="col-md-2">
                <asp:LinkButton ID="BtnFiltrar" runat="server" CssClass="btn btn-primary w-100" OnClick="BtnFiltrar_Click">
                    <i class="fas fa-filter"></i> Filtrar
                </asp:LinkButton>
            </div>

<div class="col-md-2">
  <div id="alertBoxparte" runat="server" class="alert-notification">
    <i class="fas fa-exclamation-triangle alert-icon"></i>
    <span>Información faltante</span>
  </div>
</div>
        </div>
    </asp:Panel>
<div class="row mb-4">
  <div class="col-3">
          <!-- Table -->
          <div class="table-container">
                                    <asp:ListView ID="reporteLv" runat="server">
                            <LayoutTemplate>
                                <div class="table-responsive">
                                    <table class="data-table">
                                        <thead>
                                            <tr>
                                                <th rowspan="2">Hr</th>
                                                <th colspan="2">LH</th>
                                                <th colspan="2">RH</th>
                                            </tr>
                                            <tr>
                                                <th>Real</th>
                                                <th>Scrap</th>
                                                <th>Real</th>
                                                <th>Scrap</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr id="itemPlaceholder" runat="server"></tr>
                                        </tbody>
                                    </table>
                                </div>
                            </LayoutTemplate>
                            <EmptyDataTemplate>
                                <div class="alert alert-warning text-center" role="alert">
                                    <i class="fas fa-exclamation-triangle me-2"></i>No hay datos disponibles
                                </div>
                            </EmptyDataTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("HoraDelDia") %></td>
                                    <td><%# Eval("Registros_impresos_LH") %></td>
                                    <td><%# Eval("Registros_invalidos_LH") %></td>
                                    <td><%# Eval("Registros_impresos_RH") %></td>
                                    <td><%# Eval("Registros_invalidos_RH") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:ListView>
          </div>
          

        
        </div>
        <div class="col-9">
                  <!-- Chart -->
          <div class="graph-container">
            <asp:HiddenField ID="hdnLabels" runat="server" />
            <asp:HiddenField ID="hdnMeta" runat="server" />
            <asp:HiddenField ID="hdnLH" runat="server" />
            <asp:HiddenField ID="hdnRH" runat="server" />
            <asp:HiddenField ID="hdnParos" runat="server" />
            <asp:HiddenField ID="hdnParosPareto" runat="server" />
            <asp:HiddenField ID="hdnIntervaloConfig" runat="server" />
            <div class="chart-wrapper">
              <canvas id="productionChart"></canvas>
            </div>
          </div>
          </div>
</div>

<div class="metrics-container">
  
  <div class="metrics-card">
    <div class="metrics-header">
      (LH) <asp:Label ID="lblListNParteLH" runat="server" Text="-"></asp:Label>
    </div>
    <div class="metrics-body">
      <div class="stats-grid">
        <div class="stat-card" data-bs-toggle="tooltip" id="tooltipPerformanceLH" runat="server" title="-">
          <div class="stat-icon"><i class="fa-solid fa-gauge-high"></i></div>
          <div class="stat-value"><asp:Label ID="lblPerformanceLH" runat="server" Text="-"></asp:Label></div>
          <div class="stat-label" title="Performance">Performance</div>
        </div>
        <div class="stat-card" data-bs-toggle="tooltip" id="tooltipCalidadLH" runat="server" title="-">
          <div class="stat-icon"><i class="fa-solid fa-award"></i></div>
          <div class="stat-value"><asp:Label ID="lblCalidadLH" runat="server" Text="-"></asp:Label></div>
          <div class="stat-label" title="Calidad">Calidad</div>
        </div>
        <div class="stat-card" data-bs-toggle="tooltip" id="tooltipDisponibilidadLH" runat="server" title="-">
          <div class="stat-icon"><i class="fa-solid fa-clock-rotate-left"></i></div>
          <div class="stat-value"><asp:Label ID="lblDisponibilidadLH" runat="server" Text="-"></asp:Label></div>
          <div class="stat-label" title="Disponibilidad">Disponibilidad</div>
        </div>
        <div class="stat-card" data-bs-toggle="tooltip" id="tooltipOEELH" runat="server" title="-">
          <div class="stat-icon"><i class="fa-solid fa-gears"></i></div>
          <div class="stat-value"><asp:Label ID="lblOEELH" runat="server" Text="-"></asp:Label></div>
          <div class="stat-label" title="OEE">OEE</div>
        </div>
      </div>
    </div>
  </div>
  
  <div class="metrics-card">
    <div class="metrics-header">
      (RH) <asp:Label ID="lblListNParteRH" runat="server" Text="-"></asp:Label>
    </div>
    <div class="metrics-body">
      <div class="stats-grid">
        <div class="stat-card" data-bs-toggle="tooltip" id="tooltipPerformanceRH" runat="server" title="-">
          <div class="stat-icon"><i class="fa-solid fa-gauge-high"></i></div>
          <div class="stat-value"><asp:Label ID="lblPerformanceRH" runat="server" Text="-"></asp:Label></div>
          <div class="stat-label" title="Performance">Performance</div>
        </div>
        <div class="stat-card" data-bs-toggle="tooltip" id="tooltipCalidadRH" runat="server" title="-">
          <div class="stat-icon"><i class="fa-solid fa-award"></i></div>
          <div class="stat-value"><asp:Label ID="lblCalidadRH" runat="server" Text="-"></asp:Label></div>
          <div class="stat-label" title="Calidad">Calidad</div>
        </div>
        <div class="stat-card" data-bs-toggle="tooltip" id="tooltipDisponibilidadRH" runat="server" title="-">
          <div class="stat-icon"><i class="fa-solid fa-clock-rotate-left"></i></div>
          <div class="stat-value"><asp:Label ID="lblDisponibilidadRH" runat="server" Text="-"></asp:Label></div>
          <div class="stat-label" title="Disponibilidad">Disponibilidad</div>
        </div>
        <div class="stat-card" data-bs-toggle="tooltip" id="tooltipOEERH" runat="server" title="-">
          <div class="stat-icon"><i class="fa-solid fa-gears"></i></div>
          <div class="stat-value"><asp:Label ID="lblOEERH" runat="server" Text="-"></asp:Label></div>
          <div class="stat-label" title="OEE">OEE</div>
        </div>
      </div>
    </div>
  </div>
  
  <div class="metrics-card">
    <div class="metrics-header">
      <i class="fa-solid fa-boxes-stacked me-2"></i>Total
    </div>
    <div class="metrics-body">
      <div class="total-parts-container">
        <div class="total-parts-grid">
          <div class="total-part-item">
            <div class="stat-icon"><i class="fa-solid fa-l"></i></div>
            <div class="stat-value"><asp:Label ID="lblTotalPartesLH" runat="server" Text="?"></asp:Label></div>
            <div class="stat-label">Izq.</div>
          </div>
          <div class="total-part-item">
            <div class="stat-icon"><i class="fa-solid fa-r"></i></div>
            <div class="stat-value"><asp:Label ID="lblTotalPartesRH" runat="server" Text="?"></asp:Label></div>
            <div class="stat-label">Der.</div>
          </div>
        </div>
      </div>
    </div>
  </div>
  <!-- Tiempo Muerto Card -->
<div class="metrics-card">
  <div class="metrics-header bg-danger py-1" style="font-size: 1.1rem;">
    <i class="fa-solid fa-hand me-2"></i>Tiempo muerto
  </div>
  
  <div class="metrics-body p-0">
      
      <div class="d-flex align-items-center" style="height: 100%; min-height: 110px;">
          
          <div class="d-flex flex-column justify-content-center align-items-center" 
               style="width: 40%; height: 100%; border-right: 1px solid #eee; background-color: #fff;">
              
              <span class="text-secondary fw-bold text-uppercase" style="font-size: 0.7rem; letter-spacing: 0.5px;">Total</span>
              
              <div class="text-danger fw-bold text-nowrap" style="font-size: 2.5rem; line-height: 0.9;">
                  <asp:Label ID="lblTiempoMuerto" runat="server" Text="-"></asp:Label>
              </div>
          </div>

          <div class="position-relative flex-grow-1" style="height: 100%; width: 60%; overflow: hidden;">
              <canvas id="downtimeParetoChart"></canvas>
          </div>
          
      </div>

  </div>
</div>

</div>

        <!-- Image Container -->
        <!-- <div class="image-container">
          <img src="/api/placeholder/400/250" alt="Imagen del molde">
        </div>
     -->


<div class="modal fade" id="missingInfoModal" tabindex="-1" aria-labelledby="missingInfoModalLabel" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered">
    <div class="modal-content border-0 shadow">
      <!-- Encabezado del modal con un ícono de advertencia -->
      <div class="modal-header bg-warning text-dark py-3">
        <h5 class="modal-title" id="missingInfoModalLabel">
          <i class="fas fa-exclamation-triangle me-2"></i>
          Información faltante
        </h5>
        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Cerrar"></button>
      </div>
      
      <!-- Cuerpo del modal con un mensaje más claro -->
      <div class="modal-body p-4">
        <div class="alert alert-warning bg-warning-subtle border-warning mb-3" role="alert">
          <p class="mb-2 fw-bold"><i class="fas fa-info-circle me-2"></i>Se detectó información faltante para los siguientes números de parte:</p>
        </div>
        <div class="card border-light bg-light">
          <div class="card-body p-0">
            <ul class="list-group list-group-flush" id="lista-partes">
              <asp:Literal ID="litIncompleteInfoNPartes" runat="server" />
            </ul>
          </div>
        </div>
      </div>
      
      <!-- Pie del modal con botones mejorados -->
      <div class="modal-footer border-top-0 pt-2 pb-3">
        <button type="button" class="btn btn-warning" data-bs-dismiss="modal">
          <i class="fas fa-check-circle me-1"></i>Entendido
        </button>
      </div>
    </div>
  </div>
</div>

          </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
                    </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>

  <asp:Content ID="ContentScripts" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
  <script type="text/javascript">
      // --- VARIABLES GLOBALES ---
      // Controla si el modal está abierto para pausar la recarga
      var modalEstaAbierto = false;
      // Referencia al temporizador para poder limpiarlo/reiniciarlo
      var timerRecarga = null;

      // 1. EVENTO INICIAL (Carga de página completa)
      document.addEventListener('DOMContentLoaded', function () {
          initAll();
          // Iniciamos el ciclo de recarga por primera vez
          programarSiguienteRecarga();
      });

      // 2. EVENTO POSTBACK PARCIAL (AJAX UpdatePanel)
      if (typeof(Sys) !== 'undefined') {
          Sys.WebForms.PageRequestManager.getInstance().add_endRequest(function() {
              // Reinicializar plugins y eventos
              initAll(); 
              // REINICIAMOS el ciclo solo cuando el servidor ya respondió y terminó de renderizar
              programarSiguienteRecarga(); 
          });
      }

      // --- LÓGICA DE RECARGA AUTOMÁTICA (Mejorada) ---

      function programarSiguienteRecarga() {
          // Limpiamos cualquier timer pendiente para evitar duplicados
          if (timerRecarga) clearTimeout(timerRecarga);

          // Leemos el valor desde el HiddenField (asegúrate de haber agregado hdnIntervaloConfig en el ASPX)
          var hdnIntervalo = document.getElementById('<%= hdnIntervaloConfig.ClientID %>');
          var intervalo = hdnIntervalo ? parseInt(hdnIntervalo.value) : 0;

          // Si el intervalo es válido y mayor a 0, programamos la ejecución
          if (!isNaN(intervalo) && intervalo > 0) {
              timerRecarga = setTimeout(ejecutarRecarga, intervalo);
          }
      }

      function ejecutarRecarga() {
          // VERIFICACIÓN CLAVE: Si el modal está abierto, NO hacemos click
          if (modalEstaAbierto) {
              console.log("Refresco pausado por interacción con el modal.");
              // Volvemos a programar el chequeo para dentro de X segundos
              programarSiguienteRecarga(); 
              return; 
          }

          // Si el modal está cerrado, procedemos a simular el click
          var btn = document.getElementById('<%= BtnFiltrar.ClientID %>');
          if (btn) {
              btn.click();
              // NOTA: No llamamos a programarSiguienteRecarga() aquí.
              // Esperamos a que 'add_endRequest' lo haga cuando el servidor termine.
              // Esto evita el efecto "bola de nieve" si el servidor es lento.
          }
      }

      // --- INICIALIZACIÓN GENERAL ---

      function initAll() {
          limpiarRastrosModal(); 
          initDatePickers();
          initTooltips();
          bindModalTrigger(); 
          updateChart();
          marcarFilaTotal();
          configurarDetectoresModal();
      }

      // --- MANEJO DE MODALES ---

      function configurarDetectoresModal() {
          var modalEl = document.getElementById('missingInfoModal');
          if (modalEl) {
              // Cuando el modal se muestra completamente
              modalEl.removeEventListener('shown.bs.modal', setModalAbierto);
              modalEl.addEventListener('shown.bs.modal', setModalAbierto);

              // Cuando el modal se oculta completamente
              modalEl.removeEventListener('hidden.bs.modal', setModalCerrado);
              modalEl.addEventListener('hidden.bs.modal', setModalCerrado);
          }
      }

      function setModalAbierto() {
          modalEstaAbierto = true;
      }
      
      function setModalCerrado() {
          modalEstaAbierto = false;
      }

      function limpiarRastrosModal() {
          // Elimina el fondo gris si se quedó pegado por error
          var backdrops = document.querySelectorAll('.modal-backdrop');
          backdrops.forEach(function(backdrop) {
              backdrop.remove();
          });
          document.body.classList.remove('modal-open');
          document.body.style = '';
      }

      function bindModalTrigger() {
          var alertBox = document.getElementById('<%= alertBoxparte.ClientID %>');
          if (!alertBox) return;
          alertBox.style.cursor = 'pointer';
          alertBox.onclick = showMissingInfoModal; 
      }

      function showMissingInfoModal() {
          var modalEl = document.getElementById('missingInfoModal');
          if (modalEl) {
              var myModal = new bootstrap.Modal(modalEl);
              myModal.show();
          }
      }

      // --- PLUGINS UI (Datepicker y Tooltips) ---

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
          $('.input-group.date').datepicker('destroy').datepicker(opts).datepicker('hide');
          $('.input-group.date .input-group-text').off('click').on('click', function(e) {
              e.preventDefault();
              $(this).closest('.input-group.date').datepicker('show');
          });
      }

      function initTooltips() {
          document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(function(el) {
              new bootstrap.Tooltip(el, { customClass: 'tooltip-custom' });
          });
      }

      // --- UTILERIAS GRÁFICAS ---

      function hexToRgba(hex, alpha) {
          if (!hex || hex.length < 6) return 'rgba(128, 128, 128, ' + alpha + ')';
          hex = hex.replace('#', '');
          var r = parseInt(hex.substring(0, 2), 16);
          var g = parseInt(hex.substring(2, 4), 16);
          var b = parseInt(hex.substring(4, 6), 16);
          return 'rgba(' + r + ', ' + g + ', ' + b + ', ' + alpha + ')';
      }

      function resizeChart() {
          if (window.myproductionChart) window.myproductionChart.resize();
      }

      if (document.querySelector('.chart-wrapper')) {
          new ResizeObserver(resizeChart).observe(document.querySelector('.chart-wrapper'));
      }

      // --- GRÁFICA DE PRODUCCIÓN (Line Chart) ---

      function updateChart() {
          var canvas = document.getElementById('productionChart');
          if (!canvas) return;
          var ctx = canvas.getContext('2d');
          if (!ctx) return;

          var rawLabels = document.getElementById('<%= hdnLabels.ClientID %>').value;
          var rawMeta = document.getElementById('<%= hdnMeta.ClientID %>').value;
          var rawLH = document.getElementById('<%= hdnLH.ClientID %>').value;
          var rawRH = document.getElementById('<%= hdnRH.ClientID %>').value;

          var labels = rawLabels ? rawLabels.split(',') : [];
          var meta = rawMeta ? rawMeta.split(',').map(Number) : [];
          var realLH = rawLH ? rawLH.split(',').map(Number) : [];
          var realRH = rawRH ? rawRH.split(',').map(Number) : [];

          if (labels.length === 0) {
              if (window.myproductionChart) window.myproductionChart.destroy();
              return;
          }

          var maxLH = Math.max.apply(null, realLH) || 0;
          var maxRH = Math.max.apply(null, realRH) || 0;
          var maxY = Math.max(maxLH, maxRH) + 2;

          if (window.myproductionChart) {
              window.myproductionChart.destroy();
          }

          window.myproductionChart = new Chart(ctx, {
              type: 'line',
              data: {
                  labels: labels,
                  datasets: [
                      { label: 'Meta', data: meta, borderColor: '#dc3545', backgroundColor: '#dc3545', borderWidth: 2, borderDash: [5, 5], pointRadius: 0, tension: 0, fill: false },
                      { label: 'Izquierda', data: realLH, borderColor: '#0d6efd', backgroundColor: '#0d6efd', borderWidth: 3, tension: 0.3, fill: false },
                      { label: 'Derecha', data: realRH, borderColor: '#fd7e14', backgroundColor: '#fd7e14', borderWidth: 3, tension: 0.3, fill: false }
                  ]
              },
              options: {
                  responsive: true, maintainAspectRatio: false,
                  plugins: {
                      legend: { position: 'top' },
                      tooltip: { mode: 'index', intersect: false }
                  },
                  scales: {
                      y: { beginAtZero: true, max: maxY }
                  }
              }
          });

          // Actualizamos también la gráfica de paros
          updateDowntimeChart();
      }

      // --- GRÁFICA DE PAROS (Bar Chart - Pareto) ---

      function updateDowntimeChart() {
          var canvas = document.getElementById('downtimeParetoChart');
          if (!canvas) return;
          var ctx = canvas.getContext('2d');

          var rawData = document.getElementById('<%= hdnParosPareto.ClientID %>').value;
          var dataPareto = rawData ? JSON.parse(rawData) : [];

          var topItems = dataPareto.slice(0, 4); 
          
          if (topItems.length === 0) {
              if (window.myDowntimeChart) window.myDowntimeChart.destroy();
              return;
          }

          var labels = topItems.map(function(item) { return item.Motivo; });
          var values = topItems.map(function(item) { return item.Minutos; });
          var backgroundColors = topItems.map(function(item) { return item.Color; });

          var maxValue = Math.max.apply(null, values);
          if (maxValue === 0) maxValue = 1;

          if (window.myDowntimeChart) {
              window.myDowntimeChart.destroy();
          }

          window.myDowntimeChart = new Chart(ctx, {
              type: 'bar',
              data: {
                  labels: labels,
                  datasets: [{
                      data: values,
                      backgroundColor: backgroundColors,
                      borderRadius: 6,
                      borderSkipped: false,
                      borderColor: '#ffffff',
                      borderWidth: 2,
                      barPercentage: 1.0,
                      categoryPercentage: 1.0
                  }]
              },
              options: {
                  responsive: true,
                  maintainAspectRatio: false,
                  indexAxis: 'y', 
                  plugins: {
                      legend: { display: false },
                      tooltip: {
                          callbacks: {
                              title: function() { return ''; },
                              label: function(context) { return context.raw + ' min'; }
                          }
                      },
                      datalabels: {
                          display: true,
                          align: 'end',
                          anchor: 'end',
                          clamp: true, 
                          color: '#333',
                          font: { weight: 'bold', size: 11 },
                          formatter: function(value) { return Math.round(value) + 'm'; }
                      }
                  },
                  scales: {
                      x: { display: false, min: 0, max: maxValue, grid: { display: false } },
                      y: {
                          grid: { display: false, drawBorder: false },
                          ticks: { 
                              mirror: true, 
                              color: '#000', 
                              font: { size: 14, weight: 'bold' },
                              z: 10,
                              textStrokeColor: 'rgba(255,255,255,0.7)',
                              textStrokeWidth: 3,
                              padding: 0,
                              callback: function(value, index, values) {
                                  return '   ' + this.getLabelForValue(value);
                              }
                          },
                          afterFit: function(scaleInstance) { scaleInstance.width = 0; }
                      }
                  },
                  layout: {
                      padding: { left: 0, right: 25, top: 2, bottom: 2 } 
                  }
              }
          });
      }

      // --- ESTILOS DE TABLA ---

      function marcarFilaTotal() {
          $('tr').removeClass('table-warning');
          $('tr').each(function() {
              if ($(this).find('td').first().text().trim() === 'Total') {
                  $(this).addClass('table-warning');
              }
          });
      }
  </script>
  </asp:Content>
