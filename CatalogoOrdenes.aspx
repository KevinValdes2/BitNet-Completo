<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="CatalogoOrdenes.aspx.cs" Inherits="CatalogoOrdenes" EnableEventValidation="false" %>
<%@ Import Namespace="System.Globalization" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <title>Órdenes</title>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.25/css/jquery.dataTables.css">
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.25/js/jquery.dataTables.min.js"></script>
    <link href="datepicker/css/datepicker.css" rel="stylesheet" />
    <script src="datepicker/js/bootstrap-datepicker.js"></script>
    
    <style>
    /* Centrar todo el contenido de la tabla */
    #ordenesTable td, #ordenesTable th {
        text-align: center !important;
        vertical-align: middle !important;
    }
    
    /* Ajustes generales */
    #ordenesTable td {
        padding: 8px 5px !important;
    }
    
    .center-content th, 
    .center-content td {
        text-align: center;
        vertical-align: middle;
    }
    
    /* Encabezado */
    #ordenesTable thead tr {
        background-color: #337ab7;
        color: white;
    }

    /* Ajustes específicos por columna */
    #ordenesTable tbody td:nth-child(8) {
        white-space: nowrap;
        width: auto !important;
    }

    #ordenesTable thead th:nth-child(1) { 
        width: 100px !important;
        max-width: 100px !important;
    }
    
    #ordenesTable thead th:nth-child(2) { 
        width: 100px !important;
        max-width: 100px !important;
    }
    
    #ordenesTable thead th:nth-child(3),
    #ordenesTable thead th:nth-child(4),
    #ordenesTable thead th:nth-child(5) { 
        width: 10rem;
        max-width: 10rem;
    }
    
    #ordenesTable thead th:nth-child(2),
    #ordenesTable tbody td:nth-child(2) {
        width: 100px !important;
        min-width: 100px !important;
        max-width: 150px !important;
        white-space: normal !important;
        word-break: break-word !important;
    }
    
    /* COLUMNA DE ESTATUS - ANCHO AUMENTADO */
    #ordenesTable thead th:nth-child(10),
    #ordenesTable tbody td:nth-child(10) {
        width: 100px !important;
        min-width: 100px !important;
        max-width: 150px !important;
        white-space: normal !important;
        word-break: break-word !important;
    }

    #ordenesTable thead th:nth-child(9),
    #ordenesTable tbody td:nth-child(9) {
        width: 100px !important;
        min-width: 100px !important;
        max-width: 150px !important;
        white-space: normal !important;
        word-break: break-word !important;
    }
    
    /* Indicadores de estatus */
    .status-indicator {
        display: inline-block;
        width: 12px;
        height: 12px;
        border-radius: 50%;
        margin: 0 5px;
        vertical-align: middle;
    }
    
    .status-closed {
        background-color: #28a745; /* Verde */
    }
    
    .status-active {
        background-color: #ffc107; /* Amarillo */
    }
    
    .status-completed {
        background-color: #dc3545; /* Rojo */
    }
    
    .status-released {
        background-color: #17a2b8; /* Azul claro */
    }
</style>
    
