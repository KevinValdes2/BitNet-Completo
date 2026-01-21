<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="SubProceso.aspx.cs" Inherits="Aplicacion_SubProceso" ValidateRequest="false" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <!-- Centrado vertical y horizontal -->
        <div class="row justify-content-center align-items-center" style="height:100vh;">
            <div class="col-md-6">
                <div class="card shadow">
                    <div class="card-body">
                        <h2 class="card-title text-center mb-4">Escanear etiqueta</h2>
                        
                        <!-- TextBox visible y centrado para el escaneo -->
                        <asp:TextBox 
                        ID="txtBarcode" 
                        runat="server" 
                        AutoPostBack="true" 
                        OnTextChanged="validarEtiqueta" 
                        CssClass="barcodeInput" 
                        autocomplete="off">
                    </asp:TextBox>
                    
                        
                        <!-- Label para transmitir el mensaje (se oculta en pantalla) -->
                        <asp:Label 
                            ID="lblAnuncio" 
                            runat="server" 
                            CssClass="d-none">
                        </asp:Label>
                        
                        <!-- Botón cancelar -->
                        <div class="text-center mt-4">
                            <asp:Button 
                                ID="btnCancelar" 
                                runat="server" 
                                Text="Cancelar" 
                                CssClass="btn btn-danger" 
                                OnClick="btnCancelar_Click" 
                                CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

    <!-- Modal de Bootstrap mejorado para centrado perfecto -->
    <div class="modal fade" id="alertModal" tabindex="-1" role="dialog" aria-labelledby="alertModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered modal-lg" role="document">
            <div class="modal-content">
                <div class="modal-header" id="alertModalHeader">
                    <h4 class="modal-title font-weight-bold" id="alertModalLabel">
                        <i class="fas fa-bell mr-2"></i> Alerta
                    </h4>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Cerrar">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body text-center py-4">
                    <div class="icon-container mb-3">
                        <!-- Icono de éxito (se muestra/oculta mediante JavaScript) -->
                        <i id="iconSuccess" class="fas fa-check-circle text-success" style="font-size: 48px; display: none;"></i>
                        <!-- Icono de advertencia (se muestra/oculta mediante JavaScript) -->
                        <i id="iconWarning" class="fas fa-exclamation-triangle text-warning" style="font-size: 48px; display: none;"></i>
                    </div>
                    <asp:Label ID="lblAnuncioModal" runat="server" CssClass="mensaje-modal"></asp:Label>
                </div>
            </div>
        </div>
    </div>
    
    <style>
        /* Actualización de estilos para el TextBox "txtBarcode" (clase barcodeInput) */
        .barcodeInput {
            display: block;
            margin: 0 auto 20px auto; /* Centrado horizontal con margen inferior */
            width: 80%;             /* Ancho ajustable */
            padding: 10px;
            font-size: 16px;
            border: 2px solid #ccc;
            border-radius: 4px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }
        
        /* Estilos para mejorar el centrado del modal */
        .modal-dialog {
            display: flex;
            align-items: center;
            min-height: calc(100% - 1rem);
        }
        
        /* Estilos para hacer el modal más grande y vistoso */
        .modal-lg {
            max-width: 600px;
        }
        
        /* Estilos para el texto del mensaje */
        .mensaje-modal {
            font-size: 24px;
            font-weight: 500;
            display: block;
            line-height: 1.4;
        }
        
        /* Estilos para los encabezados del modal */
        .modal-header {
            padding: 1rem 1.5rem;
        }
        
        .modal-header .modal-title {
            font-size: 26px;
        }
        
        /* Estilos para el cuerpo del modal */
        .modal-body {
            padding: 1.5rem;
        }
        
        /* Animación suave para el modal */
        .modal.fade .modal-dialog {
            transition: transform 0.3s ease-out;
            transform: translate(0, -50px);
        }
        
        .modal.show .modal-dialog {
            transform: none;
        }
        
        /* Estilos para el icono de cerrar */
        .close {
            font-size: 1.5rem;
        }
        
        /* Estilos para los iconos */
        .icon-container {
            margin-bottom: 20px;
        }
    </style>

    <script>
        $(document).ready(function () {
            // Al presionar Enter, Tab u otra tecla, se remueve el foco para disparar el TextChanged.
            $('#<%= txtBarcode.ClientID %>').on('keydown', function (e) {
                if (e.key === 'Enter' || e.keyCode === 13 || e.key === 'Tab' || e.keyCode === 9) {
                    e.preventDefault();
                    $(this).blur();
                }
            });

            // Mantener el foco en el campo de entrada
            $('#<%= txtBarcode.ClientID %>').focus();
            
            // Asegurar que el campo de entrada reciba el foco cuando se hace clic en cualquier parte de la página
            $(document).on('click', function() {
                $('#<%= txtBarcode.ClientID %>').focus();
            });

            // Leer el mensaje enviado desde el servidor (lblAnuncio está oculto).
            var anuncio = $('#<%= lblAnuncio.ClientID %>').text().trim();
            if (anuncio !== "") {
                var modalHeader = $('#alertModalHeader');
                // Si el mensaje contiene "actualizado", se considera correcto (tonos verdes).
                if (anuncio.toLowerCase().indexOf("actualizado") !== -1) {
                    modalHeader.removeClass("bg-warning text-dark").addClass("bg-success text-white");
                    $('#iconSuccess').show();
                    $('#iconWarning').hide();
                } else {
                    // Caso de error: se asigna estilo amarillo (warning).
                    modalHeader.removeClass("bg-success text-white").addClass("bg-warning text-dark");
                    $('#iconWarning').show();
                    $('#iconSuccess').hide();
                }
                // Se asigna el mensaje al label del modal y se muestra.
                $('#<%= lblAnuncioModal.ClientID %>').text(anuncio);
                
                // Asegurar que el modal está centrado antes de mostrarlo
                $('#alertModal').modal({
                    show: true,
                    backdrop: 'static',
                    keyboard: false
                });
                
                // Cierra el modal automáticamente después de 3 segundos.
                setTimeout(function(){
                    $('#alertModal').modal('hide');
                }, 3000);
            }
            
            // Al cerrar el modal, se reasigna el foco al txtBarcode.
            $('#alertModal').on('hidden.bs.modal', function () {
                $('#<%= txtBarcode.ClientID %>').focus();
            });
        });
    </script>
    <script type="text/javascript">
        function reproducirAudio(nombreAudio) {
            var ruta = '/Linea/assets/sounds/' + nombreAudio;
            var audio = new Audio(ruta);
            audio.play();
        }
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.3/css/all.min.css">
</asp:Content>
