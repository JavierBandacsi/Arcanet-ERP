<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="DetallesPartida.aspx.cs" Inherits="despacho.DetallesPartida" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <style>
        .fixed-width-dropdown {
            width: 150px;
        }

        .fixed-width-textbox {
            width: 100px;
        }

        .loader-wrapper {
            position: absolute;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: white;
            z-index: 1000;
            display: none;
        }

        .loader {
            width: 40px;
            height: 40px;
            border: 5px solid;
            border-color: #ff3333 transparent;
            border-radius: 50%;
            display: inline-block;
            box-sizing: border-box;
            animation: rotation 1s linear infinite;
            position: relative;
            top: 50%;
            left: 50%;
        }

        @keyframes rotation {
            0% {
                transform: rotate(0deg);
            }

            100% {
                transform: rotate(360deg);
            }
        }

        .title {
            align-content: center;
            align-self: center;
        }

        .bodygeneral {
            padding: 2%;
        }

        .filtro {
        }

        .btnTerminar {
            margin-left: 2%;
            margin-bottom: 10px;
        }
    </style>
    <script type="text/javascript">
        function openSmallWindow() {
            window.open('TpuTarea.aspx', '_blank', 'width=1100,height=700,scrollbars=yes,resizable=yes');
        }
    </script>
    <div class="top-bar clearfix">
        <div class="row gutter">
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <div class="page-title">
                    <h3>Detalles de la Partida</h3>
                </div>
            </div>
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <ul class="right-stats" id="mini-nav-right">
                    <li>
                        <asp:LinkButton ID="btnRegresar" runat="server" CssClass="btn btn-info" OnClick="btnRegresar_Click">
                            <i class="icon-chevron-left"></i>Regresar
                        </asp:LinkButton>
                    </li>  
                </ul>
            </div>
        </div>
    </div>
    <p><strong>Cotizacion Numero:</strong>
        <asp:Label ID="lblFolioCotizacion" runat="server" /></p>
    <p><strong>Numero de Partida:</strong>
        <asp:Label ID="lblPartida" runat="server" /></p>
    <p><strong>Descripción:</strong>
        <asp:Label ID="lblDescProducto" runat="server" CssClass="small-text" /></p>
    <p><strong>Proyecto:</strong>
        <asp:Label ID="lblIdProyecto" runat="server" /></p>
    <br />
    <div class="row gutter">
        <div class="col-md-12">
            <div id="ContentPlaceHolder_upGrid">
                <div class="row gutter">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <div class="panel panel-blue">
                            <div class="panel-heading">
                                <h4>Listado de Tareas de Cotización</h4>
                            </div>
                            <div class="panel-body">
                                <div class="table-responsive">
                                    <asp:ListView ID="lvTareasCotizacion" runat="server" OnItemCommand="lvTareasCotizacion_ItemCommand" OnDataBound="lvTareasCotizacion_DataBound">
                                        <LayoutTemplate>
                                            <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                                <thead>
                                                    <tr>
                                                        <th style="text-align: center">Clave</th>
                                                        <th style="text-align: center">Descripción</th>
                                                        <th style="text-align: center">Cantidad</th>
                                                        <th style="text-align: center">Precio Unitario</th>
                                                        <th style="text-align: center">Total</th>
                                                        <th style="text-align: center">TPU</th>
                                                        <th style="text-align: center">Eliminar</th>
                                                    </tr>
                                                </thead>
                                                <tr id="itemPlaceholder" runat="server"></tr>
                                                <tfoot>
                                                    <tr>
                                                        <tr>
                                                            <td colspan="4" style="text-align: right; font-weight: bold">Total:</td>
                                                            <td style="text-align: center; font-weight: bold">
                                                                <asp:Label ID="lblTotalPrecioUnitario" runat="server"></asp:Label>
                                                            </td>
                                                            <td colspan="2"></td>
                                                        </tr>
                                                    </tr>
                                                </tfoot>
                                            </table>
                                        </LayoutTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td style="text-align: center"><%# Eval("clave") %></td>
                                                <td id="descripciontarea" style="text-align: left"><%# Eval("descripcion") %></td>
                                                <td id="cantidadtarea" style="text-align: center"><%# TruncarDecimales(Convert.ToDecimal(Eval("cantidad")), 4) %></td>
                                               <td id="preciotarea" style="text-align: right">
                                                    <%# "$" + ((Eval("PrecioUnitario") != DBNull.Value && Eval("PrecioUnitario") != null) ? TruncarDecimales(Convert.ToDecimal(Eval("PrecioUnitario")), 4) : "0.0000") %>
                                                </td>
                                               <td id="preciototal" style="text-align: right">
                                                    <%# "$" + ((Eval("TotalTarea") != DBNull.Value && Eval("TotalTarea") != null) ? TruncarDecimales(Convert.ToDecimal(Eval("TotalTarea")), 4) : "0.0000") %>
                                                </td>
                                                <td style="text-align: center">
                                                    <asp:LinkButton ID="lbtnMateriales" runat="server" CommandArgument='<%# Eval("idTareaCotizacion")  + "ˇ" + Eval("descripcion") + "ˇ" + Eval("cantidad") %>' CommandName="materiales" CausesValidation="false">
                                                            <i class ="icon-paper"></i>
                                                    </asp:LinkButton>
                                                </td>

                                                <td style="text-align: center">
                                                    <asp:LinkButton ID="lbtnEliminar" runat="server" CommandArgument='<%# Eval("idTareaCotizacion") %>' CommandName="eliminar" CausesValidation="false">
                                                           <i class ="icon-trash"></i>
                                                    </asp:LinkButton>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            <tr>
                                                <td colspan="4" style="text-align: center;">
                                                    <label class="label label-danger">¡No hay Tareas Registradas!</label>
                                                </td>
                                            </tr>
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                    <div class="btnTerminar">
                                        <asp:Button ID="btnTerminarDet" runat="server" Text="Terminar" CssClass="btn btn-info" OnClick="btnTerminar_Click" CausesValidation="false" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <main class="bodytables">
        <div class="row-gutter">
            <div class="col-md-3">
                <asp:Button ID="Agregar" runat="server" Text="Agregar Tarea Existente" CssClass="btn btn-info" OnClick="btnAgregar_Click" CausesValidation="false" />
            </div>
            <div class="col-md-3">
                <asp:Button ID="AgregarNuevo" runat="server" Text="Agregar Tarea Nueva" CssClass="btn btn-info" OnClick="btnAgregarNuevo_Click" CausesValidation="false" />
            </div>
        </div>
        <br />
        <br />
        <br />
        <div class="col-md-12">
            <asp:Panel ID="pnlAgregar" runat="server" Visible="false">
                <div class="panel-heading">
                    <h4>Agregar Tarea Existente</h4>
                </div>
                <asp:Panel ID="pnlBuscar" runat="server" DefaultButton="btnBuscar">
                    <div class="filtro" align="left">
                        <div class="form-group row">
                            <div>
                                <label class="col-md-2 control-label" for="txtBuscarClave">Buscar por clave:</label>
                                <div class="col-md-2">
                                    <asp:TextBox ID="txtBuscarClave" runat="server" CssClass="form-control" Placeholder="Buscar por clave"></asp:TextBox>
                                </div>
                            </div>
                            <div>
                                <label class="col-md-2 control-label" for="txtBuscarDescripcion">Buscar por descripción:</label>
                                <div class="col-md-3">
                                    <asp:TextBox ID="txtBuscarDescripcion" runat="server" CssClass="form-control" Placeholder="Buscar por descripción"></asp:TextBox>
                                </div>
                            </div>

                            <!-- Botón de búsqueda -->
                            <div>
                                <div class="col-md-2">
                                    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" CssClass="btn btn-info" OnClick="btnBuscar_Click" />
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
                <asp:Repeater ID="rptSecciones" runat="server" OnItemCommand="rptSecciones_ItemCommand">
                    <HeaderTemplate>
                        <table class="table">
                            <thead>
                                <tr>
                                    <th>Clave</th>
                                    <th>Descripción</th>
                                    <th>Añadir</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkClave" CssClass="col-md-2" runat="server" CommandName="MostrarPanel" CommandArgument='<%# Eval("idSeccion") %>'>
                                    <%# Eval("clave") %>
                                </asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkClave2" CssClass="col-md-12" runat="server" CommandName="MostrarPanel" CommandArgument='<%# Eval("idSeccion") %>'>
                                <%# Eval("descripcion") %>
                                </asp:LinkButton>
                            </td>
                            <td cssclass="col-md-12"></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </tbody>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
                <div>
                    <asp:Repeater ID="rtpCategorias" runat="server" OnItemCommand="rptCategorias_ItemCommand" Visible="false">
                        <HeaderTemplate>
                            <table class="table">
                                <thead>
                                    <tr>
                                        <th></th>
                                        <th></th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <asp:LinkButton ID="lnkClave3" CssClass="col-md-1" runat="server" CommandName="MostrarPanel" CommandArgument='<%# Eval("idCategoria") %>'>
                                       <%# Eval("clave") %>
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    <asp:LinkButton ID="lnkClave4" CssClass="col-md-12" runat="server" CommandName="MostrarPanel" CommandArgument='<%# Eval("idCategoria") %>'>
                                   <%# Eval("descripcion") %>
                                    </asp:LinkButton>
                                </td>
                                <td cssclass="col-md-2"></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </tbody>
                           </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
                <div>
                    <asp:Repeater ID="rtpSubCategorias" runat="server" OnItemCommand="rptSubCategorias_ItemCommand" Visible="false">
                        <HeaderTemplate>
                            <table class="table">
                                <thead>
                                    <tr>
                                        <th></th>
                                        <th></th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <asp:LinkButton ID="lnkClave5" CssClass="col-md-2" runat="server" CommandName="MostrarPanel" CommandArgument='<%# Eval("idSubCategoria") %>'>
                                       <%# Eval("clave") %>
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    <asp:LinkButton ID="lnkClave6" CssClass="col-md-12" runat="server" CommandName="MostrarPanel" CommandArgument='<%# Eval("idSubCategoria") %>'>
                                   <%# Eval("descripcion") %>
                                    </asp:LinkButton>
                                </td>
                                <td cssclass="col-md-2"></td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </tbody>
                           </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
                <div>
                    <asp:Repeater ID="rtpTareas" runat="server" OnItemCommand="rptTareas_ItemCommand" Visible="false">
                        <HeaderTemplate>
                            <table class="table">
                                <thead>
                                    <tr>
                                        <th></th>
                                        <th></th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <tr>
                                <td>
                                    <asp:LinkButton ID="lnkClave7" runat="server" CommandName="MostrarPanel" CommandArgument='<%# Eval("idtarea") %>'>
                                            <%# Eval("clave") %>
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    <asp:LinkButton ID="lnkClave8" runat="server" CommandName="MostrarPanel" CommandArgument='<%# Eval("idtarea") %>'>
                                        <%# Eval("descripcion") %>
                                    </asp:LinkButton>
                                </td>
                                <td>
                                    <asp:Button ID="btnAñadir" runat="server" Text="Añadir" CommandName="AñadirTarea" CommandArgument='<%# Eval("idtarea") %>' CssClass="btn btn-success" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <FooterTemplate>
                            </tbody>
                           </table>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </asp:Panel>
        </div>
        <div class="col-md-12">
            <asp:Panel ID="pnlAgNuevo" Visible="false" runat="server" DefaultButton="btnAgregarTarea">

                <div class="panel-heading">
                    <h4>Agregar Tarea Nueva</h4>
                </div>
                <div class="row-gutter">
                    <!-- Campo Clave -->
                    <div class="col-md-2">
                        <asp:Label ID="lblClave" runat="server" Text="Clave:" CssClass="control-label" />
                        <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator
                            ID="rfvClave"
                            runat="server"
                            ControlToValidate="txtClave"
                            ErrorMessage="La Clave es requerida."
                            CssClass="text-danger"
                            Display="Dynamic" />
                    </div>

                    <!-- Campo Descripción -->
                    <div class="col-md-6">
                        <asp:Label ID="lblDescripcion" runat="server" Text="Descripción:" CssClass="control-label" />
                        <asp:TextBox ID="txtDescripcion" runat="server" CssClass="form-control" TextMode="MultiLine" />
                        <asp:RequiredFieldValidator
                            ID="rfvDescripcion"
                            runat="server"
                            ControlToValidate="txtDescripcion"
                            ErrorMessage="La Descripción es requerida."
                            CssClass="text-danger"
                            Display="Dynamic" />
                    </div>

                    <!-- Campo Unidad -->
                    <div class="col-md-2">
                        <asp:Label ID="lblUnidad" runat="server" Text="Unidad:" CssClass="control-label" />
                        <asp:TextBox ID="txtUnidad" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator
                            ID="rfvUnidad"
                            runat="server"
                            ControlToValidate="txtUnidad"
                            ErrorMessage="La Unidad es requerida."
                            CssClass="text-danger"
                            Display="Dynamic" />
                    </div>
                </div>
                <br />
                <div class="row-gutter">
                    <div>
                        <asp:Button ID="btnAgregarTarea" runat="server" Text="Agregar Tarea" CssClass="btn btn-info" OnClick="btnAgregarTarea_Click" CausesValidation="True" />
                    </div>
                </div>

            </asp:Panel>
        </div>


        <!-- <div>
            <asp:Button ID="btnTerminar" runat="server" Text="Terminar" CssClass="btn btn-info" OnClick="btnTerminartarea_Click" />
        </div> -->

    </main>
</asp:Content>
