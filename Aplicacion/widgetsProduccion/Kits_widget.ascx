<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Kits_widget.ascx.cs" Inherits="widgetsProduccion_Kits_widget" %>

<div class="text-center text-primary">
    <span class="fa-2x" style="color: #7b7878;">Kits Asignados</span>
</div>

<div class="text-center">
    <asp:ListView ID="lvKit" runat="server">
        <LayoutTemplate>
            <table class="table table-hover table-bordered table-condensed">
                <tr style="background-color:#337ab7;color:white;">
                    <td># Parte</td>
                    <td>Kit</td>
                    <td>Cantidad Kit</td>
                    <td>Pieza x Orden</td>
                    <td>Piezas Capturadas</td>
                    <td>Operador</td>
                    <td>Fecha/Hora</td>
                </tr>
                <tr id="itemPlaceholder" runat="server"></tr>
            </table>
        </LayoutTemplate>
        <ItemTemplate>
            <tr>
                <td><%# Eval("nparte") %></td>
                <td><%# Eval("ClaveCliente") %></td>
                <td><%# cantidadKit(Eval("nparte").ToString()) %></td>
                <td><%# cantidadTotal(Eval("nparte").ToString()) %></td>
                <td><%# cantidadWl(Eval("nparte").ToString(), Eval("ClaveCliente").ToString()) %></td>
                <td><%# nombreUsuario(Eval("nparte").ToString()) %></td>
                <td><%# fechaKit(Eval("nparte").ToString(), Eval("ClaveCliente").ToString()) %></td>
            </tr>
        </ItemTemplate>
        <EmptyDataTemplate>
            <table class="table table-hover table-bordered table-condensed">
                 <tr><td colspan="6" class="text-center"><span class="label label-danger">No hay Kits registrados!</span></td></tr>
            </table>
        </EmptyDataTemplate>
    </asp:ListView>
</div>