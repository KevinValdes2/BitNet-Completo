<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ReporteScrap.aspx.cs" Inherits="ReporteScrap" %>
<asp:Content ID="Content1" ContentPlaceHolderID="scripts" Runat="Server">
   <link href="datepicker/css/datepicker.css" rel="stylesheet" />
   <script src="datepicker/js/bootstrap-datepicker.js"></script>
   <script>
      $(document).ready(function () {
          var hoy = new Date();
          var dd = hoy.getDate();
          var mm = hoy.getMonth() + 1; //hoy es 0!
          var yyyy = hoy.getFullYear();
      
          if (dd < 10) {
              dd = '0' + dd
          }
      
          if (mm < 10) {
              mm = '0' + mm
          }
      
          hoy = dd + '/' + mm + '/' + yyyy;
      
          $("[id*='fechaITxt']").datepicker()
          $("[id*='fechaITxt']").val(hoy)
          $("[id*='fechaFTxt']").datepicker()
          $("[id*='fechaFTxt']").val(hoy)
      })
      
      function datos() {
          alert("No se puede importar información a Excel sin datos. Favor de corregir")
      }
   </script>
   <style>
      th, td {
      min-width: 20px;
      }
   </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   <!--Botones para el reporte-->
   <div class="operaciones">
      <asp:LinkButton ID="buscarLbtn" runat="server" OnClick="buscarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Buscar">
         <i class='fa fa-search fa-2x'></i>
      </asp:LinkButton>
      &nbsp;&nbsp;
      <asp:LinkButton ID="exportarLbtn" runat="server" OnClick="exportarLbtn_Click" CausesValidation="false" CssClass="enlaze" ToolTip="Exportar a Excel">
         <i class="fa fa-file-excel-o fa-2x"></i>
      </asp:LinkButton>
   </div>
   <!--Titulo de la Página-->
   <div class="col-md-12 text-center">
      <h3>Reporte de Scrap</h3>
   </div>
   <p>&nbsp;</p>
   <div class="container">
      <br />
      <div class="form-inline">
         <div class="form-group">
            <!--fecha inicio-->
            <asp:Label ID="Label5" runat="server" Text="F. Inicio:"></asp:Label>
            <asp:TextBox Cssclass="form-control form-inline" AutoPostBack="true" readonly="false" id="fechaITxt" runat="server"></asp:TextBox>
            &nbsp;&nbsp;&nbsp;
            <!--fecha fin-->
            <asp:Label ID="Label6" runat="server" Text="F. Fin:"></asp:Label>
            <asp:TextBox Cssclass="form-control form-inline" AutoPostBack="true" readonly="false" id="fechaFTxt" runat="server"></asp:TextBox>
            &nbsp;&nbsp;&nbsp;
            <asp:Button ID="BtnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-primary fa-1x" OnClick="buscarLbtn_Click" CausesValidation="false" />
         </div>
      </div>
      <br />
      <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
      <asp:UpdatePanel ID="UpdatePanel1" runat="server">
         <ContentTemplate>
            <asp:ListView ID="reporteLv" runat="server">
               <LayoutTemplate>
                  <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed" style="table-layout: auto;">
                     <tr runat="server" style="background-color:#337ab7;color:white;">
                        <th runat="server">Linea</th>
                        <th runat="server" style="text-align: center;">7 am</th>
                        <th runat="server" style="text-align: center;">8 am</th>
                        <th runat="server" style="text-align: center;">9 am</th>
                        <th runat="server" style="text-align: center;">10 am</th>
                        <th runat="server" style="text-align: center;">11 am</th>
                        <th runat="server" style="text-align: center;">12 pm</th>
                        <th runat="server" style="text-align: center;">1 pm</th>
                        <th runat="server" style="text-align: center;">2 pm</th>
                        <th runat="server" style="text-align: center;">3 pm</th>
                        <th runat="server" style="text-align: center;">4 pm</th>
                        <th runat="server" style="text-align: center;">5 pm</th>
                        <th runat="server" style="text-align: center;">6 pm</th>
                        <th runat="server" style="text-align: center;">7 pm</th>
                        <th runat="server" style="text-align: center;">Otra hr</th>
                        <th runat="server" style="text-align: center;">Total pzas</th>
                     </tr>
                     <tr id="itemPlaceholder" runat="server"></tr>
                  </table>
               </LayoutTemplate>
               <EmptyDataTemplate>
                  <table runat="server" id="itemPlaceholderContainer" border="0" class="table table-hover table-bordered table-condensed" style="table-layout: auto;">
                     <tr runat="server" style="background-color:#337ab7;color:white;">
                        <th runat="server">Linea</th>
                        <th runat="server" style="text-align: center;">8 am</th>
                        <th runat="server" style="text-align: center;">9 am</th>
                        <th runat="server" style="text-align: center;">10 am</th>
                        <th runat="server" style="text-align: center;">11 am</th>
                        <th runat="server" style="text-align: center;">12 am</th>
                        <th runat="server" style="text-align: center;">1 pm</th>
                        <th runat="server" style="text-align: center;">2 pm</th>
                        <th runat="server" style="text-align: center;">3 pm</th>
                        <th runat="server" style="text-align: center;">4 pm</th>
                        <th runat="server" style="text-align: center;">5 pm</th>
                        <th runat="server" style="text-align: center;">6 pm</th>
                        <th runat="server" style="text-align: center;">7 pm</th>
                        <th runat="server" style="text-align: center;">Otra hr</th>
                        <th runat="server" style="text-align: center;">Total</th>
                     </tr>
                     <tr>
                        <td colspan="19" align="center"><label class="label label-danger fa-1x">¡No hay datos disponibles!</label></td>
                     </tr>
                  </table>
               </EmptyDataTemplate>
               <ItemTemplate>
                  <tr>
                     <td><%# Eval("Linea") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_7AM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_8AM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_9AM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_10AM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_11AM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_12PM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_1PM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_2PM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_3PM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_4PM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_5PM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_6PM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_7PM") %></td>
                     <td style="text-align: center;"><%# Eval("Registros_FueraIntervalo") %></td>
                     <td style="text-align: center;"><%# Eval("TotalRegistros") %></td>
                  </tr>
               </ItemTemplate>
            </asp:ListView>
         </ContentTemplate>
         <Triggers>
            <asp:AsyncPostBackTrigger ControlID="buscarLbtn" EventName="Click" />
            <asp:AsyncPostBackTrigger ControlID="BtnFiltrar" EventName="Click" />
         </Triggers>
      </asp:UpdatePanel>
   </div>
</asp:Content>