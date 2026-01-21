<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Notificacion.aspx.cs" Inherits="Notificacion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <title>Buscar Notificacion</title>
    <script>
        function modificar() {
            var user = $("[id*='idNotificacionMod']").val() // Modificar el id

            if (user != "") {
                if (confirm("Deseas modificar esta notificacion?") == true) {
                    return true
                }
                else {
                    return false
                }
            }
            else {
                return true
            }
        }

        function existeScrapt() { // MODIFICAR ESTA FUNCION
            alert("Ya existe un Tiempo muerto con esa descripcion !")
            return false
        }

        function registroTiempos(id) {
            $(function () {
                $.ajax({
                    type: "POST",
                    url: "Notificacion.aspx/GetNotifyMod",
                    data: "{ids: " + id + "}",
                    contentType: "application/json; charset=utf-8",
                    success: exito,
                    failure: function (response) {
                        alert('Failure:' + response.d + 'ID: ' + id)
                    },
                    error: function (response) {
                        alert('Error:' + response.d + 'ID: ' + id)
                    }
                })
            })
        }

        function activarCheckbox(parametro, condicion, id) {
            if (parametro == condicion) {
                $("[id*='" + id + "']").prop("checked", "checked");
            }
            else {
                $("[id*='" + id + "']").prop("checked", "");
            }
        }

        function exito(response) {
            var cliente = response.d;
            $(cliente).each(function () {
                $("[id*='ddlTiempoMuerto']").val(this.IdTMuerto);
                $("[id*='ddlTipo']").val(this.TipoNotificacion);
                $("[id*='txtMedio']").val(this.MedioNotificacion);
                $("[id*='txtNombreReceptor']").val(this.NombreReceptor);

                // Extraer y adaptar las propiedades de TiempoRetraso
                let tiempo = this.TiempoRetraso;
                let horas = tiempo.Hours;
                let minutos = tiempo.Minutes;
                let segundos = tiempo.Seconds;

                let tiempoFormateado = (horas.toString().padStart(2, '0') + ":" +
                    minutos.toString().padStart(2, '0') + ":" +
                    segundos.toString().padStart(2, '0'));

                $("[id*='txtTiempo']").val(tiempoFormateado);
                $("[id*='ddlDepartamentos']").val(this.Departamento);
            });
        }

        function buscar(url, titulo) {
            window.open(url, titulo, "scrollbars=yes, height=550, width=1000");
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!-- Botones para el ABC de Perfiles -->
    <div class="operaciones">
        <asp:LinkButton ID="AgregarLbtn" runat="server" OnClick="AgregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp
        <asp:LinkButton ID="GuardarLbtn" runat="server" OnClick="GuardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="EliminarLbtn" runat="server" OnClick="EliminarLbtn_Click" OnClientClick="return confirm('Eliminar notificacion?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('NotificacionMod.aspx', 'Buscar Filtros')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>
    <!-- Botones para el ABC de Perfiles -->

    <!-- Titulo de la Página -->
    <center><h3>Notificaciones</h3></center>
    <p>&nbsp;</p>

    <!-- Formulario -->
    <div class="container">
        <div class="form-horizontal">
            <!-- Tiempo muerto -->
            <div class="form-group">
                <asp:Label ID="Label6" runat="server" Text="Asignar al tiempo muerto" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="ddlTiempoMuerto" runat="server" CssClass="form-control"></asp:DropDownList>
                    <asp:Label ID="lblErrorTiempo" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <span>&nbsp;</span>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="ddlTiempoMuerto"
                    CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el tiempo muerto !"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Tipo de notificacion -->
            <div class="form-group">
                <asp:Label ID="Label2" runat="server" Text="Tipo de Notificacion" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-control">
                        <asp:ListItem Value="1">Correo</asp:ListItem>
                        <asp:ListItem Value="2">WhatsApp</asp:ListItem>
                        <asp:ListItem Value="3">Telegram</asp:ListItem>
                    </asp:DropDownList>
                    <span>&nbsp;</span>
                </div>
            </div>

            <!-- Medio de notificacion -->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Medio (correo o número)" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtMedio" id="txtMedio" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtMedio"
                        CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el medio de notificacion !"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Nombre del receptor -->
            <div class="form-group">
                <asp:Label ID="Label3" runat="server" Text="Nombre Receptor" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtMedio" id="txtNombreReceptor" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtNombreReceptor"
                        CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el nombre del receptor !"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Tiempo de retraso -->
            <div class="form-group">
                <asp:Label ID="Label4" runat="server" Text="Tiempo Retraso" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="datetime" name="txtTiempos" runat="server" id="txtTiempos"
                            class="form-control without_ampm"
                            placeholder="hh:mm:ss" 
                            pattern="^([0-1][0-9]|2[0-3]):([0-5][0-9]):([0-5][0-9])$"
                            required/>
                    <asp:Label ID="lblError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtTiempos"
                        CssClass="label label-danger" ForeColor="white" runat="server" 
                        ErrorMessage="Falta el tiempo retraso!"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Departamento -->
            <div class="form-group">
                <asp:Label ID="Label5" runat="server" Text="Departamento" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="ddlDepartamentos" runat="server" CssClass="form-control"></asp:DropDownList>
                    <asp:Label ID="Label7" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <span>&nbsp;</span>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="ddlDepartamentos"
                    CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el departamento !"></asp:RequiredFieldValidator>
                </div>
            </div>

            <input type="hidden" name="idNotificacionMod" id="idNotificacionMod" runat="server" onchange="registroTiempos(this.value)" />
        </div>
    </div>
    <!-- Formulario -->

    <script>
        let idNumero = 'ctl00_ContentPlaceHolder1_txtTiempos';

        // Prevenir que el input se borre completamente
        document.getElementById('ctl00_ContentPlaceHolder1_txtTiempos').addEventListener('input', function (e) {
            if (this.value === '') {
                this.value = '00:00:00';
            }
        });

        document.getElementById('ctl00_ContentPlaceHolder1_txtTiempos').value = '00:00:00';
    </script>
</asp:Content>

