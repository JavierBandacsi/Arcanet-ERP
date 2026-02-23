<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MaterialesPendientes.aspx.cs" Inherits="despacho.MaterialesPendientes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
    <title>Reporte de Materiales Pendientes</title>
    <style>
        .cotizacion-header {
            cursor: pointer;
            padding: 10px;
            background-color: #f5f5f5;
            margin-bottom: 5px;
            font-weight: bold;
        }

        .cotizacion-table {
            margin-bottom: 15px;
            display: none; /* Oculta el contenido por defecto */
        }

        .pagination-container {
            display: flex;
            flex-direction: column;
            align-items: center;
            margin-top: 20px;
        }

        .pagination-buttons {
            display: flex;
            gap: 5px;
            justify-content: center;
        }

        .pagination-buttons .btn {
            font-weight: bold;
            transition: background-color 0.3s, color 0.3s;
            border: 1px solid #007bff;
        }

        .pagination-buttons .btn-outline-primary {
            color: #007bff;
            padding: 5px 15px;
            border-radius: 15px;
            font-size: 0.9em;
        }

        .pagination-buttons .btn-outline-primary.rounded {
            border-radius: 50%;
            width: 35px;
            height: 35px;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .pagination-buttons .btn.active {
            color: #ffffff;
            background-color: #007bff;
            border-color: #007bff;
            border-radius: 50%; /* Mantiene el borde redondeado */
            width: 35px;
            height: 35px;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .page-label {
            margin-top: 10px;
            font-size: 1em;
            font-weight: bold;
            color: #555;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <div class="container mt-4">
        <h2 class="text-center">Reporte Materiales Pendientes</h2>

        <div class="text-right mb-3">
            <asp:Button ID="btnAgregar" runat="server" Text="AGREGAR" CssClass="btn btn-success" OnClick="btnAgregar_Click" />
            <asp:Button ID="hyperlinkVerRequisiciones" runat="server" CssClass="btn btn-primary" OnClick="btnRequisicion" Text="Ver Requisiciones"></asp:Button>
        </div>

        <!-- Contenedor dinámico para materiales por cotización -->
        <asp:PlaceHolder ID="materialesContainer" runat="server"></asp:PlaceHolder>

        <!-- Controles de Paginación -->
        <div class="pagination-container">
            <div class="pagination-buttons">
                <asp:Button ID="btnPreviousPage" runat="server" CssClass="btn btn-outline-primary btn-sm" Text="Anterior" OnClick="btnPreviousPage_Click" />

                <asp:Repeater ID="rptPaginacion" runat="server" OnItemCommand="Page_Changed">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" CommandName="Page" CommandArgument='<%# Container.DataItem %>'
                            CssClass='<%# Container.DataItem.ToString() == lblCurrentPage.Text.Replace("Página ", "") ? "btn btn-primary btn-sm rounded active" : "btn btn-outline-primary btn-sm rounded" %>'
                            Text='<%# Container.DataItem %>'>
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:Repeater>

                <asp:Button ID="btnNextPage" runat="server" CssClass="btn btn-outline-primary btn-sm" Text="Siguiente" OnClick="btnNextPage_Click" />
            </div>

            <div class="page-label mt-2">
                <asp:Label ID="lblCurrentPage" runat="server" CssClass="text-muted"></asp:Label>
            </div>
        </div>
    </div>
<script type="text/javascript">
    // Función para agregar el objeto completo de material al carrito en localStorage
    function agregarAlCarrito(material) {
        let carrito = JSON.parse(localStorage.getItem('carrito')) || [];

        // Verificar si el material ya existe en el carrito utilizando IdMaterial
        const exists = carrito.some(item => item.IdMaterial === material.IdMaterial);
        if (!exists) {
            carrito.push(material);  // Agregar el objeto completo al carrito
            localStorage.setItem('carrito', JSON.stringify(carrito));

            // Cambiar el botón a "AGREGADO" y deshabilitarlo
            const btn = document.getElementById("btnAgregar_" + material.IdMaterial);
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


    <script type="text/javascript">
        function toggleVisibility(id) {
            var element = document.getElementById(id);
            if (element.style.display === "none") {
                element.style.display = "block";
            } else {
                element.style.display = "none";
            }
        }
    </script>
</asp:Content>

