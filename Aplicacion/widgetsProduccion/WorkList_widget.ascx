<%@ Control Language="C#" AutoEventWireup="true" CodeFile="WorkList_widget.ascx.cs" Inherits="widgetsProduccion_WorkList_widget" %>

<div class="text-center text-primary">
    <span class="fa-2x" style="color: #7b7878;">WorkList Actual</span>
</div>

<div class="text-center">
    <asp:ListView ID="lvWL" runat="server">
        <LayoutTemplate>
            <table class="table table-hover table-bordered table-condensed">
                <tr style="background-color:#337ab7;color:white;">
                    <td>Orden</td>
                    <td># Parte</td>
                    <td>Piezas</td>
                    <td>StandarPack</td>
                    <td>Pieza x Orden</td>
                    <td>Operador</td>
                    <td>Fecha/Hora</td>
                </tr>
                <tr id="itemPlaceholder" runat="server"></tr>
            </table>
        </LayoutTemplate>
        <ItemTemplate>
            <tr>
                <td><%# Eval("orden") %></td>
                <td><%# Eval("nParte") %></td>
                <td><%# Eval("cuantos") %></td>
                <td><%# Eval("StdPack") %></td>
                <td><%# Eval("cantidad") %></td>
                <td><%# Eval("Nombre") %></td>
                <td><%# fecha(int.Parse(Eval("userMesa").ToString()), long.Parse(Eval("idWl").ToString())) %></td>
            </tr>
        </ItemTemplate>
        <EmptyDataTemplate>
            <table class="table table-hover table-bordered table-condensed">
                <tr style="background-color:#337ab7;color:white;">
                    <td>Orden</td>
                    <td># Parte</td>
                    <td>Piezas</td>
                    <td>StandarPack</td>
                    <td>Pieza x Orden</td>
                    <td>Operador</td>
                    <td>Fecha-Hora</td>
                </tr>
                <tr>
                    <td colspan="6" class="text-center">
                        <span class="label label-danger">No hay Work List trabajadas!</span>
                    </td>
                </tr>
            </table>
        </EmptyDataTemplate>
    </asp:ListView>
</div>