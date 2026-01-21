<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Usuarios.aspx.cs"
    Inherits="Usuarios" %>

    <asp:Content ID="scripts" ContentPlaceHolderID="scripts" runat="server">
        <script>
            function modificar() {
                var user = $("[id*='idUser']").val()

                if (user != "") {
                    if (confirm("Deseas Modificar éste Usuario?") == true) {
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
                location.href = "Usuarios.aspx";
            }



            function existeNombre() {
                alert("Ya existe un Usuario con ese nombre !")
                return false
            }

            function existeUsuario() {
                alert("Ya existe un Usuario con ese usuario !")
                return false
            }

            function existeQR() {
                alert("Ya existe un Usuario con ese QR !")
                return false
            }

            function fallaExcel() {
                alert("Algo ocurrió mientras se cargaba el excel");
            }

        </script>
    </asp:Content>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

        <!--Botones para el ABC de Usuarios-->
        <div class="operaciones">
            <asp:LinkButton ID="agregarLbtn" runat="server" OnClick="agregarLbtn_Click" CausesValidation="false"
                CssClass="enlaze" ToolTip="Nuevo Registro">
                <i class='fa fa-plus-square fa-2x'></i>
            </asp:LinkButton>
            &nbsp;&nbsp
            <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click"
                OnClientClick="return modificar()" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
                <i class="fa fa-floppy-o fa-2x"></i>
            </asp:LinkButton>
            &nbsp;&nbsp;
            <asp:LinkButton ID="eliminarLbtn" runat="server" OnClick="eliminarLbtn_Click"
                OnClientClick="return confirm('Eliminar Usuario?')" CausesValidation="true" CssClass="enlaze"
                ToolTip="Eliminar Registro">
                <i class="fa fa-minus-square-o fa-2x"></i>
            </asp:LinkButton>
            &nbsp;&nbsp;
            <a href="javascript:buscar('UsuariosMod.aspx', 'Buscar Clientes')" class="enlaze" title="Buscar Registro">
                <i class="fa fa-search fa-2x"></i>
            </a>
            &nbsp;&nbsp;
            <a href="javascript:abrirModal()" class="enlaze" title="Cargar Archivo">
                <i class="fa fa-upload fa-2x"></i>
            </a>
            <!--
        &nbsp;&nbsp;
        <a href="javascript:abrirModalArchivos()" class="enlaze" title="Cargar Archivo">
            <i class="fa fa-upload fa-2x"></i>
        </a>
        -->
        </div>
        <!--Titulo de la Página-->
        <center>
            <h3>Usuarios</h3>
        </center>
        <p>&nbsp;</p>
        <!--Formulario-->
        <div class="container">
            <div class="form-horizontal">
                <!--nombre-->
                <div class="form-group">
                    <asp:Label ID="Label1" runat="server" CssClass="col-md-4 control-label">
                        Nombre <span style="color: red; font-weight: bold;">*</span>
                    </asp:Label>

                    <div class="col-md-4">
                        <input type="text" name="nombreTxt" id="nombreTxt" runat="server" class="form-control" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="label label-danger"
                            runat="server" ForeColor="White" ErrorMessage="Falta el nombre del Usuario !"
                            ControlToValidate="nombreTxt"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <!--usuario-->
                <div class="form-group">
                    <asp:Label ID="Label2" runat="server" CssClass="col-md-4 control-label">Usuario <span
                            style="color: red; font-weight: bold;">*</span></asp:Label>
                    <div class="col-md-4">
                        <input type="text" name="usuarioTxt" id="usuarioTxt" runat="server" class="form-control" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="label label-danger"
                            runat="server" ForeColor="White" ErrorMessage="Falta el Usuario !"
                            ControlToValidate="usuarioTxt"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <!--# De Empleado-->

                <div class="form-group">
                    <asp:Label ID="Label11" runat="server" CssClass="col-md-4 control-label">Núm. Empleado <span
                            style="color: red; font-weight: bold;">*</span></asp:Label>
                    <div class="col-md-4">
                        <input type="text" name="NumUsuarioTxt" id="NumUsuarioTxt" runat="server"
                            class="form-control" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" CssClass="label label-danger"
                            runat="server" ForeColor="White" ErrorMessage="Falta el Numero de Empleado !"
                            ControlToValidate="NumUsuarioTxt"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <!--# QR De Empleado-->
                <div class="form-group">
                    <asp:Label ID="Label6" runat="server" CssClass="col-md-4 control-label">QR <span
                            style="color: red; font-weight: bold;">*</span></asp:Label>
                    <div class="col-md-4">
                        <input type="text" name="QRUsuarioTxt" id="QRUsuarioTxt" runat="server" class="form-control" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" CssClass="label label-danger"
                            runat="server" ForeColor="White" ErrorMessage="Falta el QR Numero de Empleado !"
                            ControlToValidate="QRUsuarioTxt"></asp:RequiredFieldValidator>
                    </div>
                </div>
                <!--usuario-->
                <div class="form-group">
                    <asp:Label ID="Label3" runat="server" CssClass="col-md-4 control-label">Contraseña <span
                            style="color: red; font-weight: bold;">*</span></asp:Label>
                    <div class="col-md-4">
                        <input type="password" name="passTxt" id="passTxt" runat="server" class="form-control" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" CssClass="label label-danger"
                            runat="server" ForeColor="White" ErrorMessage="Falta la contraseña del Usuario !"
                            ControlToValidate="passTxt"></asp:RequiredFieldValidator>
                    </div>
                </div>

                <!--perfil-->
                <div class="form-group">
                    <asp:Label ID="Label4" runat="server" CssClass="col-md-4 control-label">Perfil <span
                            style="color: red; font-weight: bold;">*</span></asp:Label>
                    <div class="col-md-4">
                        <select runat="server" id="perfilDdl" class="form-control"></select>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" CssClass="label label-danger"
                            runat="server" ForeColor="White" ErrorMessage="Falta el Perfil del Usuario !"
                            ControlToValidate="perfilDdl"></asp:RequiredFieldValidator>
                        <input type="hidden" runat="server" id="idUser" name="idUser" />
                    </div>
                </div>

                <!-- Departamento -->
                <div class="form-group">
                    <asp:Label ID="Label5" runat="server" CssClass="col-md-4 control-label">Departamento <span
                            style="color: red; font-weight: bold;">*</span></asp:Label>
                    <div class="col-md-4">
                        <asp:DropDownList ID="ddlDepartamentos" runat="server" CssClass="form-control">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server"
                            ControlToValidate="ddlDepartamentos" InitialValue="0"
                            ErrorMessage="Debe seleccionar un departamento !" ForeColor="White"
                            CssClass="label label-danger" Display="Dynamic">
                        </asp:RequiredFieldValidator>
                        <input type="hidden" runat="server" id="idDepartamento" name="idDepartamento" />
                    </div>
                </div>

                <!--activo-->
                <div>
                    <div class="col-md-4"></div>
                    <div class="col-md-4">
                        <asp:CheckBox ID="activoChk" runat="server" Checked="true" />
                        <asp:Label ID="Label7" runat="server" CssClass="control-label" Text="Activo"></asp:Label>
                    </div>
                </div>

            </div>
        </div>

        <!-- Modal para carga de excel de usuarios -->
        <div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
            <div class="modal-dialog" role="document">
                <div class="modal-content" style="border: 3px solid #FFF; border: 5px solid #fff; color: #000;">
                    <div class="modal-header" style="background-color: #fff;">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span
                                aria-hidden="true">&times;</span></button>
                        <h4 class="modal-title" id="myModalLabel">Cargar Archivo Excel</h4>
                    </div>
                    <div class="modal-body">
                        <h4 style="color: #000;">Seleccionar Archivo a Cargar (.xls)</h4>
                        <p style="color: #000;">
                            <asp:RadioButtonList ID="rdbList1" runat="server"></asp:RadioButtonList>
                        </p>
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="subirBtn" runat="server" Text="Cargar" CssClass="btn btn-primary"
                            CausesValidation="false" OnClick="subirBtn_Click" />
                        <button type="button" class="mb-xs mt-xs mr-xs btn btn-warning"
                            data-dismiss="modal">Cancelar</button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Modal para la captura de imagenes-->
        <div class="modal fade" id="modalCargaArchivos" tabindex="-1" role="dialog" aria-labelledby="myModalLabel">
            <div class="modal-dialog" role="document">
                <div class="modal-content" style="border: 3px solid #FFF; border: 5px solid #fff; color: #000;">
                    <div class="modal-header" style="background-color: #fff;">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span
                                aria-hidden="true">&times;</span></button>
                        <h4 class="modal-title" id="lblmodalCargaArchivos">Cargar Archivo Excel (.xls)</h4>
                    </div>
                    <div class="modal-body">
                        <h4 style="color: #000;">Subir Carga Masiva de Productos</h4>
                        <p style="color: #000;">
                            <asp:FileUpload ID="fuImagen" accept=".xls" runat="server" />
                        </p>
                    </div>
                    <div class="modal-footer">
                        <asp:Button ID="Button1" runat="server" Text="Cargar" CssClass="btn btn-primary"
                            CausesValidation="false" OnClick="CargarArchivo_Click" />
                        <button type="button" class="mb-xs mt-xs mr-xs btn btn-warning"
                            data-dismiss="modal">Cancelar</button>
                    </div>
                </div>
            </div>
        </div>

        <script>
            function abrirModal() {
                $("#myModal").modal();
            }

            function abrirModalArchivos() {
                $("#modalCargaArchivos").modal();
            }
        </script>
        
    </asp:Content>