<%@ Page Title="Clientes" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Clientes.aspx.cs" Inherits="Clientes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <style>
        /* Estilo para el input con borde azul */
        .input-borde-azul {
            border: 2px solid #007bff; /* Azul brillante */
            border-radius: 4px;
            padding: 8px;
            transition: border-color 0.3s ease;
        }

        .input-borde-azul:focus {
            border-color: #0056b3; /* Azul más oscuro al enfocar */
            outline: none;
        }
    </style>
    <script>
        $(document).ready(function () {
            // Escucha cuando el usuario escribe en el campo Clave
            $("[id*='claveTxt']").on('input', function () {
                // Obtiene el valor actual de Clave
                var valorClave = $(this).val();
                
                // Lo copia en el campo Producto (Plantilla1)
                $("[id*='plantillaTxt1']").val(valorClave);
            });
        });

        // Función para confirmar edición solo si hay un ID seleccionado
        function modificar() {
            var user = $("[id*='idCliente']").val();
            if (user !== "") {
                return confirm("¿Deseas modificar este Cliente?");
            }
            return true;
        }

        function existeClave() {
            alert("¡Ya existe un Cliente con esa clave!");
            return false;
        }

        function guardar() {
            alert("¡Cliente guardado correctamente!");
        }

        function actualizar() {
            alert("¡Cliente actualizado correctamente!");
        }

        function eliminar() {
            alert("¡Cliente eliminado correctamente!");
        }

        // Función AJAX para buscar datos del cliente
        function registro(id) {
            if (!id) return; // Si no hay ID, no hacer nada

            $(function () {
                $.ajax({
                    type: "POST",
                    url: "Clientes.aspx/cliente",
                    data: JSON.stringify({ numero: parseInt(id) }), // Formato JSON correcto
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: exito,
                    failure: function (response) {
                        alert("Error: " + response.d);
                    },
                    error: function (response) {
                        alert("Error de conexión: " + response.d);
                    }
                });
            });
        }
        
        // Función para llenar el formulario con la respuesta
        function exito(response) {
            var data = response.d;
            
            // Verificamos si la respuesta es una lista y tomamos el primer elemento
            if (data && data.length > 0) {
                var cliente = data[0]; // Tomamos el primer objeto de la lista

                $("[id*='claveTxt']").val(cliente.clave);
                $("[id*='descripcionTxt']").val(cliente.descripcion);
                $("[id*='poTxt']").val(cliente.po);
                
                // --- CORRECCIÓN CRÍTICA: Asignar ID al HiddenField ---
                // Sin esto, el botón guardar cree que es un registro nuevo
                $("[id*='idCliente']").val(cliente.id);

                // --- CORRECCIÓN CRÍTICA: Checkboxes ---
                // Usamos .prop() para establecer el estado booleano real
                $("[id*='activoChk']").prop("checked", cliente.activo);
                $("[id*='infoChk']").prop("checked", cliente.infoGeneral);

                // Direcciones
                $("[id*='dirTxt1']").val(cliente.direccion1);
                $("[id*='dirTxt2']").val(cliente.direccion2);
                $("[id*='dirTxt3']").val(cliente.direccion3);
                $("[id*='dirTxt4']").val(cliente.direccion4);

                // Plantillas
                $("[id*='plantillaTxt1']").val(cliente.plantilla1);
                $("[id*='plantillaTxt2']").val(cliente.plantilla2);
                $("[id*='plantillaTxt3']").val(cliente.plantilla3);
                $("[id*='plantillaTxt4']").val(cliente.plantilla4);
                $("[id*='plantillaTxt5']").val(cliente.plantilla5);
                $("[id*='plantillaTxt6']").val(cliente.plantilla6);
                $("[id*='plantillaTxt7']").val(cliente.plantilla7);
                $("[id*='plantillaTxt8']").val(cliente.plantilla8);
                $("[id*='plantillaTxt9']").val(cliente.plantilla9);

                // Otros códigos
                $("[id*='plantTxt']").val(cliente.plantCode);
                $("[id*='materialTxt']").val(cliente.materialCode);
                $("[id*='strLoc1']").val(cliente.strLoc1);
                $("[id*='lineFeedLoc2']").val(cliente.lineFeedLoc2);
                $("[id*='docCode']").val(cliente.docCode);
                $("[id*='txtAlterno']").val(cliente.alterno);
            }
        }
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="operaciones">
        <asp:LinkButton ID="agregarLbtn" runat="server" OnClick="agregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="eliminarLbtn" runat="server" OnClick="eliminarLbtn_Click" OnClientClick="return confirm('¿Eliminar Usuario?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('ClientesMod.aspx', 'Buscar Clientes')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>

    <center><h3>Clientes</h3></center>
    <br />

    <div class="container">
        <div class="form-horizontal">

            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Clave:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="claveTxt" id="claveTxt" runat="server" class="form-control input-borde-azul" tabindex="1" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="label label-danger" runat="server" ForeColor="White" ErrorMessage="Falta la Clave del Cliente!" ControlToValidate="claveTxt"></asp:RequiredFieldValidator>
                </div>
                <asp:Label ID="Label2" runat="server" Text="Dirección 1:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="dirTxt1" id="dirTxt1" runat="server" class="form-control" tabindex="8" />
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label3" runat="server" Text="Descripción:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="descripcionTxt" id="descripcionTxt" runat="server" class="form-control input-borde-azul" tabindex="2" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="label label-danger" runat="server" ForeColor="White" ErrorMessage="Falta la Descripción del Cliente!" ControlToValidate="descripcionTxt"></asp:RequiredFieldValidator>
                </div>
                <asp:Label ID="Label4" runat="server" Text="Dirección 2:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="dirTxt2" id="dirTxt2" runat="server" class="form-control" tabindex="9" />
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label7" runat="server" Text="PO:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="poTxt" id="poTxt" runat="server" class="form-control" tabindex="3" />
                </div>
                <asp:Label ID="Label6" runat="server" Text="Dirección 3:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="dirTxt3" id="dirTxt3" runat="server" class="form-control" tabindex="10" />
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label5" runat="server" CssClass="col-md-1 control-label" Text="Inf. General:"></asp:Label>
                <div class="col-md-1">
                    <input type="checkbox" id="infoChk" runat="server" tabindex="4" class="checkbox" />
                </div>
                
                <asp:Label ID="Label9" runat="server" CssClass="col-md-1 control-label" Text="Activo:"></asp:Label>
                <div class="col-md-3">
                    <input type="checkbox" id="activoChk" runat="server" tabindex="11" class="checkbox" />
                </div>

                <asp:Label ID="Label8" runat="server" Text="Dirección 4:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="dirTxt4" id="dirTxt4" runat="server" class="form-control" tabindex="12" />
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label19" runat="server" Text="Plant/Doc Code:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="plantTxt" id="plantTxt" runat="server" class="form-control" tabindex="5" />
                </div>
                <asp:Label ID="Label20" runat="server" Text="Material Handling Code:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="materialTxt" id="materialTxt" runat="server" class="form-control" tabindex="13" />
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label21" runat="server" Text="StrLoc1:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="strLoc1" id="strLoc1" runat="server" class="form-control" tabindex="6" />
                </div>
                <asp:Label ID="Label22" runat="server" Text="Line Feed Loc2:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="lineFeedLoc2" id="lineFeedLoc2" runat="server" class="form-control" tabindex="14" />
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label23" runat="server" Text="DocCode:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <input type="text" name="docCode" id="docCode" runat="server" class="form-control" tabindex="7" />
                </div>
                <asp:Label ID="Label24" runat="server" Text="Etiqueta Indiv. Alterna:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-5">
                    <asp:TextBox ID="txtAlterno" runat="server" CssClass="form-control" ValidationGroup="clnte" TextMode="MultiLine" Rows="4"></asp:TextBox>
                </div>
            </div>

            <center><h5 style="background-color:#337ab7; color:white;">Impresión de Etiquetas</h5></center>

            <div class="form-group">
                <asp:Label ID="Label10" runat="server" Text="Producto:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt1" name="plantillaTxt1" runat="server" cols="20" rows="4" class="form-control" tabindex="15"></textarea>
                </div>
                <asp:Label ID="Label11" runat="server" Text="Destino:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt4" name="plantillaTxt4" runat="server" cols="20" rows="4" class="form-control" tabindex="18"></textarea>
                </div>
                <asp:Label ID="Label12" runat="server" Text="Plantilla 7:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt7" name="plantillaTxt7" runat="server" cols="20" rows="4" class="form-control" tabindex="21"></textarea>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label13" runat="server" Text="Master:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt2" name="plantillaTxt2" runat="server" cols="20" rows="4" class="form-control" tabindex="16"></textarea>
                </div>
                <asp:Label ID="Label14" runat="server" Text="Id Tarima:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt5" name="plantillaTxt5" runat="server" cols="20" rows="4" class="form-control" tabindex="19"></textarea>
                </div>
                <asp:Label ID="Label15" runat="server" Text="Plantilla 8:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt8" name="plantillaTxt8" runat="server" cols="20" rows="4" class="form-control" tabindex="22"></textarea>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label16" runat="server" Text="Mixto:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt3" name="plantillaTxt3" runat="server" cols="20" rows="4" class="form-control" tabindex="17"></textarea>
                </div>
                <asp:Label ID="Label17" runat="server" Text="Quick Receive:" CssClass="col-md-1 control-label" TabIndex="20"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt6" name="plantillaTxt6" runat="server" cols="20" rows="4" class="form-control"></textarea>
                </div>
                <asp:Label ID="Label18" runat="server" Text="Plantilla 9:" CssClass="col-md-1 control-label"></asp:Label>
                <div class="col-md-3">
                    <textarea id="plantillaTxt9" name="plantillaTxt9" runat="server" cols="20" rows="4" class="form-control" tabindex="23"></textarea>
                    
                    <input type="hidden" runat="server" id="idCliente" name="idCliente" />
                </div>
            </div>

        </div>
    </div>
</asp:Content>