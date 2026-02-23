<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MaterialesAgregados.aspx.cs" Inherits="despacho.MaterialesAgregados" %>
<asp:Content ID="Content1" ContentPlaceHolderID="scripts" runat="server">
    <title>Materiales Agregados</title>
    <script type="text/javascript">
        function cargarMaterialesDesdeLocalStorage() {
            let carrito = JSON.parse(localStorage.getItem('carrito')) || [];
            const tbody = document.getElementById("materialesAgregadosBody");

            carrito.forEach(material => {
                const row = document.createElement("tr");

                const idMaterial = material.IdMat || material.IdMaterial || "N/A";
                const descripcion = material.DescripcionMat || material.DescripcionMaterial || "N/A";
                const observaciones = material.ObservacionesMat || "N/A";
                const moneda = material.MonedaMat || "N/A";
                const costoUnitario = material.CostoUMat || material.PrecioUnitario || "N/A";
                const unidad = material.UnidadMat || "N/A";

                row.innerHTML = `
                    <td>${idMaterial}</td>
                    <td>${descripcion}</td>
                    <td>${observaciones}</td>
                    <td>${moneda}</td>
                    <td>${costoUnitario}</td>
                    <td>${unidad}</td>
                    <td>
                        <button class="btn btn-danger btn-sm" onclick="eliminarMaterial('${idMaterial}')">ELIMINAR</button>
                    </td>
                `;
                tbody.appendChild(row);
            });
        }

        function eliminarMaterial(codigo) {
            let carrito = JSON.parse(localStorage.getItem('carrito')) || [];
            carrito = carrito.filter(material => material.IdMat != codigo && material.IdMaterial != codigo);
            localStorage.setItem('carrito', JSON.stringify(carrito));
            document.getElementById("materialesAgregadosBody").innerHTML = "";
            cargarMaterialesDesdeLocalStorage();
        }

        // Función para enviar la requisición mediante AJAX
        function enviarRequisicion() {
            let carrito = localStorage.getItem('carrito') || '[]';

            fetch('MaterialesAgregados.aspx/GuardarRequisicion', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ carrito: carrito })
            })
                .then(response => response.json())
                .then(data => {
                    if (data.d && !data.d.startsWith("Error")) { // Si no es un error, mostrar el ID
                        localStorage.removeItem('carrito');
                        window.location.href = "MaterialesPendientes.aspx";

                    } else {
                        console.error("Error al enviar la requisición:", data.d);
                        alert("Error al enviar la requisición");
                    }
                })
                .catch(error => console.error("Error en el envío:", error));
        }

        document.addEventListener("DOMContentLoaded", cargarMaterialesDesdeLocalStorage);
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder" runat="server">
    <div class="container" style="margin-top: 20px;">
        <div class="row" style="margin-bottom: 20px;">
            <div class="col-xs-3">
                <asp:Button ID="btnRegresar" runat="server" Text="REGRESAR" CssClass="btn btn-primary btn-block" OnClick="btnRegresar_Click" style="background-color:#00A5E3; color:white; font-weight:bold;" />
            </div>
            <div class="col-xs-6 text-center">
                <h2 style="margin: 0;">Materiales Agregados</h2>
            </div>
        </div>

        <div class="table-responsive">
            <table class="table table-bordered table-hover">
                <thead class="table-light">
                    <tr>
                        <th>idMaterial</th>
                        <th>Descripción</th>
                        <th>Observaciones</th>
                        <th>Moneda</th>
                        <th>C/Unitario</th>
                        <th>Unidad</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody id="materialesAgregadosBody"></tbody>
            </table>
        </div>

        <div class="text-center" style="margin-top: 20px;">
            <asp:Button ID="btnEnviarRequisicion" runat="server" Text="ENVIAR REQUISICION" CssClass="btn btn-success btn-lg"
                        OnClientClick="enviarRequisicion(); return false;"
                        style="background-color:#28C76F; color:white; font-weight:bold;" />
        </div>
    </div>
</asp:Content>
