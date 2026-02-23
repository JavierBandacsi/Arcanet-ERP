using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
	public partial class ListaDeMateriales : System.Web.UI.Page
	{
        private int pageSize = 10; // Tamaño de página para la paginación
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

                // Cargar carrito desde el localStorage (enviado en un campo oculto)
                string carritoJson = Request.Form["carrito"];
                if (!string.IsNullOrEmpty(carritoJson))
                {
                    // Cambiar a List<cMaterial> en lugar de List<int>
                    List<cMaterial> carrito = JsonConvert.DeserializeObject<List<cMaterial>>(carritoJson);
                    ViewState["Carrito"] = carrito; // Guardar carrito en ViewState
                }
                else
                {
                    ViewState["Carrito"] = new List<cMaterial>();
                }

                CargarMateriales(CurrentPage, txtBuscar.Text);
            }
        }

        private void CargarMateriales(int pageNumber, string searchTerm = "")
        {
            int totalPages;
            List<cMaterial> materiales = cMaterial.ObtenerMaterialesPaginados(pageNumber, pageSize, out totalPages, searchTerm);

            btnPreviousPage.Enabled = (CurrentPage > 1);
            btnNextPage.Enabled = (CurrentPage < totalPages);
            lblCurrentPage.Text = "Página " + CurrentPage;

            materialesContainer.Controls.Clear();

            if (materiales.Count == 0)
            {
                Label noDataLabel = new Label
                {
                    Text = "No se encontraron materiales.",
                    CssClass = "text-muted"
                };
                materialesContainer.Controls.Add(noDataLabel);
                return;
            }

            // Asegúrate de que carrito esté inicializado
            List<cMaterial> carrito = ViewState["Carrito"] as List<cMaterial> ?? new List<cMaterial>();

            foreach (var material in materiales)
            {
                TableRow row = new TableRow();
                row.Cells.Add(new TableCell { Text = material.Codigo });
                row.Cells.Add(new TableCell { Text = material.DescripcionMat });
                row.Cells.Add(new TableCell { Text = material.ObservacionesMat });
                row.Cells.Add(new TableCell { Text = material.MonedaMat });
                row.Cells.Add(new TableCell { Text = material.CostoUMat != 0 ? material.CostoUMat.ToString("C2") : "N/A" });
                row.Cells.Add(new TableCell { Text = material.UnidadMat });
                row.Cells.Add(new TableCell { Text = material.ProveedorMat });

                TableCell actionCell = new TableCell();

                // Convertir el objeto material a JSON para pasarlo a la función JavaScript
                string materialJson = Newtonsoft.Json.JsonConvert.SerializeObject(material);

                Button agregarButton = new Button
                {
                    Text = carrito.Exists(m => m.IdMat == material.IdMat) ? "AGREGADO" : "AGREGAR",
                    CssClass = carrito.Exists(m => m.IdMat == material.IdMat) ? "btn btn-success btn-sm" : "btn btn-info btn-sm",
                    Enabled = !carrito.Exists(m => m.IdMat == material.IdMat),
                    ID = "btnAgregar_" + material.IdMat
                };

                // Pasar el objeto material completo en formato JSON a la función agregarAlCarrito
                agregarButton.Attributes.Add("onclick", $"agregarAlCarrito({materialJson}); return false;");
                actionCell.Controls.Add(agregarButton);
                row.Cells.Add(actionCell);

                materialesContainer.Controls.Add(row);
            }

            GenerarPaginacion(totalPages);
        }

        protected void btnPreviousPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                CargarMateriales(CurrentPage, txtBuscar.Text);
            }
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            CurrentPage++;
            CargarMateriales(CurrentPage, txtBuscar.Text);
        }

        private void GenerarPaginacion(int totalPages)
        {
            List<int> pages = new List<int> { 1 };

            for (int i = CurrentPage - 2; i <= CurrentPage + 2; i++)
            {
                if (i > 1 && i < totalPages)
                {
                    pages.Add(i);
                }
            }

            if (totalPages > 1)
            {
                pages.Add(totalPages);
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
                    CargarMateriales(CurrentPage, txtBuscar.Text);
                }
            }
        }

        protected void btnRegresar_Click(object sender, EventArgs e)
        {
            Response.Redirect("MaterialesPendientes.aspx");
        }

        protected void btnMaterialesAgregados_Click(object sender, EventArgs e)
        {
            Response.Redirect("MaterialesAgregados.aspx");
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CurrentPage = 1;
            CargarMateriales(CurrentPage, txtBuscar.Text);
        }
    }
}