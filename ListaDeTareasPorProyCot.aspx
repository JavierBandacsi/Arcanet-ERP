<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ListaDeTareasPorProyCot.aspx.cs" Inherits="despacho.ListaDeTareasPorProyCot" %>
    <asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
        <%-- <script type="text/javascript">
            function confirmarDesactivar() {
            return confirm('¿Está seguro que desea desactivar esta Categoria?');
            }
            </script>--%>
            <style>
                .dashboard-wrapper {
                    padding-left: 0;
                    padding-right: 0;
                }

                .progress {
                    border-radius: 6px;
                    margin-top: 5px;
                    margin-bottom: 0px;
                    height: 10px;
                }

                .card-row.progress-container {
                    display: flex;
                    align-items: center;
                    gap: 0.5rem;
                }

                .card-row.progress-container .progress {
                    flex-grow: 1;
                    height: 10px;
                }

                .progress-percentage {
                    white-space: nowrap;
                }
            </style>
            <link href="css/mobile-components/mobile-styles.css" rel="stylesheet" type="text/css" />
    </asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
        <!-- Top Bar Starts -->
        <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"></asp:ScriptManagerProxy>
        <div class="top-bar clearfix">
            <div class="row gutter">
                <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                    <div class="page-title">
                        <h3>Proyecto/ Cotizacion</h3>
                        <p><a href="home.aspx">Principal</a></p>
                    </div>
                </div>
                <%-- <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                    <ul class="right-stats" id="mini-nav-right">
                        <li>
                            <a href="TareatiposAdd.aspx" class="btn btn-info">
                                <i class="icon-add-to-list"></i>Agregar
                            </a>
                        </li>
                    </ul>
            </div>--%>
        </div>
        </div>
        <!-- Top Bar Ends -->

        <!-- Row Starts -->

        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div id="ContentPlaceHolder_upGrid">
                    <div class="row gutter">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                            <div class="card">
                                <div class="card-body">


                                    <asp:ListView ID="ListViewTareasPorProyYCotizacion" runat="server">
                                        <LayoutTemplate>
                                            <div class="responsive-grid">
                                                <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                            </div>
                                        </LayoutTemplate>
                                        <ItemTemplate>
                                            <div class="card-item">
                                                <div class="card-header">
                                                    <strong>Folio Cotización: <%# Eval("folioCotizacion") %></strong>
                                                </div>
                                                <div class="card-row">
                                                    <span class="card-label">Cliente:</span>
                                                    <span class="card-value">
                                                        <%# Eval("nombreCliente") %>
                                                    </span>
                                                </div>
                                                <div class="card-row">
                                                    <span class="card-label">Proyecto:</span>
                                                    <span class="card-value">
                                                        <%# Eval("nombreProyecto") %>
                                                    </span>
                                                </div>

                                                <div class="card-row progress-container">
                                                    <div class="progress" role="progressbar">
                                                        <div class="progress-bar"
                                                            style='<%# "width:" + Eval("porcentajeProgreso") + "%" %>'>
                                                        </div>
                                                    </div>
                                                    <span class="progress-percentage">
                                                        <%# Eval("porcentajeProgreso") %>%
                                                    </span>
                                                </div>
                                                <div class="progress-text">
                                                    <span>
                                                        <%# Eval("tareasConProgreso") %>
                                                    </span>/<span>
                                                        <%# Eval("cantidadRegistros") %>
                                                    </span>
                                                    <span>tareas con avance</span>
                                                </div>


                                                <div class="card-actions">
                                                    <a href="tareaPedirMaterialCotizacion.aspx?idCotizacion=<%# Eval("idCotizacion")%>"
                                                        class="btn-base btn-verMateriales">
                                                        <i class="icon-layers3"></i>
                                                        <span>Materiales</span>
                                                    </a>
                                                    <a href="#" class="btn-base btn-verPersonal"
                                                        onclick="event.preventDefault(); alert('Work in progress');">
                                                        <i class="icon-man"></i>
                                                        <span>Personal</span>
                                                    </a>
                                                    <a href="listaDeTareas.aspx?idCotizacion=<%# Eval("idCotizacion")%>"
                                                        class="btn-base btn-verTareas">
                                                        <i class="icon-eye3"></i>
                                                        <span>Tareas</span>
                                                    </a>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            <div class="no-records">
                                                <label class="label label-danger">¡No hay Registros!</label>
                                            </div>
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
        <!-- Row Ends -->

    </asp:Content>