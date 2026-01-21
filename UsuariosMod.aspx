<%@ Page Language="C#" AutoEventWireup="true" CodeFile="UsuariosMod.aspx.cs" Inherits="UsuariosMod" %>

    <!DOCTYPE html>

    <html xmlns="http://www.w3.org/1999/xhtml">

    <head runat="server">
        <meta charset="utf-8">
        <meta http-equiv="X-UA-Compatible" content="IE=edge">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
        <title>Buscar Usuarios</title>

        <!-- Bootstrap -->
        <link href="css/bootstrap.min.css" rel="stylesheet" />

        <!--Fontawesome-->
        <link href="css/font-awesome.css" rel="stylesheet" />

        <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
        <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
        <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
        <script>
            function enviar(id, nombre, usuario, pass, perfil, activo, qr, numeroEmpleado, idDepartamento) {
                window.opener.$("[id*='nombreTxt']").val(nombre);
                window.opener.$("[id*='usuarioTxt']").val(usuario); // Corregido
                window.opener.$("[id*='NumUsuarioTxt']").val(numeroEmpleado);
                window.opener.$("[id*='QRUsuarioTxt']").val(qr);
                window.opener.$("[id*='passTxt']").val(pass); // Corregido
                window.opener.$("[id*='perfilDdl']").val(perfil); // Corregido
                window.opener.$("[id*='ddlDepartamentos']").val(idDepartamento);
                window.opener.$("[id*='idUser']").val(id);

                if (activo == 'True') {
                    window.opener.$("[id*='activoChk']").prop("checked", "checked");
                } else {
                    window.opener.$("[id*='activoChk']").prop("checked", "");
                }

                window.close();
            }

            //funcion para saber que parametros utilizar
            function parametros() {
                var parametro = "";
                //verificamos si los campos están vacios
                if ($("[id*='nombreTxt']").val() != "") {
                    parametro += " WHERE Nombre LIKE '%" + $("[id*='nombreTxt']").val() + "%'"
                }
                //asignamos el valor de la variable a un input tipo hidden
                $("[id*='hdParametrosUsuarios']").val(parametro)
            }

        </script>
    </head>

    <body>
        <form id="form1" runat="server">
            <div>
                <!--titulo-->
                <center>
                    <h3>Buscar Usuarios</h3>
                </center>

                <div class="container">
                    <div class="form-inline">
                        <div class="form-group">
                            <asp:Label ID="Label1" runat="server" Text="Nombre" CssClass="form-control-static">
                            </asp:Label>
                            <asp:TextBox ID="nombreTxt" CssClass="form-control form-inline" runat="server">
                            </asp:TextBox>
                        </div>

                        <div class="form-group">
                            <asp:Button ID="enviarBtn" runat="server" OnClick="enviarBtn_Click"
                                CssClass="btn btn-primary" OnClientClick="parametros()" Text="Buscar" />
                        </div>
                    </div>
                    <p>&nbsp;</p>
                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" AllowPaging="true"
                        PageSize="10" ShowFooter="false" CssClass="table table-hover table-bordered table-condensed"
                        AllowSorting="true" OnPageIndexChanging="GridView1_PageIndexChanging"
                        OnSorting="GridView1_Sorting">
                        <Columns>
                            <asp:TemplateField HeaderText="Seleccionar" HeaderStyle-BackColor="#337ab7"
                                HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                                <ItemTemplate>

                                    <a href="javascript:enviar(
                                    <%# Eval(" ID") %>,
                                        '<%# Eval("Nombre") %>',
                                            '<%# Eval("Usuario") %>',
                                                '<%# Eval("Contrasena") %>',
                                                    '<%# Eval("perfil") %>',
                                                        '<%# Eval("Activo") %>',
                                                            '<%# Eval("qr") %>',
                                                                '<%# Eval("numeroEmpleado") %>',
                                                                    '<%# Eval("idDepartamento") %>')">
                                                                        <i class="fa fa-arrow-left"></i>
                                    </a>

                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Nombre" HeaderText="Nombre" SortExpression="Nombre"
                                HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Perfil" SortExpression="Descripcion"
                                HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                            <asp:BoundField DataField="Usuario" HeaderText="Usuario" SortExpression="Usuario"
                                HeaderStyle-BackColor="#337ab7" HeaderStyle-ForeColor="White" />
                            <asp:TemplateField HeaderText="Seleccionar" HeaderStyle-BackColor="#337ab7"
                                HeaderStyle-ForeColor="White" ItemStyle-CssClass="text-center">
                                <ItemTemplate>
                                    <%# contraseña(Eval("Activo").ToString()) %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Activo" HeaderStyle-BackColor="#337ab7"
                                HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <i class="fa <%# clase(Eval(" Activo")) %> fa-2x"></i>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <asp:HiddenField ID="hdParametrosUsuarios" runat="server" />
            <asp:HiddenField ID="hdOrden" runat="server" Value="ASC" />
        </form>
        <p>&nbsp;</p>
        <!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
        <script src="js/jquery.min.js"></script>
        <!-- Include all compiled plugins (below), or include individual files as needed -->
        <script src="js/bootstrap.min.js"></script>
    </body>
    </html>