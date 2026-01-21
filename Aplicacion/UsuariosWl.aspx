<%@ Page Title="" Language="C#" MasterPageFile="~/Aplicacion/Plantilla.master" AutoEventWireup="true" CodeFile="UsuariosWl.aspx.cs" Inherits="Aplicacion_UsuariosWl" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <!--columna 1 vacia-->
    <div class="col-md-2"></div>
    <!--columna 2 central-->
    <div class="col-md-8 alert alert-success">
        <p>&nbsp;</p>
        <!--Titulo-->
        <div class="text-center fa-3x">
            Anotar Usuarios de Orden de Trabajo
        </div>
        <!--Imagen-->
        <div class="text-center">
            <i class="fas fa-user-alt fa-10x"></i>
            <p></p>
        </div>
        <!--columna vacia-->
        <div class="col-md-3">
            <asp:Button ID="btnSiguiente" runat="server" Text="Siguiente" CausesValidation="false" 
                CssClass="btn btn-success fa-2x" OnClick="btnSiguiente_Click" />
        </div>
        <!--Campo de lectura-->
        <div class="col-md-6">
            <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-control" AutoPostBack="true"
                OnSelectedIndexChanged="ddlUser_SelectedIndexChanged"></asp:DropDownList>
            <br />
        </div>
        <!--Botón-->
        <div class="col-md-3">
            <div class="pull-right">
                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" CssClass="btn btn-danger fa-2x" 
                    OnClick="btnCancelar_Click" CausesValidation="false" />
            </div>
        </div>
        <p>&nbsp;</p>
        <!--Componentes-->
        <div class="col-md-3">
            <p>&nbsp;</p>
        </div>
        <div class="col-md-6 text-center">
            <asp:ListView ID="ListView1" runat="server" OnItemCommand="ListView1_ItemCommand">
                <LayoutTemplate>
                    <table class="table table-hover table-bordered table-condensed">
                        <tr style="background-color: #337ab7; color: white;">
                            <td>Usuario</td>
                            <td>Eliminar</td>
                        </tr>
                        <tr id="itemPlaceholder" runat="server"></tr>
                    </table>
                </LayoutTemplate>
                <ItemTemplate>
                    <tr>
                        <td><%# Eval("nombre") %></td>
                        <td class="text-center">
                            <asp:LinkButton ID="LinkButton1" runat="server" CommandName="eliminar" CommandArgument='<%# Eval("id") %>'>
                                <i class="fas fa-times text-danger fa-2x"></i>
                            </asp:LinkButton>
                        </td>
                    </tr>
                </ItemTemplate>

            </asp:ListView>
        </div>
        <div class="col-md-3">
            <p>&nbsp;</p>
        </div>
    </div>
</asp:Content>