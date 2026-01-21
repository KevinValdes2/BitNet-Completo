<%@ Page Language="C#" AutoEventWireup="true"
    CodeFile="Error.aspx.cs" Inherits="Error"
    ResponseEncoding="utf-8" UICulture="es-ES" Culture="es-ES" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Error - Sistema</title>
    <!-- Bootstrap CSS -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.2/css/bootstrap.min.css" rel="stylesheet">
    <!-- Bootstrap Icons -->
    <link href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-icons/1.11.2/font/bootstrap-icons.min.css" rel="stylesheet">
    <style>
        :root {
          --primary:      #3a86ff;
          --primary-dark: #145dc4;
          --info:         #4cc9f0;
          --success:      #2dc653;
          --success-dark: #27ae60;
          --danger:       #e63946;
          --warning:      #ffc300;
          --light:        #f8f9fa;
          --dark:         #212529;
          --gray:         #6c757d;
          --gray-light:   #e9ecef;
          --gray-dark:    #343a40;
          --border:       #dee2e6;
          --body-background-color: #edf0f6;
          --shadow:       rgba(0, 0, 0, 0.1);
          --border-radius: 0.75rem;
          --transition:   all 0.15s ease-in-out;
        }
        
        body {
            background-color: var(--body-background-color);
            min-height: 100vh;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }
        
        .error-container {
            background: var(--light);
            border-radius: var(--border-radius);
            box-shadow: 0 4px 12px var(--shadow);
            border: 1px solid var(--border);
        }
        
        .error-icon {
            font-size: 4rem;
            color: var(--danger);
        }
        
        .btn-custom {
            background-color: var(--primary);
            border-color: var(--primary);
            border-radius: var(--border-radius);
            padding: 12px 30px;
            font-weight: 600;
            text-transform: uppercase;
            letter-spacing: 1px;
            transition: var(--transition);
            color: white;
        }
        
        .btn-custom:hover {
            background-color: var(--primary-dark);
            border-color: var(--primary-dark);
            color: white;
        }
        
        .support-alert {
            background-color: var(--success);
            border: none;
            border-radius: var(--border-radius);
            color: white;
        }
        
        .error-details {
            background-color: var(--gray-light);
            border-radius: var(--border-radius);
            border: 2px solid var(--danger);
        }
        
        .detail-label {
            font-weight: 600;
            color: var(--gray-dark);
        }
        
        .detail-value {
            color: var(--dark);
            word-break: break-all;
        }
    </style>
</head>
<body>
    <form runat="server">
        <div class="container-fluid d-flex align-items-center justify-content-center min-vh-100 py-5">
            <div class="row justify-content-center w-100">
                <div class="col-6">
                    <div class="error-container p-5 text-center">
                        <!-- Icono y Título -->
                        <div class="row align-items-center">
                            <div class="col-auto">
                                <i class="bi bi-exclamation-triangle-fill error-icon"></i>
                            </div>
                            <div class="col">
                                <h1 class="display-5 fw-bold text-dark mb-0">
                                    ¡Se ha producido un error!
                                </h1>
                            </div>
                            <div class="col-auto">
                                <i class="bi bi-exclamation-triangle-fill error-icon"></i>
                            </div>
                        </div>
                        
                        <!-- Descripción General -->
                        <p class="lead text-muted mb-4">
                            Ha ocurrido un problema inesperado. Revisa los detalles a continuación.
                        </p>
                        
                        <!-- Detalles del Error -->
                        <div class="error-details p-4 mb-4 text-start">
                            <h5 class="mb-3 text-center">
                                <i class="bi bi-info-circle me-2"></i>
                                Detalles del Error
                            </h5>
                            
                            <div class="row mb-3">
                                <div class="col-md-3">
                                    <span class="detail-label">Tipo:</span>
                                </div>
                                <div class="col-md-9 detail-value">
                                    <asp:Literal ID="litType" runat="server" />
                                </div>
                            </div>
                            
                            <div class="row mb-3">
                                <div class="col-md-3">
                                    <span class="detail-label">Mensaje:</span>
                                </div>
                                <div class="col-md-9 detail-value">
                                    <asp:Literal ID="litMessage" runat="server" />
                                </div>
                            </div>
                            
                            <div class="row mb-3">
                                <div class="col-md-3">
                                    <span class="detail-label">Archivo:</span>
                                </div>
                                <div class="col-md-9 detail-value">
                                    <asp:Literal ID="litFile" runat="server" />
                                </div>
                            </div>
                            
                            <div class="row mb-3">
                                <div class="col-md-3">
                                    <span class="detail-label">Línea:</span>
                                </div>
                                <div class="col-md-9 detail-value">
                                    <asp:Literal ID="litLine" runat="server" />
                                </div>
                            </div>
                            
                            <div class="row mb-3">
                                <div class="col-md-3">
                                    <span class="detail-label">URL:</span>
                                </div>
                                <div class="col-md-9 detail-value">
                                    <asp:Literal ID="litUrl" runat="server" />
                                </div>
                            </div>
                            
                            <div class="row">
                                <div class="col-md-3">
                                    <span class="detail-label">Método HTTP:</span>
                                </div>
                                <div class="col-md-9 detail-value">
                                    <asp:Literal ID="litMethod" runat="server" />
                                </div>
                            </div>
                        </div>
                        
                        <!-- Botón de Acción -->
                        <div class="d-grid gap-3 d-flex justify-content-center mb-4">
                            <asp:Button ID="btnRetry" runat="server" 
                                Text="Reintentar" 
                                CssClass="btn btn-custom btn-lg"
                                OnClick="btnRetry_Click" />
                        </div>
                        
                        <!-- Mensaje de Soporte -->
                        <div class="alert support-alert d-flex align-items-center" role="alert">
                            <i class="bi bi-question-circle-fill fs-4 me-3"></i>
                            <div class="flex-grow-1 text-start">
                                <h5 class="alert-heading mb-1 fw-bold">¿Necesitas ayuda?</h5>
                                <b class="mb-0">
                                    Comunícate con el área de sistemas para recibir soporte si el problema persiste.
                                </b>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <!-- HiddenField para la URL original -->
        <asp:HiddenField ID="hfOriginalUrl" runat="server" />
    </form>
    
    <!-- Bootstrap JS -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.2/js/bootstrap.bundle.min.js"></script>
</body>
</html>