using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class MaterialesPendientes : System.Web.UI.Page
    {
        private int pageSize = 5;  // Tamaño de página para cotizaciones
        protected int CurrentPage
        {
            get
            {
                return ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1;
            }
            set
            {
                ViewState["CurrentPage"] = value;
            }
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CurrentPage = 1;
                CargarMaterialesPorCotizacion(CurrentPage);
            }
        }

        private void CargarMaterialesPorCotizacion(int pageNumber)
        {
            int totalPages;
            Dictionary<int, List<cDetallesTarea>> materialesPorCotizacion = cDetallesTarea.ObtenerMaterialesPorCotizacionPaginado(pageNumber, pageSize, out totalPages);

            // Actualizar el estado de los botones de paginación
            btnPreviousPage.Enabled = (CurrentPage > 1);
            btnNextPage.Enabled = (CurrentPage < totalPages);
            lblCurrentPage.Text = "Página " + CurrentPage;

            materialesContainer.Controls.Clear();

            if (materialesPorCotizacion.Count == 0)
            {
                Label noDataLabel = new Label
                {
                    Text = "No se encontraron materiales pendientes.",
                    CssClass = "text-muted"
                };
                materialesContainer.Controls.Add(noDataLabel);
                return;
            }

            foreach (var cotizacion in materialesPorCotizacion)
            {
                int idCotizacion = cotizacion.Key;
                List<cDetallesTarea> materiales = cotizacion.Value;

                // Encabezado de la cotización con botón para desplegar
                Literal cotizacionLiteral = new Literal
                {
                    Text = $"<div class='cotizacion-header' onclick='toggleVisibility(\"cotizacion-{idCotizacion}\")'>" +
                           $"Cotización ID: {idCotizacion} <span class='dropdown-icon'>▼</span></div>" +
                           $"<div id='cotizacion-{idCotizacion}' class='cotizacion-table' style='display:none;'>"
                };
                materialesContainer.Controls.Add(cotizacionLiteral);

                // Crear tabla de materiales
                Table table = new Table { CssClass = "table table-bordered table-hover" };
                TableRow headerRow = new TableRow();
                headerRow.Cells.Add(new TableHeaderCell { Text = "Código" });
                headerRow.Cells.Add(new TableHeaderCell { Text = "Descripción" });
                headerRow.Cells.Add(new TableHeaderCell { Text = "Familia" });
                headerRow.Cells.Add(new TableHeaderCell { Text = "Precio Unitario" });
                headerRow.Cells.Add(new TableHeaderCell { Text = "Cantidad" });
                headerRow.Cells.Add(new TableHeaderCell { Text = "Fecha Pedido" });
                headerRow.Cells.Add(new TableHeaderCell { Text = "Acciones" });
                table.Rows.Add(headerRow);

                foreach (var material in materiales)
                {
                    TableRow row = new TableRow();
                    row.Cells.Add(new TableCell { Text = material.IdDetalleTarea.ToString() });
                    row.Cells.Add(new TableCell { Text = material.DescripcionMaterial });
                    row.Cells.Add(new TableCell { Text = material.FamiliaMaterial });
                    row.Cells.Add(new TableCell { Text = material.PrecioUnitario.ToString("N2") });
                    row.Cells.Add(new TableCell { Text = material.Cantidad.ToString() });
                    row.Cells.Add(new TableCell { Text = material.FechaPedido != DateTime.MinValue ? material.FechaPedido.ToString("dd/MM/yyyy") : "Sin fecha" });

                    // Crear el botón "AGREGAR" que llama a la función JavaScript agregarAlCarrito
                    TableCell actionCell = new TableCell();
                    Button agregarButton = new Button
                    {
                        Text = "AGREGAR",
                        CssClass = "btn btn-info btn-sm",
                        ID = "btnAgregar_" + material.IdMaterial,
                        OnClientClick = $"agregarAlCarrito({{ " +
                                        $"IdDetalleTarea: {material.IdDetalleTarea}, " +
                                        $"IdCotizacion: {material.IdCotizacion}, " +
                                        $"IdTarea: {material.IdTarea}, " +
                                        $"IdMaterial: {material.IdMaterial}, " +
                                        $"IdProyecto: {material.IdProyecto}, " +
                                        $"DescripcionMaterial: '{material.DescripcionMaterial.Replace("'", "\\'")}', " +
                                        $"FamiliaMaterial: '{material.FamiliaMaterial.Replace("'", "\\'")}', " +
                                        $"PrecioUnitario: {material.PrecioUnitario.ToString(System.Globalization.CultureInfo.InvariantCulture)}, " +
                                        $"Cantidad: {material.Cantidad}, " +
                                        $"Estatus: '{material.Estatus.Replace("'", "\\'")}', " +
                                        $"FechaPedido: '{material.FechaPedido:yyyy-MM-dd}', " +
                                        $"NumeroPartida: {material.NumeroPartida} " +
                                        $"}}); return false;"
                    };
                    actionCell.Controls.Add(agregarButton);
                    row.Cells.Add(actionCell);

                    table.Rows.Add(row);
                }

                // Agregar la tabla y cerrar el div de cotización
                materialesContainer.Controls.Add(table);
                materialesContainer.Controls.Add(new Literal { Text = "</div>" });
            }

            GenerarPaginacion(totalPages);
        }

        protected void btnPreviousPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                CargarMaterialesPorCotizacion(CurrentPage);
            }
        }

        protected void btnRequisicion(object sender, EventArgs e)
        {

            Response.Redirect("http://198.251.71.57/Arcanet-Compras/Requisiciones.aspx");
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage < (int)ViewState["TotalPages"])
            {
                CurrentPage++;
                CargarMaterialesPorCotizacion(CurrentPage);
            }
        }

        private void GenerarPaginacion(int totalPages)
        {
            ViewState["TotalPages"] = totalPages;
            List<int> pages = new List<int> { 1 };  // Primera página

            // Páginas antes y después de la actual
            for (int i = CurrentPage - 2; i <= CurrentPage + 2; i++)
            {
                if (i > 1 && i < totalPages)
                {
                    pages.Add(i);
                }
            }

            if (totalPages > 1)
            {
                pages.Add(totalPages);  // Última página
            }

            rptPaginacion.DataSource = pages;
            rptPaginacion.DataBind();
        }

        protected void Page_Changed(object sender, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Page")
            {
                int selectedPage;
                if (int.TryParse(e.CommandArgument.ToString(), out selectedPage))
                {
                    CurrentPage = selectedPage;
                    CargarMaterialesPorCotizacion(CurrentPage);
                }
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            Response.Redirect("ListaDeMateriales.aspx");
        }
    }
}