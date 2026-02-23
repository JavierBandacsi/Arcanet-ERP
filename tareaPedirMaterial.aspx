<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="tareaPedirMaterial.aspx.cs" Inherits="despacho.tareasPedirMaterial" %>
    <asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
        <style>
            .dashboard-wrapper {
                padding-left: 0;
                padding-right: 0;
            }

            .category-section {
                grid-column: 1 / -1;
                background-color: #adb5bd;
                padding: 1rem;
                border-radius: 4px;
                /*margin-bottom: 0.5rem;*/
            }

            .hierarchy-path {
                display: flex;
                gap: 0.5rem;
                flex-wrap: wrap;
                align-items: center;
                font-weight: bold;
                font-size: smaller;
            }

            .hierarchy-path span:not(:last-child)::after {
                content: ">";
                margin-left: 0.5rem;
            }

            .partida-section {
                grid-column: 1 / -1;
                background-color: #c0c0c0;
                padding: 1rem;
                border-radius: 4px;
                display: block;
                /* Hace que el enlace cubra toda el área */
                cursor: pointer;
                /* Cambia el cursor a pointer */
                color: inherit;
                /* Mantiene el color del texto */
                text-decoration: none;
                /* Quita subrayado */
                text-align: justify;
            }

            .btn-base {
                border: 0px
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
                        <h3>Materiales</h3>
                        <asp:HyperLink ID="linkTareasCotizacion" runat="server">/Tareas de Cotización</asp:HyperLink>
                    </div>
                </div>

            </div>
        </div>
        <!-- Top Bar Ends -->

        <!-- Card informacion de la cotizacion -->
        <div class="card-item" style="margin-bottom: 10px;">
            <div class="card-header">
                <span class="card-label">Folio cotización:</span>
                <span class="card-value">
                    <asp:Label ID="lblFolio" runat="server" />
                </span>
            </div>
            <div class="card-row">
                <span class="card-label">Cliente:</span>
                <span class="card-value">
                    <asp:Label ID="lblNombreCliente" runat="server" />
                </span>
            </div>
            <div class="card-row">
                <span class="card-label">Proyecto:</span>
                <span class="card-value">
                    <asp:Label ID="lblIdNombreProyecto" runat="server" />
                </span>
            </div>
        </div>

        <!-- Row Starts -->

        <asp:UpdatePanel ID="upGrid" runat="server">
            <ContentTemplate>
                <div id="ContentPlaceHolder_upGrid">
                    <div class="row gutter">
                        <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                            <asp:ListView ID="ListViewMateriales" runat="server">
                                <LayoutTemplate>
                                    <div class="responsive-grid">
                                        <asp:PlaceHolder ID="itemPlaceholder" runat="server" />
                                </LayoutTemplate>
                                <ItemTemplate>
                                    <!-- Encabezado del material -->
                                    <a href="#collapseIdTarea<%#Eval(" IdTarea")%>" data-toggle="collapse"
                                        class="partida-section">
                                        <div class="hierarchy-path">
                                            <strong>
                                                <%#Eval("IdTarea")%> - <%#Eval("TareaDescripcion")%>
                                            </strong>
                                        </div>
                                    </a>


                                    <!-- Contenido Colapsable -->
                                    <div id="collapseIdTarea<%#Eval(" IdTarea")%>" class="collapse">
                                        <asp:Repeater ID="RepeaterMateriales" runat="server"
                                            DataSource='<%# Eval("Materiales") %>'>
                                            <ItemTemplate>
                                                <div class="card-item">
                                                    <div class="card-header">
                                                        <strong>
                                                            <%# Eval("DescripcionMaterial") %>
                                                        </strong>
                                                    </div>

                                                    <div class="card-row">
                                                        <span class="card-label">Familia:</span>
                                                        <span class="card-value">
                                                            <%# Eval("FamiliaMaterial") %>
                                                        </span>
                                                    </div>
                                                    <div class="card-row">
                                                        <span class="card-label">Unidad:</span>
                                                        <span class="card-value">
                                                            <%# Eval("UnidadMaterial") %>
                                                        </span>
                                                        <span class="card-label">Cantidad:</span>
                                                        <span class="card-value">
                                                            <%# Eval("Cantidad") %>
                                                        </span>
                                                        <span class="card-label">Saldo:</span>
                                                        <span class="card-value">
                                                            <%# Eval("Saldo") %>
                                                        </span>
                                                    </div>

                                                    <div class="card-actions">
                                                        <a href="tareaMaterialPedidos.aspx?idCotizacion=<%# Eval("idCotizacion") %>&idTareaCotizacion=<%#Eval("IdTarea")%>&IdDetalleTarea=<%#Eval("IdDetalleTarea")%>"
                                                            class="btn-base btn-verMateriales">
                                                            <i class="icon-layers3"></i>
                                                            <span>
                                                                <%# Convert.ToDecimal(Eval("Saldo"))==0
                                                                    ? "Ver solicitudes" 
                                                                    : "Solicitar Material"%>
                                                            </span>
                                                        </a>
                                                    </div>
                                                </div>
                                            </ItemTemplate>
                                        </asp:Repeater>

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
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Content>