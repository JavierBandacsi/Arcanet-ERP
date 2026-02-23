<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ordenes.aspx.cs" Inherits="despacho.ordenes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
    <style>
    .pagination {
        display: flex;
        justify-content: center;
        padding: 10px 0;
    }
    .pagination a, .pagination span {
        color: #007bff;
        padding: 8px 16px;
        text-decoration: none;
        border-radius: 4px;
        margin: 0 2px;
        border: 1px solid #ddd;
        background-color: #f9f9f9;
        font-weight: bold;
    }
    .pagination a:hover {
        background-color: #007bff;
        color: #fff;
    }
    .pagination .selected {
        background-color: #007bff;
        color: white;
        pointer-events: none;
    }
</style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"></asp:ScriptManagerProxy>
    <div class="top-bar clearfix">
        <div class="row gutter">
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <div class="page-title">
                    <h3>Aprobaciones</h3>
                    <p>/ <a href="home.aspx">Home</a></p>
                </div>
            </div>
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <ul class="right-stats" id="mini-nav-right">
                    <li>
                        <a href="ordenesAdd.aspx" class="btn btn-info">
                            <i class="icon-add-to-list"></i>Agregar
                        </a>
                    </li>
                </ul>
            </div>
        </div>
    </div>

    <asp:UpdatePanel ID="upGrid" runat="server">
        <ContentTemplate>
            <div id="ContentPlaceHolder_upGrid">
                <div class="row gutter">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="panel panel-blue">
                            <div class="panel-heading">
                                <h4>Historial de Aprobaciones</h4>
                            </div>
                            <div class="panel-body">
                                <div class="row gutter">
                                    <div class="col-md-12">
                                        <asp:CheckBox ID="chbxProgramadas" runat="server" class="radio-inline" Text="Programadas" Checked="false" AutoPostBack="True" OnCheckedChanged="chbxProgramadas_CheckedChanged" />
                                    </div>
                                </div>
                                <div class="row gutter">
                                    <div class="col-md-2">
                                        <asp:Label ID="lblFechaI" runat="server" Text="Fecha Inicio:" class="control-label"></asp:Label>
                                        <asp:TextBox ID="txtFechaI" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="txtFechaI_CalendarExtender" runat="server" TargetControlID="txtFechaI" FirstDayOfWeek="Monday" Format="yyyy-MM-dd" PopupPosition="BottomRight" />
                                    </div>
                                    <div class="col-md-2">
                                        <asp:Label ID="lblFechaF" runat="server" Text="Fecha Fin:" class="control-label"></asp:Label>
                                        <asp:TextBox ID="txtFechaF" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="txtFechaF_CalendarExtender" runat="server" TargetControlID="txtFechaF" FirstDayOfWeek="Monday" Format="yyyy-MM-dd" PopupPosition="BottomRight" />
                                    </div>
                                    <div class="col-md-8">
                                        <br />
                                        <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" class="btn btn-info" OnClick="btnFiltrar_Click" />
                                    </div>
                                </div>
                                <br />
                                <div class="table-responsive">
                                    <h5>Ordenes Pendientes</h5>
                                    <asp:GridView ID="gridViewFalse" runat="server" AllowPaging="True" PageSize="5" AutoGenerateColumns="False" OnPageIndexChanging="gridViewFalse_PageIndexChanging" OnRowCommand="gridViewFalse_RowCommand" CssClass="table table-striped table-bordered paginated-gridview" PagerStyle-CssClass="pagination">
                                        <Columns>
                                            <asp:BoundField DataField="Folio" HeaderText="Folio" />
                                            <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:yyyy-MM-dd}" />
                                            <asp:BoundField DataField="NombreCliente" HeaderText="Nombre del Cliente" />
                                            <asp:BoundField DataField="Vendedor" HeaderText="Vendedor" />
                                            <asp:TemplateField HeaderText="Orden de Compra">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnOC" runat="server" CommandName="Orden" CommandArgument='<%# Eval("idSolicitud") %>' CssClass="icon-file-text2"  Style="text-align: center; display: block;"/>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Aprobar">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="btnAprobar" runat="server" CommandName="Aprobar" CommandArgument='<%# Eval("Folio") %>' CssClass="icon-check2" Style="text-align: center; display: block;" />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <br />
                                    <h5>Órdenes Aprobadas</h5>
                                    <asp:GridView ID="gridViewTrue" runat="server" AllowPaging="True" PageSize="5" AutoGenerateColumns="False" OnPageIndexChanging="gridViewTrue_PageIndexChanging" OnRowCommand="gridViewTrue_RowCommand" CssClass="table table-striped table-bordered paginated-gridview" PagerStyle-CssClass="pagination">
                                    <Columns>
                                        <asp:BoundField DataField="Folio" HeaderText="Folio" />
                                        <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:yyyy-MM-dd}" />
                                        <asp:BoundField DataField="NombreCliente" HeaderText="Nombre del Cliente" />
                                        <asp:BoundField DataField="Vendedor" HeaderText="Vendedor" />
                                        <asp:BoundField DataField="Aprobo" HeaderText="Aprobó" />
                                        <asp:TemplateField HeaderText="Asignar">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtnValidarSolicitud" runat="server" CommandArgument='<%# Eval("idSolicitud") %>' CommandName="ValSol" CssClass="icon-clipboard" Style="text-align: center; display: block;"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>

                                </div>
                            </div>
                        </div>

                        <!-- Button trigger modal -->
                        <button type="button" style="display: none;" id="btnShowPopup" class="btn btn-primary btn-lg" data-toggle="modal" data-target="#myModal">
                            Launch demo modal
                        </button>

                        <!-- Modal -->
                        <div class="modal fade" id="myModal">
                            <div class="modal-dialog">
                                <div class="modal-content">
                                    <div class="modal-header">
                                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                            <span aria-hidden="true">&times;</span>
                                        </button>
                                        <h4 class="modal-title">
                                            <asp:Label ID="mlblTitle" runat="server" />
                                        </h4>
                                    </div>
                                    <div class="modal-body">
                                        <asp:Label ID="lblID" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblIDS" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblFolio" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblAux" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="mlblMessage" runat="server" />
                                    </div>
                                    <div class="modal-footer">
                                        <asp:Button ID="mbtnClose" runat="server" Text="Cerrar" class="btn btn-default" OnClick="mbtnClose_Click" />
                                        <button type="button" style="display: none;" id="btnClosePopup" class="btn btn-default" data-dismiss="modal">Close</button>
                                        <asp:Button ID="mbtnAceptar" runat="server" Text="Aceptar" class="btn btn-info" OnClick="mbtnAceptar_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="chbxProgramadas" EventName="CheckedChanged" />
            <asp:AsyncPostBackTrigger ControlID="btnFiltrar" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
