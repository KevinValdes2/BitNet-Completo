<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Configuracion.aspx.cs" Inherits="Configuracion" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--Botones para el ABC de Perfiles-->
    <div class="operaciones">
        <asp:LinkButton ID="guardarLbtn" runat="server" OnClick="guardarLbtn_Click" CausesValidation="true" CssClass="enlaze" ToolTip="Guardar Registro">
            <i class="fa fa-floppy-o fa-2x"></i>
        </asp:LinkButton>
    </div>
    <!--Titulo de la Página-->
    <center>
        <h3>Sistema</h3>
    </center>
    <p>&nbsp;</p>
    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!--correo para embarques-->
            <div class="form-group">
                <asp:Label ID="Label4" runat="server" Text="Enviar Correos Embarque:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <textarea name="correoEmbTxt" id="correoEmbTxt" class="form-control" runat="server" cols="10" rows="5"></textarea>
                </div>
            </div>
            <!--Datos smtp-->
            <div class="form-group">
                <asp:Label ID="Label5" runat="server" Text="Smtp:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="smtpTxt" id="smtpTxt" runat="server" class="form-control" />
                </div>
            </div>
            <div class="form-group">
                <asp:Label ID="Label6" runat="server" Text="Correo Smtp:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="correoSmtpTxt" id="correoSmtpTxt" runat="server" class="form-control" />
                </div>
            </div>
            <!-- Puerto del correo -->
            <div class="form-group">
                <asp:Label ID="Label8" runat="server" Text="Puerto:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="puertoTxt" id="puertoTxt" runat="server" class="form-control" />
                </div>
            </div>
            <!-- Intervalo de reportes -->
            <div class="form-group">
                <asp:Label ID="Label9" runat="server" Text="Intervalo de Reportes (segundos):" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="intervaloReportesTxt" id="intervaloReportesTxt" runat="server" class="form-control" />
                </div>
            </div>
            <!-- Horas de ajuste -->
            <div class="form-group">
                <asp:Label ID="Label10" runat="server" Text="Horas de Ajuste:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="horasAjusteTxt" id="horasAjusteTxt" runat="server" class="form-control" />
                </div>
            </div>
            <div class="form-group">
                <asp:Label ID="Label7" runat="server" Text="Password Smtp:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox runat="server" ID="passwordSmtpTxt" TextMode="Password" CssClass="form-control"></asp:TextBox>
                </div>
            </div>
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Carpeta Alertas:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <input type="text" name="alertasTxt" id="alertasTxt" runat="server" class="form-control" />
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" CssClass="label label-danger" runat="server" ForeColor="White"
                        ErrorMessage="Falta la Carpeta de las Alertas !" ControlToValidate="alertasTxt"></asp:RequiredFieldValidator>
                </div>
            </div>
            <div class="form-group">
                <asp:Label ID="lblImpresion" runat="server" CssClass="col-md-4 control-label" Text="Seleccione el modo de impresión"></asp:Label>
                <div class="col-md-4 row">
                    <div class="col-md-6">
                        <asp:RadioButton ID="radioZPL" runat="server" Checked="true" GroupName="rgImpresion" onclick="mostrarCarpetaImpresiones();" />
                        Impresión ZPL
                    </div>
                    <div class="col-md-6">
                        <asp:RadioButton ID="radioServer" runat="server" Checked="false" GroupName="rgImpresion" onclick="mostrarCarpetaImpresiones();" />
                        Impresión Server
                    </div>
                </div>
            </div>
            <div class="form-group" id="divPathImpresiones">
                <asp:Label ID="lblPath" runat="server" CssClass="col-md-4 control-label" Text="Carpeta de Impresiones"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtPathImpresiones" runat="server" CssClass="form-control" placeholder="Carpeta donde se colocarán los archivos"></asp:TextBox>
                </div>
            </div>

            <div class="form-group">
                <asp:Label ID="Label2" runat="server" CssClass="col-md-4 control-label" Text="Reportar piezas terminadas a ERP ORACLE"></asp:Label>
                <div class="col-md-4 row">
                    <div class="col-md-6">
                        <asp:RadioButton ID="RadioNoReporteo" runat="server" Checked="true" GroupName="rgReporteo" onclick="mostrarCarpetaReporteo();" />
                        NO
                    </div>
                    <div class="col-md-6">
                        <asp:RadioButton ID="RadioSiReporteo" runat="server" Checked="false" GroupName="rgReporteo" onclick="mostrarCarpetaReporteo();" />
                        SI
                    </div>
                </div>
            </div>
            <div class="form-group" id="divPathReporteoERP">
                <asp:Label ID="Label3" runat="server" CssClass="col-md-4 control-label" Text="Carpeta de Reporte Oracle"></asp:Label>
                <div class="col-md-4">
                    <asp:TextBox ID="txtPathERP" runat="server" CssClass="form-control" placeholder="Carpeta donde se colocarán los archivos"></asp:TextBox>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript">
        function mostrarCarpetaImpresiones() {
            var radioServer = document.getElementById('<%= radioServer.ClientID %>');
            var divPathImpresiones = document.getElementById('divPathImpresiones');

            if (radioServer.checked) {
                divPathImpresiones.style.display = 'block';
            } else {
                divPathImpresiones.style.display = 'none';
            }
        }

        window.onload = function () {
            mostrarCarpetaImpresiones();
        }
    </script>

    <script type="text/javascript">
        function mostrarCarpetaReporteo() {
            var RadioSiReporteo = document.getElementById('<%= RadioSiReporteo.ClientID %>');
            var divPathReporteoERP = document.getElementById('divPathReporteoERP');

            if (RadioSiReporteo.checked) {
                divPathReporteoERP.style.display = 'block';
            } else {
                divPathReporteoERP.style.display = 'none';
            }
        }

        window.onload = function () {
            mostrarCarpetaReporteo();
        }
    </script>

</asp:Content>
