<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Apendices/Apendice.master" AutoEventWireup="true" CodeFile="RecuperarGolpes.aspx.cs" Inherits="RecuperarGolpes" %>

<asp:Content ID="ContentStyles" ContentPlaceHolderID="StylesPlaceHolder" runat="server">
    <style>
        :root {
            --primary: #3a86ff;
            --primary-dark: #145dc4;
            --info: #4cc9f0;
            --success: #2dc653;
            --success-dark: #27ae60;
            --danger: #e63946;
            --warning: #ffc300;
            --light: #f8f9fa;
            --dark: #212529;
            --gray: #6c757d;
            --gray-light: #e9ecef;
            --gray-dark: #343a40;
            --border: #dee2e6;
            --body-bg: #edf0f6;
            --border-radius: 0.75rem;
            --shadow: rgba(0, 0, 0, 0.1);
            --transition-default: all 0.15s ease-in-out;
        }

        /* títulos */
        .page-title {
            color: var(--dark);
            font-weight: 700;
            position: relative;
            padding-bottom: 0.75rem;
        }
        .page-title::after {
            content: '';
            position: absolute;
            left: 50%;
            bottom: 0;
            transform: translateX(-50%);
            width: 80px;
            height: 3px;
            background-color: var(--primary);
            border-radius: 2px;
        }
    </style>
</asp:Content>

<asp:Content ID="ContentBody" ContentPlaceHolderID="ContentPlaceHolderMPR" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    
    <div class="col-6 py-1">
        <div class="row my-4">
            <div class="col-12 text-center">
                <h1 runat="server" id="lblTitulo" class="page-title">Recuperar Golpes</h1>
                <p class="text-black mb-0" style="font-size:1.25rem;">Selecciona uno o varios registros con error para recuperarlos.</p>

                <!-- WL y Cavity -->
                <div class="mt-2">
                    <span class="badge bg-secondary">WL:</span>
                    <asp:Label ID="lblIdWl" runat="server" CssClass="badge bg-dark ms-1"></asp:Label>

                    <span class="badge bg-info text-dark ms-3">Cavity:</span>
                    <asp:Label ID="lblCavity" runat="server" CssClass="badge bg-light text-dark ms-1"></asp:Label>
                </div>
            </div>
        </div>

        <div class="row justify-content-center">
            <div class="col-8">
                <!-- Alertas -->
                <asp:Panel ID="pnlValidacion" runat="server" CssClass="alert d-none" Visible="false">
                    <asp:Literal ID="litValidacion" runat="server"></asp:Literal>
                </asp:Panel>
        
                <asp:Panel ID="pnlAccion" runat="server" CssClass="alert d-none" Visible="false">
                    <asp:Literal ID="litAccion" runat="server"></asp:Literal>
                </asp:Panel>
        
                <asp:Panel ID="pnlParametrosFaltantes" runat="server" CssClass="alert alert-warning d-none" Visible="false">
                    Falta el parámetro <strong>variablePlc</strong> en la URL. Usa: <code>&amp;variablePlc=2</code> (u otro valor).
                </asp:Panel>
                <asp:Panel ID="pnlSinRegistros" runat="server" CssClass="alert alert-info d-none" Visible="false">
                    No hay registros con error para los filtros actuales.
                </asp:Panel>
            </div>
        </div>

        <!-- Lista -->
        <div class="row justify-content-center">
            <div class="col-8">
                <asp:Repeater ID="rptErrores" runat="server">
                    <HeaderTemplate>
                        <div class="list-group" id="listaErrores">
                    </HeaderTemplate>

                    <ItemTemplate>
                        <!-- Solo se habilita si es error ('FALTA CONFIGURACION' o 'SIN DATOS') -->
                        <button type="button"
                                class="list-group-item list-group-item-action d-flex justify-content-between align-items-center selectable-item mb-2"
                                data-id='<%# Eval("id") %>'
                                data-variable='<%# Eval("variable") %>'
                                data-status='<%# Eval("status") %>'
                                data-idwl='<%# Eval("idWL") %>'
                                data-fecha='<%# Eval("fechaCreacion","{0:yyyy-MM-dd HH:mm:ss}") %>'
                                <%# (Eval("status") != null && (
                                        Eval("status").ToString() == "FALTA CONFIGURACION" ||
                                        Eval("status").ToString() == "SIN DATOS"
                                    ) ? "" : "disabled") %>>
                            <div class="text-start p-1">
                                <div class="fw-bold" style="font-size:1.5rem;"><%# Eval("fechaCreacion", "{0:dd/MM/yyyy HH:mm:ss}") %></div>
                                <small style="font-size:1.25rem;"><%# Eval("descripcionError") %></small>
                            </div>
                        </button>
                    </ItemTemplate>

                    <FooterTemplate>
                        </div>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>

        <!-- Botones -->
        <div class="row mt-3 justify-content-center">
            <div class="col-2">
            <asp:Button ID="btnRegresarPrincipal" runat="server"
                CssClass="btn btn-danger btn-lg w-100"
                Text="Cancelar"
                UseSubmitBehavior="false"
                OnClick="btnRegresarPrincipal_Click" />
            </div>
            <div class="col-3">
            <asp:Button ID="btnRecuperarSeleccionados" runat="server"
                CssClass="btn btn-primary btn-lg w-100"
                Text="Recuperar Golpes"
                UseSubmitBehavior="false"
                OnClick="btnRecuperarSeleccionados_Click" />
            </div>
            <div class="col-3">
            <asp:Button ID="btnGolpeVacio" runat="server"
                CssClass="btn btn-warning btn-lg w-100"
                Text="Golpe Vacio"
                UseSubmitBehavior="false"
                OnClick="btnGolpeVacio_Click" />
            </div>
        </div>

        <!-- Hidden Fields -->
        <asp:HiddenField ID="hdfSeleccionados" runat="server" />
        <asp:HiddenField ID="hdnConfigValida" runat="server" />
    </div>
