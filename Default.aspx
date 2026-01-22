<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <style>
        .welcome-container {
            display: flex;
            flex-direction: column;
            align-items: center;
            justify-content: center;
            height: 75vh; 
            text-align: center;
        }

        /* 1. EL LOGO EN GRANDE */
        .hero-logo {
            max-width: 400px; 
            width: 80%; 
            height: auto;
            margin-bottom: 20px;
            /* Eliminé el filtro inicial para que no ensucie */
            
            opacity: 0;
            transform: scale(0.5);
            animation: logo-entrance 1.2s cubic-bezier(0.175, 0.885, 0.32, 1.275) forwards; 
            animation-delay: 0.2s;
        }

        /* 2. SUBTÍTULO "BIENVENIDO" */
        .hero-subtitle {
            font-family: 'Segoe UI', sans-serif;
            font-size: 2.5em; 
            color: var(--accent-color); 
            text-transform: uppercase;
            letter-spacing: 4px;
            font-weight: 700;
            margin-bottom: 20px;
            text-shadow: var(--accent-glow);
            
            opacity: 0;
            animation: slide-up 0.8s ease forwards;
            animation-delay: 1.0s;
        }

        /* 3. LÍNEA DECORATIVA */
        .hero-divider {
            width: 0;
            height: 3px;
            background: var(--accent-color);
            box-shadow: var(--accent-glow);
            margin-bottom: 30px;
            animation: expand-line 0.8s ease forwards;
            animation-delay: 1.2s;
        }

        /* 4. TEXTO DE BIENVENIDA */
        .welcome-text {
            color: var(--text-muted);
            margin-bottom: 0; 
            font-size: 1.2em;
            
            opacity: 0;
            animation: fade-in 1s forwards;
            animation-delay: 1.4s;
        }

        /* === ANIMACIONES === */
        @keyframes logo-entrance {
            0% { 
                opacity: 0; 
                transform: scale(0.5) translateY(50px); 
                filter: blur(10px); 
            }
            60% { 
                opacity: 1; 
                transform: scale(1.1) translateY(0); 
                filter: blur(0); 
            }
            100% { 
                opacity: 1; 
                transform: scale(1) translateY(0); 
                filter: none; /* <--- AQUÍ ESTÁ EL CAMBIO: SIN SOMBRA AL FINAL */
            } 
        }

        @keyframes slide-up {
            from { transform: translateY(20px); opacity: 0; }
            to { transform: translateY(0); opacity: 1; }
        }
        @keyframes expand-line {
            from { width: 0; }
            to { width: 150px; } 
        }
        @keyframes fade-in {
            from { opacity: 0; }
            to { opacity: 1; }
        }

    </style>

    <div class="container">
        <div class="row">
            <div class="col-xs-12">
                
                <div class="welcome-container">
                    
                    <img src="/Linea/images/logo-bn-nuevo.png" alt="BitNet Logo" class="hero-logo" />

                    <h1 class="hero-subtitle">
                        Bienvenido
                    </h1>

                    <div class="hero-divider"></div>

                    <p class="welcome-text">
                        Hola, <strong><%= Request.Cookies["login"] != null ? Request.Cookies["login"]["usuario"] : "Operador" %></strong>. 
                        <br />
                        <span style="font-size: 0.9em; opacity: 0.8;">El sistema está listo para operar.</span>
                    </p>

                </div>

            </div>
        </div>
    </div>

</asp:Content>