<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReporteHoraXHora_Widget.ascx.cs" Inherits="widgetsProduccion_ReporteHoraXHora_Widget" %>

<style>
    /* 1. TUS VARIABLES DE COLOR (Globales) */
    :root {
      --primary-color: #0d6efd;
      --secondary-color: #6c757d;
      --success-color: #198754;
      --danger-color: #dc3545;
      --warning-color: #ffc107;
      --info-color: #0dcaf0;
      --light-color: #f8f9fa;
      --dark-color: #212529;
      --primary:     #3a86ff;
      --info:        #4cc9f0;
      --success:     #2dc653;
      --danger:      #e63946;
      --warning:     #ffc300;
      --light:       #f8f9fa;
      --dark:        #212529;
      --gray:        #6c757d;
      --gray-light:  #e9ecef;
      --gray-dark:   #343a40;
      --border:      #dee2e6;
      --shadow:      rgba(0, 0, 0, 0.1);
    }

    /* 2. ESTILOS DE TABLA (Ajustados: Grande pero no Gigante) */
    .tabla-grande {
        font-size: 16px; /* Bajó de 20px */
        width: 100%;
        margin-bottom: 0;
        border: none !important; 
    }
    
    .tabla-grande th {
        text-align: center;
        background-color: var(--primary-color);
        color: white;
        padding: 8px !important; /* Bajó de 10px */
        font-size: 18px; /* Bajó de 22px */
        border: none !important;
    }

    .tabla-grande td {
        padding: 8px !important; /* Bajó de 12px (Menos aire vertical) */
        vertical-align: middle !important;
        border-color: var(--border) !important;
        color: var(--dark-color);
        border-left: none !important;
        border-right: none !important;
    }

    /* 3. ESTILO FILA TOTAL (Destacada pero coherente) */
    .fila-total-destacada td {
        font-size: 24px !important; /* Bajó de 32px */
        font-weight: 900 !important;
        background-color: var(--light-color) !important; 
        color: var(--primary-color);
        border-top: 3px solid var(--primary-color) !important;
    }

    /* Textos de Scrap */
    .texto-scrap {
        color: var(--danger-color);
        font-weight: bold;
    }
    
    .texto-scrap-cero {
        color: var(--gray-light); 
    }

    /* 4. AJUSTES DEL PANEL (Sin bordes) */
    .panel-custom {
        border: none !important;
        box-shadow: none !important;
        height: 100%;
        margin-bottom: 0;
    }

    .panel-custom > .panel-heading {
        background-color: var(--primary-color);
        color: white;
        padding: 10px;
        border: none !important;
        border-radius: 4px 4px 0 0;
    }

    /* Scrollbar */
    .panel-body::-webkit-scrollbar { width: 8px; }
    .panel-body::-webkit-scrollbar-track { background: var(--light-color); }
    .panel-body::-webkit-scrollbar-thumb { background: var(--secondary-color); border-radius: 4px; }

    .selector-molde-container {
        padding: 10px;
        background-color: var(--light-color);
        border-bottom: 1px solid var(--border);
    }
</style>
<div class="panel panel-primary panel-custom">
    
    <div class="panel-heading text-center">
        <h3 class="panel-title" style="font-size: 24px; font-weight: bold;">
            <asp:Label ID="lblTituloWidget" runat="server" Text="Hora Por Hora"></asp:Label>
        </h3>
    </div>

    <asp:Panel ID="pnlSelectorMolde" runat="server" CssClass="selector-molde-container" Visible="false">
        <div class="row">
            <div class="col-xs-12">
                <div class="input-group">
                    <span class="input-group-addon" id="lblMoldeAddon" style="font-weight:bold;">Molde:</span>
                    <asp:DropDownList ID="ddlMoldes" runat="server" 
                        CssClass="form-control input-lg" 
                        AutoPostBack="true" 
                        OnSelectedIndexChanged="ddlMoldes_SelectedIndexChanged"
                        style="font-weight:bold; color: var(--primary-color);">
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </asp:Panel>

    <div class="panel-body" style="padding: 0; height: calc(100% - 105px); overflow-y: auto; border: none !important;">
        <asp:ListView ID="lvReporteHxH" runat="server">
            <LayoutTemplate>
                <table class="table table-striped tabla-grande">
                    <thead>
                        <tr>
                            <th style="width: 30%;">Hr</th>
                            <th style="width: 35%;">Real</th>
                            <th style="width: 35%;">Scrap</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr id="itemPlaceholder" runat="server"></tr>
                    </tbody>
                </table>
            </LayoutTemplate>
            <ItemTemplate>
                <tr class='<%# Eval("ClaseCss") %>'>
                    <td class="text-center"><%# Eval("Hora") %></td>
                    <td class="text-center" style="font-weight:bold;"><%# Eval("Real") %></td>
                    <td class="text-center">
                        <span class='<%# (int)Eval("Scrap") > 0 ? "texto-scrap" : "texto-scrap-cero" %>'>
                            <%# Eval("Scrap") %>
                        </span>
                    </td>
                </tr>
            </ItemTemplate>
            <EmptyDataTemplate>
                <div class="alert text-center" style="background-color: var(--warning-color); color: var(--dark-color); margin: 20px; font-size: 16px;">
                    <strong><i class="glyphicon glyphicon-warning-sign"></i></strong> Sin datos este turno.
                </div>
            </EmptyDataTemplate>
        </asp:ListView>
    </div>
</div>