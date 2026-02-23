<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="solicitudesMod.aspx.cs" Inherits="despacho.solicitudesMod" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">

    <style>
        .margin-left-custom {
            margin-left: 15px; /* Ajusta este valor según tus necesidades */
        }
    </style>
    &nbsp;<!-- Top Bar Starts --><asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"></asp:ScriptManagerProxy>
    <div class="top-bar clearfix">
        <div class="row gutter">
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <div class="page-title">
                    <h3>Modificar Solicitud</h3>
                    <p>/ <a href="solicitudes.aspx">Solicitudes</a></p>
                </div>
            </div>
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <ul class="right-stats" id="mini-nav-right">
                    <li>
                        <a href="solicitudes.aspx" class="btn btn-info">
                            <i class="icon-chevron-left"></i>Regresar
                        </a>
                    </li>
                    <%# Eval("cantidad") %>
                    <li>
                        <a href="home.aspx" class="btn btn-info">
                            <i class="icon-bulb"></i>Ayuda
                        </a>
                        <%# Eval("subtotal") %>
                    </li>
                </ul>
            </div>
            <%# Eval("iva") %>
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
                <asp:UpdatePanel ID="upForm" runat="server">
                    <ContentTemplate>
                        <div class="panel-body">
                            <form id="defaultForm" method="post">
                                <div class="form-group">
                                    <div class="row gutter">
                                        <asp:Panel ID="Panel1" runat="server">
                                            <div class="form-group">
                                                <asp:Panel ID="pnlSolicitud" runat="server">
                                                    <div class="panel-heading">
                                                        <h4>Datos de la Solicitud</h4>
                                                    </div>
                                                    <div class="row gutter">
                                                        <div class="col-md-12">
                                                            <asp:Label ID="lblFoli" runat="server" class="control-label" Text="Folio:"></asp:Label>
                                                            <asp:Label ID="lblFolio" runat="server" class="form-control" name="folio"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row gutter">
                                                        <div class="col-md-4">
                                                            <asp:Label ID="Label1" runat="server" class="control-label" Text="Fecha de Entrega:"></asp:Label>
                                                            <asp:TextBox ID="txtFecha" runat="server" class="form-control" name="fecha" TextMode="DateTime" AutoComplete="off"></asp:TextBox>
                                                            <ajaxToolkit:CalendarExtender ID="txtFecha_CalendarExtender" runat="server" BehaviorID="txtFecha_CalendarExtender" TargetControlID="txtFecha" FirstDayOfWeek="Monday" Format="dd/MM/yyyy" PopupPosition="BottomRight" />
                                                        </div>
                                                        <div class="col-md-4">
                                                            <asp:Label ID="Label2" runat="server" class="control-label" Text="Hora:"></asp:Label><br />
                                                            <div class="row gutter">
                                                                <div class="col-md-4">
                                                                    <asp:DropDownList ID="cbxHora" runat="server" class="form-control">
                                                                        <asp:ListItem>01</asp:ListItem>
                                                                        <asp:ListItem>02</asp:ListItem>
                                                                        <asp:ListItem>03</asp:ListItem>
                                                                        <asp:ListItem>04</asp:ListItem>
                                                                        <asp:ListItem>05</asp:ListItem>
                                                                        <asp:ListItem>06</asp:ListItem>
                                                                        <asp:ListItem Selected="True">07</asp:ListItem>
                                                                        <asp:ListItem>08</asp:ListItem>
                                                                        <asp:ListItem>09</asp:ListItem>
                                                                        <asp:ListItem>10</asp:ListItem>
                                                                        <asp:ListItem>11</asp:ListItem>
                                                                        <asp:ListItem>12</asp:ListItem>
                                                                        <asp:ListItem>13</asp:ListItem>
                                                                        <asp:ListItem>14</asp:ListItem>
                                                                        <asp:ListItem>15</asp:ListItem>
                                                                        <asp:ListItem>16</asp:ListItem>
                                                                        <asp:ListItem>17</asp:ListItem>
                                                                        <asp:ListItem>18</asp:ListItem>
                                                                        <asp:ListItem>19</asp:ListItem>
                                                                        <asp:ListItem>20</asp:ListItem>
                                                                        <asp:ListItem>21</asp:ListItem>
                                                                        <asp:ListItem>22</asp:ListItem>
                                                                        <asp:ListItem>23</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </div>
                                                                <div class="col-md-4">
                                                                    <asp:DropDownList ID="cbxMinutos" runat="server" class="form-control">
                                                                        <asp:ListItem Selected="True">00</asp:ListItem>
                                                                        <asp:ListItem>01</asp:ListItem>
                                                                        <asp:ListItem>02</asp:ListItem>
                                                                        <asp:ListItem>03</asp:ListItem>
                                                                        <asp:ListItem>04</asp:ListItem>
                                                                        <asp:ListItem>05</asp:ListItem>
                                                                        <asp:ListItem>06</asp:ListItem>
                                                                        <asp:ListItem>07</asp:ListItem>
                                                                        <asp:ListItem>08</asp:ListItem>
                                                                        <asp:ListItem>09</asp:ListItem>
                                                                        <asp:ListItem>10</asp:ListItem>
                                                                        <asp:ListItem>11</asp:ListItem>
                                                                        <asp:ListItem>12</asp:ListItem>
                                                                        <asp:ListItem>13</asp:ListItem>
                                                                        <asp:ListItem>14</asp:ListItem>
                                                                        <asp:ListItem>15</asp:ListItem>
                                                                        <asp:ListItem>16</asp:ListItem>
                                                                        <asp:ListItem>17</asp:ListItem>
                                                                        <asp:ListItem>18</asp:ListItem>
                                                                        <asp:ListItem>19</asp:ListItem>
                                                                        <asp:ListItem>20</asp:ListItem>
                                                                        <asp:ListItem>21</asp:ListItem>
                                                                        <asp:ListItem>22</asp:ListItem>
                                                                        <asp:ListItem>23</asp:ListItem>
                                                                        <asp:ListItem>24</asp:ListItem>
                                                                        <asp:ListItem>25</asp:ListItem>
                                                                        <asp:ListItem>26</asp:ListItem>
                                                                        <asp:ListItem>27</asp:ListItem>
                                                                        <asp:ListItem>28</asp:ListItem>
                                                                        <asp:ListItem>29</asp:ListItem>
                                                                        <asp:ListItem>30</asp:ListItem>
                                                                        <asp:ListItem>31</asp:ListItem>
                                                                        <asp:ListItem>32</asp:ListItem>
                                                                        <asp:ListItem>33</asp:ListItem>
                                                                        <asp:ListItem>34</asp:ListItem>
                                                                        <asp:ListItem>35</asp:ListItem>
                                                                        <asp:ListItem>36</asp:ListItem>
                                                                        <asp:ListItem>37</asp:ListItem>
                                                                        <asp:ListItem>38</asp:ListItem>
                                                                        <asp:ListItem>39</asp:ListItem>
                                                                        <asp:ListItem>40</asp:ListItem>
                                                                        <asp:ListItem>41</asp:ListItem>
                                                                        <asp:ListItem>42</asp:ListItem>
                                                                        <asp:ListItem>43</asp:ListItem>
                                                                        <asp:ListItem>44</asp:ListItem>
                                                                        <asp:ListItem>45</asp:ListItem>
                                                                        <asp:ListItem>46</asp:ListItem>
                                                                        <asp:ListItem>47</asp:ListItem>
                                                                        <asp:ListItem>48</asp:ListItem>
                                                                        <asp:ListItem>49</asp:ListItem>
                                                                        <asp:ListItem>50</asp:ListItem>
                                                                        <asp:ListItem>51</asp:ListItem>
                                                                        <asp:ListItem>52</asp:ListItem>
                                                                        <asp:ListItem>53</asp:ListItem>
                                                                        <asp:ListItem>54</asp:ListItem>
                                                                        <asp:ListItem>55</asp:ListItem>
                                                                        <asp:ListItem>56</asp:ListItem>
                                                                        <asp:ListItem>57</asp:ListItem>
                                                                        <asp:ListItem>58</asp:ListItem>
                                                                        <asp:ListItem>59</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-4">
                                                            <asp:Label ID="Label3" runat="server" class="control-label" Text="Estado:"></asp:Label>
                                                            <asp:DropDownList ID="ddlEstadoSolicitud" runat="server" class="form-control" DataSourceID="dsEstadoSolicitud" DataTextField="estado" DataValueField="id">
                                                            </asp:DropDownList>
                                                            <asp:SqlDataSource ID="dsEstadoSolicitud" runat="server" ConnectionString="<%$ ConnectionStrings:cnx %>" SelectCommand="SELECT * FROM [estadosSolicitud]"></asp:SqlDataSource>
                                                        </div>
                                                         <div class="col-md-4">
                                                            <asp:Label ID="Label28" runat="server" class="control-label" Text="Requiere Factura:"></asp:Label>
                                                            <asp:DropDownList ID="ddlReqFac" runat="server" class="form-control">
                                                                <asp:ListItem Value="">Seleccionar</asp:ListItem>
                                                                <asp:ListItem Value="SI">Si</asp:ListItem>
                                                                <asp:ListItem Value="NO">No</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                                <br />
                                                <asp:Panel ID="Panel3" runat="server">
                                                    <div class="panel-heading">
                                                        <h4>Datos del Cliente</h4>
                                                    </div>
                                                    <div class="row gutter">
                                                        <div class="col-md-3">
                                                            <asp:Label ID="Label5" runat="server" class="control-label" Text="Clave:"></asp:Label>
                                                            <asp:TextBox ID="txtClaveCliente" runat="server" class="form-control" name="clave" OnTextChanged="txtClaveCliente_TextChanged" AutoPostBack="True"></asp:TextBox>
                                                            <ajaxToolkit:AutoCompleteExtender ID="txtClaveCliente_AutoCompleteExtender" runat="server" BehaviorID="txtClaveCliente_AutoCompleteExtender" DelimiterCharacters="" ServicePath="" TargetControlID="txtClaveCliente" ServiceMethod="getDataClaveCliente" MinimumPrefixLength="1" CompletionSetCount="1" UseContextKey="True">
                                                            </ajaxToolkit:AutoCompleteExtender>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:Label ID="Label8" runat="server" class="control-label" Text="Nombre:"></asp:Label>
                                                            <asp:TextBox ID="txtNombreCliente" runat="server" class="form-control" OnTextChanged="txtNombreCliente_TextChanged" AutoPostBack="True"></asp:TextBox>
                                                            <ajaxToolkit:AutoCompleteExtender ID="txtNombreCliente_AutoCompleteExtender" runat="server" BehaviorID="TtxtNombreCliente_AutoCompleteExtender" DelimiterCharacters="" ServicePath="" TargetControlID="txtNombreCliente" ServiceMethod="getDataNombreCliente" MinimumPrefixLength="1" CompletionSetCount="1" UseContextKey="True">
                                                            </ajaxToolkit:AutoCompleteExtender>
                                                        </div>
                                                        <div class="col-md-3" style="display:none">
                                                            <asp:Label ID="Label9" runat="server" class="control-label" Text="Forma de Pago:"></asp:Label>
                                                            <asp:DropDownList ID="ddlFP" runat="server" class="form-control" AutoPostBack="True" DataTextField="nombre" DataValueField="id" OnSelectedIndexChanged="ddlFP_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:Label ID="label14" runat="server" CssClass="control-label" Text="Requisitor"></asp:Label>
                                                            <asp:DropDownList ID="ddlRequisitor" runat="server" CssClass="form-control">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:Label ID="Label10" runat="server" class="control-label" Text="Vendedor:"></asp:Label>
                                                            <asp:DropDownList ID="ddlVendedores" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlVendedores_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                                <br />
                                                <asp:Panel ID="Panel2" runat="server">
                                                    <div class="panel-heading">
                                                        <h4>Datos del Proyecto</h4>
                                                    </div>
                                                    <div class="row gutter">
                                                        <div class="col-md-3">
                                                            <asp:Label ID="lblProyecto" runat="server" class="control-label" Text="" Visible="false"></asp:Label>
                                                            <asp:Label ID="Label4" runat="server" class="control-label" Text="Proyecto:"></asp:Label>
                                                            <asp:DropDownList ID="ddlProyectos" runat="server" class="form-control" DataTextField="tipo" DataValueField="id" OnSelectedIndexChanged="ddlProyectos_SelectedIndexChanged" AutoPostBack="True">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:Label ID="Label6" runat="server" class="control-label" Text="Código Postal:"></asp:Label>
                                                            <asp:TextBox ID="txtCP" runat="server" class="form-control" MaxLength="5" onkeypress="return onlyNumbers(event)" AutoPostBack="True" OnTextChanged="txtCP_TextChanged" ReadOnly="true"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-3">
                                                            Estado:
                                                            <asp:DropDownList ID="ddlEstados" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlEstados_SelectedIndexChanged" disabled="disabled">
                                                            </asp:DropDownList>
                                                        </div>
                                                        <div class="col-md-3">
                                                            Ciudad:
                                                            <asp:DropDownList ID="ddlCiudades" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlCiudades_SelectedIndexChanged" disabled="disabled">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="row gutter">
                                                        <div class="col-md-3">
                                                            <asp:Label ID="Label7" runat="server" class="control-label" Text="Colonia:"></asp:Label><br />
                                                            <asp:TextBox ID="txtColonia" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                                            <div style="display:none">
                                                                <ajaxToolkit:ComboBox ID="cbxColonias" runat="server" AutoCompleteMode="SuggestAppend" AutoPostBack="True" DropDownStyle="Simple" name="colonia" DataTextField="asenta" DataValueField="asenta" OnSelectedIndexChanged="cbxColonias_SelectedIndexChanged" readonly="true">
                                                                </ajaxToolkit:ComboBox>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:Label ID="Label11" runat="server" class="control-label" Text="Calle:"></asp:Label>
                                                            <asp:TextBox ID="txtCalle" runat="server" class="form-control" name="calle" ReadOnly="true"></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:Label ID="Label12" runat="server" class="control-label" Text="Número:"></asp:Label>
                                                            <asp:TextBox ID="txtNumero" runat="server" class="form-control" name="numero" onkeypress="return onlyNumbers(event)" AutoComplete="off" ReadOnly="true" ></asp:TextBox>
                                                        </div>
                                                        <div class="col-md-3">
                                                            <asp:Label ID="Label13" runat="server" class="control-label" Text="Interior:"></asp:Label>
                                                            <asp:TextBox ID="txtInterior" runat="server" class="form-control" name="interior" MaxLength="5" AutoComplete="off" ReadOnly="true"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                                <br />
                                                <asp:Panel ID="Panel4" runat="server">
                                                    <div class="row gutter">
                                                        <div class="col-md-12">
                                                            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                                        </div>
                                                    </div>
                                                    <div class="row gutter">
                                                        <div class="col-md-4">
                                                            <asp:Button ID="btnAgregarDetalle" runat="server" OnClick="btnAgregarDetalle_Click" Text="Modificar Solicitud" class="btn btn-info" CausesValidation="false" />
                                                            &nbsp;<asp:Button ID="btnCancelar" runat="server" class="btn btn-info" PostBackUrl="~/solicitudes.aspx" Text="Cancelar" />
                                                        </div>
                                                    </div>
                                                </asp:Panel>
                                            </div>
                                        </asp:Panel>
                                        <%--<asp:UpdatePanel ID="upGrid" runat="server">
                                            <ContentTemplate>--%>
                                        <asp:Panel ID="pnlDetalleProductos" runat="server" BorderWidth="1px" Visible="False">
                                            <div class="panel-heading">
                                                <h4></h4>
                                            </div>
                                            <div class="row gutter">
                                               <div class="col-md-2 margin-left-custom">
                                                    <asp:Label ID="lblPartida" runat="server" class="control-label" Text="N° de la Partida:" ></asp:Label>
                                                    <asp:TextBox ID="txtPartida" runat="server" class="form-control" name="Partida" onkeypress="return onlyNumbers(event)" ></asp:TextBox>
                                                    <asp:RequiredFieldValidator 
                                                        ID="ffvPartida" 
                                                        runat="server" 
                                                        ControlToValidate="txtPartida" 
                                                        ErrorMessage="El número de partida es requerido." 
                                                        CssClass="text-danger" 
                                                        Display="Dynamic" />
                                                </div>
                                                <div class="col-md-6">
                                                    <asp:Label ID="lblDescProducto" runat="server" class="control-label" Text="Descripción:"></asp:Label>
                                                    <asp:TextBox ID="txtDescProducto" runat="server" class="form-control label-desc" name="descP" ValidationGroup="partida"></asp:TextBox>
                                                    <asp:RequiredFieldValidator 
                                                        ID="rfvDescProducto" 
                                                        runat="server" 
                                                        ControlToValidate="txtDescProducto" 
                                                        ErrorMessage="La Descripción es requerida." 
                                                        CssClass="text-danger" 
                                                        Display="Dynamic" />
                                                </div>
                                                 <div class="col-md-3">
                                                     <asp:Label ID="lblUnidad" runat="server" CssClass="control-label" Text="Unidad: "></asp:Label>
                                                     <asp:DropDownList 
                                                         ID="ddlUnidad" 
                                                         runat="server" 
                                                         CssClass="form-control" 
                                                         AppendDataBoundItems="true"
                                                         ValidationGroup="partida">
                                                     </asp:DropDownList>
                                                     <asp:RequiredFieldValidator 
                                                         ID="rfvUnidad" 
                                                         runat="server" 
                                                         ControlToValidate="ddlUnidad" 
                                                         InitialValue="" 
                                                         ErrorMessage="La Unidad es requerida." 
                                                         CssClass="text-danger" 
                                                         Display="Dynamic" />
                                                 </div>
                                                <div class="col-md-3">
                                                    <asp:Label ID="lblErrorPartida" runat="server" ForeColor="Red"></asp:Label>
                                                    <br />
                                                    <br />
                                                   <asp:Button ID="btnInsertarProducto" runat="server" Text="Insertar" class="btn btn-info" OnClick="btnInsertarProducto_Click"  CausesValidation="True" ValidationGroup="partida"/>
                                                   <asp:Button ID="btnModProducto" runat="server"  class="btn btn-info" OnClick="btnModProducto_Click" Text="Modificar" Visible="False" />
                                                 </div>
                                            </div>
                                            <div class="row gutter">
                                                <div class="col-md-12">
                                                    <div id="ContentPlaceHolder_upGrid">
                                                        <div class="row gutter">
                                                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                                                <div class="panel panel-blue">
                                                                    <div class="panel-heading">
                                                                        <h4>Detalle</h4>
                                                                    </div>
                                                                    <div class="panel-body">
                                                                        <div class="table-responsive">

                                                                            <asp:ListView ID="lvDetalles" runat="server" OnItemCommand="lvDetalles_ItemCommand" OnItemDeleting="lvDetalles_ItemDeleting">
                                                                                <LayoutTemplate>
                                                                                    <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                                                                        <thead>
                                                                                            <tr>
                                                                                                <th style="text-align: center" id="NumeroPartida">N° de partida</th>
                                                                                                <th style="text-align: left" id="NombrePartida">Descripción</th>
                                                                                                <th style="text-align: center" id="cantidad">Cantidad</th>
                                                                                                <th style="text-align: center" id="unidad">Unidad</th>
                                                                                                <th style="text-align: center" id="subTotal">Precio Unitario
                                                                                                </th>
                                                                                                <th style="text-align: center" id="total">Total</th>
                                                                                                <th style="text-align: center" id="modificar">Presupuesto</th>
                                                                                                <th style="text-align: center" id="eliminar">Eliminar</th>
                                                                                            </tr>
                                                                                        </thead>
                                                                                        <tr id="itemPlaceholder" runat="server"></tr>
                                                                                        <tfoot>
                                                                                            <tr>
                                                                                                 <th style="text-align: center">N° de partida</th>
                                                                                                 <th style="text-align: center">Descripción</th>
                                                                                                 <th style="text-align: center">Cantidad</th>
                                                                                                 <th style="text-align: center">Unidad</th>
                                                                                                 <th style="text-align: center">Precio Unitario</th>
                                                                                                 <th style="text-align: center">Total</th>
                                                                                                 <th style="text-align: center">Detalles</th>
                                                                                                 <th style="text-align: center">Eliminar</th>
                                                                                            </tr>
                                                                                        </tfoot>
                                                                                    </table>
                                                                                </LayoutTemplate>
                                                                                <ItemTemplate>
                                                                                    <tr>
                                                                                        <td style="text-align: center"><%# Eval("NumeroPartida") %></td>
                                                                                        <td style="text-align: left"><%# Eval("NombrePartida") %></td>
                                                                                        <td style="text-align: center"><%# TruncarDecimales(Convert.ToDecimal(Eval("cantidad")), 4) %></td>
                                                                                        <td style="text-align: center"><%# Eval("unidad") %></td>
                                                                                        <td style="text-align: right"><%# TruncarDecimales(Convert.ToDecimal(Eval("subtotal")), 4) %></td>
                                                                                        <td style="text-align: right"><%# TruncarDecimales(Convert.ToDecimal(Eval("total")), 4) %></td>
                                                                                        <td style="text-align: center">
                                                                                            <asp:LinkButton ID="lbtnMod" runat="server" CausesValidation="false" CommandArgument='<%# Eval("id") + "ˇ" + Eval("NumeroPartida") + "ˇ" + Eval("NombrePartida") %>' CommandName="modificar"><i class="icon-edit"></i>
                                                                                            </asp:LinkButton>
                                                                                        </td>
                                                                                        <td style="text-align: center">
                                                                                            <asp:LinkButton ID="lbtnEliminar" runat="server" CausesValidation="false" CommandArgument='<%# Eval("id") %>' CommandName="eliminar"><i class="icon-delete"></i>
                                                                                            </asp:LinkButton>
                                                                                        </td>
                                                                                    </tr>
                                                                                </ItemTemplate>
                                                                                <EmptyDataTemplate>
                                                                                    <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                                                                        <thead>
                                                                                            <tr>
                                                                                                <th style="text-align: center" id="NumeroPartida">N° de partida</th>
                                                                                                <th style="text-align: center" id="NombrePartida">Descripción</th>
                                                                                                <th style="text-align: center" id="cantidad">Cantidad</th>
                                                                                                <th style="text-align: center" id="subTotal">Precio Unitario</th>
                                                                                                <th style="text-align: center" id="total">Total</th>
                                                                                                <th style="text-align: center" id="modificar">Presupuesto</th>
                                                                                                <th style="text-align: center" id="eliminar">Eliminar</th>
                                                                                            </tr>
                                                                                        </thead>
                                                                                        <tr>
                                                                                            <td colspan="15">
                                                                                                <label class="label label-danger">¡No hay Partidas Registradas!</label></td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </EmptyDataTemplate>
                                                                            </asp:ListView>
                                                                        </div>
                                                                        <asp:Button ID="btnFinalizar" runat="server" class="btn btn-info" OnClick="btnAgregarDetalle_Click" PostBackUrl="~/solicitudes.aspx" Text="Terminar" CausesValidation="false"/>
                                                                    </div>
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </asp:Panel>
                                        <%--</ContentTemplate>
                                            <Triggers>
                                               
                                                <asp:AsyncPostBackTrigger ControlID="btnInsertarProducto" EventName="Click" />
                                                <asp:AsyncPostBackTrigger ControlID="btnModProducto" EventName="Click" />
                                                <asp:AsyncPostBackTrigger ControlID="lvDetalles" EventName="ItemCommand" />
                                            </Triggers>
                                        </asp:UpdatePanel>--%>
                                    </div>
                                    <asp:Panel ID="pnlArchivos" runat="server">
                                        <h2>Archivos</h2>
                  
                                        <br />
                                        <div style="margin-top: 5px">
                                            <asp:ListView ID="lvArchivos" runat="server" OnItemCommand="lvArchivos_ItemCommand">
                                                <LayoutTemplate>
                                                    <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                                        <thead>
                                                            <tr>
                                                                <th colspan="3" style="text-align: center; background-color: #f8f9fa;">Archivos Subidos</th>
                                                            </tr>
                                                            <tr>
                                                                <th style="text-align: center">Nombre del Archivo</th>
                                                                <th style="text-align: center">Fecha de Subida</th>
                                                                <th style="text-align: center">Descargar</th>
                                                            </tr>
                                                        </thead>
                                                        <tr id="itemPlaceholder" runat="server"></tr>
                                                        <tfoot>
                                                        </tfoot>
                                                    </table>
                                                </LayoutTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td style="text-align: center"><%# Eval("Descripcion") %></td>
                                                        <td style="text-align: center"><%# Eval("Fecha", "{0:yyyy-MM-dd HH:mm}") %></td>
                                                        <td style="text-align: center">
                                                            <asp:LinkButton ID="btnDescargar" runat="server" CommandArgument='<%# Eval("UbicacionAr") + ";" + Eval("Descripcion") %>' CommandName="descargar" CssClass="icon-file-text2" CausesValidation="false"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                                        <thead>
                                                            <tr>
                                                                <th style="text-align: center">Nombre del Archivo</th>
                                                                <th style="text-align: center">Fecha de Subida</th>
                                                                <th style="text-align: center">Acciones</th>
                                                            </tr>
                                                        </thead>
                                                        <tr>
                                                            <td colspan="3" style="text-align: center">
                                                                <label class="label label-danger">¡No hay archivos registrados!</label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </EmptyDataTemplate>
                                            </asp:ListView>

                                            <asp:label ID="lblMessage" text= " " runat="server" />
                                        </div>
                                    </asp:Panel>
                                    <br />
                                    <br />
                                    <div>
                                        <div class="col-md-3">
                                            <asp:Button ID="btnUpload" runat="server" CssClass="btn btn-info" Text="Subir Archivo" OnClick="btnUpload_Click" CausesValidation="false" />
                                        </div>
                                    </div>
                                    <!-- Button trigger modal -->
                                    <button type="button" style="display: none;" id="btnShowPopup" class="btn btn-primary btn-lg"
                                        data-toggle="modal" data-target="#myModal">
                                        Launch demo modal
                                    </button>

                                    <!-- Modal -->
                                    <div class="modal fade" id="myModal">
                                        <div class="modal-dialog">
                                            <div class="modal-content">
                                                <div class="modal-header">
                                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                                        <span aria-hidden="true">&times;</span></button>
                                                    <h4 class="modal-title">
                                                        <asp:Label ID="mlblTitle" runat="server" />
                                                    </h4>
                                                </div>
                                                <div class="modal-body">
                                                    <asp:Label ID="mlblMessage" runat="server" />
                                                </div>
                                                <div class="modal-footer">
                                                    <asp:Button ID="mbtnClose" runat="server" Text="Cerrar" class="btn btn-default" OnClick="mbtnClose_Click" />
                                                    <button type="button" style="display: none;" id="btnClosePopup" class="btn btn-default" data-dismiss="modal">
                                                        Close</button>
                                                    <asp:Button ID="mbtnAceptar" runat="server" Text="Aceptar" class="btn btn-info" OnClick="mbtnAceptar_Click" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- /.modal -->
                                    <div class="form-group">
                                        <div class="row gutter">
                                            <div class="col-md-8">
                                                &nbsp;<asp:HiddenField ID="hfIdCliente" runat="server" />
                                                <asp:HiddenField ID="hfIdVendedor" runat="server" />
                                                <asp:HiddenField ID="hfIdProyecto" runat="server" />
                                                <asp:HiddenField ID="hfIdSolicitud" runat="server" />
                                                <asp:HiddenField ID="hfIdDS" runat="server" />
                                                <asp:HiddenField ID="hfIdFP" runat="server" />
                                                <asp:HiddenField ID="hfIdProducto" runat="server" />
                                                <asp:HiddenField ID="hfIdElemento" runat="server" />
                                                <asp:HiddenField ID="hfIdEstado" runat="server" />
                                                <asp:HiddenField ID="hfIdCiudad" runat="server" />
                                                <asp:HiddenField ID="hfIdEstadoCP" runat="server" />
                                                <asp:HiddenField ID="hfIdCiudadCP" runat="server" />
                                                <asp:HiddenField ID="hfSearchBy" runat="server" />
                                                <asp:HiddenField ID="hfIdFolio" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <br />
                                    <br />
                                </div>
                        </div>
                        </form>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="txtClaveCliente" EventName="TextChanged" />
                        <asp:AsyncPostBackTrigger ControlID="txtNombreCliente" EventName="TextChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlFP" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlVendedores" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlProyectos" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="txtCP" EventName="TextChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlEstados" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="ddlCiudades" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="cbxColonias" EventName="SelectedIndexChanged" />
                        <asp:AsyncPostBackTrigger ControlID="btnAgregarDetalle" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="btnInsertarProducto" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="btnModProducto" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="lvDetalles" EventName="ItemCommand" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <!-- Row Ends -->

</asp:Content>
