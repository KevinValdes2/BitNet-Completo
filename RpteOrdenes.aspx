<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RpteOrdenes.aspx.cs" Inherits="RpteOrdenes" %>

 

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <link href="datepicker/css/datepicker.css" rel="stylesheet" />
    <script src="datepicker/js/bootstrap-datepicker.js"></script>


     <div class="operaciones">
        <asp:LinkButton ID="buscarLbtn" runat="server" OnClick="buscarLbtn_Click"  CausesValidation="false" CssClass="enlaze" ToolTip="Buscar">
            <i class='fa fa-search fa-2x'></i>
        </asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="exportarLbtn" runat="server" OnClick="exportarLbtn_Click"  CausesValidation="false" CssClass="enlaze" ToolTip="Exportar a Excel">
            <i class="fa fa-file-excel-o fa-2x"></i>
        </asp:LinkButton>        
    </div>
        <div class="col-md-12 text-center"><h3>Reporte de Ordenes en Producción</h3></div>


     <p>&nbsp;</p>
    <div class="container">
        <div class="form-inline">
            <div class="form-group">
                
                &nbsp;&nbsp;&nbsp;
                <!--hu-->
               <%-- <asp:Label ID="Label2" runat="server" Text="N° Orden:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" id="txtorden" runat="server"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;--%>
                <!--estacion-->
                <asp:Label ID="Label3" runat="server" Text="Estación:"></asp:Label>
                <asp:DropDownList ID="cmbestacion" AutoPostBack="false" runat="server" CssClass="form-control form-inline"></asp:DropDownList>
                &nbsp;
                <!--fecha inicio-->
                <asp:Label ID="Label1" runat="server" Text="F. Inicio:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" AutoPostBack="true" TextMode="Date" readonly="false" id="txtfechaI" runat="server"></asp:TextBox>
                &nbsp;&nbsp;&nbsp;
                <!--fecha fin-->
                <asp:Label ID="Label4" runat="server" Text="F. Fin:"></asp:Label>
                <asp:TextBox Cssclass="form-control form-inline" AutoPostBack="true" TextMode="Date" readonly="false" id="txtfechaF" runat="server"></asp:TextBox>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col-md-12 col-md-12 col-xs-12 " >
        
           
                <asp:GridView ID="GridView1" runat="server" CellPadding="2" GridLines="None" Height="400px" Width="100%" AutoGenerateColumns="False" ForeColor="#333333">
                    <AlternatingRowStyle BackColor="White" />
                    <emptydatatemplate>
                
                        <h3 class="text-center" style="color: red;">No se encontró información</h3>
                
                    </emptydatatemplate> 
                    <Columns>
                        <asp:BoundField DataField="Id" HeaderText="ID" Visible="False" >
                        <HeaderStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Orden" HeaderText="Orden" >
                        <HeaderStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="NumParte" HeaderText="NumParte" >
                        <HeaderStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Estacion" HeaderText="Estacion" >
                        <HeaderStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" >
                        <HeaderStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:BoundField DataField="Usuario" HeaderText="Usuario" >
                        <HeaderStyle HorizontalAlign="Center" />
                        </asp:BoundField>
                    </Columns>
                    <EditRowStyle BackColor="#2461BF" />
                    <FooterStyle BackColor="#507CD1" ForeColor="White" Font-Bold="True" />
                    <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                    <RowStyle BackColor="#EFF3FB" />
                    <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                </asp:GridView>              
                </div>
       
            </div>
        <br />
      
    </div>



</asp:Content>

