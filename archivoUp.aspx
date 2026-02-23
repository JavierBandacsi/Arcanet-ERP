<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="archivoUp.aspx.cs" Inherits="despacho.archivoUp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
    <script type="text/javascript">
    function disableValidation() {
        var inputs = document.querySelectorAll('[required]');
        inputs.forEach(input => input.removeAttribute('required'));
    }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <h2>Subir Archivos</h2>
        <div>
            <label for="fileInput">Selecciona un archivo:</label>
            
            <div class="row-gutter">
                <div class="col-md-3">
                    <asp:FileUpload ID="fileUploadControl" CssClass="form-control col-md-3" runat="server" />
                </div>
                <div class="col-md-3">
                    <asp:DropDownList ID="ddlTipoArchivo" CssClass="form-control col-md-3" required="true" runat="server">
                        <asp:ListItem Text="Seleccionar tipo de archivo" Value="" Selected="True" />
                        <asp:ListItem Text="Orden de compra" Value="Orden de compra" />
                        <asp:ListItem Text="Cotización" Value="Cotizacion" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:Button ID="btnUpload" runat="server" CssClass="btn btn-info" Text="Subir Archivo" OnClick="btnUpload_Click" />
                </div>
                <div>
                    <asp:Button ID="btnTerminar" Text="Terminar" CssClass="btn btn-info" runat="server" 
                                CausesValidation="false" OnClick="btnTerminar_Click" 
                                OnClientClick="disableValidation();" />
                </div>
            </div>
            <asp:HiddenField ID="hfIdSolicitud" runat="server" />
        </div>
        <div>
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>
        
    <br />
    <asp:Panel ID="pnlArchivos" runat="server">
    <h2>Archivos</h2>
        <br />
        <asp:ListView ID="lvArchivos" runat="server" OnItemCommand="lvArchivos_ItemCommand">
            <LayoutTemplate>
                <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                    <thead>
                        <tr>
                            <th colspan="5" style="text-align: center; background-color: #f8f9fa;">Archivos Subidos</th>
                        </tr>
                        <tr>
                            <th style="text-align: center">Nombre del Archivo</th>
                            <th style="text-align: center">Fecha de Subida</th>
                            <th style="text-align: center">Tipo</th>
                            <th style="text-align: center">Descargar</th>
                            <th style="text-align: center">Eliminar</th>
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
                    <td style="text-align: center"><%# Eval("TipoArchivo") %></td>
                    <td style="text-align: center">
                        <asp:LinkButton ID="btnDescargar" runat="server" CommandArgument='<%# Eval("UbicacionAr") + ";" + Eval("Descripcion") %>' CommandName="descargar" CssClass="icon-file-text2" CausesValidation="false"></asp:LinkButton>
                    </td>
                    <td>
                        <asp:LinkButton ID="btnEliminar" runat="server" CommandArgument='<%# Eval("UbicacionAr") + ";" + Eval("IdArchivo") %>' CommandName="eliminar" CssClass="icon-bin"> </asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>
            <EmptyDataTemplate>
                <table id="responsiveTable" class="table table-striped table-bordered no-margin">
                    <thead>
                        <tr>
                            <th style="text-align: center">Nombre del Archivo</th>
                            <th style="text-align: center">Fecha de Subida</th>
                            <th style="text-align: center">Tipo</th>
                            <th style="text-align: center">Descargar</th>
                            <th style="text-align: center">Eliminar</th>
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

        <asp:label ID="Label1" text= " " runat="server" />
    </div>
</asp:Panel>

</asp:Content>
