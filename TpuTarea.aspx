<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TpuTarea.aspx.cs" Inherits="despacho.TpuTarea" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <style>
        .sub-header {
            background-color: #acb0c3;
            text-align: center;
            padding: 10px;
            font-weight: bold;
            color: white;
            margin-bottom: 20px;
        }

        .table {
            width: 100%;
            margin-top: 10px;
        }
        .table th, .table td {
            vertical-align: middle!important;
        }

            .table th, .table td:not(.text-left, .text-right) {
                text-align: center;
            }

        .header {
            background-color: #2874A6;
            color: white;
            text-align: center;
            font-weight: bold;
            padding: 5px;
        }

        .sub-header {
            background-color: #1A5276;
            color: white;
            text-align: center;
            font-weight: bold;
            padding: 5px;
            margin-bottom: 5px;
        }

        .sub-header2 {
            background-color: #85C1E9;
            color: white;
            text-align: center;
            font-weight: bold;
            padding: 5px;
            margin-top: 20px;
        }

        .button-spacing {
            margin-top: 15px;
            margin-bottom: 5px;
            margin-left: 5%;
        }
    </style>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>


    <asp:Panel ID="pnlTarea" runat="server">
        <div class="col-md-12">
            <!-- Encabezado -->
            <div class="row header">
                <div class="col-lg-2 col-md-2">
                    <asp:Button ID="btnRegresar" runat="server" CssClass="btn btn-info" Text="Regresar" OnClick="btnRegresar_Click" CausesValidation="false" />
                </div>
                <div class="col-lg-8 col-md-8">
                    <h2>TPU</h2>
                </div>
                <div class="col-lg-2 col-md-2"></div>
                <br />
                <asp:TextBox ID="txtTarea" runat="server" CssClass="form-control" Style="color: black"></asp:TextBox>
                <div>
                    <div class="col-md-3 mt-3">
                        <asp:Label Text="Cantidad:" runat="server" />
                        <asp:TextBox ID="txtCantidadtarea" CssClass="from-control" runat="server" Style="color: black" Placeholder="Cantidad"></asp:TextBox>
                    </div>
                </div>
                <asp:Button ID="btnDatosTarea" runat="server" Text="Guardar" CssClass="btn btn-info button-spacing" OnClick="btnDatosTarea_Click" />
            </div>
        </div>
    </asp:Panel>

    <div class="form-group">
        <div class="row gutter">
            <div class="col-md-8">
                &nbsp;<asp:HiddenField ID="hfIdCotizacion" runat="server" />
                <asp:HiddenField ID="hfIdTarea" runat="server" />
                <asp:HiddenField ID="hfIdProyecto" runat="server" />
                <asp:HiddenField ID="hfIdMaterial" runat="server" />
                <asp:HiddenField ID="hfDMaterial" runat="server" />
                <asp:HiddenField ID="hfDCodigo" runat="server" />
                <asp:HiddenField ID="hfDFamilia" runat="server" />
                <asp:HiddenField ID="hfIPrecio" runat="server" />
                <asp:HiddenField ID="hfICantidad" runat="server" />
                <asp:HiddenField ID="hfNumPartida" runat="server" />
                <asp:HiddenField ID="hfDUnidad" runat="server" />
            </div>
        </div>
    </div>

    <div class="sub-header">
        <h3>Materiales</h3>
    </div>
    <div class="row">
        <asp:UpdatePanel ID="UpdatePanelMateriales" runat="server">
            <ContentTemplate>
                <div class="row">
                    <div class="col-md-6">
                        <button type="button" class="btn btn-primary" onclick="cargarMateriales()">
                            Seleccionar Material
                        </button>

                    </div>
                    <div class="col-md-6">
                        <asp:Button ID="btnNuevoMat" runat="server" CssClass="btn btn-info w-100" Text="Material Nuevo" OnClientClick="abrirModalNuevoMaterial(); return false;" />
                    </div>
                </div>

                <asp:Panel ID="Panel1" runat="server" Visible="false">
                    <!-- Contenido para Material Existente -->
                </asp:Panel>

                <asp:Panel ID="Panel2" runat="server" Visible="false">
                    <!-- Contenido para Material Nuevo -->
                </asp:Panel>
            </ContentTemplate>
        </asp:UpdatePanel>
        <table class="table table-bordered mt-3">
            <thead>
                <tr style="background-color: #acb0c3; color: white;">
                    <th>No</th>
                    <th>Descripción</th>
                    <th>Unidad</th>
                    <th>Cantidad</th>
                    <th>Precio Unitario</th>
                    <th>Total</th>
                    <th>Acciones</th>
                </tr>
            </thead>
            <tbody id="tablaMateriales">
            </tbody>
            <tfoot>
                <tr>
                    <td colspan="5" class="text-right font-weight-bold">TOTAL MATERIAL</td>
                    <td><span id="totalMaterial"></span></td>
                </tr>
            </tfoot>
        </table>
        <asp:Repeater ID="rptMateriales" runat="server" OnItemCommand="rptMateriales_ItemCommand">
            <HeaderTemplate>
            </HeaderTemplate>
            <ItemTemplate>
            </ItemTemplate>
            <FooterTemplate>
            </FooterTemplate>
        </asp:Repeater>


        <div class="sub-header">
            <h3>Maquinaria</h3>
        </div>
        <div class="row">
            <asp:UpdatePanel ID="UpdatePanelMaquinaria" runat="server">
                <ContentTemplate>
                    <div class="row">
                        <div class="col-md-6">
                            <button type="button" class="btn btn-primary" onclick="cargarMaquinaria()">
                                Seleccionar Maquinaria
                            </button>
                        </div>
                        <div class="col-md-6">
                            <button class="btn btn-primary" onclick="abrirModalNuevaMaquinaria()">Agregar Nueva Maquinaria</button>
                        </div>
                    </div>

                    <asp:Panel ID="PanelMaquinariaExistente" runat="server" Visible="false">
                        <!-- Contenido para Maquinaria Existente -->
                    </asp:Panel>

                    <asp:Panel ID="PanelNuevaMaquinaria" runat="server" Visible="false">
                        <!-- Contenido para Nueva Maquinaria -->
                    </asp:Panel>
                </ContentTemplate>
            </asp:UpdatePanel>
            <table class="table table-bordered mt-3">
                <thead>
                    <tr style="background-color: #acb0c3; color: white;">
                        <th>No</th>
                        <th>Descripción</th>
                        <th>Unidad</th>
                        <th>Cantidad</th>
                        <th>Precio Unitario</th>
                        <th>Total</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody id="tablaMaquinaria">
                </tbody>
                <tfoot>
                    <tr>
                        <td colspan="5" class="text-right font-weight-bold">TOTAL MAQUINARIA</td>
                        <td><span id="totalMaquinaria"></span></td>
                    </tr>
                </tfoot>
            </table>
            <asp:Repeater ID="rptMaquinaria" runat="server">
                <HeaderTemplate>
                </HeaderTemplate>
                <ItemTemplate>
                    
                </ItemTemplate>
                <FooterTemplate>
                </FooterTemplate>
            </asp:Repeater>
        </div>

        <!-- Modal para Selección de Maquinaria -->
        <div class="modal fade" id="modalSeleccionarMaquinaria" tabindex="-1" role="dialog" aria-labelledby="modalSeleccionarMaquinariaLabel">
            <div class="modal-dialog modal-lg" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                        <h4 class="modal-title" id="modalSeleccionarMaquinariaLabel">Seleccionar Maquinaria</h4>
                    </div>
                    <div class="modal-body">
                        <div class="form-group mt-3">
                            <input type="text" id="txtBuscarMaquinaria" class="form-control" placeholder="Buscar por descripción..." />
                            <button class="btn btn-primary mt-2" id="btnBuscarMaquinaria" onclick="buscarMaquinaria(event)">Buscar</button>
                        </div>
                        <table class="table table-striped" id="tablaMaquinariaN">
                            <thead>
                                <tr>
                                    <th>ID Maquinaria</th>
                                    <th>Descripción</th>
                                    <th>Unidad</th>
                                    <th>Costo Unitario</th>
                                    <th>Acción</th>
                                </tr>
                            </thead>
                            <tbody>
                                <!-- Filas dinámicas generadas con JavaScript -->
                            </tbody>
                        </table>
                        <div class="pagination">
                            <button id="btnAnteriorMaquinaria" class="btn btn-secondary" onclick="cargarMaquinaria(paginaActualMaquinaria - 1); return false;">Anterior</button>
                            <span>Página <span id="paginaActualMaquinaria">1</span> de <span id="totalPaginasMaquinaria">1</span></span>
                            <button id="btnSiguienteMaquinaria" class="btn btn-secondary" onclick="cargarMaquinaria(paginaActualMaquinaria + 1); return false;">Siguiente</button>
                        </div>

                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
                    </div>
                </div>
            </div>
        </div>

        <!-- Modal para Nueva Maquinaria -->
        <div class="modal fade" id="modalNuevaMaquinaria" tabindex="-1" role="dialog" aria-labelledby="modalNuevaMaquinariaLabel">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="modalNuevaMaquinariaLabel">Agregar Nueva Maquinaria</h5>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <form id="formNuevaMaquinaria">
                            <div class="form-group">
                                <label for="ddlFamiliaCostosNuevaMaquinaria">Familia de Costos</label>
                                <select id="ddlFamiliaCostosNuevaMaquinaria" class="form-control">
                                    <option value="Maquinaria">Maquinaria</option>
                                    <option value="Renta de Maquinaria">Renta de Maquinaria</option>
                                </select>
                            </div>
                            <div class="form-group">
                                <label for="ddlUnidadNuevo">Unidad</label>
                                <select id="ddlUnidadNuevo" class="form-control">
                                    <!-- Opciones dinámicas se llenan aquí -->
                                </select>
                            </div>
                            <div class="form-group">
                                <label for="txtPrecioUnitarioNuevo">Precio Unitario</label>
                                <input type="number" id="txtPrecioUnitarioNuevo" class="form-control" placeholder="Ingrese el precio unitario" step="0.01" />
                            </div>
                            <div class="form-group">
                                <label for="txtCantidadNuevo">Cantidad</label>
                                <input type="number" id="txtCantidadNuevo" class="form-control" placeholder="Ingrese la cantidad" step="0.01" />
                            </div>
                            <div class="form-group">
                                <label for="txtDescripcionNuevo">Descripción</label>
                                <textarea id="txtDescripcionNuevo" class="form-control" rows="3" placeholder="Ingrese la descripción"></textarea>
                            </div>
                        </form>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
                        <button type="button" class="btn btn-primary" onclick="guardarNuevaMaquinaria()">Guardar</button>
                    </div>
                </div>
            </div>
        </div>

        <div>
            <h3>Comidas y hospedaje</h3>
            <table class="table table-bordered">
                <thead>
                    <tr>
                        <th>No</th>
                        <th>Descripción</th>
                        <th>Unidad</th>
                        <th>Cantidad</th>
                        <th>Precio Unitario</th>
                        <th>Total</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody id="tablaComidasHospedaje">
                    <tr id="fila-comida">
                        <th>1</th>
                        <td class="text-left">Comidas</td>
                        <td>SERVICIO</td>
                        <td>
                            <input type="text" class="form-control cantidad-editable text-right" value="0"
                                data-iddetalletarea="" onblur="calcularTotalViaticos()" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtPrecioUComida" runat="server" CssClass="form-control precio-unitario text-right" ClientIDMode="Static"></asp:TextBox></td>
                        <td class="text-right">$0.00</td>
                        <td>
                            <a href="javascript:void(0);" onclick="guardarOActualizarViaticos('comida')">Guardar</a>
                        </td>
                    </tr>
                    <tr id="fila-hospedaje">
                        <th>2</th>
                        <td class="text-left">Hospedaje</td>
                        <td>DIA</td>
                        <td>
                            <input type="text" class="form-control cantidad-editable text-right" value="0"
                                data-iddetalletarea="" onblur="calcularTotalViaticos()" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtPrecioUHospedaje" runat="server" CssClass="form-control precio-unitario text-right" ClientIDMode="Static"></asp:TextBox>
                        </td>
                        <td class="text-right">$0.00</td>
                        <td>
                            <a href="javascript:void(0);" onclick="guardarOActualizarViaticos('hospedaje')">Guardar</a>
                        </td>
                    </tr>
                </tbody>
                <tfoot>
                    <tr>
                        <td colspan="5" class="text-right font-weight-bold">TOTAL VIÁTICOS</td>
                        <td id="totalViaticos">$0.00</td>
                        <td></td>
                    </tr>
                </tfoot>
            </table>
        </div>

        <div class="sub-header">
            <!-- Tabla de Mano de Obra -->
            <h3>Mano de obra</h3>
        </div>
        <!-- Botón para abrir el modal -->
        <button class="btn btn-primary mt-3" onclick="abrirModalManoDeObra()">Agregar Mano de Obra</button>

        <!-- Modal para Selección de Mano de Obra -->
        <div class="modal fade" id="modalManoDeObra" tabindex="-1" role="dialog" aria-labelledby="modalManoDeObraLabel">
            <div class="modal-dialog modal-lg" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="modalManoDeObraLabel">Seleccionar Mano de Obra</h5>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <!-- Tabla para mostrar mano de obra -->
                        <table class="table table-bordered">
                            <thead>
                                <tr>
                                    <th>NO</th>
                                    <th>DESCRIPCIÓN</th>
                                    <th>ACCIONES</th>
                                </tr>
                            </thead>
                            <tbody id="tablaManoDeObra">
                                <!-- Aquí se cargarán dinámicamente los datos -->
                            </tbody>
                        </table>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
                    </div>
                </div>
            </div>
        </div>



        <!-- Tabla de Mano de Obra Agregada -->
        <h3>Mano de Obra Agregada</h3>
        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>NO</th>
                    <th>DESCRIPCIÓN</th>
                    <th>UNIDAD</th>
                    <th>CANTIDAD</th>
                    <th>P.UNITARIO</th>
                    <th>TOTAL</th>
                    <th>ACCIONES</th>
                </tr>
            </thead>
            <tbody id="tablaManoDeObraAgregada">
                <!-- Aquí se cargarán dinámicamente los datos -->
            </tbody>
            <tfoot>
                <tr>
                    <td colspan="5" class="text-right">Total Mano de Obra</td>
                    <td class="text-right" id="totalManoDeObra">$0.00</td>
                </tr>
            </tfoot>
        </table>

        <!-- Tabla de Gastos Adicionales -->
        <div class="sub-header">
            <h3>Desglose de Gastos Adicionales</h3>
        </div>

        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>NO</th>
                    <th>CONCEPTO</th>
                    <th>%</th>
                    <th>SUBTOTAL MANO DE OBRA</th>
                </tr>
            </thead>
            <tbody id="tablaGastosAdicionales">
                <tr>
                    <td>1</td>
                    <td class="text-left">Herramienta Menor</td>
                    <td>
                        <input type="number" class="form-control porcentaje-input text-right" id="porcentajeHerramienta" value="5"
                            onchange="actualizarPorcentaje('Herramienta', this.value)" />
                    </td>
                    <td class="text-right" id="subtotalHerramienta">$0.00</td>
                </tr>
                <tr>
                    <td>2</td>
                    <td class="text-left">Equipo de Seguridad</td>
                    <td>
                        <input type="number" class="form-control porcentaje-input text-right" id="porcentajeSeguridad" value="3"
                            onchange="actualizarPorcentaje('Seguridad', this.value)" />
                    </td>
                    <td class="text-right" id="subtotalSeguridad">$0.00</td>
                </tr>
                <tr>
                    <td>3</td>
                    <td class="text-left">Supervisión</td>
                    <td>
                        <input type="number" class="form-control porcentaje-input text-right" id="porcentajeSupervision" value="10"
                            onchange="actualizarPorcentaje('Supervision', this.value)" />
                    </td>
                    <td class="text-right" id="subtotalSupervision">$0.00</td>
                </tr>
            </tbody>
            <tfoot>
                <tr>
                    <td colspan="3" class="text-right">Total Porcentajes</td>
                    <td class="text-right" id="totalAdicional">$0.00</td>
                </tr>
            </tfoot>
        </table>

        <div class="mt-4">
            <h3>Resumen de Totales</h3>
            <table class="table table-bordered table-striped">
                <thead>
                    <tr class="bg-primary text-white">
                        <th>Rubro</th>
                        <th>Subtotal</th>
                        <th>Porcentaje</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td class="text-left">Materiales</td>
                        <td id="subtotalMateriales" class="text-right">$0.00</td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td class="text-left">Mano de Obra</td>
                        <td id="subtotalManoObra" class="text-right">$0.00</td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td class="text-left">Maquinaria</td>
                        <td id="subtotalMaquinaria" class="text-right">$0.00</td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td class="text-left">Viáticos</td>
                        <td id="subtotalViaticos" class="text-right">$0.00</td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td class="text-left">Indirectos</td>
                        <td id="subtotalIndirectos" class="text-right">$0.00</td>
                        <td>
                            <asp:TextBox ID="indirectosPorcentaje" runat="server" ClientIDMode="Static" CssClass="form-control text-right"></asp:TextBox>
                        </td>
                        <td></td>
                    </tr>
                </tbody>
                <tfoot>
                    <tr>
                        <td colspan="2" class="text-right font-weight-bold">Total Final</td>
                        <td id="totalFinal" class="font-weight-bold text-center">$0.00</td>
                    </tr>
                </tfoot>
            </table>

            <div class="mt-3 text-center">
                <asp:Button ID="btnRegresar2" runat="server" CssClass="btn btn-info btn-lg" Text="Regresar" OnClick="btnRegresar_Click" CausesValidation="false" />
                <button onclick="actualizarTotalesTareaCotizacion()" class="btn btn-success btn-lg">Guardar Totales</button>
            </div>
        </div>



        <asp:HiddenField ID="HiddenField2" runat="server" />
        <asp:HiddenField ID="HiddenField3" runat="server" />
        <asp:HiddenField ID="HiddenField4" runat="server" />
        <asp:HiddenField ID="HiddenField5" runat="server" />
        <asp:HiddenField ID="HiddenField6" runat="server" />

        <div class="modal fade" id="modalSeleccionarMaterial" tabindex="-1" role="dialog" aria-labelledby="modalSeleccionarMaterialLabel">
            <div class="modal-dialog modal-lg" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                        <h4 class="modal-title" id="modalSeleccionarMaterialLabel">Seleccionar Material</h4>
                    </div>
                    <div class="modal-body">
                        <!-- Campo de búsqueda -->
                        <div class="form-group mt-3">
                            <input type="text" id="txtBuscar" class="form-control" placeholder="Buscar por descripción..." />
                            <button class="btn btn-primary mt-2" id="btnBuscar" onclick="buscarMateriales(event)">Buscar</button>
                        </div>
                        <!-- Tabla dinámica para los materiales -->
                        <table class="table table-striped" id="tablaMaterialesN">
                            <thead>
                                <tr>
                                    <th>ID Material</th>
                                    <th>Descripción</th>
                                    <th>Unidad</th>
                                    <th>Costo Unitario</th>
                                    <th>Acción</th>
                                </tr>
                            </thead>
                            <tbody>
                                <!-- Filas dinámicas generadas con JavaScript -->
                            </tbody>
                        </table>
                        <!-- Contenedor para botones de paginación -->
                        <div class="pagination">
                            <button id="btnPrimera" class="btn btn-secondary" onclick="cargarMateriales(1); return false;">« Primera</button>
                            <button id="btnMenosCinco" class="btn btn-secondary" onclick="cargarMateriales(Math.max(1, paginaActual - 5)); return false;">« -5</button>
                            <button id="btnAnterior" class="btn btn-secondary" onclick="cargarMateriales(paginaActual - 1); return false;">‹ Anterior</button>
    
                            <span>Página <span id="paginaActual"></span> de <span id="totalPaginas"></span></span>

                            <button id="btnSiguiente" class="btn btn-secondary" onclick="cargarMateriales(paginaActual + 1); return false;">Siguiente ›</button>
                            <button id="btnMasCinco" class="btn btn-secondary" onclick="cargarMateriales(Math.min(totalPaginas, paginaActual + 5)); return false;">+5 »</button>
                            <button id="btnUltima" class="btn btn-secondary" onclick="cargarMateriales(totalPaginas); return false;">Última »</button>
                        </div>

                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-default" data-dismiss="modal">Cerrar</button>
                    </div>
                </div>
            </div>
        </div>
        <asp:HiddenField ID="HiddenField1" runat="server" />


        <!-- Modal para Nuevo Material -->
        <div class="modal fade" id="modalNuevoMaterial" tabindex="-1" role="dialog" aria-labelledby="modalNuevoMaterialLabel">
            <div class="modal-dialog" role="document">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="modalNuevoMaterialLabel">Agregar Nuevo Material</h5>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body">
                        <form id="formNuevoMaterial">
                            <div class="form-group">
                                <label for="ddlFamiliaCostosNuevoMaterial">Familia de Costos</label>
                                <select id="ddlFamiliaCostosNuevoMaterial" class="form-control">
                                    <option value="Material">Material</option>
                                </select>
                            </div>
                            <div class="form-group">
                                <label for="ddlUnidadNuevoMaterial">Unidad</label>
                                <select id="ddlUnidadNuevoMaterial" class="form-control">
                                    <!-- Opciones dinámicas se llenan aquí -->
                                </select>
                            </div>
                            <div class="form-group">
                                <label for="txtPrecioUnitarioNuevoMaterial">Precio Unitario</label>
                                <input type="number" id="txtPrecioUnitarioNuevoMaterial" class="form-control" placeholder="Ingrese el precio unitario" step="0.01" />
                            </div>
                            <div class="form-group">
                                <label for="txtCantidadNuevoMaterial">Cantidad</label>
                                <input type="number" id="txtCantidadNuevoMaterial" class="form-control" placeholder="Ingrese la cantidad" step="0.01" />
                            </div>
                            <div class="form-group">
                                <label for="txtDescripcionNuevoMaterial">Descripción</label>
                                <textarea id="txtDescripcionNuevoMaterial" class="form-control" rows="3" placeholder="Ingrese la descripción"></textarea>
                            </div>
                        </form>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-secondary" data-dismiss="modal">Cerrar</button>
                        <button type="button" class="btn btn-primary" onclick="guardarNuevoMaterial()">Guardar</button>
                    </div>
                </div>
            </div>
        </div>



        <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
        <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

        <!-- Plugins adicionales -->
        <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-validator/0.5.3/js/bootstrapValidator.min.js"></script>
        <script src="https://cdn.datatables.net/1.13.6/js/jquery.dataTables.min.js"></script>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery-sparklines/2.1.2/jquery.sparkline.min.js"></script>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/scrollup/2.4.1/jquery.scrollUp.min.js"></script>

        <script src="js/tpuTarea.js"></script>
</asp:Content>
