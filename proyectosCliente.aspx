<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="proyectosCliente.aspx.cs" Inherits="despacho.proyectosCliente" EnableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">

    </asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <asp:ScriptManagerProxy ID="ScriptManagerProxy1" runat="server"></asp:ScriptManagerProxy>
    &nbsp;<!-- Top Bar Starts -->
    <div class="top-bar clearfix">
        <div class="row gutter">
            <div class="col-lg-6 col-md-6 col-sm-6 col-xs-12">
                <div class="page-title">
                    <h3>Proyectos</h3>
                    <p>/ <a href="clientes.aspx">Clientes</a></p>
                </div>
            </div>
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
                                  <asp:Panel ID="pnldatos" runat="server">
                                    <div class="row gutter">
                                        <div class="col-md-4">
                                            Cliente:
                                            <asp:Label ID="lblCliente" runat="server" class="form-control" name="cliente"></asp:Label>
                                        </div>
                                        <div class="col-md-8">
                                        </div>
                                    </div>
                                    <div class="row gutter">
                                        <div class="col-md-4">
                                            Proyecto:
                                            <asp:TextBox ID="txtProyecto" runat="server" class="form-control" name="proyecto" ValidationGroup="proyecto"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvProyecto" runat="server" 
                                                ControlToValidate="txtProyecto"
                                                ErrorMessage="El campo Proyecto es obligatorio."
                                                ForeColor="Red"
                                                Display="Dynamic"
                                                ValidationGroup="Guardar" />
                                        </div>
                                        <div class="col-md-4">
                                            Código Postal:
                                            <asp:TextBox ID="txtCP" runat="server" AutoPostBack="True" ReadOnly="true" class="form-control" MaxLength="5"  onkeypress="return onlyNumbers(event)" AutoCompleteType="None"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row gutter">
                                        <div class="col-md-4">
                                            Estado:
                                            <asp:TextBox ID="txtEstado" ReadOnly="true" class="form-control" runat="server" />
                                        </div>
                                        <div class="col-md-4">
                                            Ciudad:
                                            <asp:TextBox ID="txtCiudad" ReadOnly="true" class="form-control" runat="server" />
                                        </div>
                                     </div>
                                    <div class="row gutter">
                                        <div class="col-md-"3">
                                            Colonia:
                                            <asp:TextBox ID="txtColonia" ReadOnly="true" class="form-control" runat="server" />
                                        </div>
                                    </div>
                                    
                                    <div class="row gutter">
                                        <div class="col-md-4">
                                            Calle:
                                            <asp:TextBox ID="txtCalle" ReadOnly="true" runat="server" class="form-control" name="calle"></asp:TextBox>
                                        </div>
                                        <div class="col-md-4">
                                            Número:
                                            <asp:TextBox ID="txtNumero" ReadOnly="true" runat="server" class="form-control" name="numero" TextMode="Number"></asp:TextBox>
                                        </div>
                                        <div class="col-md-"4">
                                            Interior:
                                            <asp:TextBox ID="txtInterior" ReadOnly="true" runat="server" class="form-control" name="numero" TextMode="Number" MaxLength="5" Width="20%"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row gutter">
                                        <div class="col-md-12">
                                            <br />
                                            <asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row gutter">
                                        <div class="col-md-12">
                                            <br />
                                            <asp:Button ID="btnGuardar" runat="server" OnClick="btnGuardar_Click" Text="Guardar" ValidationGroup="proyecto" class="btn btn-info"/>
                                            <asp:Button ID="btnVolver" runat="server" class="btn btn-info" PostBackUrl="~/clientes.aspx" Text="Volver" />
                                        </div>
                                    </div>
                        </asp:Panel>
                                    <div class="row gutter">
                                        <div class="col-md-12">
                                            <asp:UpdatePanel ID="upGrid" runat="server">
                                                <ContentTemplate>
                                                    <div id="ContentPlaceHolder_upGrid">
                                                        <div class="row gutter">
                                                            <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                                                                <div class="panel panel-blue">
                                                                    <div class="panel-heading">
                                                                        <h4></h4>
                                                                    </div>
                                                                    <div class="panel-body">
                                                                        <div class="table-responsive">
                                                                            <asp:ListView ID="lvDetalles" runat="server" OnItemCommand="lvDetalles_ItemCommand" OnItemDeleting="lvDetalles_ItemDeleting" OnItemUpdating="lvDetalles_ItemUpdating">
                                                                                <LayoutTemplate>
                                                                                    <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                                                                        <thead>
                                                                                            <tr>
                                                                                                <th style="text-align: center" id="proyecto">Proyecto</th>
                                                                                                <th style="text-align: center" id="cp">Código Postal</th>
                                                                                                <th style="text-align: center" id="colonia">Colonia</th>
                                                                                                <th style="text-align: center" id="calle">Calle</th>
                                                                                                <th style="text-align: center" id="numero">Número</th>
                                                                                                <th style="text-align: center" id="interior">Interior</th>
                                                                                                <th style="text-align: center" id="modificar">Modificar</th>
                                                                                                <th style="text-align: center" id="eliminar">Eliminar</th>
                                                                                            </tr>
                                                                                        </thead>
                                                                                        <tr id="itemPlaceholder" runat="server"></tr>
                                                                                        <tfoot>
                                                                                            <tr>
                                                                                                <th style="text-align: center">Proyecto</th>
                                                                                                <th style="text-align: center">Código Postal</th>
                                                                                                <th style="text-align: center">Colonia</th>
                                                                                                <th style="text-align: center">Calle</th>
                                                                                                <th style="text-align: center">Número</th>
                                                                                                <th style="text-align: center">Interior</th>
                                                                                                <th style="text-align: center">Modificar</th>
                                                                                                <th style="text-align: center">Eliminar</th>
                                                                                            </tr>
                                                                                        </tfoot>
                                                                                    </table>
                                                                                </LayoutTemplate>
                                                                                <ItemTemplate>
                                                                                    <tr>
                                                                                        <td style="text-align: center"><%# Eval("nombre") %></td>
                                                                                        <td style="text-align: center"><%# Eval("cp") %></td>
                                                                                        <td style="text-align: center"><%# Eval("colonia") %></td>
                                                                                        <td style="text-align: center"><%# Eval("calle") %></td>
                                                                                        <td style="text-align: center"><%# Eval("numero") %></td>
                                                                                        <td style="text-align: center"><%# Eval("interior") %></td>
                                                                                        <td style="text-align: center">
                                                                                            <asp:LinkButton ID="lbtnModificar" runat="server" CommandArgument='<%# Eval("id") + "ˇ" + Eval("nombre") + "ˇ" + Eval("cp") + "ˇ" + Eval("colonia") + "ˇ" + Eval("calle") + "ˇ" + Eval("numero") + "ˇ" + Eval("interior") + "ˇ" + Eval("idEstado") + "ˇ" + Eval("idCiudad") %>' CommandName="update"><i class="icon-new-message"></i></asp:LinkButton>
                                                                                        </td>
                                                                                        <td style="text-align: center">
                                                                                            <asp:LinkButton ID="lbtnEliminar" runat="server" CommandArgument='<%# Eval("id") + "ˇ" + Eval("nombre") %>' CommandName="delete"><i class="icon-delete"></i></asp:LinkButton>
                                                                                        </td>
                                                                                    </tr>
                                                                                </ItemTemplate>
                                                                                <EmptyDataTemplate>
                                                                                    <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                                                                                        <thead>
                                                                                            <tr>
                                                                                                <th style="text-align: center" id="proyecto">Proyecto</th>
                                                                                                <th style="text-align: center" id="cp">Código Postal</th>
                                                                                                <th style="text-align: center" id="colonia">Colonia</th>
                                                                                                <th style="text-align: center" id="calle">Calle</th>
                                                                                                <th style="text-align: center" id="numero">Número</th>
                                                                                                <th style="text-align: center" id="interior">Interior</th>
                                                                                                <th style="text-align: center" id="modificar">Modificar</th>
                                                                                                <th style="text-align: center" id="eliminar">Eliminar</th>
                                                                                            </tr>
                                                                                        </thead>
                                                                                        <tr>
                                                                                            <td colspan="8">
                                                                                                <label class="label label-danger">¡El cliente no tiene proyectos!</label></td>
                                                                                        </tr>
                                                                                    </table>
                                                                                </EmptyDataTemplate>
                                                                            </asp:ListView>
                                                                        </div>
                                                                    </div>
                                                                    <asp:HiddenField ID="hfIdProy" runat="server" />
                                                                    <asp:HiddenField ID="hfIdEstado" runat="server" />
                                                                    <asp:HiddenField ID="hfIdCiudad" runat="server" />
                                                                    <asp:HiddenField ID="hfIdEstadoCP" runat="server" />
                                                                    <asp:HiddenField ID="hfIdCiudadCP" runat="server" />
                                                                    <asp:HiddenField ID="hfSearchBy" runat="server" />
                                                                    <asp:HiddenField ID="hfIdCliente" runat="server" />
                                                                </div>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </div>
                                </div>
                            </form>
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
                        </form>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnGuardar" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="lvDetalles" EventName="ItemCommand" />
                        <asp:AsyncPostBackTrigger ControlID="lvDetalles" EventName="ItemDeleting" />
                        <asp:AsyncPostBackTrigger ControlID="lvDetalles" EventName="ItemUpdating" />
                        <asp:AsyncPostBackTrigger ControlID="mbtnAceptar" EventName="Click" />
                        <asp:AsyncPostBackTrigger ControlID="mbtnClose" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <!-- Row Ends -->
</asp:Content>
