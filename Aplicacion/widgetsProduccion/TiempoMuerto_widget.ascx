
<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TiempoMuerto_widget.ascx.cs" Inherits="widgetsProduccion_TiempoMuerto_widget" %>

<div class="text-center text-primary">
    <span class="fa-2x" style="color: #7b7878;">Tiempos Muertos</span>
</div>

<div class="text-center">
    <asp:ListView ID="lvMuerto" runat="server">
        <LayoutTemplate>
            <table class="table table-hover table-bordered table-condensed">
                <tr style="background-color:#b91d1d;color:white;">
                    <td>Orden</td>
                    <td># Parte</td>
                    <td>Tipo</td>
                    <td>Hora Inicio</td>
                    <td>Hora Fin</td>
                    <td>Operador</td>
                    <td>Fecha/Hora</td>
                </tr>
                <tr id="itemPlaceholder" runat="server"></tr>
                <tr id="trTotalMuerto" runat="server" visible="false" style="background-color:#f5f5f5;">
                    <td colspan="5" class="text-right"><strong>Total tiempo muerto:</strong></td>
                    <td colspan="2" class="text-center">
                        <asp:Label ID="lblTotalFooter" runat="server" />
                    </td>
                </tr>
            </table>
        </LayoutTemplate>
        <ItemTemplate>
            <tr>
                <td><%# Eval("orden") %></td>
                <td><%# Eval("workList") %></td>
                <td><%# Eval("descripcion") %></td>
                <td><%# horaNoNull(Eval("fechaInicial").ToString()) %></td>
                <td><%# horaNoNull(Eval("fechaFinal").ToString()) %></td>
                <td>
                    <span style="white-space:nowrap; overflow:hidden; text-overflow:ellipsis; display:block; max-width:120px;">
                        <%# Eval("Nombre") %>
                    </span>
                </td>
                <td><%# Convert.ToDateTime(Eval("fechaInicial")).ToString("dd/MM/yyyy") %></td>
            </tr>
        </ItemTemplate>
    </asp:ListView>
</div>