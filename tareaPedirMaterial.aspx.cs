using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services;
using System.Web;

namespace despacho
{
    public partial class tareasPedirMaterial : System.Web.UI.Page
    {
        cTarea cTarea = new cTarea();
        cTareaPedidos cTareaPedidos = new cTareaPedidos();

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetNoStore();
            try
            {
                if (!IsPostBack)
                {
                    cargarRedireccion();
                    getInfoQuoteById();
                    llenarGrid();
                }
            }
            catch (Exception)
            {
                // Considera agregar manejo de errores aquí
            }
        }

        private void cargarRedireccion()
        {
            int idCotizacion = int.Parse(Request.QueryString["idCotizacion"]);
            linkTareasCotizacion.NavigateUrl = $"listaDeTareas.aspx?idCotizacion={idCotizacion}";
            linkTareasCotizacion.Text = $"/Regresar a Tareas de Cotización {idCotizacion}";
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
            int idTarea = int.Parse(Request.QueryString["idTareaCotizacion"]);
            DataTable materialesTable = cTarea.GetMaterialsByTask(idTarea);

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
