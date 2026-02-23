using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class listaDeTareas : System.Web.UI.Page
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
            // Obtiene el DataTable desde la base de datos
            int idCotizacion = int.Parse(Request.QueryString["idCotizacion"]);
            DataTable tareasTable = cTarea.ObtenerTareasPorProyectoYCotizacion(idCotizacion);

            // Convertir el DataTable a IEnumerable de objetos anónimos
            var tareas = tareasTable.AsEnumerable().Select(row => new
            {
                IdTareaCotizacion = row.Field<int>("idTareaCotizacion"),
                NumeroPartida = row.Field<int>("NumeroPartida"),
                NombrePartida = row.Field<string>("NombrePartida"),
                Clave = row.Field<string>("Clave"),
                Descripcion = row.Field<string>("Descripcion"),
                IdCotizacion = row.Field<int>("IdCotizacion"),
                Progreso = row.Field<int>("Progreso"),
                //FechaDeInicio = row.Field<DateTime>("FechaDeInicio"),
                //FechaDeTermino = row.Field<DateTime>("FechaDeTermino"),
            });

            // Agrupar las tareas por NumeroPartida, incluyendo el NombrePartida
            var tareasAgrupadas = tareas
                .GroupBy(t => new { t.NumeroPartida, t.NombrePartida })
                .Select(g => new
                {
                    NumeroPartida = g.Key.NumeroPartida,
                    NombrePartida = g.Key.NombrePartida,
                    Tareas = g.ToList()
                })
                .ToList();

            // Asigna las tareas agrupadas al ListView
            ListViewTareas.DataSource = tareasAgrupadas;
            ListViewTareas.DataBind();
        }

        [WebMethod]
        public static void UpdateProgress(int idTareaCotizacion, int progress)
        {
            var cTarea = new cTarea();
            cTarea.updateProgresTaskById(idTareaCotizacion, progress);
        }

        [WebMethod]
        public static void UpdateTaskDatesById(int idTareaCotizacion, string FechaDeInicio, string FechaDeTermino)
        {
            try
            {
                // Intentar convertir las fechas al formato esperado
                if (!DateTime.TryParseExact(FechaDeInicio, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaInicio))
                {
                    throw new Exception("El formato de FechaDeInicio no es válido. Se esperaba 'yyyy-MM-dd'.");
                }

                if (!DateTime.TryParseExact(FechaDeTermino, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaTermino))
                {
                    throw new Exception("El formato de FechaDeTermino no es válido. Se esperaba 'yyyy-MM-dd'.");
                }

                var cTarea = new cTarea();
                bool resultado = cTarea.UpdateTaskDatesById(idTareaCotizacion, fechaInicio, fechaTermino);

                if (!resultado)
                {
                    throw new Exception("No se pudo actualizar la tarea.");
                }
            }
            catch (Exception ex)
            {
                // Lanzar un error claro para el cliente
                throw new Exception($"Error al actualizar las fechas de la tarea: {ex.Message}");
            }
        }





    }
}