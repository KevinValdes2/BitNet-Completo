<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="AllReporteLineas.aspx.cs" Inherits="AllReporteLineas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
    <link rel="stylesheet" href="css/styles.css" />
    <title>Pantalla de Todas las lineas</title>
    <style>
        #containerCards {
            display: grid;
            grid-template-columns: repeat(auto-fill, minmax(250px, 1fr));
            gap: 20px;
            padding: 20px;
            margin: 0 auto;
            max-height: 700px; /* Ajusta la altura máxima según tus necesidades */
            overflow-y: auto;
        }

        .card {
            border: 1px solid #ccc;
            border-radius: 8px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            transition: transform 0.2s;
        }

        .card:hover {
            transform: scale(1.05);
        }

        .marco {
            width: 90%;
            border: 1px solid #ddd;
            border-radius: 12px;
            overflow: hidden;
            margin: 15px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            transition: transform 0.2s ease-in-out;
            display: inline-block;
            vertical-align: top;
            font-family: 'Arial', sans-serif;
        }

        .marco:hover {
            transform: scale(1.02);
        }

        .marco.azul {
            border-color: #00AEEF;
        }

        .marco.rojo {
            border-color: red;
        }

        .marco.verde {
            border-color: green;
        }

        .encabezado {
            padding: 12px;
            text-align: center;
            color: white;
            font-size: 2rem;
            font-weight: bold;
            border-radius: 12px 12px 0 0;
        }

        .marco .card-body .piezasBuenas {
            font-size: 1.7rem;
            font-weight: bold;
            color: green !important;
            margin: 5px 0;
        }

        .marco .card-body .piezasMalas {
            font-size: 1.7rem;
            font-weight: bold;
            color: red !important;
            margin: 5px 0;
        }

        .texto {
            text-align: center;
        }

        .card-body {
            padding: 10px 15px;
        }

        .card-body h4 {
            margin: 5px 0;
            font-weight: bold;
            color: #333;
        }

        .card-body p {
            margin: 4px 0;
            font-size: 0.95rem;
            color: #555;
        }

        .divisor {
            margin: 10px 0;
            border: 1px solid #eee;
        }

        .card-body .infoGeneral {
            font-size: 1.7rem;
            color: black;
            font-weight: bold;
        }

        .card-body .infoGeneral.id-info {
            margin-top: 5px;
        }

        .card-body .infoGeneral.total-info {
            margin-bottom: 10px;
        }

        .marco.gris {
            border-color: #aaa;
        }

        .marco.gris .encabezado {
            background-color: #aaa;
        }

        .marco.azul {
            border-color: #00AEEF;
        }

        .marco.azul .encabezado {
            background-color: #00AEEF;
        }
	.container{

	padding:0px;
            width: 90%;
}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <div class="col-md-12 text-center"><h3>Reporte Estaciones</h3></div>

        <!-- Diseño de las cards -->
        <div id="containerCards">
            
        </div>
    </div>

    <script src="./controladoresJS/CardsEstaciones.js"></script>
</asp:Content>
