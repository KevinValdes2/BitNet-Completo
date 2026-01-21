<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Moldes.aspx.cs" Inherits="Moldes" EnableEventValidation="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <h3>Editar Molde</h3>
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
            <button type="button" class="btn btn-primary" id="saveChangesBtn">Guardar cambios</button>
        </form>
    </div>

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script>
        $(document).ready(function () {
    // Obtener el ID del molde desde la URL
    var urlParams = new URLSearchParams(window.location.search);
    var id = urlParams.get('id');

    if (id) {
        // Llamada AJAX para obtener los datos del molde
        $.ajax({
            type: "POST",
            url: "Moldes.aspx/ObtenerMoldePorId",
            data: JSON.stringify({ id: id }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (response) {
                if (response.d) {
                    var molde = response.d;
                    // Llenar el formulario con los datos del molde
                    $('#editId').val(molde.id);
                    $('#editTool').val(molde.tool);
                    $('#editCavity').val(molde.cavity);
                    $('#editMachine').val(molde.machine);
                    $('#editCycleTime').val(molde.cycleTime);
                    $('#editPiecesHr').val(molde.piecesHr);
                } else {
                    alert('No se encontraron datos para el molde seleccionado.');
                }
            },
            error: function (err) {
                console.error("Error en la llamada AJAX:", err);
            }
        });
    } else {
        alert('ID de molde no proporcionado.');
    }
});

            // Manejar el evento de clic para el botón "Guardar cambios"
            $('#saveChangesBtn').on('click', function () {
                var id = $('#editId').val();
                var tool = $('#editTool').val();
                var cavity = $('#editCavity').val();
                var machine = $('#editMachine').val();
                var cycleTime = $('#editCycleTime').val();
                var piecesHr = $('#editPiecesHr').val();

                // Enviar los datos actualizados al backend
                $.ajax({
                    type: "POST",
                    url: "Moldes.aspx/ActualizarMolde",
                    data: JSON.stringify({
                        id: id,
                        tool: tool,
                        cavity: cavity,
                        machine: machine,
                        cycleTime: cycleTime,
                        piecesHr: piecesHr
                    }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        if (response.d) {
                            alert('Molde actualizado correctamente.');
                            window.location.href = 'Moldes.aspx'; // Redirigir a la página principal
                        } else {
                            alert('Error al actualizar el molde.');
                        }
                    },
                    error: function (err) {
                        console.error("Error en la llamada AJAX:", err);
                    }
                });
            });
        });
    </script>
</asp:Content>