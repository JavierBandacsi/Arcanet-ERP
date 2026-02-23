<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ListaDeMateriales.aspx.cs" Inherits="despacho.ListaDeMateriales" %>
<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
    <title>Lista de Materiales</title>
    <style>
.header-buttons {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
}

.header-buttons .btn {
    font-weight: bold;
    color: white;
    padding: 5px 15px; /* Ajustar para que el botón sea más pequeño */
    font-size: 0.9em;
}

.btn-regresar {
    background-color: #00A5E3;
}

.btn-materiales-agregados {
    background-color: #FF5F58;
}

.btn-buscar {
    background-color: #28C76F;
    font-weight: bold;
    padding: 5px 15px; /* Ajustar para el tamaño compacto */
    font-size: 0.9em;
}

.search-container {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 20px;
}

.search-container input {
    flex: 1;
}

.table-responsive {
    max-height: 400px;
    overflow-y: auto;
}

.table th, .table td {
    text-align: center;
    vertical-align: middle;
}

.pagination-container {
    margin-top: 20px;
    display: flex;
    flex-direction: column;
    align-items: center;
}

.pagination-buttons {
    display: flex;
    gap: 8px;
    justify-content: center;
}

.pagination-buttons .btn {
    font-weight: bold;
    width: auto; /* Ajustar ancho al contenido */
    padding: 5px 10px; /* Espaciado compacto */
    font-size: 0.9em;
    border-radius: 50%;
    display: flex;
    align-items: center;
    justify-content: center;
    transition: background-color 0.3s, color 0.3s;
    border: 1px solid #007bff;
}

.pagination-buttons .btn-outline-primary {
    color: #007bff;
    border-radius: 15px;
}

.pagination-buttons .btn-outline-primary:hover {
    background-color: #007bff;
    color: white;
}

.pagination-buttons .btn.active {
    background-color: #007bff;
    color: white;
    border-color: #007bff;
}

.page-label {
    font-size: 0.9em;
    color: #555;
    margin-top: 10px;
}


    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <div class="container" style="margin-top: 20px;">
        <div class="header-buttons">
            <asp:Button ID="btnRegresar" runat="server" Text="REGRESAR" CssClass="btn btn-primary btn-regresar" OnClick="btnRegresar_Click" />
            <h2 class="text-center" style="margin: 0;">Materiales Pendientes</h2>
            <asp:Button ID="btnMaterialesAgregados" runat="server" Text="MATERIALES AGREGADOS" CssClass="btn btn-danger btn-materiales-agregados" OnClick="btnMaterialesAgregados_Click" />
        </div>

        <div class="search-container">
            <span>Buscar por ID, Descripción, Número de Código u Observaciones:</span>
            <asp:TextBox ID="txtBuscar" runat="server" CssClass="form-control" placeholder="Buscar..." />
            <asp:Button ID="btnBuscar" runat="server" Text="BUSCAR" CssClass="btn btn-success btn-buscar" OnClick="btnBuscar_Click" />
        </div>

        <!-- Tabla de materiales pendientes -->
        <div class="table-responsive">
            <table class="table table-bordered table-hover">
                <thead class="table-light">
                    <tr>
                        <th>Código</th>
                        <th>Descripción</th>
                        <th>Observaciones</th>
                        <th>Moneda</th>
                        <th>C/Unitario</th>
                        <th>Unidad</th>
                        <th>Información</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:PlaceHolder ID="materialesContainer" runat="server"></asp:PlaceHolder>
                </tbody>
            </table>
        </div>

        <!-- Controles de Paginación -->
        <div class="pagination-container">
            <div class="pagination-buttons">
                <asp:Button ID="btnPreviousPage" runat="server" Text="Anterior" CssClass="btn btn-outline-primary" OnClick="btnPreviousPage_Click" />
                <asp:Repeater ID="rptPaginacion" runat="server" OnItemCommand="Page_Changed">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CommandName="Page" CommandArgument='<%# Container.DataItem %>'
                            CssClass='<%# Container.DataItem.ToString() == lblCurrentPage.Text.Replace("Página ", "") ? "btn btn-primary btn-outline-primary active" : "btn btn-outline-primary" %>'
                            Text='<%# Container.DataItem %>'>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Button ID="btnNextPage" runat="server" Text="Siguiente" CssClass="btn btn-outline-primary" OnClick="btnNextPage_Click" />
            </div>
            <asp:Label ID="lblCurrentPage" runat="server" CssClass="page-label" Text="Página 1"></asp:Label>
        </div>
    </div>

<script type="text/javascript">
    function agregarAlCarrito(material) {
        let carrito = JSON.parse(localStorage.getItem('carrito')) || [];

        // Verificar si el material ya existe en el carrito
        const exists = carrito.some(item => item.IdMat === material.IdMat);
        if (!exists) {
            carrito.push(material); // Agregar el objeto completo al carrito
            localStorage.setItem('carrito', JSON.stringify(carrito));

            // Cambiar el botón a "AGREGADO" y deshabilitarlo
            const btn = document.getElementById("btnAgregar_" + material.IdMat);
            if (btn) {
                btn.textContent = "AGREGADO";
                btn.classList.remove("btn-info");
                btn.classList.add("btn-success");
                btn.disabled = true;
            }
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        // Solo enviar el carrito al servidor si no se ha enviado ya en esta sesión
        if (!sessionStorage.getItem("carritoEnviado")) {
            const carrito = JSON.parse(localStorage.getItem('carrito')) || [];
            if (carrito.length > 0) {
                const form = document.createElement("form");
                form.method = "post";
                form.action = window.location.href;

                const input = document.createElement("input");
                input.type = "hidden";
                input.name = "carrito";
                input.value = JSON.stringify(carrito);

                form.appendChild(input);
                document.body.appendChild(form);
                sessionStorage.setItem("carritoEnviado", "true");
                form.submit();
            }
        }
    });
</script>

</asp:Content>
