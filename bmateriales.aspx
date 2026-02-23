<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="bmateriales.aspx.cs" Inherits="despacho.bmateriales" %>
<%@ Import Namespace="System.Data.SqlClient" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <title>Consulta de Materiales</title>
    <link href="css/bootstrap.min.css" rel="stylesheet" media="screen" />

    <!-- Main CSS -->
    <link href="css/main.css" rel="stylesheet" media="screen" />

    <!-- Ion Icons -->
    <link href="fonts/icomoon/icomoon.css" rel="stylesheet" />

    <!-- Pricing plans CSS -->
    <link rel="stylesheet" href="css/pricing.css" />

    <script src="js/jquery.js"></script>

    <!-- moment (necessary for Bootstrap's JavaScript plugins) -->
    <script src="Scripts/moment.min.js"></script>

    <!-- bootstrap -->
    <script src="js/bootstrap.min.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Consulta de Materiales</h1>
            
            <!-- Filtros de búsqueda y ordenación -->
            <div class="row-gutter">
                <div class="col-md-3">
                    <asp:TextBox ID="txtDescripcion" runat="server"  CssClass="form-control " placeholder="Buscar por Descripción"/>
                </div>
                <div class="col-md-3">
                    <asp:TextBox ID="txtClave" runat="server"  CssClass="form-control" placeholder="Buscar por Clave"/>
                </div>
            </div>
            <div class="row-gutter"> 
                <div class="col-md-3">
                    <asp:Label Text="Familia:" runat="server" />
                    <asp:DropDownList ID="ddlFamilia" runat="server" placeholder="Buscar por Familia"  CssClass="form-control">
                        <asp:ListItem Text="Seleccione familia" Value="" />
                        <asp:ListItem Text="Materiales" Value="Material" />
                        <asp:ListItem Text="Comidas y Hospedaje" Value="Comidas y hospedaje" />
                        <asp:ListItem Text="Renta de maquinaria" Value="Equipo" />
                        <asp:ListItem Text="Servicios Externos" Value="Servicios Externos" />
                    </asp:DropDownList>
                </div>
            </div>
            <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="btn btn-primary" />

            <!-- Tabla de Resultados -->
            <asp:GridView ID="gvMateriales" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered" OnPageIndexChanging="gvMateriales_PageIndexChanging" OnRowCommand="gvMateriales_RowCommand">
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:Button ID="btnSeleccionar" runat="server" Text="Seleccionar" CommandName="Seleccionar" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn-seleccionar" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="idmat" HeaderText="Id Material" SortExpression="idmat" />
                    <asp:BoundField DataField="clave" HeaderText="Clave" SortExpression="clave" />
                    <asp:BoundField DataField="Descripcionmat" HeaderText="Descripción" SortExpression="Descripcionmat" />
                    <asp:BoundField DataField="unidadmat" HeaderText="Unidad" SortExpression="unidadmat" />
                    <asp:BoundField DataField="costoumat" HeaderText="Costo Unitario" SortExpression="costoumat" />
                </Columns>
            </asp:GridView>

            <!-- Paginación -->
            <asp:Label ID="lblPaginacion" runat="server" />
        </div>
    </form>

</body>
</html>
