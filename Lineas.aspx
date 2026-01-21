<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Lineas.aspx.cs" Inherits="Lineas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="Server">
    <script>
        // Valida el formulario y pregunta si se desea modificar en función de hdfLinea.
        function modificar() {
            if (typeof Page_ClientValidate === 'function' && !Page_ClientValidate('linea')) {
                alert("Por favor, completa los campos requeridos.");
                return false;
            }
            var user = $("[id*='hdfLinea']").val();
            return user !== "" ? confirm("Deseas Modificar ésta Linea?") : true;
        }

        // Realiza la llamada AJAX para obtener los datos de una línea.
        function registroL(id) {
            $.ajax({
                type: "POST",
                url: "Lineas.aspx/lineaDatos",
                data: JSON.stringify({ id: id }),
                contentType: "application/json; charset=utf-8",
                success: exitoL,
                error: function (xhr, status, error) {
                    alert("Error: " + error);
                }
            });
        }

        // Activa o desactiva un checkbox comparando el valor recibido con la condición.
        function activarCheckbox(valor, condicion, id) {
            $("[id*='" + id + "']").prop("checked", valor == condicion);
        }

        // Asigna los datos recibidos de la llamada AJAX a los controles de la página.
        function exitoL(response) {
            var data = response.d;
            $.each(data, function (i, item) {
                // Mapeo para campos de texto
                var mappings = {
                    "txtLinea": item.linea,
                    "txtNum": item.numero,
                    "txtSegundos": item.segundos,
                    "txtSingle": item.impresoraSingle,
                    "txtMaster": item.impresoraMaster,
                    "txtImp3": item.impresora3,
                    "txtImp4": item.impresora4,
                    "txtZplSingle600": item.zplSingle600,
                    "txtZplMaster600": item.zplMaster600,
                    "txtZplImp3600": item.zplImpresora3600,
                    "txtZplImp4600": item.zplImpresora4600,
                    "txtMensaje": item.mensajeAlerta,
                    "txtMensajeNo": item.mensajeNoAlerta,
                    "txtTiempo": item.tiempoAlerta,
                    "txtZoom": item.zoomAlerta,
                    "impresora200dp": item.impresora200dp,
                    "impresora600dp": item.impresora600dp,
                    "txtIpPLC": item.IpPLC,
                    "txtPuertoPLC": item.PuertoPLC,
                    "txtVariablePLC": item.VariablePLC,
                    "txtDireccionIp1": item.IPSensor1,
                    "txtDireccionIp2": item.IPSensor2,
                    "txtDistancia1": item.distanciaSensor1,
                    "txtDistancia2": item.distanciaSensor2,
                    "txtSegundosSensor1": item.tiempoDeteccion1,
                    "txtSegundosSensor2": item.tiempoDeteccion2,
                    "txtlado": item.lado
                };

                $.each(mappings, function (selector, value) {
                    $("[id*='" + selector + "']").val(value);
                });

                // Asignación de checkboxes usando la función auxiliar
                activarCheckbox(item.huella, "SI", "chkHuella");
                activarCheckbox(item.qr, "SI", "chkQR");
                activarCheckbox(item.stdPack, "NO", "chkStdp");
                activarCheckbox(item.single600, "SI", "chkI600");
                activarCheckbox(item.master600, "SI", "chkM600");
                activarCheckbox(item.impresora3600, "SI", "chkimp3600");
                activarCheckbox(item.impresora4600, "SI", "chkimp4600");
                activarCheckbox(item.alerta, true, "chkAlerta");
                activarCheckbox(item.ftq, true, "chkFtq");
                activarCheckbox(item.autorizacionpp, true, "chkAutorizacionPP");
                activarCheckbox(item.autorizacionOP, true, "chkAutorizacionOP");
                activarCheckbox(item.conteoPLC, true, "chkConteoPLC");
                activarCheckbox(item.anotarComponentes, true, "chkComponentes");
                activarCheckbox(item.cantidadPiezasCorrectas, true, "cantidadPiezasCorrectas");
                activarCheckbox(item.anotarUsuarios, true, "chkUsuarios");
                activarCheckbox(item.validacionPresencia, true, "chkPresencia");
                activarCheckbox(item.sensor1, "SI", "chkSensor1");
                activarCheckbox(item.sensor2, "SI", "chkSensor2");
                activarCheckbox(item.lecturaEscaner, true, "lecturaEscaner");
                activarCheckbox(item.incrementarDespues, true, "incrementarDespues");
                activarCheckbox(item.anotarFixure, true, "chkFixure");
                activarCheckbox(item.lecturaStdPack, true, "chblecturaStdPack");
                activarCheckbox(item.subProceso, true, "chbSubProceso");
                activarCheckbox(item.noDeclararFG, true, "chbNoDeclararFG");

                // ==== NUEVO: Revisar conexión PLC ====
                if (item.revisarConexionPLC) {
                    $('#<%= hdfPLCRevisarConexion.ClientID %>').val(item.revisarConexionPLC);
                } else {
                    $('#<%= hdfPLCRevisarConexion.ClientID %>').val('');
                }
                renderPLCRevisarConexion();
                // ==== FIN NUEVO ====
            });
        }

        // Abre una nueva ventana para buscar registros.
        function buscar(url, titulo) {
            window.open(url, titulo, "scrollbars=yes, height=550, width=1000");
        }
    </script>

    <script>
        // ==========================
        // Revisar conexión PLC (cliente)
        // ==========================

        function agregarPLCConexion() {
            var ip = $('#<%= txtPLCRevIp.ClientID %>').val().trim();
            var nombre = $('#<%= txtPLCRevNombre.ClientID %>').val().trim();

            // No agregamos filas totalmente vacías
            if (ip === "" && nombre === "") {
                return;
            }

            var tbody = $('#tblPLCRevisarConexion tbody');
            var rowHtml = '<tr>' +
                '<td>' + ip + '</td>' +
                '<td>' + nombre + '</td>' +
                '<td style="text-align:center;">' +
                    '<a href="javascript:void(0);" onclick="eliminarPLCConexion(this)" title="Eliminar">' +
                        '<i class="fa fa-trash"></i>' +
                    '</a>' +
                '</td>' +
            '</tr>';

            tbody.append(rowHtml);

            // Actualiza el hidden con la lista serializada
            actualizarHiddenPLCRevisarConexion();

            // Limpia las cajas de captura
            $('#<%= txtPLCRevIp.ClientID %>').val('');
            $('#<%= txtPLCRevNombre.ClientID %>').val('');
        }

        function eliminarPLCConexion(elemento) {
            $(elemento).closest('tr').remove();
            actualizarHiddenPLCRevisarConexion();
        }

        // Serializa la tabla a formato: ip|nombre;ip|nombre;...
        function actualizarHiddenPLCRevisarConexion() {
            var filas = [];
            $('#tblPLCRevisarConexion tbody tr').each(function () {
                var tds = $(this).find('td');
                var ip = $.trim(tds.eq(0).text());
                var nombre = $.trim(tds.eq(1).text());

                if (ip !== "" || nombre !== "") {
                    filas.push(ip + '|' + nombre);
                }
            });

            $('#<%= hdfPLCRevisarConexion.ClientID %>').val(filas.join(';'));
        }

        // Reconstruye la tabla a partir del contenido del hidden
        function renderPLCRevisarConexion() {
            var valor = $('#<%= hdfPLCRevisarConexion.ClientID %>').val();
            var tbody = $('#tblPLCRevisarConexion tbody');
            tbody.empty();

            if (!valor) return;

            var pares = valor.split(';');
            $.each(pares, function (i, par) {
                if (!par) return;
                var partes = par.split('|');
                var ip = partes.length > 0 ? partes[0] : '';
                var nombre = partes.length > 1 ? partes[1] : '';

                var rowHtml = '<tr>' +
                    '<td>' + ip + '</td>' +
                    '<td>' + nombre + '</td>' +
                    '<td style="text-align:center;">' +
                        '<a href="javascript:void(0);" onclick="eliminarPLCConexion(this)" title="Eliminar">' +
                            '<i class="fa fa-trash"></i>' +
                        '</a>' +
                    '</td>' +
                '</tr>';

                tbody.append(rowHtml);
            });
        }

        // Cuando cargue la página (postback o no), intenta reconstruir la tabla
        $(document).ready(function () {
            renderPLCRevisarConexion();
        });

    </script>

    <style>
        /* Estilo para el input con borde azul */
        .input-borde-azul {
            border: 2px solid #007bff;
            border-radius: 4px;
            padding: 8px;
            transition: border-color 0.3s ease;
        }
        .input-borde-azul:focus {
            border-color: #0056b3;
            outline: none;
        }
    </style>

    <script>
        // Función para habilitar/deshabilitar los RequiredFieldValidators según el estado del checkbox
        function habilitarValidadores() {
            var chkPresencia = document.getElementById('<%= chkPresencia.ClientID %>');
            var rfvIpPLC = document.getElementById('<%= rfvIpPLC.ClientID %>');
            var rfvPuertoPLC = document.getElementById('<%= rfvPuertoPLC.ClientID %>');
            var rfvVariablePLC = document.getElementById('<%= rfvVariablePLC.ClientID %>');
            var enable = chkPresencia.checked;
            rfvIpPLC.enabled = enable;
            rfvPuertoPLC.enabled = enable;
            rfvVariablePLC.enabled = enable;
        }

        // Asocia el evento onchange del checkbox a la función de habilitar validadores
        var chkPresencia = document.getElementById('<%= chkPresencia.ClientID %>');
        chkPresencia.onchange = habilitarValidadores;
        // Llama a la función inicialmente para configurar el estado correcto
        habilitarValidadores();
    </script>

    <style>
        /* Estilo para el input con borde azul */
        .input-borde-azul {
            border: 2px solid #007bff; /* Azul brillante */
            border-radius: 4px;        /* Bordes redondeados opcionales */
            padding: 8px;              /* Espaciado interno */
            transition: border-color 0.3s ease; /* Efecto suave al enfocar */
        }

        /* Cambio de borde al enfocar */
        .input-borde-azul:focus {
            border-color: #0056b3; /* Azul más oscuro al enfocar */
            outline: none;         /* Elimina el borde de enfoque predeterminado */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <!--Botones para el ABC de Usuarios-->
    <div class="operaciones">
        <asp:LinkButton ID="agregarLbtn" runat="server" OnClick="agregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp
        <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" ValidationGroup="linea" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('LineasMod.aspx', 'Buscar Linea')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>
    <!--Titulo de la Página-->
    <h3 class="text-center">Linea</h3>
    <p>&nbsp;</p>
    <div class="container">
        <div class="form-horizontal">
            <!--Linea-->
            <div class="form-group">
                <asp:Label runat="server" Text="Nombre de Linea" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtLinea" runat="server" CssClass="form-control input-borde-azul" ValidationGroup="linea"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtLinea" CssClass="label label-danger" ForeColor="White"
                        ErrorMessage="Falta agregar el nombre de la Linea!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--Linea-->
            <div class="form-group">
                <asp:Label runat="server" Text="Número de Linea" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtNum" runat="server" CssClass="form-control input-borde-azul" ValidationGroup="linea" TextMode="Number"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtNum" CssClass="label label-danger" ForeColor="White"
                        ErrorMessage="Falta agregar el número de la Linea!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!-- Lista desplegable para escoger el lado de la línea -->
            <div class="form-group">
                <asp:Label runat="server" Text="Escoger lado de la línea" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="txtlado" runat="server" CssClass="form-control input-borde-azul" ValidationGroup="linea">
                        <asp:ListItem Text="Derecho o único" Value="derecho" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Izquierdo" Value="izquierdo"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <!--Tiempo-->
            <div class="form-group">
                <asp:Label runat="server" Text="Tiempo de espera entre impresiones" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtSegundos" runat="server" CssClass="form-control input-borde-azul" ValidationGroup="linea" Text="0"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtSegundos" CssClass="label label-danger" ForeColor="White"
                        ErrorMessage="Falta agregar el tiempo de espera de la Linea!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtSegundos" ValidationExpression="^[0-9]*"
                        CssClass="label label-danger" ForeColor="White" ErrorMessage="Solo Numeros!" ValidationGroup="linea"></asp:RegularExpressionValidator>
                </div>
            </div>
            <!--Impresora Single-->
            <div class="form-group">
                <asp:Label runat="server" Text="Impresora para etiqueta individual" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtSingle" runat="server" CssClass="form-control input-borde-azul" ValidationGroup="linea"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtSingle" CssClass="label label-danger" ForeColor="White"
                        ErrorMessage="Falta agregar la Impresora Individual!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!-- Impresora 200dp -->
            <div class="form-group">
                <asp:Label runat="server" Text="Impresora 200dp" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="impresora200dp" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtSingle" CssClass="label label-danger" ForeColor="White"
                        ErrorMessage="Falta agregar la Impresora Individual 200dp!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!-- Impresora 600dp -->
            <div class="form-group">
                <asp:Label runat="server" Text="Impresora 600dp" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="impresora600dp" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtSingle" CssClass="label label-danger" ForeColor="White"
                        ErrorMessage="Falta agregar la Impresora Individual 600dp!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!-- Checkbox de 600dpi -->
            <div class="form-group">
                <asp:CheckBox ID="chkI600" runat="server" />
                <asp:Label runat="server" Text="Imprimir en 600dpi Impresora Individual" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>
            <!-- ZPL individual 600 -->
            <div class="form-group">
                <asp:Label ID="Label28" runat="server" Text="ZPL Individual 600" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <textarea name="zplTxt" id="txtZplSingle600" runat="server" class="form-control" rows="5"></textarea>
                </div>
                <br />
            </div>
            <!--Impresora Master-->
            <div class="form-group">
                <asp:Label runat="server" Text="Impresora para etiqueta de Standar Pack / StdPack" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtMaster" runat="server" CssClass="form-control input-borde-azul" ValidationGroup="linea"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtMaster" CssClass="label label-danger" ForeColor="White"
                        ErrorMessage="Falta agregar la impresora de Standar Pack!" ValidationGroup="linea"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!-- Checkbox de impresora master -->
            <div class="form-group">
                <asp:CheckBox ID="chkM600" runat="server" />
                <asp:Label runat="server" Text="Imprimir en 600dpi Impresora Master" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

            <!-- Text area masteri 600 -->
            <div class="form-group">
                <asp:Label runat="server" Text="ZPL Master 600" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <textarea name="zplTxt" id="txtZplMaster600" runat="server" class="form-control" rows="5"></textarea>
                </div>
                <br />
            </div>

            <!--Impresora3-->
            <div class="form-group">
                <asp:Label runat="server" Text="Impresora para etiqueta individual(diseño alterno)" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtImp3" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                </div>
            </div>

            <!-- Imprimir diseño alterno -->
            <div class="form-group">
                <asp:CheckBox ID="chkimp3600" runat="server" />
                <asp:Label runat="server" Text="Imprimir en 600dpi Impresora individual(diseño alterno)" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

            <!-- ZPL Alterno 600 -->
            <div class="form-group">
                <asp:Label ID="Label30" runat="server" Text="ZPL Alterno 600" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <textarea name="zplTxt" id="txtZplImp3600" runat="server" class="form-control" rows="5"></textarea>
                </div>
                <br />
            </div>
            <!--Impresora4-->
            <div class="form-group">
                <asp:Label ID="Label22" runat="server" Text="Impresora 4" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtImp4" runat="server" CssClass="form-control" ValidationGroup="linea"></asp:TextBox>
                </div>
            </div>
            <div class="form-group">
                <asp:CheckBox ID="chkimp4600" runat="server" />
                <asp:Label runat="server" Text="Imprimir en 600dpi Impresora 4" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>
            <div class="form-group">
                <asp:Label ID="Label31" runat="server" Text="ZPL Impresora 4 600" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <textarea name="zplTxt" id="txtZplImp4600" runat="server" class="form-control" rows="5"></textarea>
                </div>
                <br />
            </div>
            <!--Alerta de Calidad-->
            <div class="form-group">
                <asp:CheckBox ID="chkAlerta" runat="server" />
                <asp:Label ID="Label35" runat="server" Text="Alertas de Calidad" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>
            <!--Mensaje Alerta-->
            <div class="form-group">
                <asp:Label ID="Label36" runat="server" Text="Mensaje de Alerta de Calidad" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <textarea name="txtMensaje" id="txtMensaje" runat="server" class="form-control" rows="3"></textarea>
                </div>
            </div>
            <!--Mensaje No Alerta-->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Mensaje sin Alerta de Calidad" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <textarea name="txtMensajeNo" id="txtMensajeNo" runat="server" class="form-control" rows="3"></textarea>
                </div>
            </div>
            <!--Tiempo-->
            <div class="form-group">
                <asp:Label ID="Label37" runat="server" Text="Tiempo de Alerta de Calidad" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtTiempo" runat="server" CssClass="form-control" Text="15"></asp:TextBox>
                </div>
            </div>
            <!--Zoom-->
            <div class="form-group">
                <asp:Label ID="Label2" runat="server" Text="Zoom de Alertas (%)" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtZoom" runat="server" CssClass="form-control" Text="100"></asp:TextBox>
                </div>
            </div>

            <!-- Subtitulo de configuraciones de arranque -->
            <div class="col-md-14 bg-primary" style="padding: 1px; margin-bottom: 17px;">
                <h4 class="text-center">Configuraciones de arranque</h4>
            </div>
            <!-- Subtitulo de configuraciones de arranque -->

            <div class="form-group">
                <asp:UpdatePanel ID="upCheck" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>
                        <!-- FTQ y login huella -->
                        <div class="form-group">
                            <asp:CheckBox ID="chkFtq" runat="server" />
                            <asp:Label ID="Label23" runat="server" Text="FTQ" CssClass="control-label"></asp:Label>
                            <div class="col-md-4"></div>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:CheckBox ID="chkHuella" runat="server" AutoPostBack="True" OnCheckedChanged="chkHuella_CheckedChanged" />
                            <asp:Label ID="Label24" runat="server" Text="Login con Huella" CssClass="control-label"></asp:Label>
                        </div>
                        
                        <!-- QR y no imprimir etiqueta stdpack -->
                        <div class="form-group">
                            <asp:CheckBox ID="chkQR" runat="server" AutoPostBack="True" Checked="true" OnCheckedChanged="chkQR_CheckedChanged" />
                            <asp:Label ID="Label25" runat="server" Text="Login con QR o RFID" CssClass="control-label"></asp:Label>
                            <div class="col-md-4"></div>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:CheckBox ID="chkStdp" runat="server" />
                            <asp:Label ID="Label26" runat="server" Text="No Imprimir Etiqueta StdPack" CssClass="control-label"></asp:Label>
                        </div>
                        
                        <!-- QR y no imprimir etiqueta stdpack -->
                        <div class="form-group">
                            <asp:CheckBox ID="chkAutorizacionPP" runat="server" AutoPostBack="true" OnCheckedChanged="chkAutorizacionPP_CheckedChanged" />
                            <asp:Label ID="Label27" runat="server" Text="Autorización Primera Pieza" CssClass="control-label"></asp:Label>
                            <div class="col-md-4"></div>
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp
                            <asp:CheckBox ID="chkAutorizacionOP" runat="server" AutoPostBack="true" OnCheckedChanged="chkAutorizacionOP_CheckedChanged" />
                            <asp:Label ID="Label29" runat="server" Text="Autorización Orden parcial" CssClass="control-label"></asp:Label>
                        </div>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </div>

            <!-- Subtitulo Opciones -->
            <div class="col-md-14 bg-primary" style="padding: 1px; margin-bottom: 17px;">
                <h4 class="text-center">Opciones</h4>
            </div>
            <!-- Subtitulo Opciones -->

            <div class="form-group">
                <!-- Habilitar modalos para anotar componentes -->
                <asp:CheckBox ID="chkComponentes" runat="server" />
                <asp:Label ID="Label17" runat="server" Text="Anotar componentes" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <!-- Habilitar modalos para anotar usuarios -->
                <asp:CheckBox ID="chkUsuarios" runat="server" />
                <asp:Label ID="Label18" runat="server" Text="Anotar usuarios" CssClass="control-label"></asp:Label>
            </div>

            <!-- Anotar la fixure y conteo de PLC -->
            <div class="form-group">
                <asp:CheckBox ID="chkFixure" runat="server" />
                <asp:Label ID="Label21" runat="server" Text="Anotar Fixure" CssClass="control-label"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <div class="col-md-4"></div>
                <asp:CheckBox ID="chkConteoPLC" runat="server" AutoPostBack="true" OnCheckedChanged="chkConteoPLC_CheckedChanged"  />
                <asp:Label ID="Label8" runat="server" Text="Conteo de piezas mediante PLC" CssClass="control-label"></asp:Label>
            </div>

            <!-- Lectura por escaner y incrementar despues -->
            <div class="form-group">
                <asp:CheckBox ID="lecturaEscaner" runat="server" />
                <asp:Label ID="Label19" runat="server" Text="Lectura por escaner" CssClass="control-label"></asp:Label>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <div class="col-md-4"></div>
                <asp:CheckBox ID="incrementarDespues" Checked="true" runat="server"/>
                <asp:Label ID="Label20" runat="server" Text="Incrementar despues de imprimir" CssClass="control-label"></asp:Label>
            </div>

            <!-- Anotar cantidad de piezas correctas -->
            <div class="form-group">
                <asp:CheckBox ID="cantidadPiezasCorrectas" runat="server" />
                <asp:Label ID="Label32" runat="server" Text="Cantidad de piezas correctas en una orden iniciada" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

            <!-- Lectura de std pack -->
            <div class="form-group">
                <asp:CheckBox ID="chblecturaStdPack" runat="server" />
                <asp:Label ID="Label33" runat="server" Text="Habilitar lectura de Std Pack" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

            <!-- Es una estacion con subProceso -->
            <div class="form-group">
                <asp:CheckBox ID="chbSubProceso" runat="server" />
                <asp:Label ID="lblSubProceso" runat="server" Text="Lectura SubProceso" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

            <!-- No declarar a BANScann las piezas buenas(Finish Good, solo SCRAP -->
            <div class="form-group">
                <asp:CheckBox ID="chbNoDeclararFG" runat="server" />
                <asp:Label ID="lblNoDeclararFG" runat="server" Text="No declarar Finish Good" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

            <!-- Subtitulo Sensores -->
            <div class="col-md-14 bg-primary" style="padding: 1px; margin-bottom: 17px;">
                <h4 class="text-center">Sensores</h4>
            </div>
            <!-- Subtitulo Sensores -->

            <!--Activar Presencia en linea-->
            <div class="form-group">
                <asp:CheckBox ID="chkPresencia" runat="server" />
                <asp:Label ID="Label3" runat="server" Text="Validación de Presencia en Línea" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

            <div class="form-group">
                <!-- Habilitar sensor 1 de deteccion -->
                <asp:CheckBox ID="chkSensor1" runat="server" />
                <asp:Label ID="Label9" runat="server" Text="Habilitar sensor 1 de deteccion" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

             <!-- Configuraciones para el sensor 1 -->
            <div class="form-group">
                <asp:Label ID="Label11" runat="server" Text="Direccion IP del sensor 1" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtDireccionIp1" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
           </div>

            <div class="form-group">
                <asp:Label ID="Label12" runat="server" Text="Distancia del sensor 1 (mm)" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtDistancia1" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label13" runat="server" Text="Tiempo en segundos del sensor 1" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtSegundosSensor1" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>

                <!-- Habilitar sensor 2 de deteccion -->
            <div class="form-group">
                <asp:CheckBox ID="chkSensor2" runat="server" />
                <asp:Label ID="Label10" runat="server" Text="Habilitar sensor 2 de deteccion" CssClass="control-label"></asp:Label>
                <div class="col-md-4"></div>
            </div>

             <!-- Configuraciones para el sensor 2 -->
            <div class="form-group">
                <asp:Label ID="Label14" runat="server" Text="Direccion IP del sensor 2" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtDireccionIp2" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label15" runat="server" Text="Distancia del sensor 2 (mm)" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtDistancia2" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label16" runat="server" Text="Tiempo en segundos del sensor 2" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtSegundosSensor2" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <!-- Codigo dependiente del checkbox de chkPresencia -->

            <!-- Configuraciones PLC -->
            <!-- Subtitulo PLC -->
            <div class="col-md-14 bg-primary" style="padding: 1px; margin-bottom: 17px;">
                <h4 class="text-center">PLC</h4>
            </div>
            <!-- Subtitulo PLC -->
            <div class="form-group">
                <asp:Label ID="Label4" runat="server" Text="IP de envío del PLC" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtIpPLC" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvIpPLC" runat="server" ControlToValidate="txtIpPLC"
                        InitialValue="" ErrorMessage="IP es requerida" Display="Dynamic"
                        ValidationGroup="linea" EnableClientScript="true" />
                </div>
            </div>
            <div class="form-group">
                <asp:Label ID="Label5" runat="server" Text="Puerto de envío del PLC" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtPuertoPLC" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvPuertoPLC" runat="server" ControlToValidate="txtPuertoPLC"
                        InitialValue="" ErrorMessage="Puerto es requerido" Display="Dynamic"
                        ValidationGroup="linea" EnableClientScript="true" />
                </div>
            </div>
            <div class="form-group">
                <asp:Label ID="Label6" runat="server" Text="Variable del PLC" CssClass="control-label col-md-4"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtVariablePLC" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvVariablePLC" runat="server" ControlToValidate="txtVariablePLC"
                        InitialValue="" ErrorMessage="Variable es requerida" Display="Dynamic"
                        ValidationGroup="linea" EnableClientScript="true" />
                </div>
                <asp:Label ID="Label7" runat="server" Text="" CssClass="control-label"></asp:Label>
            </div>

            <!-- Sub-sección PLC: Revisar conexión (opcional) -->
            <div class="form-group">
                <div class="col-md-8 col-md-offset-2">
                    <div class="panel panel-info">
                        <div class="panel-heading" style="padding: 6px 12px;">
                            <strong>PLC · Revisar conexión (opcional)</strong>
                            <div class="small">
                                Registra las IP y nombres de dispositivos relacionados con esta línea para verificar su conexión.
                            </div>
                        </div>

                        <div class="panel-body" style="padding: 10px 15px;">
                            <!-- Fila compacta para capturar nueva IP / Nombre -->
                            <div class="form-inline text-center" style="margin-bottom: 10px;">
                                <div class="form-group" style="margin-right: 10px;">
                                    <label for="<%= txtPLCRevIp.ClientID %>">IP</label>
                                    <asp:TextBox ID="txtPLCRevIp" runat="server"
                                        CssClass="form-control input-sm"
                                        Style="width: 160px;"></asp:TextBox>
                                </div>

                                <div class="form-group" style="margin-right: 10px;">
                                    <label for="<%= txtPLCRevNombre.ClientID %>">Nombre</label>
                                    <asp:TextBox ID="txtPLCRevNombre" runat="server"
                                        CssClass="form-control input-sm"
                                        Style="width: 220px;"></asp:TextBox>
                                </div>

                                <button type="button"
                                        class="btn btn-success btn-sm"
                                        onclick="agregarPLCConexion()">
                                    <i class="fa fa-plus"></i> Agregar
                                </button>
                            </div>

                            <!-- Hidden para mandar la lista al servidor -->
                            <asp:HiddenField ID="hdfPLCRevisarConexion" runat="server" />

                            <!-- Tabla visual de las conexiones a revisar (más angosta) -->
                            <div class="table-responsive" style="max-height: 220px; overflow-y: auto;">
                                <table id="tblPLCRevisarConexion"
                                       class="table table-condensed table-bordered table-striped"
                                       style="margin-bottom: 0;">
                                    <thead>
                                        <tr>
                                            <th style="width: 160px;">IP</th>
                                            <th style="width: 220px;">Nombre</th>
                                            <th style="width: 60px; text-align: center;">Acciones</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <!-- Las filas se generan con JavaScript -->
                                    </tbody>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Hidden existente para el id de la línea -->
            <input type="hidden" runat="server" id="hdfLinea" name="hdfLinea" onchange="registroL(this.value)" />

        </div>
    </div>
    <p>&nbsp;</p>
</asp:Content>
