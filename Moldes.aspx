<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Moldes.aspx.cs" Inherits="Moldes" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <title>Moldes</title>
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.25/css/jquery.dataTables.css">
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.25/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" type="text/css" href="CSSTablaMoldes.css">
    <!-- Toastr para notificaciones -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.css">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.js"></script>
    
    <script>
        function showToast(message, type) {
            toastr.options = {
                closeButton: true,
                progressBar: true,
                positionClass: 'toast-top-right',
                timeOut: 5000
            };
            
            switch(type) {
                case 'success':
                    toastr.success(message);
                    break;
                case 'error':
                    toastr.error(message);
                    break;
                case 'warning':
                    toastr.warning(message);
                    break;
                default:
                    toastr.info(message);
            }
        }
        
        function showModalError(modalId, message, type) {
            var alertClass = type === 'error' ? 'alert-danger' : 
                             type === 'warning' ? 'alert-warning' : 'alert-info';
            
            var alertHtml = '<div class="alert ' + alertClass + ' alert-dismissible fade show" role="alert">' +
                           message +
                           '<button type="button" class="close" data-dismiss="alert" aria-label="Close">' +
                           '<span aria-hidden="true">&times;</span>' +
                           '</button>' +
                           '</div>';
            
            $('#' + modalId + ' .alert-container').html(alertHtml);
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Formulario -->
    <form>
        <!-- Título de la Página -->
        <header>
            <h3>Moldes</h3>
        </header>
    </form>

    <!-- Tabla -->
    <div id="Tabla">
        <table id="toolTable" class="display" style="width:100%">
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Tool</th>
                    <th>Cavity</th>
                    <th>Machine</th>
                    <th>Cycle Time</th>
                    <th>Pieces/Hr</th>
                    <th>Acciones</th>
                </tr>
            </thead>    
            <tbody>
                <!-- Los datos se llenarán dinámicamente -->
            </tbody>
        </table>
    </div>

    <!-- Modal para editar -->
    <div id="editModal" class="modal fade" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Editar Fila</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <form id="editForm">
                        <input type="hidden" id="editId" name="id" />
                        <div class="form-group">
                            <label for="editTool">Tool</label>
                            <input type="text" class="form-control" id="editTool" name="tool" required>
                        </div>
                        <div class="form-group">
                            <label for="editCavity">Cavity</label>
                            <input type="text" class="form-control" id="editCavity" name="cavity" required>
                        </div>
                        <div class="form-group">
                            <label for="editMachine">Machine</label>
                            <input type="text" class="form-control" id="editMachine" name="machine" required>
                        </div>
                        <div class="form-group">
                            <label for="editCycleTime">Cycle Time</label>
                            <input type="text" class="form-control" id="editCycleTime" name="cycleTime" required>
                        </div>
                        <div class="form-group">
                            <label for="editPiecesHr">Pieces/Hr</label>
                            <input type="text" class="form-control" id="editPiecesHr" name="piecesHr" required>
                        </div>
                    </form>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
                    <button type="button" class="btn btn-primary" id="saveChangesBtn">Guardar cambios</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Modal para el elemento Excel -->
    <div id="excelModal" class="modal fade" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Subir Archivo Excel</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="alert-container" id="excelModalAlert"></div>
                    <div id="Excel" type="button" style="display: flex; justify-content: center; align-items: center; height: 50vh;">
                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="form-control" />
                        <asp:Button ID="CenteredButton" runat="server" Text="Subir archivo" 
                        CssClass="btn btn-primary" OnClick="subirExcel" 
                        OnClientClick="prepareModal('excelModal');" />
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>

    <script>
        function clearExcelModalAlert() {
            $('#excelModalAlert').empty();
        }
    
        $(document).ready(function () {
            var table; // Variable para almacenar la instancia de DataTables

            // Función para inicializar o actualizar la tabla
            function initOrUpdateTable(data) {
                if (!$.fn.DataTable.isDataTable('#toolTable')) {
                    // Si la tabla no está inicializada, créala
                    table = $('#toolTable').DataTable({
                        data: data,
                        columns: [
                            { data: 'id' },
                            { data: 'tool' },
                            { data: 'cavity' },
                            { data: 'machine' },
                            { data: 'cycleTime' },
                            { data: 'piecesHr' },
                            {
                                data: null,
                                render: function (data, type, row) {
                                    return '<button class="btn btn-primary btn-sm edit-btn" type="button" data-id="' + data.id + '">Editar</button> ' +
                                           '<button class="btn btn-danger btn-sm delete-btn" type="button" data-id="' + data.id + '">Eliminar</button>';
                                }
                            }
                        ],
                        dom: '<"top"l<"clear">><"top"i<"custom-button">><"clear">frt<"bottom"ip><"clear">',
                        initComplete: function () {
                            // Agregar el botón personalizado al lado de "Show entries"
                            $('.custom-button').html('<button class="btn btn-success" type="button" id="customButton">Excel Moldes</button>');
                        }
                    });

                    // Manejar el evento de clic para el botón personalizado
                    $('#customButton').on('click', function () {
                        $('#excelModalAlert').empty();
                        $('#excelModal').modal('show'); // Abrir el modal
                    });
                } else {
                    // Si la tabla ya está inicializada, actualiza los datos
                    table.clear().rows.add(data).draw();
                }
            }

            // Llamada AJAX al WebMethod GetMoldes
            $.ajax({
                type: "POST",
                url: "Moldes.aspx/GetMoldes",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (result) {
                    if (result.d && result.d.data && Array.isArray(result.d.data)) {
                        // Inicializar o actualizar la tabla con los datos obtenidos
                        initOrUpdateTable(result.d.data);
                    } else {
                        console.error("La respuesta no contiene un array de datos válido.", result);
                    }
                },
                error: function (err) {
                    console.error("Error en la llamada AJAX:", err);
                }
            });

            $('#toolTable').on('click', '.edit-btn', function () {
                var id = $(this).data('id');
                console.log("ID seleccionado para edición:", id); // Depuración

                var row = table.row($(this).closest('tr')).data();
                console.log("Datos de la fila seleccionada:", row); // Depuración

                if (!row) {
                    console.error("No se encontraron datos para la fila seleccionada.");
                    return;
                }

                // Llenar el modal con los datos de la fila
                $('#editId').val(row.id);
                $('#editTool').val(row.tool);
                $('#editCavity').val(row.cavity);
                $('#editMachine').val(row.machine);
                $('#editCycleTime').val(row.cycleTime);
                $('#editPiecesHr').val(row.piecesHr);

                // Mostrar el modal
                $('#editModal').modal('show');
            });

            // Manejar el evento de clic para el botón "Guardar cambios"
            $('#saveChangesBtn').on('click', function () {
                var dataToSend = {
                    id: parseInt($('#editId').val()),
                    tool: $('#editTool').val(),
                    cavity: $('#editCavity').val(),
                    machine: $('#editMachine').val(),
                    cycleTime: parseFloat($('#editCycleTime').val()) || 0,
                    piecesHr: parseFloat($('#editPiecesHr').val()) || 0
                };
                console.log("Datos a enviar:", dataToSend);

                $.ajax({
                    type: "POST",
                    url: "Moldes.aspx/ActualizarMolde",
                    data: JSON.stringify(dataToSend),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        console.log("Respuesta del servidor:", response);
                        if (response.d) {
                            showToast("Actualizado correctamente", "success");
                            $('#editModal').modal('hide');
                            // Recargar los datos de la tabla
                            $.ajax({
                                type: "POST",
                                url: "Moldes.aspx/GetMoldes",
                                data: "{}",
                                contentType: "application/json; charset=utf-8",
                                dataType: "json",
                                success: function (result) {
                                    if (result.d && result.d.data && Array.isArray(result.d.data)) {
                                        initOrUpdateTable(result.d.data);
                                    }
                                },
                                error: function (err) {
                                    console.error("Error en la llamada AJAX:", err);
                                }
                            });
                        } else {
                            showToast("Error al guardar los cambios", "error");
                        }
                    },
                    error: function (xhr, status, error) {
                        console.error("Error en AJAX:", xhr.responseText);
                        showToast("Error técnico al guardar los cambios", "error");
                    }
                });
            });

            // Manejar el evento de clic para el botón de eliminar
            $('#toolTable').on('click', '.delete-btn', function () {
                var id = $(this).data('id');
                if (confirm('Estas seguro de que deseas eliminar la fila con ID: ' + id + '?')) {
                    $.ajax({
                        type: "POST",
                        url: "Moldes.aspx/EliminarMolde",
                        data: JSON.stringify({ id: id }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            if (response.d) {
                                showToast('Fila eliminada correctamente.', 'success');

                                // Recargar los datos de la tabla
                                $.ajax({
                                    type: "POST",
                                    url: "Moldes.aspx/GetMoldes",
                                    data: "{}",
                                    contentType: "application/json; charset=utf-8",
                                    dataType: "json",
                                    success: function (result) {
                                        if (result.d && result.d.data && Array.isArray(result.d.data)) {x
                                            initOrUpdateTable(result.d.data);
                                        }
                                    },
                                    error: function (err) {
                                        console.error("Error en la llamada AJAX:", err);
                                    }
                                });
                            } else {
                                showToast('Error al eliminar la fila.', 'error');
                            }
                        },
                        error: function (err) {
                            console.error("Error en la llamada AJAX:", err);
                            showToast('Error técnico al eliminar la fila.', 'error');
                        }
                    });
                }
            });
        });

        // Función mejorada para mostrar errores en modales
    function showModalError(modalId, message, type) {
        var alertClass = 'alert ' + 
                        (type === 'error' ? 'alert-danger' : 
                         type === 'warning' ? 'alert-warning' : 'alert-info');
        
        var alertHtml = '<div class="' + alertClass + ' alert-dismissible fade show" role="alert">' +
                       '<button type="button" class="close" data-dismiss="alert" aria-label="Close">' +
                       '<span aria-hidden="true">&times;</span></button>' +
                       message + '</div>';
        
        // Seleccionar el contenedor correcto
        var $container = $('#' + modalId).find('.alert-container');
        $container.html(alertHtml);
        $container.find('.alert').alert();
    }

    // Función para limpiar alertas antes de mostrar el modal
    function prepareModal(modalId) {
        $('#' + modalId).find('.alert-container').empty();
        $('#' + modalId).modal('show');
    }

    // Configuración global de toastr
    toastr.options = {
        closeButton: true,
        progressBar: true,
        positionClass: 'toast-top-right',
        timeOut: 5000,
        extendedTimeOut: 2000,
        preventDuplicates: true
    };

    function showNotification(message, type) {
        switch(type) {
            case 'success':
                toastr.success(message);
                break;
            case 'error':
                toastr.error(message);
                break;
            case 'warning':
                toastr.warning(message);
                break;
            default:
                toastr.info(message);
        }
    }
    </script>
</asp:Content>