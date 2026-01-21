<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="OrdenesAdd.aspx.cs" Inherits="OrdenesAdd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <script src="js/jquery-ui.min.js"></script>
    <script>
        function modificar() { // MODIFICAR ESTA FUNCION
            var user = $("[id*='idOrdenesMod']").val()

            if (user != "") {
                if (confirm("Deseas modificar esta orden?") == true) {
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
            alert("Ya existe un Scrap con ese nombre !")
            return false
        }

        function registroP(id) {
            $(function () {
                $.ajax({
                    type: "POST",
                    url: "OrdenesAdd.aspx/GetOrdenes",
                    data: "{ids: " + id + "}",
                    contentType: "application/json; charset=utf-8",
                    success: exitoScrap,
                    failure: function (response) {
                        alert('Failure:' + response.d + 'ID: ' + id)
                    },
                    error: function (response) {
                        alert('Error:' + response.d + 'ID: ' + id)
                    }
                })
            })
        }

        function exitoScrap(response) {
            var cliente = response.d
            $(cliente).each(function () {
                let molde = this.molde ? this.molde : "Indefinido en el producto";
                console.log("molde: " + molde);
                let stdPackProducto = this.stdPackProducto ? this.stdPackProducto : "Indefinido en el producto";
                let numeroIdLinea = this.numeroLinea + ", id: " + this.idLinea;

                $("[id*='txtOrden']").val(this.orden)
                $("[id*='dropNumeroParte']").val(this.nParte)
                $("[id*='txtCantidad']").val(this.cantidad)
                $("[id*='dropDownEstacion']").val(this.nombreLinea)
                $("[id*='txtStdPack']").val(this.stdpack)
                $("[id*='txtMolde']").val(molde)
                $("[id*='hdStdPackDefault']").val(stdPackProducto)
                $("[id*='txtNumero']").val(numeroIdLinea)
                $("[id*='txtlado']").val(this.line_wkst).change();
            });
        }

        function buscar(url, titulo) {
            window.open(url, titulo, "scrollbars=yes, height=550, width=1000");
        }
    </script>
    <link href="css/jquery-ui.min.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--Botones para el ABC de Usuarios-->
    <div class="operaciones">
        <asp:LinkButton ID="agregarLbtn" runat="server" OnClick="agregarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Nuevo Registro">
            <i class='fa fa-plus-square fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp
        <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click" OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="eliminarLbtn" runat="server" OnClick="eliminarLbtn_Click" OnClientClick="return confirm('Eliminar Orden?')" CausesValidation="true" CssClass="enlaze" ToolTip="Eliminar Registro">
            <i class="fa fa-minus-square-o fa-2x"></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <a href="javascript:buscar('OrdenesMod.aspx', 'Buscar Clientes')" class="enlaze" title="Buscar Registro">
            <i class="fa fa-search fa-2x"></i>
        </a>
    </div>

    <!--Titulo de la  Página-->
    <h3 class="text-center">Ordenes</h3>

    <div class="container">
        <div class="form-horizontal">
            <!--Orden-->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Orden" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtOrden" id="txtOrden" runat="server" class="form-control" />
                    <asp:Label ID="lblErrorOrden" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="label label-danger" runat="server" ForeColor="White"
                        ErrorMessage="Falta la Orden !" ControlToValidate="txtOrden"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- No de parte dropdownlist -->
            <div class="form-group">
                <asp:Label ID="Label5" runat="server" Text="No° de Parte" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="dropNumeroParte" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:Label ID="lblNParte" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="label label-danger" runat="server" ForeColor="White" 
                        ErrorMessage="Falta el numero de parte!" ControlToValidate="dropNumeroParte"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Molde deshabilitados -->
            <div class="form-group">
                <asp:Label ID="Label4" runat="server" Text="Molde" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtMolde" id="txtMolde" runat="server" class="form-control" readonly />
                </div>
            </div>

            <!-- Standar pack default deshabilitados -->
            <div class="form-group">
                <asp:Label ID="Label8" runat="server" Text="Std Pack del producto" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="hdStdPackDefault" id="hdStdPackDefault" runat="server" class="form-control" readonly />
                </div>
            </div>

            <!-- Standar pack -->
            <div class="form-group">
                <asp:Label ID="Label3" runat="server" Text="Std Pack de la orden" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtStdPack" id="txtStdPack" runat="server" class="form-control" />
                    <asp:Label ID="lblStdPackError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" CssClass="label label-danger" runat="server" ForeColor="White"
                        ErrorMessage="Falta la el standar pack !" ControlToValidate="txtStdPack"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Cantidad -->
            <div class="form-group">
                <asp:Label ID="Label2" runat="server" Text="Cantidad" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="number" name="txtCantidad" id="txtCantidad" runat="server" class="form-control" />
                    <asp:Label ID="lblErrorCantidad" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="label label-danger" runat="server" ForeColor="White"
                        ErrorMessage="Falta la Cantidad !" ControlToValidate="txtCantidad"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Estacion dropdownlist -->
            <div class="form-group">
                <asp:Label ID="Label6" runat="server" Text="Linea" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="dropDownEstacion" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:Label ID="lblError" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="label label-danger" runat="server" ForeColor="White" 
                    ErrorMessage="Falta la estacion !" ControlToValidate="dropDownEstacion"></asp:RequiredFieldValidator>
                </div>
            </div>

            <!-- Numero deshabilitados -->
            <div class="form-group">
                <asp:Label ID="Label7" runat="server" Text="Numero de la linea seleccionada" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="txtNumero" id="txtNumero" runat="server" class="form-control" readonly />
                </div>
            </div>

            <!-- Lado -->
            <div class="form-group">
                <asp:Label runat="server" Text="Escoger lado para la orden" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:DropDownList ID="txtlado" runat="server" CssClass="form-control" ValidationGroup="linea">
                        <asp:ListItem Text="Derecho o único" Value="RH" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Izquierdo" Value="LH"></asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="lblErrorLadoLinea" runat="server" CssClass="label label-danger" Visible="false"></asp:Label>
                </div>
            </div>

            <input type="hidden" name="idOrdenesMods" id="idOrdenesMod" runat="server" onchange="registroP(this.value)" />
        </div>
    </div>

    <script>
        $(document).ready(function () {
            listaIdInputs = ["dropNumeroParte", "dropDownEstacion"];
            listaRutas = ["handlersInputs/NumerosDeParte.ashx", "handlersInputs/NombresDeLineas.ashx"];

            for (let i = 0; i < listaIdInputs.length; i++) {
                llenarInputsComoSelects(listaIdInputs[i], listaRutas[i]);
            }

            $("[id*='dropNumeroParte']").on("blur", function () {
                var numeroParte = $(this).val();

                if (numeroParte) {
                    $.ajax({
                        type: "POST",
                        url: "OrdenesAdd.aspx/GetMoldeByClave",
                        data: JSON.stringify({ clave: numeroParte }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            var molde = response.d.molde;
                            var stdpack = response.d.stdPack;

                            if (molde) {
                                $("[id*='txtMolde']").val(molde);
                            } else {
                                $("[id*='txtMolde']").val("Molde Indefinido");
                            }

                            if (stdpack) {
                                $("[id*='hdStdPackDefault']").val(stdpack);
                            } else {
                                $("[id*='hdStdPackDefault']").val("Standar Pack Indefinido");
                            }
                        },
                        error: function (error) {
                            console.log("Error:", error);
                        }
                    });
                } else {
                    $("[id*='txtMolde']").val("");
                    $("[id*='hdStdPackDefault']").val("");
                }
            });

            $("[id*='dropDownEstacion']").on("blur", function () {
                var nombreEstacion = $(this).val();

                if (nombreEstacion) {
                    $.ajax({
                        type: "POST",
                        url: "OrdenesAdd.aspx/GetNumeroLineaSeleccionada",
                        data: JSON.stringify({ linea: nombreEstacion }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (response) {
                            let linea = response.d.numero;
                            let lineaid = response.d.id;

                            if (linea && lineaid) {
                                let mensaje = linea + ", id: " + lineaid;
                                $("[id*='txtNumero']").val(mensaje);
                            } else if (linea) {
                                $("[id*='txtNumero']").val(linea);
                            } else {
                                $("[id*='txtNumero']").val("");
                            }
                        },
                        error: function (error) {
                            console.log("Error:", error);
                        }
                    });
                } else {
                    $("[id*='txtNumero']").val("");
                }
            });
        });

        function llenarInputsComoSelects(idDelinput, ruta) {
            // Aplica autocompletado a dropNumeroParte
            $("[id*='" + idDelinput + "']").autocomplete({
                source: ruta
            });
        }
    </script>
</asp:Content>

