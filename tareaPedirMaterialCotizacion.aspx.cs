using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class tareaPedirMaterialCotizacion : System.Web.UI.Page
    {
        cTarea cTarea = new cTarea();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    getInfoQuoteById();
                    llenarGrid();
                }
            }
            catch (Exception)
            {
                // Considera agregar manejo de errores aquí
            }
        }

        protected void getInfoQuoteById()
        {
            int idCotizacion = int.Parse(Request.QueryString["idCotizacion"]);
            DataTable cotizacionInfo = cTarea.GetInfoQuoteById(idCotizacion);

            if (cotizacionInfo.Rows.Count > 0)
            {
                DataRow row = cotizacionInfo.Rows[0];
                lblFolio.Text = row["folio"].ToString();
                lblNombreCliente.Text = row["nombreCliente"].ToString();
                lblIdNombreProyecto.Text = row["nombreProyecto"].ToString();
            }
        }

        protected void llenarGrid()
        {
            // Llama a GetMaterialsByTask para obtener el DataTable
            int idCotizacion = int.Parse(Request.QueryString["idCotizacion"]);
            DataTable materialesTable = cTarea.GetMaterialsByQuote(idCotizacion);

            // Convertir el DataTable a IEnumerable de objetos anónimos
            var materiales = materialesTable.AsEnumerable().Select(row => new
            {
                IdDetalleTarea = row.Field<int>("IdDetalleTarea"),
                IdCotizacion = row.Field<int>("IdCotizacion"),
                IdTarea = row.Field<int>("IdTarea"),
                IdMaterial = row.Field<int>("IdMaterial"),
                IdProyecto = row.Field<int>("IdProyecto"),
                DescripcionMaterial = row.Field<string>("DescripcionMaterial"),
                FamiliaMaterial = row.Field<string>("FamiliaMaterial"),
                PrecioUnitario = row.Field<decimal>("PrecioUnitario"),
                Cantidad = row.Field<decimal>("Cantidad"),
                Saldo = row.Field<decimal>("Saldo"),
                UnidadMaterial = row.Field<string>("UnidadMaterial"),
                Estatus = row.Field<string>("Estatus"),
                TareaDescripcion = row.Field<string>("TareaDescripcion")
            });

            // Agrupar los materiales por IdTarea, incluyendo TareaDescripcion
            var materialesAgrupados = materiales
                .GroupBy(m => new { m.IdTarea, m.TareaDescripcion })
                .Select(g => new
                {
                    IdTarea = g.Key.IdTarea,
                    TareaDescripcion = g.Key.TareaDescripcion,
                    Materiales = g.ToList()
                })
                .ToList();

            // Asigna los materiales agrupados al ListView
            ListViewMateriales.DataSource = materialesAgrupados;
            ListViewMateriales.DataBind();
        }

        [WebMethod]
        public static bool SolicitarMaterial(int idDetalleTarea)
        {
            cTarea cTarea = new cTarea();
            return cTarea.ActualizarEstatusMaterial(idDetalleTarea);
        }
    }
}
