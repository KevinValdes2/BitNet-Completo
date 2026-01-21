<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Productos.aspx.cs" Inherits="Productos" ValidateRequest="false" %>

<asp:Content ID="scripts" ContentPlaceHolderID="scripts" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.css">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/toastr.js/latest/toastr.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.min.js"></script>
    <link rel="stylesheet" href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
    
    <script>
        // Configuración global de toastr
        toastr.options = {
            closeButton: true,
            progressBar: true,
            positionClass: 'toast-top-right',
            timeOut: 5000,
            extendedTimeOut: 2000,
            preventDuplicates: true
        };

        function showToast(message, type) {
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

        function clearProductosModalAlert() {
            $('#productosModalAlert').empty();
        }

        function prepareModal(modalId) {
            $('#' + modalId).find('.alert-container').empty();
            $('#' + modalId).modal('show');
        }

        function modificar() {
            var user = $("[id*='idProducto']").val()

            if (user != "") {
                if (confirm("Deseas Modificar éste producto?") == true) {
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

        function carga(lista) {
            alert("Datos cargados");
            location.href = "Productos.aspx";
        }

        function abrirModal() {
            $("#myModal").modal();
        }

        function registroP(id) {
            $(function () {
                $.ajax({
                    type: "POST",
                    url: "Productos.aspx/produc",
                    data: "{ids: " + id + "}",
                    contentType: "application/json; charset=utf-8",
                    success: exitoP,
                    failure: function (response) {
                        alert(response.d)
                    },
                    error: function (response) {
                        alert(response.d)
                    }
                })
            })
        }

        function buscarProductos() {
            // Obtener los valores de los campos de texto
            var metaPiezas = document.getElementById('metaPiezaTxt').value;
            var molde = document.getElementById('moldeTxt').value;
            var machineName = document.getElementById('machineNameTxt').value;

            // Realizar la solicitud AJAX
            var xhr = new XMLHttpRequest();
            xhr.open("POST", "ProductosMod.aspx/BuscarProductos", true);
            xhr.setRequestHeader("Content-Type", "application/json; charset=utf-8");
            xhr.onreadystatechange = function () {
                if (xhr.readyState === 4 && xhr.status === 200) {
                    var response = JSON.parse(xhr.responseText);
                    if (response.d) {
                        // Aquí puedes procesar la respuesta y llenar los campos del formulario
                        var data = response.d;
                        document.getElementById('metaPiezaTxt').value = data.cycleTime;
                        document.getElementById('moldeTxt').value = data.tool;
                        document.getElementById('machineNameTxt').value = data.machine;
                    }
                }
            };
            var data = JSON.stringify({
                metaPiezas: metaPiezas,
                molde: molde,
                machineName: machineName
            });
            xhr.send(data);
        }

        //Funcion para que al buscar un producto se muestren los valores en sus campos
        function exitoP(response) {
            var cliente = response.d
            $(cliente).each(function () {
                $("[id*='claveTxt']").val(this.clave)
                $("[id*='descTxt']").val(this.descripcion)
                $("[id*='stdPackTxt']").val(this.stdPack)
                $("[id*='clienteSlct']").val(this.idCliente)
                $("[id*='claveCTxt']").val(this.claveCliente)
                $("[id*='claveC2Txt']").val(this.claveCliente2)
                $("[id*='campo1Txt']").val(this.campo1)
                $("[id*='campo2Txt']").val(this.campo2)
                $("[id*='campo3Txt']").val(this.campo3)
                $("[id*='idProducto']").val(this.id)
                $("[id*='pesoTxt']").val(this.peso)
                $("[id*='unidadSlct']").val(this.unidad)

                $("[id*='metaPiezaTxt']").val(this.metaPieza)
                $("[id*='moldeTxt']").val(this.molde)
                $("[id*='machineNameTxt']").val(this.machineName)

                $("[id*='taraTxt']").val(this.taraContenedor)
                $("[id*='npTxt']").val(this.npContenedor)
                $("[id*='matH']").val(this.materialHandlingCode)
                $("[id*='stdBolsa']").val(this.bolsa)
                $("[id*='zplTxt']").val(this.zpl)
                //mostrar valor de codigo lectura
                $("[id*='codigoLectura']").val(this.CodigoPLectura)

                if (this.activo == 'True') {
                    $("[id*='activoChk']").prop("checked", "checked")
                }
                else {
                    $("[id*='activoChk']").prop("checked", "")
                }

                if (this.impBolsa == 'SI') {
                    $("[id*='bolsaChk']").prop("checked", "checked")
                }
                else {
                    $("[id*='bolsaChk']").prop("checked", "")
                }
                if (this.alt == 'SI') {
                    $("[id*='altChk']").prop("checked", "checked")
                }
                else {
                    $("[id*='altChk']").prop("checked", "")
                }
                if (this.paquete == 'SI') {
                    $("[id*='paqueteChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='paqueteChk']").prop("checked", "");
                }
                if (this.noGage == 'SI') {
                    $("[id*='gageChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='gageChk']").prop("checked", "");
                }
                if (this.lectura == 'SI') {
                    $("[id*='lecturaChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='lecturaChk']").prop("checked", "");
                }
                if (this.individualX2 == 'True') {
                    $("[id*='individualX2Chk']").prop("checked", "checked")
                }
                else {
                    $("[id*='individualX2Chk']").prop("checked", "")
                }
                if (this.validacionHU == 'SI') {
                    $("[id*='validacionHUChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='validacionHUChk']").prop("checked", "");
                }
                if (this.validarPresencia == 'SI') {
                    $("[id*='presenciaChk']").prop("checked", "checked")
                }
                else {
                    $("[id*='presenciaChk']").prop("checked", "")
                }
                //mostrar valor de leer codigo
                if (this.leerCodigo == 'SI') {
                    $("[id*='LeercodigoChk']").prop("checked", "checked");

                }
                else {
                    $("[id*='LeercodigoChk']").prop("checked", "");
                }
                if (this.impresionPorCavidad == 'True') {
                    $("[id*='impresionCavidadChk']").prop("checked", "checked");
                }
                else {
                    $("[id*='impresionCavidadChk']").prop("checked", "");
                }

            });
        }

        function buscar(url, titulo) {
            window.open(url, titulo, "scrollbars=yes, height=550, width=1000");
        }

        function fallaExcel(mensaje) {
            alert("Algo ocurrió mientras se cargaba el excel" + mensaje);
        }

        function carga(nombresNoInsertados) {
            if (nombresNoInsertados) {
                var nombresArray = nombresNoInsertados.split(',');
                console.log("Usuarios que no se insertaron:");
                nombresArray.forEach(function (nombre) {
                    console.log(nombre);
                });
                console.log("Total: " + nombresArray.length)
            } else {
                console.log("Todos los usuarios fueron insertados correctamente.");
            }

            alert("Datos cargados");
            location.href = "Productos.aspx";
        }

                $(document).ready(function () {
            // Autocompletado para el campo Molde
            $("#<%= moldeTxt.ClientID %>").autocomplete({
                source: function (request, response) {
                    $.ajax({
                        url: "Productos.aspx/GetMoldes",
                        data: JSON.stringify({ prefix: request.term }),
                        type: "POST",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (data) {
                            response($.map(data.d, function (item) {
                                return {
                                    label: item.molde,  // Mostramos el nombre del molde
                                    value: item.molde,  // Valor que se inserta en el campo
                                    machineName: item.machineName,  // Datos adicionales
                                    metaPieza: item.MetaPieza        // que necesitamos
                                };
                            }));
                        },
                        error: function (xhr, status, error) {
                            console.error("Error en autocompletado:", error);
                        }
                    });
                },
                minLength: 1,  // Empieza a buscar después de 1 caracter
                select: function (event, ui) {
                    // Cuando seleccionas un molde de la lista
                    $("#<%= moldeTxt.ClientID %>").val(ui.item.value);
                    // Llenamos los otros campos directamente
                    $("#<%= machineNameTxt.ClientID %>").val(ui.item.machineName);
                    $("#<%= metaPiezaTxt.ClientID %>").val(ui.item.metaPieza);
                    return false;
                }
            });
        });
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
        
        /* Estilo para el botón de Excel Productos */
        .btn-excel-productos {
            background-color: #17a2b8; /* Color azul info */
            color: white;
            border: none;
            padding: 5px 10px;
            border-radius: 4px;
            cursor: pointer;
        }
        
        .btn-excel-productos:hover {
            background-color: #138496; /* Color más oscuro al pasar el mouse */
        }
        
        .btn-excel-productos i {
            margin-right: 5px;
        }
    </style>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--Botones para el ABC de Productos-->
    <div class="operaciones">
        <asp:LinkButton ID="agregarLbtn" runat="server" OnClick="agregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="eliminarLbtn" runat="server" OnClick="eliminarLbtn_Click" OnClientClick="return confirm('Eliminar Producto?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('ProductosMod.aspx', 'Buscar Productos')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
        &nbsp;&nbsp;
        <a href="ReporteProductos.aspx" class="enlaze" title="Exportar a Excel">
            <i class="fa fa-file-excel-o fa-2x"></i>
        </a>
        &nbsp;&nbsp;
        <!-- Nuevo botón para Excel Productos -->
        <button type="button" class="btn-excel-productos" title="Subir Excel de Productos" onclick="prepareModal('excelProductosModal');">
            <i class="fa fa-upload fa-2x"></i> Excel Productos
        </button>
        &nbsp;&nbsp;
    </div>
    <!--Titulo de la  Página-->
    <h3 class="text-center">Productos</h3>
    <br />
    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!--clave-->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="No. Producto" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="claveTxt" id="claveTxt" runat="server" class="form-control input-borde-azul" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="label label-danger" runat="server" ForeColor="White"
                        ErrorMessage="Falta la Clave del Producto !" ControlToValidate="claveTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--descripcion-->
            <div class="form-group">
                <asp:Label ID="Label2" runat="server" Text="Descripcion" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="descTxt" id="descTxt" runat="server" class="form-control input-borde-azul" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="label label-danger" runat="server" ForeColor="White"
                        ErrorMessage="Falta la Descripcion del Producto !" ControlToValidate="descTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--cliente-->
            <div class="form-group">
                <asp:Label ID="Label3" runat="server" Text="Cliente" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="clienteSlct" runat="server" CssClass="form-control input-borde-azul" AutoPostBack="true" OnSelectedIndexChanged="clienteSlct_SelectedIndexChanged"></asp:DropDownList>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="label label-danger" runat="server" ForeColor="White"
                        ErrorMessage="Falta el Cliente del Producto !" ControlToValidate="clienteSlct"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--claveCliente-->
            <div class="form-group">
                <asp:Label ID="Label4" runat="server" Text="No. Cliente" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="claveCTxt" id="claveCTxt" runat="server" class="form-control input-borde-azul" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="label label-danger" runat="server" ForeColor="White"
                        ErrorMessage="Falta la Clave del Cliente !" ControlToValidate="claveCTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
            <!--ClaveCliente2-->
            <div class="form-group">
                <asp:Label ID="Label16" runat="server" Text="No. Cliente" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="claveC2Txt" id="claveC2Txt" runat="server" class="form-control" />
                </div>
            </div>
            <!--stdPack-->
            <div class="form-group">
                <asp:Label ID="Label6" runat="server" Text="Piezas por Caja / Std Pack" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="stdPackTxt" id="stdPackTxt" runat="server" class="form-control input-borde-azul" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" CssClass="label label-danger" runat="server" ForeColor="White"
                    ErrorMessage="Falta el standar pack !" ControlToValidate="stdPackTxt"></asp:RequiredFieldValidator>
                    <asp:RegularExpressionValidator ID="RegexValidatorStdPack" CssClass="label label-danger" runat="server"
                    ErrorMessage="Debe ser un número entero" ControlToValidate="stdPackTxt"
                    ValidationExpression="^\d+$" ForeColor="White"></asp:RegularExpressionValidator>
                    <br />
                </div>
            </div>
            <!--Peso730-->
            <div class="form-group">
                <asp:Label ID="Label10" runat="server" Text="Peso" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="pesoTxt" id="pesoTxt" runat="server" class="form-control" value="0" />
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Solo Numeros!" ForeColor="White"
                        ControlToValidate="pesoTxt" ValidationExpression="^[0-9]*" CssClass="label label-danger"></asp:RegularExpressionValidator>
                    <br />
                </div>
            </div>
            <!--Unidad de Peso-->
            <div class="form-group">
                <asp:Label ID="Label13" runat="server" Text="Unidad" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="unidadSlct" runat="server" CssClass="form-control"></asp:DropDownList>
                    <br />
                </div>
            </div>

            <!-- Molde -->
            <div class="form-group">
                <asp:Label ID="Label28" runat="server" Text="Molde" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="moldeTxt" runat="server" CssClass="form-control input-borde-azul"></asp:TextBox>

                    <!-- 1. Validar que NO esté vacío -->
                    <asp:RequiredFieldValidator 
                        ID="rfvMolde" 
                        runat="server" 
                        ControlToValidate="moldeTxt"
                        ErrorMessage="Debe indicar un molde."
                        Display="Dynamic"
                        CssClass="label label-danger" 
                        ForeColor="White" />
                </div>
            </div>

            <!-- Machine Name -->
            <div class="form-group">
                <asp:Label ID="Label29" runat="server" Text="Machine Name" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="machineNameTxt" runat="server" CssClass="form-control input-borde-azul"></asp:TextBox>

                    <!-- Si quieres que Machine Name nunca esté vacío: -->
                    <asp:RequiredFieldValidator 
                        ID="rfvMachineName" 
                        runat="server" 
                        ControlToValidate="machineNameTxt"
                        ErrorMessage="Debe indicar un Machine Name."
                        Display="Dynamic"
                        CssClass="label label-danger" 
                        ForeColor="White" />
                </div>
            </div>

            <!-- Meta piezas por hora -->
            <div class="form-group">
                <asp:Label ID="Label24" runat="server" Text="Meta piezas por hora" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="metaPiezaTxt" runat="server" CssClass="form-control input-borde-azul"></asp:TextBox>

                    <!-- 1. Validar que NO esté vacío -->
                    <asp:RequiredFieldValidator 
                        ID="rfvmetaPieza" 
                        runat="server" 
                        ControlToValidate="metaPiezaTxt"
                        ErrorMessage="Debe especificar la meta de piezas."
                        Display="Dynamic"
                        CssClass="label label-danger" 
                        ForeColor="White" />

                    <asp:CompareValidator
                        ID="cvmetaPiezaNotZero"
                        runat="server"
                        ControlToValidate="metaPiezaTxt"
                        Operator="NotEqual"
                        Type="Integer"
                        ValueToCompare="0"
                        ErrorMessage="La meta de piezas no puede ser 0."
                        Display="Dynamic"
                        CssClass="label label-danger"
                        ForeColor="White" />
                </div>
            </div>


            <!--tara-->
            <div class="form-group">
                <asp:Label ID="Label11" runat="server" Text="Tara de Contenedor (Kg)" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="taraTxt" id="taraTxt" runat="server" class="form-control" value="0" />
                    <br />
                </div>
            </div>
            <!--np-->
            <div class="form-group">
                <asp:Label ID="Label12" runat="server" Text="NP Contenedor" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="npTxt" id="npTxt" runat="server" class="form-control" />
                    <br />
                </div>
            </div>
            <!--campo1-->
            <div class="form-group">
                <asp:Label ID="Label7" runat="server" Text="Diseño" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="campo1Txt" id="campo1Txt" runat="server" class="form-control" />
                    <br />
                </div>
            </div>
            <!--campo2-->
            <div class="form-group">
                <asp:Label ID="Label8" runat="server" Text="Campo Ad. 2" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="campo2Txt" id="campo2Txt" runat="server" class="form-control" />
                    <br />
                </div>
            </div>
            <!--campo3-->
            <div class="form-group">
                <asp:Label ID="Label9" runat="server" Text="Campo Ad. 3" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="campo3Txt" id="campo3Txt" runat="server" class="form-control" />
                    <br />
                </div>
            </div>
            <!--material handling-->
            <div class="form-group">
                <asp:Label ID="Label14" runat="server" Text="Material Handling Code" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="matH" id="matH" runat="server" class="form-control" />
                    <br />
                </div>
            </div>
            <!--bolsa-->
            <div class="form-group">
                <asp:Label ID="Label20" runat="server" Text="Standar Pack Bolsa" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="stdBolsa" id="stdBolsa" runat="server" class="form-control" />
                    <br />
                </div>
            </div>
            <!--zpl-->
            <div class="form-group">
                <asp:Label ID="Label15" runat="server" Text="ZPL Etiqueta" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <textarea name="zplTxt" id="zplTxt" runat="server" class="form-control" rows="5"></textarea>
                <br />
                </div>
            </div>

            <!--Codigo para lectura antes de fixure-->
            <div class="form-group">
                <asp:Label ID="Label21" runat="server" Text="Codigo para lectura antes de fixure" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="codigoLectura" id="codigoLectura" runat="server" class="form-control" />
               <br />
                    </div>
            </div>
  <div class="form-group">
                <div class="col-md-12">
                    <h4 class="text-center" style="margin-top: 15px; margin-bottom: 20px; border-bottom: 1px solid #eee; padding-bottom: 5px;">
                        Opciones y Validaciones
                    </h4>
                </div>

                <div class="col-md-4 col-md-offset-3">
                    
                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="activoChk" Checked="true" runat="server" />
                            <strong>Activo</strong>
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="paqueteChk" runat="server" />
                            Paquete
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="gageChk" runat="server" />
                            Sin Gage
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="bolsaChk" runat="server" />
                            Imprimir Stp. Bolsa
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="altChk" runat="server" />
                            Etiqueta Alterna
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="individualX2Chk" runat="server" />
                            Etiqueta individual x2
                        </label>
                    </div>
                </div>

                <div class="col-md-4">
                    
                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="lecturaChk" runat="server" />
                            Lectura de Etiqueta
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="LeercodigoChk" runat="server" />
                            Leer Código
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="presenciaChk" runat="server" />
                            Validar Presencia
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="validacionHUChk" Checked="false" runat="server" />
                            Validación HU
                        </label>
                    </div>

                    <div class="checkbox">
                        <label>
                            <asp:CheckBox ID="impresionCavidadChk" runat="server" />
                            Impresión por Cavidad
                        </label>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <input type="hidden" runat="server" id="idProducto" name="idProducto" onchange="registroP(this.value)" />
    <p>&nbsp;</p>

    <!-- Modal para la captura de imagenes-->
    <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
        <div class="modal-dialog" role="document">
            <div class="modal-content" style="border: 3px solid #FFF; border: 5px solid #fff; color: #000;">
                <div class="modal-header" style="background-color: #fff;">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="myModalLabel">Cargar Archivo Excel</h4>
                </div>
                <div class="modal-body">
                    <h4 style="color: #000;">Seleccionar Archivo a Cargar</h4>
                    <p style="color: #000;">
                        <asp:RadioButtonList ID="rdbList1" runat="server"></asp:RadioButtonList>
                    </p>
                </div>
                <div class="modal-footer">
                    <asp:Button ID="subirBtn" runat="server" Text="Cargar" CssClass="btn btn-primary" CausesValidation="false" OnClick="subirBtn_Click" />
                    <button type="button" class="mb-xs mt-xs mr-xs btn btn-warning" data-dismiss="modal">Cancelar</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Modal para Excel Productos -->
    <div id="excelProductosModal" class="modal fade" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">Subir Archivo Excel de Productos</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="alert-container" id="productosModalAlert"></div>
                    <div id="ExcelProductos" type="button" style="display: flex; justify-content: center; align-items: center; height: 50vh;">
                        <asp:FileUpload ID="FileUploadProductos" runat="server" CssClass="form-control" />
                        <asp:Button ID="btnSubirProductos" runat="server" Text="Subir archivo" 
                            CssClass="btn btn-primary" OnClick="subirExcelProductos" 
                            OnClientClick="prepareModal('excelProductosModal');" />
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>