</asp:Content>

<asp:Content ID="ContentScripts" ContentPlaceHolderID="ScriptsPlaceHolder" runat="server">
<script type="text/javascript">
// Selección múltiple: alterna "active" y guarda IDs, pero solo si config válida y si el status es de error
document.addEventListener('DOMContentLoaded', function () {
    function isConfigValida() {
        var hf = document.getElementById('<%= hdnConfigValida.ClientID %>');
        return (hf && (hf.value || '').toLowerCase() === 'true');
    }

    // Deshabilita botón Recuperar si la config no es válida
    var btnRecuperar = document.getElementById('<%= btnRecuperarSeleccionados.ClientID %>');
    if (!isConfigValida() && btnRecuperar) {
        btnRecuperar.setAttribute('disabled', 'disabled');
    }

    document.addEventListener('click', function (e) {
        var item = e.target && e.target.closest('.selectable-item');
        if (!item) return;

        // Si la config no es válida, no permitir selección
        if (!isConfigValida()) return;

        // Solo errores: 'FALTA CONFIGURACION' o 'SIN DATOS'
        var status = item.getAttribute('data-status') || '';
        var s = status.toUpperCase().trim();
        if ((s !== 'FALTA CONFIGURACION' && s !== 'SIN DATOS') || item.hasAttribute('disabled')) return;

        // Alternar estado visual
        item.classList.toggle('active');

        // Recolectar IDs seleccionados
        var activos = document.querySelectorAll('.selectable-item.active');
        var ids = [];
        for (var i = 0; i < activos.length; i++) {
            var id = activos[i].getAttribute('data-id');
            if (id) { ids.push(id); }
        }

        // Setear hidden
        var hf = document.getElementById('<%= hdfSeleccionados.ClientID %>');
        if (hf) { hf.value = ids.join(','); }
    });
});
</script>
</asp:Content>
