<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Importar.aspx.cs" Inherits="Importar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <script>
        function error()
        {
            alert("Solo se permiten archivos con extensión xls o xlsx")
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--Titulo de la Página-->
    <center><h3>Importar</h3></center>
    <p>&nbsp;</p>
    <!--Formulario-->
    <div class="container">
        <div class="form-horizontal">
            <!--tiempo de espera-->
            <div class="form-group">
                <asp:Label ID="Label1" runat="server" Text="Seleccionar Archivo de SAP:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                    <asp:FileUpload ID="excelFu" runat="server" /><br />
                    <asp:Button ID="subirBtn" runat="server" CssClass="btn btn-primary" Text="Subir. Incluye respaldo automático " OnClick="subirBtn_Click" />
                </div>
                <div class="col-md-4">
                    <asp:Button ID="respaldarBtn" runat="server" CssClass="btn btn-primary" Text="Respaldar" />
                    <br />
                    <br />
                    <asp:Button ID="restaurarBtn" runat="server" CssClass="btn btn-primary" Text="Restaurar" />
                </div>
                
            </div>
            <!--botones-->
            <div class="form-group">
                <div class="col-md-12 text-center">
                    
                </div>
                
            </div>
            <p>&nbsp;</p>
            <!--ultima-->
            <div class="form-group">
                <asp:Label ID="Label3" runat="server" Text="Ultima Modificación:" CssClass="col-md-4 control-label"></asp:Label>
                <div class="col-md-4">
                     <input type="text" name="modTxt" id="modTxt" runat="server" readonly="readonly" class="form-control" />
                </div>
            </div>
        </div>
    </div>
</asp:Content>

