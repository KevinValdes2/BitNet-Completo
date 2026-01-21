<%@ Page Title="" Language="C#" MasterPageFile="~/Administracion/Administracion.master" AutoEventWireup="true" CodeFile="PerfilAddOrEdit.aspx.cs" Inherits="PerfilAddOrEdit" %>
<%@ MasterType VirtualPath="~/Administracion/Administracion.master" %>

<asp:Content ID="ContentStyles" ContentPlaceHolderID="StylesPlaceHolder" runat="server">
<link rel="stylesheet" type="text/css" href="css/PaginaFormulario.css"/>
</asp:Content>

<asp:Content ID="ContentBody" ContentPlaceHolderID="ContentPlaceHolderMPR" runat="server">
  <!-- Contenedor principal -->
  <div class="col-3">
    <div class="row my-4">
      <div class="col-12 text-center">
        <h1 runat="server" id="lblTitulo" class="page-title">Titulo De La Pagina</h1>
      </div>
    </div>
    <asp:HiddenField ID="hfPerfilId" runat="server" />
    
    <div class="container-container">
      
      <!-- Campo Nombre -->
      <div class="mb-3">
        <label for="txtNombre" class="form-label">Nombre del Perfil</label>
        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" 
                    placeholder="Ingrese el nombre del perfil" />
        <asp:Label ID="lblNombreDuplicado" runat="server" CssClass="text-danger" 
                  Visible="false"></asp:Label>
        <asp:RequiredFieldValidator 
          ID="rfvNombre" 
          runat="server" 
          ControlToValidate="txtNombre"
          ErrorMessage="El nombre es obligatorio."
          Display="Dynamic"
          CssClass="invalid-feedback"
          ValidationGroup="ValidationGroupPerfiles" />
      </div>

      <!-- Campo Descripción -->
      <div class="mb-3">
        <label for="txtDescripcion" class="form-label">Descripción</label>
        <asp:TextBox ID="txtDescripcion" runat="server"
                    CssClass="form-control" TextMode="MultiLine" Rows="2"
                    placeholder="Describa el propósito y alcance del perfil" />
          <asp:RequiredFieldValidator 
          ID="rfvDescripcion" 
          runat="server" 
          ControlToValidate="txtDescripcion"
          ErrorMessage="La descripción es obligatoria."
          Display="Dynamic"
          CssClass="invalid-feedback"
          ValidationGroup="ValidationGroupPerfiles" />
      </div>

      <!-- Aquí listamos categorías y dentro sus permisos -->
<asp:Repeater ID="rptCategorias" runat="server" OnItemDataBound="rptCategorias_ItemDataBound">
  <ItemTemplate>
    <div class="categoria-card">
      <div class="categoria-header"><%# Eval("categoria") %></div>
      <div class="permisos-list">
        <asp:CheckBoxList 
          ID="cblPermisos" 
          runat="server"
          CssClass="checkboxlist"
          DataTextField="nombre" 
          DataValueField="id"
          RepeatLayout="UnorderedList"
          RepeatDirection="Vertical" />
      </div>
    </div>
  </ItemTemplate>
</asp:Repeater>


      <!-- Botones -->
      <div class="btn-group">
      <asp:Button ID="btnGuardar" runat="server" Text="Guardar" 
                 CssClass="btn btn-save" OnClick="btnGuardar_Click" 
                 ValidationGroup="ValidationGroupPerfiles" />
        <asp:Button ID="btnCancel" runat="server" Text="Cancelar" 
                   CssClass="btn btn-cancelar" OnClick="btnCancel_Click" 
                    CausesValidation="false"
                    UseSubmitBehavior="false"
                    OnClientClick="Page_ValidationActive = false;" />
      </div>

    </div>
  </div>

</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
  <script type="text/javascript">
    function resaltarCamposInvalidos() {
      // 1) Limpiar label duplicado
      var lblDup = document.getElementById('<%= lblNombreDuplicado.ClientID %>');
      if (lblDup) {
        lblDup.innerText = '';
        lblDup.style.display = 'none';
      }

      // 2) Forzar validación de ASP.NET
      if (typeof(Page_ClientValidate) === "function") {
        Page_ClientValidate('ValidationGroupPerfiles');
      }

      // 3) Inicializamos aquí hasError
      var hasError = false;

      // 4) Recorremos validadores para marcar campos
      for (var i = 0; i < Page_Validators.length; i++) {
        var val = Page_Validators[i];
        var ctrl = document.getElementById(val.controltovalidate);
        if (!ctrl) continue;

        if (!val.isvalid) {
          hasError = true;
          ctrl.classList.add('is-invalid');
          val.style.display = 'block';
        } else {
          ctrl.classList.remove('is-invalid');
          val.style.display = 'none';
        }
      }

      // 5) Si hubo errores, lanzamos el toast
      if (hasError) {
        Swal.fire({
          toast: true,
          position: 'top-end',
          icon: 'warning',
          title: 'Corrige los campos marcados',
          customClass: { popup: 'colored-toast swal2-icon-warning' },
          showConfirmButton: false,
          timer: 2800,
          timerProgressBar: true
        });
      }
    }

    // Al hacer click en "Guardar"
    document.addEventListener("DOMContentLoaded", function() {
      var btn = document.getElementById('<%= btnGuardar.ClientID %>');
      if (btn) {
        btn.addEventListener('click', function(e) {
          setTimeout(resaltarCamposInvalidos, 0);
        });
      }
    });

    // También tras UpdatePanel
    if (window.Sys && Sys.WebForms && Sys.WebForms.PageRequestManager) {
      Sys.WebForms.PageRequestManager.getInstance()
        .add_endRequest(resaltarCamposInvalidos);
    }
  </script>
</asp:Content>