<script>
    (function($) {
    'use strict';

    // ============================================
    //  UTILIDADES PARA MANEJO DE FECHAS Y VALIDACIÓN
    // ============================================

    /**
     * Parsea una cadena en formato "dd/mm/yyyy" a un objeto Date.
     * @param {string} dateString - Fecha en formato "dd/mm/yyyy"
     * @returns {Date} Objeto Date correspondiente
     */
    function parseDate(dateString) {
        const [dd, mm, yyyy] = dateString.split('/').map(Number);
        return new Date(yyyy, mm - 1, dd);
    }

    /**
     * Formatea un objeto Date a cadena "dd/mm/yyyy".
     * @param {Date} date - Objeto Date a formatear
     * @returns {string} Fecha formateada
     */
    function formatDate(date) {
        const dd = String(date.getDate()).padStart(2, '0');
        const mm = String(date.getMonth() + 1).padStart(2, '0');
        const yyyy = date.getFullYear();
        return `${dd}/${mm}/${yyyy}`;
    }

    /**
     * Valida que una cadena tenga el patrón "dd/mm/yyyy".
     * @param {string} dateString - Cadena de fecha a validar
     * @returns {boolean} true si es válida, false en caso contrario
     */
    function isValidDate(dateString) {
        return /^\d{2}\/\d{2}\/\d{4}$/.test(dateString);
    }

    // ============================================
    //  INICIALIZACIÓN DE LOS DATEPICKERS
    // ============================================

    /**
     * Configura ambos campos de fecha (inicio y fin) para que
     * se muestren con la fecha de hoy por defecto.
     */
    function initDatePickers() {
        // Generamos un objeto Date con la fecha actual
        const hoy = new Date();
        // Creamos un string "dd/mm/yyyy" para hoy
        const fechaHoyStr = formatDate(hoy);

        // Opciones comunes para ambos datepickers
        const opts = {
            format: 'dd/mm/yyyy',   // Patrón de visualización
            autoclose: true,        // Cierra el picker al seleccionar
            startDate: '01/01/2000',// Fecha mínima seleccionable
            endDate: '+0d'          // Hasta hoy como máximo
        };

        // Selecciona los inputs cuyo id contenga 'fechaITxt' y 'fechaFTxt',
        // inicializa el datepicker y les asigna hoy como valor.
        $("[id*='fechaITxt']")
            .datepicker(opts)
            .val(fechaHoyStr);
        $("[id*='fechaFTxt']")
            .datepicker(opts)
            .val(fechaHoyStr);
    }

    // ============================================
    //  MAPEO DE ESTATUS A CLASES CSS PARA INDICADORES
    // ============================================
    const STATUS_CLASSES = {
        completed: 'status-terminado',
        active:    'status-active',
        released:  'status-released'
        // Agrega más estatus si los necesitas
    };

    // ============================================
    //  INICIALIZACIÓN DE LA TABLA CON DataTables
    // ============================================
    /**
     * Configura y devuelve la instancia de DataTable
     * que carga datos vía AJAX y define columnas,
     * renderizadores y mensajes de error.
     */
    function initTable() {
        return $('#ordenesTable').DataTable({
            // Configuración de la llamada AJAX
            ajax: {
                url: 'CatalogoOrdenes.aspx/GetOrdenes',
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                data: function() {
                    // Envia los valores de los datepickers y el dropdown de estatus
                    return JSON.stringify({
                        fechaInicio: $("[id*='fechaITxt']").val(),
                        fechaFin:    $("[id*='fechaFTxt']").val(),
                        estatus:     $("[id*='estatusOrdenDropDownList']").val()
                    });
                },
                // Procesa la respuesta para devolver sólo el array de datos
                dataSrc: function(json) {
                    if (json?.d) {
                        if (json.d.success) {
                            return json.d.data;         // Datos para llenar la tabla
                        }
                        console.error('Error del servidor:', json.d.error);
                        $('.error-message').text(json.d.error || 'Error al cargar los datos');
                    } else {
                        console.error('Respuesta inesperada:', json);
                        $('.error-message').text('Formato de respuesta inválido');
                    }
                    return []; // En caso de error, devuelve array vacío
                },
                error: function(xhr) {
                    // Manejo de errores de red o servidor
                    console.error('Error en AJAX:', xhr.responseText);
                    $('.error-message').text('Error: ' + xhr.responseText);
                }
            },

            // Definición de columnas y cómo renderizar celdas
            columns: [
                { data: 'orden',             title: 'No° de Orden',       className: 'dt-center' },
                { data: 'claveProducto',     title: 'No° de Parte',       className: 'dt-center' },
                { data: 'cantidad',          title: 'Cantidad requerida', className: 'dt-center' },
                { data: 'cantidadImpresion', title: 'Etiqueta Escaneada', className: 'dt-center' },
                { data: 'cantidadPendiente', title: 'Cantidad restante',   className: 'dt-center' },
                {
                    data: 'cantidadInvalida',
                    title: 'Scrap',
                    render: data => data
                        ? `<span class="text-danger">${data}</span>` // Rojo si hay scrap
                        : '0'
                },
                {
                    data: 'qty_deliv',
                    title: 'Cantidad en BAAN',
                    className: 'dt-center',
                    render: data => (data == null || data === '')
                        ? '0'
                        : String(parseFloat(data))
                },
                { data: 'nombreLinea',       title: 'Linea',             className: 'dt-center' },
                { data: 'fechaAlta',         title: 'Fecha de alta',     className: 'dt-center' },
                {
                    data: 'estatus',
                    title: 'Estatus',
                    render: data => {
                        const key = (data || '').toLowerCase();
                        const cls = STATUS_CLASSES[key] || STATUS_CLASSES.released;
                        // Muestra el texto y un indicador de estado coloreado
                        return `${data} <span class="status-indicator ${cls}"></span>`;
                    }
                }
            ],

            // Idioma y opciones de usabilidad
            language: {
                url: '//cdn.datatables.net/plug-ins/1.10.25/i18n/Spanish.json'
            },
            responsive: true,   // Adapta columnas a pantallas pequeñas
            processing: true,   // Muestra mensaje de "Procesando..."
            serverSide: false   // Procesamiento de paginación en el cliente
        });
    }

    // ============================================
    //  PUNTO DE ENTRADA: CUANDO EL DOM ESTÉ LISTO
    // ============================================
    $(function() {
        // 1) Inicializa los datepickers con fecha de hoy
        initDatePickers();

        // 2) Crea la tabla y guarda la instancia
        const table = initTable();

        // 3) Agrega evento al botón de búsqueda para recargar la tabla
        $('#<%= buscarLbtn.ClientID %>').on('click', function(e) {
            e.preventDefault(); // Evita postback
            const fi = $("[id*='fechaITxt']").val();
            const ff = $("[id*='fechaFTxt']").val();

            // Valida formato de fecha antes de recargar
            if (!isValidDate(fi) || !isValidDate(ff)) {
                alert('Formato de fecha inválido. Use dd/mm/aaaa');
                return;
            }
            table.ajax.reload(); // Refresca datos en la tabla
        });
    });

})(jQuery);

