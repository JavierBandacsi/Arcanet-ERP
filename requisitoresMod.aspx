<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="requisitoresMod.aspx.cs" Inherits="despacho.requisitoresMod" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    &nbsp;<!-- Top Bar Starts --><asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"></asp:ScriptManagerProxy>
    <div class="top-bar clearfix">
        <div class="row gutter">
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <div class="page-title">
                    <h3>Agregar Requisitor</h3>
                    <p>/ <a href="requisitores.aspx">Requisitores</a></p>
                </div>
            </div>
            <%--<asp:DropDownList ID="ddlTipoProducto" runat="server" class="form-control" DataSourceID="dsTipoProducto" DataTextField="tipo" DataValueField="id" ></asp:DropDownList>
                                                                                        <asp:SqlDataSource ID="dsTipoProducto" runat="server" ConnectionString="<%$ ConnectionStrings:cnx %>" SelectCommand="SELECT * FROM [tiposProductos]"></asp:SqlDataSource>--%>
        </div>
    </div>
    <!-- Top Bar Ends -->

    <!-- Row Starts -->
    <div class="row">
        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
            <div class="panel">
                <div class="panel-heading">
                    <h4></h4>
                </div>
                <div class="form-group">
                    <table class="nav-justified">
                        <tr>
                            <td>&nbsp;</td>
                            <td>
                                <div class="row gutter">
                                    <div class="col-md-8">
                                        Nombre del Requisitor:
                                    </div>
                                </div>
                            </td>
                            <td>
                                <div class="row gutter">
                                    <div class="col-md-8">
                                        Email:
                                    </div>
                                </div>
                            </td>
                            <td>
                                <div class="row gutter">
                                    <div class="col-md-8">
                                        Cliente:
                                    </div>
                                </div>
                            </td>
                            <td>
                                <div class="row gutter">
                                    <div class="col-md-8">
                                        Activo:
                                    </div>
                                </div>
                            </td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                            <td>
                                <asp:TextBox ID="txtNombreRequisitor" runat="server" class="form-control"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlCliente" runat="server" class="form-control">
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:CheckBox ID="chbxDirecto" runat="server" Text="Sí" />
                            </td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                            <td colspan="4">
                                <asp:Label ID="lblError" runat="server" Font-Size="Large" ForeColor="Red"></asp:Label>
                            </td>
                            <td>&nbsp;</td>
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                            <td>
                                <asp:Button ID="btnGuardar" runat="server" OnClick="btnGuardar_Click" Text="Modificar" class="btn btn-info" />
                                &nbsp;
                                <asp:Button ID="btnCancelar" runat="server" class="btn btn-info" OnClick="btnCancelar_Click" Text="Cancelar" />
                            </td>
                            <td></td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
