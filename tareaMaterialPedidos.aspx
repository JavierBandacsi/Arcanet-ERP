<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="tareaMaterialPedidos.aspx.cs" Inherits="despacho.tareaMaterialPedidos" %>
    <asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">

        <!-- Solo DatePicker CSS y JS -->
        <link rel="stylesheet"
            href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.9.0/css/bootstrap-datepicker.min.css">
        <script
            src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.9.0/js/bootstrap-datepicker.min.js"></script>
        <script
            src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.9.0/locales/bootstrap-datepicker.es.min.js"></script>

        <script>
            function showTemporaryAlert(message, alertType) {
                const alertContainer = document.getElementById('alertContainer');

                // Configura el contenido y las clases de la alerta
                alertContainer.innerHTML = message;
                alertContainer.className = `alert ${alertType}`; // Se ha quitado 'fw-bold' para controlar el peso de la fuente con CSS

                // Establece el tamaño de la fuente y el peso
                alertContainer.style.fontSize = '16px'; // Aumenta el tamaño de la fuente según sea necesario
                alertContainer.style.fontWeight = 'bold'; // Asegura que el texto sea negrita

                alertContainer.style.display = 'block'; // Muestra el contenedor

                // Oculta la alerta después de 5 segundos
                setTimeout(() => {
                    alertContainer.classList.add('d-none');
                    alertContainer.style.display = 'none'; // Oculta el contenedor
                }, 5000); // 5000 milisegundos = 5 segundos
            }
        </script>
        <script>
            function initDatepicker() {
                $('#<%= txtFechaRequerida.ClientID %>').datepicker({
                    format: 'dd/mm/yyyy',
                    language: 'es',
                    autoclose: true,
                    todayHighlight: true,
                    orientation: 'bottom',
                    startDate: '0d',
                    container: 'body',
                    showOnFocus: true,
                    clearBtn: true,
                    // Quitamos templates si estamos usando CSS para los botones
                    templates: {
                        leftArrow: '',
                        rightArrow: ''
                    }
                });
            }

            $(document).ready(function () {
                initDatepicker();

                if (typeof (Sys) !== 'undefined') {
                    var prm = Sys.WebForms.PageRequestManager.getInstance();
                    prm.add_endRequest(function () {
                        initDatepicker();
                    });
                }
            });
        </script>


        <style>
            .dashboard-wrapper {
                padding-left: 0;
                padding-right: 0;
            }

            .btn-base {
                border: 0px
            }
        </style>

        <style>
            /* Estilos generales del datepicker */
            .datepicker-dropdown {
                width: 300px;
                max-width: 300px;
                padding: 10px;
                background-color: white;
                box-shadow: 0 2px 10px rgba(0, 0, 0, 0.1);
            }

            /* Estilos específicos para los botones de navegación */
            .datepicker .prev,
            .datepicker .next {
                background: none !important;
                border: none;
                font-size: 20px;
                color: #333;
                visibility: visible !important;
                cursor: pointer;
                padding: 5px 10px;
            }

            /* Añadir contenido para los botones */
            .datepicker .prev:before {
                content: "←";
                /* Flecha izquierda */
            }

            .datepicker .next:before {
                content: "→";
                /* Flecha derecha */
            }

            /* Hover estados para los botones */
            .datepicker .prev:hover,
            .datepicker .next:hover {
                background-color: #f0f0f0 !important;
                border-radius: 4px;
            }

            /* Estilos para el encabezado del datepicker */
            .datepicker .datepicker-switch {
                width: auto;
                font-weight: bold;
                cursor: pointer;
                padding: 5px;
            }

            .datepicker .datepicker-switch:hover {
                background-color: #f0f0f0;
                border-radius: 4px;
            }

            /* Resto de los estilos anteriores */
            .datepicker table {
                width: 100%;
                margin: 0;
            }

            .datepicker table tr td,
            .datepicker table tr th {
                height: 40px;
                width: 40px;
                border-radius: 4px;
                padding: 8px;
            }

            .datepicker {
                font-size: 16px;
                border-radius: 8px;
            }

            .datepicker-days {
                padding: 5px;
                background: white;
            }

            .datepicker table tr td.active,
            .datepicker table tr td.active:hover {
                background-color: #007bff !important;
                color: white !important;
            }

            .datepicker table tr td:hover {
                background-color: #f0f0f0;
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
                        <h3>Solicitar Material</h3>
                        <asp:HyperLink ID="linkRedireccion" runat="server"></asp:HyperLink>
                    </div>
                </div>
            </div>
        </div>
        <!-- Top Bar Ends -->

        <!-- Card informacion de la cotizacion y TAREA -->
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
            <div class="card-row">
                <span class="card-label">Tarea:</span>
                <span class="card-value">
                    <asp:Label ID="lblTareaDescripcion" runat="server" />
                </span>
            </div>
        </div>

        <!-- Card informacion del MATERIAL -->
        <asp:UpdatePanel ID="updMaterial" runat="server">
            <ContentTemplate>
                <div class="card-item" style="margin-bottom: 15px;">
                    <div class="card-header">
                        <strong id="lblDescripcionMaterial" runat="server"></strong>
                    </div>
                    <div class="card-row">
                        <span class="card-label">Familia:</span>
                        <span class="card-value">
                            <asp:Label ID="lblFamiliaMaterial" runat="server" />
                        </span>
                    </div>
                    <div class="card-row">
                        <span class="card-label">Unidad:</span>
                        <span class="card-value">
                            <asp:Label ID="lblUnidadMaterial" runat="server" />
                        </span>
                        <span class="card-label">Cantidad:</span>
                        <span class="card-value">
                            <asp:Label ID="lblCantidadMaterial" runat="server" />
                        </span>
                        <span class="card-label">Saldo:</span>
                        <span class="card-value">
                            <asp:Label ID="lblCantidadMaterialSaldo" runat="server" />
                        </span>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

        <!-- ALERT -->
        <div id="alertContainer" class="alert d-none" role="alert"
            style="display: none; position: fixed; bottom: 20px; left: 50%; transform: translateX(-50%); z-index: 1050; min-width: 300px; text-align: center;">
        </div>

        <!-- Card de Pedir Material -->
        <asp:UpdatePanel ID="UpdatePanelSolicitar" runat="server" UpdateMode="Conditional">
            <ContentTemplate>
                <div class="card-item">
                    <div class="card-row">
                        <span class="card-label">Cantidad a solicitar:</span>
                        <asp:TextBox ID="txtSaldo" runat="server" CssClass="form-control" placeholder="Saldo">
                        </asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvSaldo" runat="server" ControlToValidate="txtSaldo"
                            ErrorMessage="Este campo es obligatorio." CssClass="text-danger" Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revSaldo" runat="server" ControlToValidate="txtSaldo"
                            ErrorMessage="Por favor ingresa un valor numérico válido."
                            ValidationExpression="^(\d+)?(\.\d{1,2})?$" CssClass="text-danger" Display="Dynamic" />
                    </div>

                    <div class="card-row">
                        <span class="card-label">Fecha Requerida:</span>
                        <div class="input-group">
                            <asp:TextBox ID="txtFechaRequerida" runat="server" CssClass="form-control datepicker"
                                placeholder="Selecciona fecha">
                            </asp:TextBox>
                            <span class="input-group-text">
                                <i class="fas fa-calendar"></i>
                            </span>
                        </div>
                        <asp:RequiredFieldValidator ID="rfvFechaRequerida" runat="server"
                            ControlToValidate="txtFechaRequerida" ErrorMessage="La fecha es obligatoria."
                            CssClass="text-danger" Display="Dynamic" />
                    </div>
                    <div class="card-actions">
                        <asp:Button ID="btnSolicitar" runat="server" Text="Solicitar" CssClass="btn-base"
                            OnClick="btnSolicitar_Click" />
                    </div>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnSolicitar" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>


        <h4 style="margin:20px 0 0 0"><strong>Lista de Pedidos</strong></h4>

        <!-- Registro de los pedidos -->
        <asp:UpdatePanel ID="updatePanelPedidos" runat="server">
            <ContentTemplate>
                <div class="row gutter">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <asp:ListView ID="ListViewPedidos" runat="server">
                            <LayoutTemplate>
                                <div class="responsive-grid">
                                    <asp:PlaceHolder ID="itemPlaceholder" runat="server"></asp:PlaceHolder>
                                </div>
                            </LayoutTemplate>
                            <ItemTemplate>
                                <div class="card-item">
                                    <div class="card-header">
                                        <span>Pedido: <%# Eval("idPedido") %></span>
                                    </div>
                                    <div class="card-row">
                                        <span class="card-label">Estatus:</span>
                                        <span class="card-value">
                                            <%# Eval("estatusPedido") %>
                                        </span>
                                    </div>
                                    <div class="card-row">
                                        <span class="card-label">Cantidad:</span>
                                        <span class="card-value">
                                            <%# Eval("cantidadPedido") %>
                                        </span>
                                    </div>
                                    <div class="card-row">
                                        <span class="card-label">Fecha Pedido:</span>
                                        <span class="card-value">
                                            <%# Eval("fechaPedido", "{0:dd/MM/yyyy}" ) %>
                                        </span>
                                    </div>
                                    <div class="card-row">
                                        <span class="card-label">Fecha Requerido:</span>
                                        <span class="card-value">
                                            <%# Eval("fechaRequerido", "{0:dd/MM/yyyy}" ) %>
                                        </span>
                                    </div>
                                </div>
                            </ItemTemplate>
                            <EmptyDataTemplate>
                                <div class="no-records">
                                    <label class="label label-danger">¡No hay pedidos registrados!</label>
                                </div>
                            </EmptyDataTemplate>
                        </asp:ListView>

                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Content>