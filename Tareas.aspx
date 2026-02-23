<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Tareas.aspx.cs" Inherits="despacho.Tareas" %>
<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
<%--    <script type="text/javascript">
        function confirmarDesactivar() {
            return confirm('¿Está seguro que desea desactivar esta Categoria?');
        }
    </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <!-- Top Bar Starts -->
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"></asp:ScriptManagerProxy>
    <div class="top-bar clearfix">
        <div class="row gutter">
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <div class="page-title">
                    <h3>Tareas</h3>
                    <p><a href="home.aspx">Home</a></p>
                </div>
            </div>
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <ul class="right-stats" id="mini-nav-right">
                    <li>
                        <a href="TareasAdd.aspx" class="btn btn-info">
                            <i class="icon-add-to-list"></i>Agregar
                        </a>
                    </li>
                </ul>
            </div>
        </div>
    </div>
    <!-- Top Bar Ends -->

    <!-- Row Starts -->
    <asp:UpdatePanel ID="upGrid" runat="server">
        <ContentTemplate>
            <div id="ContentPlaceHolder_upGrid">
                <div class="row gutter">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="panel panel-blue">

                            <div class="panel-body">
                                <div class="table-responsive">
                                    <%--<asp:ListView ID="listView" runat="server" OnItemCommand="listView_ItemCommand" OnItemDeleting="listView_ItemDeleting">--%>
                                        <asp:ListView ID="ListViewTareas" runat="server">
                                        <LayoutTemplate>
                                            <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                                <thead>
                                                    <tr>
                                                        <th style="text-align: center" id="clave">Clave</th>
                                                        <th id="descripcion">Descripcion</th>
                                                        <th style="text-align: center" id="Seccion">Seccion</th>
                                                        <th style="text-align: center" id="Categoria">Categoria</th>
                                                        <th style="text-align: center" id="SubCategoria">SubCategoria</th>
                                                        <th style="text-align: center" id="Tipo">Tipo</th>
                                                        <th style="text-align: center" id="modificar">Modificar</th>
                                                        <th style="text-align: center" id="eliminar">Eliminar</th>
                                                    </tr>
                                                </thead>
                                                <tr id="itemPlaceholder" runat="server"></tr>
                                            </table>
                                        </LayoutTemplate>
                                            <ItemTemplate>
                                                <tr>
                                                    <td style="text-align: center"><%# Eval("clave") %></td>
                                                    <td><%# Eval("descripcion") %></td>
                                                    <td style="text-align: center"><%# Eval("seccionDescripcion") %></td>
                                                    <td style="text-align: center"><%# Eval("categoriaDescripcion") %></td>
                                                    <td style="text-align: center"><%# Eval("subCategoriaDescripcion") %></td>
                                                    <td style="text-align: center"><%# Eval("tipoDescripcion") %></td>
                                                    <td style="text-align: center">
                                                        <a href="TareaModificar.aspx?idTarea=<%# Eval("idTarea") %>">
                                                            <i class="icon-new-message"></i>
                                                        </a>
                                                    </td>
                                                    <td style="text-align: center">
                                                        <asp:LinkButton ID="lbtnEliminar" runat="server" 
                                                            CommandArgument='<%# Eval("idTarea") + "ˇ" + Eval("descripcion") %>'
                                                            OnClientClick="return confirmarDesactivar();"
                                                            CommandName="Delete">
                                                            <i class="icon-delete"></i>
                                                        </asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        <EmptyDataTemplate>
                                            <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                      <%--          <thead>
                                                    <tr>
                                                        <th style="text-align: center" id="clave">Clave</th>
                                                        <th id="descripcion">Descripcion</th>
                                                        <th style="text-align: center" id="modificar">Modificar</th>
                                                        <th style="text-align: center" id="eliminar">Eliminar</th>
                                                    </tr>
                                                </thead>--%>
                                                <tr>
                                                    <td colspan="3">
                                                        <label class="label label-danger">¡No hay Tareas Registradas!</label></td>
                                                </tr>
                                            </table>
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                </div>
                            </div>
                        </div>
  
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- Row Ends -->

</asp:Content>
