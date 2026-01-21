<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MostrarVersiones.aspx.cs" Inherits="MostrarVersiones" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
    <!-- Aquí puedes agregar cualquier contenido específico para la sección head, como CSS o JavaScript -->
    <style>
        /* Estilos generales */
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f4;
            margin: 0;
            padding: 0;
        }

        .version-container {
            max-width: 800px;
            margin: 50px auto;
            padding: 20px;
            background-color: #fff;
            border-radius: 10px;
            box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
        }

        h1 {
            text-align: center;
            color: #333;
            margin-bottom: 30px;
        }

        .list-view {
            list-style-type: none;
            padding: 0;
        }

        .list-view-item {
            background-color: #f9f9f9;
            border: 1px solid #ddd;
            border-radius: 5px;
            padding: 15px;
            margin-bottom: 10px;
        }

        .list-view-item:first-child {
            background-color: #e3f2fd; /* Color destacado para la primera versión */
            border: 2px solid #90caf9;
        }

        .list-view-item h3 {
            margin-top: 0;
            color: #333;
        }

        .list-view-item p {
            margin: 5px 0;
            color: #555;
        }
        /* Estilo para resaltar la versión actual */
        .version-actual {
            background-color: #e3f2fd; /* Color azul claro */
            border: 2px solid #90caf9;
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="version-container">
        <h1>Versiones del Proyecto</h1>

        <!-- Lista de versiones usando ListView -->
        <asp:ListView ID="lvVersiones" runat="server">
            <LayoutTemplate>
                <ul class="list-view">
                    <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                </ul>
            </LayoutTemplate>
            <ItemTemplate>
                <li class="list-view-item <%# ((VersionProyecto)Container.DataItem).EsActual ? "version-actual" : "" %>">
                    <h3><%# Eval("Titulo") %></h3>
                    <p><strong>Numero: </strong><%# Eval("Numero") %></p>
                    <p><strong>Descripcion: </strong><%# Eval("Descripcion") %></p>
                    <p><strong>Fecha: </strong><%# Eval("Fecha") %></p>
                </li>
            </ItemTemplate>
        </asp:ListView>
    </div>
</asp:Content>