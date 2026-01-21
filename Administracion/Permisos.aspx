<%@ Page Title="" Language="C#" MasterPageFile="~/Administracion/Administracion.master" AutoEventWireup="true" CodeFile="Permisos.aspx.cs" Inherits="Permisos" %>
<%@ MasterType VirtualPath="~/Administracion/Administracion.master" %>


<asp:Content ID="ContentStyles" ContentPlaceHolderID="StylesPlaceHolder" runat="server">
<link rel="stylesheet" type="text/css" href="css/PaginaTabla.css?v=1.0.0"/>
</asp:Content>

<asp:Content ID="ContentBody" ContentPlaceHolderID="ContentPlaceHolderMPR" runat="server">

  <!-- Contenedor principal -->
  <div class="col-6">
    <div class="row my-4">
      <div class="col-12 text-center">
        <h1 runat="server" id="lblTitulo" class="page-title">Permisos</h1>
      </div>
    </div>

    <asp:UpdatePanel ID="upPermisos" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
      <ContentTemplate>
        <div class="container-container">
          <asp:GridView ID="gvPermisos" runat="server" ClientIDMode="Static"
              CssClass="table table-striped table-hover"
              AutoGenerateColumns="false"
              ShowHeaderWhenEmpty="true"
              UseAccessibleHeader="true"
              OnRowCommand="gvPermisos_RowCommand">
            <Columns>
              <asp:BoundField DataField="id" HeaderText="ID" />
              <asp:BoundField DataField="nombre"      HeaderText="Nombre" />
              <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
              <asp:BoundField DataField="categoria"   HeaderText="Categoría" />

              <asp:TemplateField HeaderText="Acciones" ItemStyle-CssClass="text-center">
                <ItemTemplate>
                  <div class="dropdown">
                    <button class="btn-dropdown-menu-tabla" type="button" data-bs-toggle="dropdown">
                      <i class="fa-solid fa-ellipsis-vertical"></i>
                    </button>
                    <ul class="dropdown-menu dropdown-menu-end">
                      <li>
                        <asp:LinkButton runat="server"
                            CssClass="dropdown-item"
                            CommandName="Editar"
                            CommandArgument='<%# Eval("id") %>'>
                          <i class="fa-solid fa-pen icon-edit me-2"></i>Editar
                        </asp:LinkButton>
                      </li>
                      <li>
                        <asp:LinkButton runat="server"
                            CssClass="dropdown-item text-danger"
                            CommandName="Eliminar"
                            CommandArgument='<%# Eval("id") %>'>
                          <i class="fa-solid fa-trash icon-delete me-2"></i>Eliminar
                        </asp:LinkButton>
                      </li>
                    </ul>
                  </div>
                </ItemTemplate>
              </asp:TemplateField>
            </Columns>
          </asp:GridView>
        </div>
<asp:Button ID="btnConfirmDelete" runat="server" OnClick="btnConfirmDelete_Click" Style="display:none;" />
<asp:HiddenField ID="hfDeleteId" runat="server" />
      </ContentTemplate>
        <Triggers>
    <asp:AsyncPostBackTrigger ControlID="btnConfirmDelete" EventName="Click" />
  </Triggers>
    </asp:UpdatePanel>
  </div>



</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
  <script type="text/javascript">
    // 0. Arranca al cargar la página y tras cada postback parcial
    document.addEventListener('DOMContentLoaded', initAll);
    if (typeof(Sys) !== 'undefined') {
      Sys.WebForms.PageRequestManager.getInstance().add_endRequest(initAll);
    }

    function initAll() {
      initDataTable();
    }


    // 2. Inicialización de DataTable (date-eu.js ya cargado en MasterPage)
    function initDataTable() {
      var selector = '#gvPermisos';

      // Destruye instancia previa
      if (window.datatableInstance) {
        window.datatableInstance.destroy();
      }

      // Crea nueva instancia y la guarda en global
      window.datatableInstance = $(selector)
        .addClass('table-responsive-md')
        .DataTable({
          language: {
            url: 'https://cdn.datatables.net/plug-ins/1.11.5/i18n/es-ES.json',
            lengthMenu: "Mostrar _MENU_ registros",
            zeroRecords: "No se encontraron resultados",
            info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
            infoEmpty: "Mostrando 0 registros",
            infoFiltered: "(filtrado de _MAX_ registros totales)",
            search: "Buscar:",
            processing: '<i class="fas fa-sync fa-spin mr-2"></i>Procesando...',
            paginate: {
              first: '<i class="fas fa-angle-double-left"></i>',
              previous: '<i class="fas fa-angle-left"></i>',
              next: '<i class="fas fa-angle-right"></i>',
              last: '<i class="fas fa-angle-double-right"></i>'
            }
          },
          buttons: [
            {
              extend: 'excelHtml5',    // si no quieres que sea Excel, puedes usar simplemente `text` y `action`
              text: '<i class="fa-solid fa-plus"></i> Agregar',
              className: 'btn btn-sm btn-add',
              action: function (e, dt, node, config) {
                // Redirige a la página de Agregar/Editar (sin query string para nuevo)
                window.location.href = 'PermisoAddOrEdit.aspx';
              }
            }
          ],
          columnDefs: [
            { orderable: false, targets: -1 }  // la última columna
          ],
          stateSave: true,
          stateDuration: 600,
          stateSaveParams: function (settings, data) {
            data.search.search = "";
          },
          pageLength: -1,
          paging: false,
          responsive: true,
          processing: true,
          dom:
            "<'row mb-2'<'col-sm-6 d-flex align-items-center'f><'col-sm-6 d-flex justify-content-end align-items-center'B>>" +
            "<'row'<'col-sm-12'tr>>" +
            "<'row'<'col-sm-5'i><'col-sm-7'p>>",
          initComplete: function() {
            $('.dataTables_length select').addClass('form-select form-select-sm');
            $('.dataTables_filter input').addClass('form-control form-control-sm');
            $('.dataTables_filter label').prepend(
              '<i class="fas fa-search mr-2" style="color: var(--primary); margin-right:.5rem;"></i>'
            );
            $('.dataTables_length label').prepend(
              '<i class="fas fa-list-ol mr-2" style="color: var(--primary); margin-right:.5rem;"></i>'
            );
            $(selector).find('thead th')
              .filter('.sorting, .sorting_asc, .sorting_desc')
              .attr('title', 'Haga clic para ordenar');
          },
          drawCallback: function() {
            $('.dataTables_paginate .paginate_button').addClass('btn btn-sm');
          }
        });
    }

 </script>
</asp:Content>
