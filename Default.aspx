<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   <div class="container">
       <div class="row">
           <div class="col-xs-12">
               <!-- Sección principal con el logo centrado verticalmente -->
               <div class="text-center" style="min-height: 60vh; display: table; width: 100%;">
                   <div style="display: table-cell; vertical-align: middle;">
                       <img src="/Linea/images/logobitnet2.png" 
                            class="img-responsive center-block" 
                            style="max-width: 300px;" 
                            alt="Logo Bitnet" />
                       
                       <!-- Opcional: Agrega un título o descripción -->
                       <h2 class="text-muted" style="margin-top: 30px; font-weight: 300;">
                           Bienvenido
                       </h2>
                   </div>
               </div>
           </div>
       </div>
   </div>
</asp:Content>