</script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="col-md-12 text-center">
        <h3>Órdenes</h3>
    </div>
    <div class="col-md-12 text-center">
        <asp:Button ID="btnAgregarMas" runat="server" Text="Agregar órdenes" CssClass="btn btn-primary fa-1x" OnClick="btnAgregarMas_Click" CausesValidation="false" />
    </div>
    
    <!-- Filtros -->
    <div class="container">
        <div class="form-inline" style="margin: 20px 0;">
            <div class="form-group">
                <asp:Label ID="Label5" runat="server" Text="F. Inicio:" style="margin-right: 5px;"></asp:Label>
                <asp:TextBox CssClass="form-control" ID="fechaITxt" runat="server" style="margin-right: 15px;"></asp:TextBox>
                
                <asp:Label ID="Label6" runat="server" Text="F. Fin:" style="margin-right: 5px;"></asp:Label>
                <asp:TextBox CssClass="form-control" ID="fechaFTxt" runat="server" style="margin-right: 15px;"></asp:TextBox>
                
                <asp:Label ID="Label3" runat="server" Text="Estatus:" style="margin-right: 5px;"></asp:Label>
                <asp:DropDownList ID="estatusOrdenDropDownList" runat="server" CssClass="form-control" style="margin-right: 15px;"></asp:DropDownList>
                
                <asp:Button ID="buscarLbtn" runat="server" Text="Filtrar" CssClass="btn btn-primary" CausesValidation="false" />
            </div>
        </div>
        
        <div class="error-message"></div>
        
        <!-- Tabla -->
        <div class="table-responsive">
            <table id="ordenesTable" class="display" style="width:100%">
                <thead>
                    <tr>
                        <th>No° de Orden</th>
                        <th>No° de Parte</th>
                        <th>Cantidad requerida</th>
                        <th>Etiquetas Escaneadas</th>
                        <th>Cantidad restante</th>
                        <th>Scrap</th>
                        <th>Cantidad en BAAN</th>
                        <th>Linea</th>
                        <th>Fecha de alta</th>
                        <th>Estatus</th>
                    </tr>
                </thead>
                <tbody>
                    <!-- Los datos se llenarán dinámicamente mediante AJAX -->
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>