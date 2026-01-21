﻿<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NotificacionesAdd.aspx.cs" Inherits="Aplicacion_NotificacionesAdd" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <!-- The above 3 meta tags *must* come first in the head; any other head content must come *after* these tags -->
    <title>Modificar Paquete</title>

    <!-- Bootstrap -->
    <link href="../css/bootstrap.min.css" rel="stylesheet" />
    <link href="../css/paginado.css" rel="stylesheet" />

    <!--Fontawesome-->
    <link href="../css/font-awesome.css" rel="stylesheet" />

    <!-- HTML5 shim and Respond.js for IE8 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 9]>
      <script src="https://oss.maxcdn.com/html5shiv/3.7.3/html5shiv.min.js"></script>
      <script src="https://oss.maxcdn.com/respond/1.4.2/respond.min.js"></script>
    <![endif]-->
    <style>
        .without_ampm::-webkit-datetime-edit-ampm-field {
           display: none;
         }
         input[type=time]::-webkit-clear-button {
           -webkit-appearance: none;
           -moz-appearance: none;
           -o-appearance: none;
           -ms-appearance:none;
           appearance: none;
           margin: -10px; 
         }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <!--titulo-->
            <h3 class="text-center">Agregar Notificacion</h3>
            <div class="container">
                <div class="form-inline">
                    <div class="form-group">
                        <a href="Notificaciones.aspx?idTMuerto=<%= Request.QueryString["idTMuerto"] %>" class="btn btn-primary">Regresar
                        </a>
                    </div>
                </div>
                <p>&nbsp;</p>
                <div class="form-horizontal">

                    <!--Tipo-->
                    <div class="form-group">
                        <asp:Label ID="Label2" runat="server" Text="Tipo de Notificacion" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <asp:DropDownList ID="ddlTipo" runat="server" CssClass="form-control" OnSelectedIndexChanged="ddlTipo_SelectedIndexChanged" AutoPostBack="true">
                                <asp:ListItem Value="1">Correo</asp:ListItem>
                                <asp:ListItem Value="2">WhatsApp</asp:ListItem>
                                <asp:ListItem Value="3">Telegram</asp:ListItem>
                            </asp:DropDownList>
                            <span>&nbsp;</span>
                        </div>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label1" runat="server" Text="Medio (correo o número)" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="txtMedio" id="txtMedio" runat="server" class="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtMedio"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el medio de notificacion !"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label3" runat="server" Text="Nombre Receptor" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="txtMedio" id="txtNombreReceptor" runat="server" class="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txtNombreReceptor"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el nombre del receptor !"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label4" runat="server" Text="Tiempo Retraso" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <!-- Usamos type="datetime" para personalizar el input -->
                            <input type="datetime" name="txtTiempo" id="txtTiempo" runat="server" 
                                   class="form-control without_ampm" 
                                   placeholder="hh:mm:ss" 
                                   pattern="^([0-1][0-9]|2[0-3]):([0-5][0-9]):([0-5][0-9])$"
                                   required oninput="validateTime(this)" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtTiempo"
                                CssClass="label label-danger" ForeColor="white" runat="server" 
                                ErrorMessage="Falta el tiempo retraso!"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <div class="form-group">
                        <asp:Label ID="Label5" runat="server" Text="Departamento" CssClass="col-md-4 control-label"></asp:Label>
                        <div class="col-md-4">
                            <input type="text" name="txtDepartamento" id="txtDepartamento" runat="server" class="form-control" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="txtDepartamento"
                                CssClass="label label-danger" ForeColor="white" runat="server" ErrorMessage="Falta el departamento !"></asp:RequiredFieldValidator>
                        </div>
                    </div>

                    <!--Botones-->
                    <div class="form-group text-center">
                        <asp:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-success"
                            OnClick="btnAgregar_Click" />
                    </div>
                </div>
                <center>
                    <asp:Label ID="LabelAlerta" runat="server" Text="" class="label label-danger"></asp:Label></center>
            </div>
        </div>
        <!--Modal Alert-->
        <div class="modal fade" id="modalAlert" tabindex="-1" role="dialog" aria-labelledby="myModalLabel1" aria-hidden="true" data-backdrop="static">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header" style="color: #000;">
                        <h4 class="modal-title" id="myModalLabel1">Aviso</h4>
                    </div>
                    <div class="modal-body fa-2x text-center" style="color: #000;">
                        <asp:Label ID="lblMensaje" runat="server"></asp:Label>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-success fa-2x" data-dismiss="modal" id="Button3">Aceptar</button>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <script>
        function validateTime(input) {
            const regex = /^([0-1][0-9]|2[0-3]):([0-5][0-9]):([0-5][0-9])$/;
            if (!regex.test(input.value)) {
                input.setCustomValidity("El formato debe ser hh:mm:ss y los valores deben estar entre 00:00:00 y 23:59:59.");
            } else {
                input.setCustomValidity("");
            }
        }

        // Prevenir que el input se borre completamente
        document.getElementById('txtTiempo').addEventListener('input', function (e) {
            if (this.value === '') {
                this.value = '00:00:00';
            }
        });

        document.getElementById('txtTiempo').value = '00:00:00';
    </script>
</body>
</html>