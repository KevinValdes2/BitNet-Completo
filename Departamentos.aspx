<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Departamentos.aspx.cs" Inherits="Departamentos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <title>Gestión de Departamentos</title>
    <script>
        function modificar() {
            var depto = $("[id*='idDepartamentoMod']").val(); // Modificar el ID

            if (depto != "") {
                if (confirm("¿Deseas modificar este departamento?")) {
                    return true;
                } else {
                    return false;
                }
            } else {
                return true;
            }
        }

        function existeDepartamento() {
            alert("¡Ya existe un departamento con ese nombre!");
            return false;
        }

        function registroDepartamentos(id) {
            $.ajax({
                type: "POST",
                url: "Departamentos.aspx/GetDepartamentoMod",
                data: JSON.stringify({ ids: id }),  // Corrección: El parámetro debe estar bien formateado
                contentType: "application/json; charset=utf-8",
                dataType: "json",  // Asegurarse de que el tipo de respuesta sea JSON
                success: function (response) {
                    exito(response);
                },
                failure: function (response) {
                    alert('Error al buscar el departamento: ' + response.d + ' ID: ' + id);
                },
                error: function (response) {
                    alert('Error en la búsqueda: ' + response.d + ' ID: ' + id);
                }
            });
        }

        function exito(response) {
            var depto = response.d;
            if (depto && depto.length > 0) {
                $(depto).each(function () {
                    if (this.DepartamentoNombre) {
                        $("[id*='txtDepartamento']").val(this.DepartamentoNombre);
                    } else {
                        alert('Error: El departamento no tiene un nombre válido.');
                    }
                });
            } else {
                alert('Error: No se encontraron resultados.');
            }
        }

        function buscar(url, titulo) {
            window.open(url, titulo, "scrollbars=yes, height=550, width=1000");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Botones para las operaciones -->
    <div class="operaciones">
        <asp:LinkButton ID="AgregarLbtn" runat="server" OnClick="AgregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Departamento">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp
        <asp:LinkButton ID="GuardarLbtn" runat="server" OnClick="GuardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Departamento">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="EliminarLbtn" runat="server" OnClick="EliminarLbtn_Click" OnClientClick="return confirm('¿Eliminar departamento?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Departamento">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('DepartamentosMod.aspx', 'Buscar Departamentos')" class="enlaze" title="Buscar Departamento">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>
    <!-- Fin botones -->

    <!-- Título de la Página -->
    <center><h3>Gestión de Departamentos</h3></center>
    <p>&nbsp;</p>

    <!-- Mensaje de error -->
    <div class="form-group">
        <div class="col-md-offset-4 col-md-4">
            <asp:Label ID="lblError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
        </div>
    </div>

    <!-- Formulario -->
    <div class="container">
        <div class="form-horizontal">
            <!-- Nombre del Departamento -->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Nombre del Departamento" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtDepartamento" id="txtDepartamento" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtDepartamento"
                        CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el nombre del departamento!"></asp:RequiredFieldValidator>
                </div>
            </div>

            <input type="hidden" name="idDepartamentoMod" id="idDepartamentoMod" runat="server" onchange="registroDepartamentos(this.value)" />
        </div>
    </div>
    <!-- Fin Formulario -->
</asp:Content>
