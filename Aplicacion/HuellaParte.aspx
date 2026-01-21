<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="HuellaParte.aspx.cs" Inherits="Aplicacion_HuellaParte" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
    <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="Timer1" EventName="Tick" />
        </Triggers>
        <ContentTemplate>
            <div class="modal-body text-center">
                <asp:Timer ID="Timer1" runat="server" OnTick="Timer1_Tick" Interval="3000" Enabled="True"></asp:Timer>
                <!--Imagen-->
                <img src="recursos/scan.gif" onclick="window.location.assign('appurl3://algo')" />
            </div>
            <div class="modal-footer">
                <a href="WorkList.aspx?ln=<%= Request.QueryString["ln"]%>" class="btn btn-danger fa-2x">
                    Cancelar
                </a>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>