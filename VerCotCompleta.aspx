<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="VerCotCompleta.aspx.cs" Inherits="despacho.VerCotCompleta" %>
<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
        <style>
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

    <script>
        // Abre la ventana emergente para seleccionar materiales
        function mat(url, target, width, height) {
            var ventana = window.open(url, target, "width=" + width + ", height=" + height);
            if (ventana == null) {
                alert("Por favor, habilita las ventanas emergentes en tu navegador.");
            }
            ventana.focus();
        }


        function setMaterialData(idmat, codigo, descripcion, unidad, precio) {
            document.getElementById('<%= hfIdMaterial.ClientID %>').value = idmat;
            document.getElementById('<%= hfDMaterial.ClientID %>').value = descripcion;
            document.getElementById('<%= hfDCodigo.ClientID %>').value = codigo;
            document.getElementById('<%= hfIPrecio.ClientID %>').value = precio;
            document.getElementById('<%= hfDUnidad.ClientID %>').value = unidad;
            document.getElementById('<%= hfICantidad.ClientID %>').value = document.getElementById('<%= txtCantidad.ClientID %>').value;

            alert('Por favor Oprima Guardar Material');
        }
    </script>
    <asp:Panel ID="pnlTarea" runat="server">
        <div class="col-md-12">
            <!-- Encabezado -->
            <div class="row header">
                <div class="col">Agregar Materiales a Tarea:</div>
                <br />
                <asp:Label ID="lblTarea" runat="server" CssClass="form-control" Style="color: black"></asp:Label>
                <div class="col-md-3">
                    <asp:Label Text="Cantidad:" runat="server" />
                    <asp:Label ID="lblCantidadtarea" CssClass="from-control" runat="server" Style="color: black" Placeholder="Cantidad"></asp:Label>
                </div>
                <asp:Button ID="btnDatosTarea" runat="server" Text="Guardar" CssClass="btn btn-info button-spacing" Visible="false" OnClick="btnDatosTarea_Click"/>
            </div>
        </div>
    </asp:Panel>
    <br />
    <asp:Panel ID="pnlBotones" Visible="false" runat="server">
        <div class="row">
            <div class="col-md-3 button-spacing">
               <asp:Button ID="btnAgregar" runat="server" CssClass="btn btn-info w-100" Text="Agregar Material Existente" OnClick="btnAgregar_Click" />
            </div>
            <div class="col-md-3 button-spacing">
                <asp:Button ID="btnNuevo" runat="server" CssClass="btn btn-info w-100" Text="Agregar Material Nuevo" OnClick="btnNuevoMat_Click" />
            </div>
            <div class="col-md-3 button-spacing">
                <asp:Button ID="btnObras" runat="server" CssClass="btn btn-info w-100" Text="Agregar Mano de obra" OnClick="btnObras_CLick" />
            </div>
        </div>
    </asp:Panel>
    <br />
    <!-- Tabla para los materiales -->
    <div>
        <asp:Panel ID="pnlAgregar" runat="server" Visible="false">
        <table class="table table-bordered" align="center">
            <thead>
                <tr class="text-center" bgcolor="#acb0c3" style="color: white">
                    <th><strong></strong></th>
                    <th><strong></strong></th>
                    <th><strong></strong></th>
                    <th><strong>Guardar</strong></th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>
                     <asp:DropDownList ID="ddlFamiliaCostos" runat="server" placeholder="Familia de costos" CssClass="form-control">
                        <asp:ListItem Text="Materiales" Value="Materiales" />
                        <asp:ListItem Text="Comidas y Hospedaje" Value="Comidas y hospedaje" />
                        <asp:ListItem Text="Renta de maquinaria" Value="Equipo" />
                        <asp:ListItem Text="Servicios Externos" Value="Servicios Externos" />
                    </asp:DropDownList>
                    </td>
                    <td>
                        <asp:TextBox ID="txtCantidad" placeholder="Cantidad" runat="server" CssClass="form-control" OnKeyUp="multi()" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtCodigo" runat="server" placeholder="Seleccione Material" CssClass="form-control" OnFocus="this.blur();" OnClick="mat('bmateriales.aspx', 'hijo', 800, 500)" />
                    </td>
                    <td>
                         <asp:Button ID="btnGuardar" runat="server"  CssClass="btn btn-info" Text="Guardar Material" Visible="false" OnClick="btnGuardar_Click" />
                    </td>
                </tr>
            </tbody>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlAdMatNuevo" runat="server" Visible="false">
        <table class="table table-bordered" aling="center">
            <thead>
                <tr class="text-center" bgcolor="#acb0c3" style="color: white">
                    <td><strong></strong></td>
                    <td><strong></strong></td>
                    <td><strong></strong></td>
                    <td><strong></strong></td>
                    <td><strong>Guardar</strong></td>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>
                        <asp:TextBox ID="txtClave" runat="server" placeholder="Clave" CssClass="form-control" />
                    </td>
                    <td>
                      <asp:DropDownList ID="ddlFamiliaCostos3" placeholder="Familia de costos" runat="server" CssClass="form-control">
                        <asp:ListItem Text="Materiales" Value="Material" />
                        <asp:ListItem Text="Comidas y Hospedaje" Value="Comidas y hospedaje" />
                        <asp:ListItem Text="Renta de maquinaria" Value="Equipo" />
                        <asp:ListItem Text="Servicios Externos" Value="Servicios Externos" />
                     </asp:DropDownList>
                    </td>
                    <td>
                        <asp:TextBox ID="txtDescripcion" runat="server" placeholder="Descripcion" CssClass="form-control" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtUnidad2" runat="server" placeholder="Unidad de Material" CssClass="form-control" />
                    </td>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <asp:TextBox ID="txtPrecUnitario" runat="server" placeholder="Precio unitario" CssClass="form-control" />
                    </td>
                    <td><asp:TextBox ID="txtCantidad3" runat="server" placeholder="Cantidad" CssClass="form-control" /></td>
                    <td></td>
                    <td></td>
                    <td>
                        <asp:Button ID="btnGuardarMatNuev" runat="server" Visible="false" CssClass="btn btn-info" Text="Guardar Material" OnClick="btnGuardar3_Click" />
                    </td>
                </tr>
            </tbody>
        </table>
    </asp:Panel>
    <asp:Panel ID="pnlObra" runat="server" Visible="false" >
        <table class="table table-bordered" align="center">
            <thead>
                <tr class="text-center" bgcolor="#acb0c3" style="color: white">
                    <th><strong>Familia de costos</strong></th>
                    <th><strong>Cantidad</strong></th>
                    <th><strong>Servicio</strong></th>
                    <th><strong>Unidad</strong></th>
                    <th><strong>Precio unitario</strong></th>
                    <th><strong>Guardar</strong></th>
                </tr>
                <tr>
                     <td>
                         <asp:DropDownList ID="ddlFamiliaCostos2" runat="server" placeholder="Familia de costos" CssClass="form-control">
                           <asp:ListItem Text="Mano de Obra" Value="Mano de Obra" />
                        </asp:DropDownList>
                     </td>
                     <td>
                         <asp:TextBox ID="txtCantidad2" runat="server" CssClass="form-control" OnKeyUp="multi()" />
                     </td>
                     <td>
                         <asp:TextBox ID="txtCodigo2" runat="server" CssClass="form-control"  />
                     </td>
                    <td>
                        <asp:TextBox ID="txtUnidad" runat="server" CssClass="form-control" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtPrecio" runat="server" CssClass="form-control" />
                    </td>
                     <td>
                         <asp:Button ID="btnGuardar2" runat="server" CssClass="btn btn-info" Visible="false" Text="Guardar Servicio" OnClick="btnGuardar2_Click" />
                     </td>
                 </tr>
            </thead>
        </table>
     </asp:Panel>
    </div>
    <br />
        <asp:Repeater ID="rptFamiliaCostos" runat="server" >
            <ItemTemplate>
                <!-- Encabezado de la Familia de Costos -->
                <div class="sub-header2 ">
                    <h5><%# Eval("FamiliaMaterial") %></h5>
                </div>

                <!-- Tabla de materiales dentro de cada Familia de Costos -->
                <table class="table table-bordered">
                    <thead>
                        <tr style="background-color: #acb0c3; color: white;">
                            <th>No</th>
                            <th>Descripción</th>
                            <th>Unidad</th>
                            <th>Cantidad</th>
                            <th>Precio Unitario</th>
                            <th>Total</th>
                            <th>Elminar</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptMateriales" runat="server" OnItemCommand="rptMateriales_ItemCommand" DataSource='<%# Eval("Materiales") %>'>
                            <ItemTemplate>
                                <tr>
                                    <td><%# Container.ItemIndex + 1 %></td>
                                    <td><%# Eval("DescripcionMaterial") %></td>
                                    <td><%# Eval("UnidadMaterial") %></td>
                                    <td><%# Eval("Cantidad") %></td>
                                    <td><%# Eval("PrecioUnitario") %></td>
                                    <td><%# Eval("PrecioTotal") %></td>
                                   <td style="text-align: center">
                                        <asp:LinkButton ID="lbtnEliminar" runat="server" CommandArgument='<%# Eval("IdDetalleTarea") %>' CommandName="eliminar">
                                           <i class ="icon-trash"></i>
                                        </asp:LinkButton>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                        <!-- Fila de total -->
                        <tr>
                            <td colspan="5" style="text-align: right; font-weight: bold;">Total:</td>
                            <td><%# Eval("TotalPorFamilia") %></td>
                        </tr>
                    </tbody>
                </table>
            </ItemTemplate>
        </asp:Repeater>


    <div>
        <div class="sub-header">
            <h6>Indirectos:</h6>
        </div>
        <asp:Panel ID="pnlPorcentajes" runat="server">
            <table class="table">
                <thead>
                    <tr style="background-color: #acb0c3; color: white;">
                        <th>Indirecto de Oficina</th>
                        <th>Indirecto de Campo</th>
                        <th>Utilidad</th>
                    </tr>
                </thead>
                <tr>
                    <td>
                        <asp:TextBox ID="txtIndOficina" placeholder="Indirectos de Oficina" runat="server" CssClass="form-control" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtIndCampo" placeholder="Indirecos de Campo" runat="server" CssClass="form-control" />
                    </td>
                    <td>
                        <asp:TextBox ID="txtUtilidad" placeholder="Utilidad" runat="server" CssClass="form-control" />
                    </td>
                </tr>
                <tr>
                    <td>
                    <asp:Button ID="btnCalcular" runat="server" Text="Calcular" CssClass="btn btn-info" Visible="false" OnClick="btnCalcular_Click" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <div class="sub-header col-md-12">
        <asp:Label ID="pnlCantidades" CssClass="sub-header" runat="server">
            <div class="row-gutter">
                <div class="col-md-3">
                    <h5>Costo Directo: <asp:Label ID="lblPrecioTotal" runat="server" Font-Bold="true"/></h5>
                </div>
                <div class="col-md-3">
                    <h5>Indirecto de Oficina: <asp:Label ID="lblIndOfi" runat="server" Font-Bold="true"/></h5>
                </div>
                <div>
                    <h5>Indirecto de Campo: <asp:Label ID="lblIndCamp" runat="server" Font-Bold="true" /></h5>
                </div>
            </div>
            <div class="row-gutter">
                <div class="col-md-4">
                    <h5>Total de Costos indirectos: <asp:Label ID="lblIndirectos" runat="server" Font-Bold="true" /></h5>
                </div>
                <div class="col-md-3">
                    <h5>Utilidad:<asp:Label ID="lblUtilidad" runat="server" Font-Bold="true" /></h5>
                </div>
                <div class="col-md-3">
                    <h5>Precio Unitario: <asp:Label ID="lblprecioUnitario" runat="server" Font-Bold="true" /></h5>
                </div>
            </div>
        </asp:Label>
    </div>
    <!-- Label para el total general de todas las familias -->
    <br />
    <br />
    <br />
    <div class="row-gutter">
        <asp:Button ID="btnTerminar" runat="server" text="Terminar" CssClass="btn btn-info" OnClick="btnTerminar_Click"/>
    </div>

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
</asp:Content>
