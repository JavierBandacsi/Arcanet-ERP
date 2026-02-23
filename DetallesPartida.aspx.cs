using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

namespace despacho
{
    public partial class DetallesPartida : System.Web.UI.Page
    {
            cTarea cTar = new cTarea();
            cSolicitudes cSol = new cSolicitudes();
            cSucursales cSuc = new cSucursales();
            cClientes cClt = new cClientes();
            cUtilidades cUtl = new cUtilidades();
            cProyectos cPro = new cProyectos();
            cProductos cProd = new cProductos();
            cTipoProducto cTP = new cTipoProducto();
            cProductosFactor cPF = new cProductosFactor();
            cUsuarios cUsr = new cUsuarios();
            cDetallesSolicitud cDS = new cDetallesSolicitud();
            cTPU tPU = new cTPU();
 

        private string CadenaDeConexion
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    CargarSecciones();
                    llenarDetalles();
                   
                    

                    string idCotizacion = Request.QueryString["idCotizacion"];
                    string nombrePartida = Request.QueryString["nombrePartida"];
                    string numeroPartida = Request.QueryString["numeroPartida"];
                    string proyecto = Request.QueryString["Proyecto"];
                    string folio = Request.QueryString["Folio"];

                    lblFolioCotizacion.Text = folio;
                    lblPartida.Text = numeroPartida;
                    lblDescProducto.Text = nombrePartida;
                    lblIdProyecto.Text = proyecto;

                }
            }
            catch (Exception ex)
            {

            }
        }


        private void cargarcotizacion(string idCotizacion)
        {
            int idcot = Convert.ToInt32(idCotizacion);

            string query = @"SELECT id, folio, fecha, hora, anio, orden, idCliente, idVendedor, idEstadoSolicitud, 
                     idProyecto, idFormaPago, idSucursal, idUsuario, fechaAlta, idUsuarioMod, fechaMod, 
                     eliminada, fechaElimino, idUsuarioElimino, id_factura, estatusPago, reqFac 
                     FROM solicitudes 
                     WHERE id = @idCotizacion";

            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["cnx"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idCotizacion", idcot);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Puedes acceder a los valores de las columnas así:
                            int id = reader.GetInt32(0); // id
                            string folio = reader.GetString(1); // folio
                            DateTime fecha = reader.GetDateTime(2); // fecha
                            TimeSpan hora = reader.GetTimeSpan(3); // hora
                            int anio = reader.GetInt32(4); // anio
                            string orden = reader.GetString(5); // orden
                            int idCliente = reader.GetInt32(6); // idCliente
                            int idVendedor = reader.GetInt32(7); // idVendedor
                            int idEstadoSolicitud = reader.GetInt32(8); // idEstadoSolicitud
                            int idProyecto = reader.GetInt32(9); // idProyecto
                            int idFormaPago = reader.GetInt32(10); // idFormaPago
                            int idSucursal = reader.GetInt32(11); // idSucursal
                            int idUsuario = reader.GetInt32(12); // idUsuario
                            DateTime fechaAlta = reader.GetDateTime(13); // fechaAlta
                            int? idUsuarioMod = reader.IsDBNull(14) ? (int?)null : reader.GetInt32(14); // idUsuarioMod
                            DateTime? fechaMod = reader.IsDBNull(15) ? (DateTime?)null : reader.GetDateTime(15); // fechaMod
                            bool eliminada = reader.GetBoolean(16); // eliminada
                            DateTime? fechaElimino = reader.IsDBNull(17) ? (DateTime?)null : reader.GetDateTime(17); // fechaElimino
                            int? idUsuarioElimino = reader.IsDBNull(18) ? (int?)null : reader.GetInt32(18); // idUsuarioElimino
                            int? idFactura = reader.IsDBNull(19) ? (int?)null : reader.GetInt32(19); // id_factura
                            string estatusPago = reader.GetString(20); // estatusPago
                            bool reqFac = reader.GetBoolean(21); // reqFac


                        }
                    }
                }
            }
        }

        private void CargarSecciones()
        {
            var dtSecciones = cTar.ObtenerSecciones();
            rptSecciones.DataSource = dtSecciones;
            rptSecciones.DataBind();
        }

        private void CargarCategoriasPorSeccion(string idSeccion)
        {
            int idSec = Convert.ToInt32(idSeccion);
            var dtCategorias = cTar.ObtenerCategoriasPorId(idSec);
            rtpCategorias.DataSource = dtCategorias;
            rtpCategorias.DataBind();
        }

        private void CargarSubcategorias(string idCategoria)
        {
            int idCat = Convert.ToInt32(idCategoria);
            var dtSubCategorias = cTar.obtenerSubCategoriasPorId(idCat);
            rtpSubCategorias.DataSource = dtSubCategorias;
            rtpSubCategorias.DataBind();
        }

        private void cargartareas(string idSubCategoria)
        {
            int idsubcat = Convert.ToInt32(idSubCategoria);
            var dtTareas = cTar.obtenerTareasporSubcategorias(idsubcat);
            rtpTareas.DataSource = dtTareas;
            rtpTareas.DataBind();
        }

        protected void rptSecciones_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string selectedId = e.CommandArgument.ToString();

            foreach (RepeaterItem item in rptSecciones.Items)
            {
                // Encuentra el LinkButton con el CommandArgument correspondiente
                LinkButton lnkClave = (LinkButton)item.FindControl("lnkClave");
                LinkButton lnkClave2 = (LinkButton)item.FindControl("lnkClave2");

                // Si el CommandArgument coincide con el seleccionado, muestra el item, de lo contrario, ocúltalo
                if (lnkClave != null && lnkClave2 != null)
                {
                    bool isSelected = lnkClave.CommandArgument == selectedId || lnkClave2.CommandArgument == selectedId;
                    item.Visible = isSelected;
                }
            }


            rtpCategorias.Visible = true;
            rtpSubCategorias.Visible = false;
            rtpTareas.Visible = false;
            CargarCategoriasPorSeccion(selectedId);
        }

        protected void rptCategorias_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string selectedId = e.CommandArgument.ToString();

            // Ocultar todos los ítems y mostrar solo el seleccionado
            foreach (RepeaterItem item in rtpCategorias.Items)
            {
                LinkButton lnkClave3 = (LinkButton)item.FindControl("lnkClave3");
                LinkButton lnkClave4 = (LinkButton)item.FindControl("lnkClave4");

                if (lnkClave3 != null && lnkClave4 != null)
                {
                    bool isSelected = lnkClave3.CommandArgument == selectedId || lnkClave4.CommandArgument == selectedId;
                    item.Visible = isSelected;
                }
            }

            // Recargar subcategorías correspondientes
            CargarSubcategorias(selectedId);

            // Mostrar el panel de subcategorías
            rtpSubCategorias.Visible = true;
            rtpTareas.Visible = false;
        }

        protected void rptSubCategorias_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string selectedId = e.CommandArgument.ToString();

            // Ocultar todos los ítems y mostrar solo el seleccionado
            foreach (RepeaterItem item in rtpSubCategorias.Items)
            {
                LinkButton lnkClave5 = (LinkButton)item.FindControl("lnkClave5");
                LinkButton lnkClave6 = (LinkButton)item.FindControl("lnkClave6");

                if (lnkClave5 != null && lnkClave6 != null)
                {
                    bool isSelected = lnkClave5.CommandArgument == selectedId || lnkClave6.CommandArgument == selectedId;
                    item.Visible = isSelected;
                }

            }

            cargartareas(selectedId);

            // Mostrar el panel de subcategorías
            rtpTareas.Visible = true;
        }

        protected void rptTareas_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AñadirTarea")
            {
                string idTarea = e.CommandArgument.ToString();

                // Obtener datos de la tarea
                var dtTarea = cTar.obtenerTareaPorId(int.Parse(idTarea));


                // Verificar que se obtuvieron los datos de la tarea y que hay al menos una fila
                if (dtTarea != null && dtTarea.Rows.Count > 0)
                {
                    var tarea = dtTarea.Rows[0]; // Obtiene la primera fila

                    string clave = tarea["clave"].ToString();
                    string descripcion = tarea["descripcion"].ToString();
                    // int idCotizacion = int.Parse(lblFolioCotizacion.Text);
                    // int idProyecto = int.Parse(lblIdProyecto.Text);
                    string numeroPartida = Request.QueryString["numeroPartida"];
                    string NombrePartida = Request.QueryString["nombrePartida"];
                    string idCotizacion = Request.QueryString["idCotizacion"];
                    string idProyecto = Request.QueryString["Proyecto"];
                    int IdProyecto = int.Parse(idProyecto);

                    // Insertar en la tabla tareasCotizacion
                    using (SqlConnection conexion = new SqlConnection(CadenaDeConexion))
                    {
                        string query = @"INSERT INTO tareasCotizacion (idCotizacion, idProyecto, idSeccion, idCategoria, idTipo, subcategoria, clave, descripcion, unidad, progreso, NumeroPartida, NombrePartida, cantidad) 
                                 VALUES (@idCotizacion, @idProyecto, @idSeccion, @idCategoria, @idTipo, @subcategoria, @clave, @descripcion, @unidad, @progreso, @NumeroPartida, @NombrePartida, @Cantidad)";

                        using (SqlCommand comando = new SqlCommand(query, conexion))
                        {
                            comando.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                            comando.Parameters.AddWithValue("@idProyecto", IdProyecto);
                            comando.Parameters.AddWithValue("@idSeccion", tarea["idSeccion"]);
                            comando.Parameters.AddWithValue("@idCategoria", tarea["idCategoria"]);
                            comando.Parameters.AddWithValue("@idTipo", tarea["idTipo"]);
                            comando.Parameters.AddWithValue("@subcategoria", tarea["idsubcat"]);
                            comando.Parameters.AddWithValue("@clave", clave);
                            comando.Parameters.AddWithValue("@descripcion", descripcion);
                            comando.Parameters.AddWithValue("@unidad", tarea["unidad"]);
                            comando.Parameters.AddWithValue("@progreso", 0); // Por defecto en 0 o según lo requerido
                            comando.Parameters.AddWithValue("@NumeroPartida", int.Parse(numeroPartida));
                            comando.Parameters.AddWithValue("@NombrePartida", NombrePartida);
                            comando.Parameters.AddWithValue("@Cantidad", 1);

                            conexion.Open();
                            comando.ExecuteNonQuery();
                        }
                    }

                    pnlAgNuevo.Visible = false;
                    pnlAgregar.Visible = false;
                    llenarDetalles();
                }
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            pnlAgregar.Visible = true;
            pnlAgNuevo.Visible = false;
            rtpCategorias.Visible = false;
            rtpSubCategorias.Visible = false;
            rtpTareas.Visible = false;
            rptSecciones.Visible = true;
            CargarSecciones();
        }

        protected void btnAgregarNuevo_Click(object sender, EventArgs e)
        {
            pnlAgNuevo.Visible = true;
            pnlAgregar.Visible = false;
            rptSecciones.Visible = true;
            rtpTareas.Visible = false;

            cTar = new cTarea();

            // Usar el nuevo método en lugar del anterior
            string folioGenerado = cTar.GetNextClaveFromFolios();

            // Verificar si hubo error
            if (folioGenerado.StartsWith("ERROR:"))
            {
                // Mostrar mensaje de error al usuario
                ClientScript.RegisterStartupScript(this.GetType(), "alert",
                    $"alert('{folioGenerado}');", true);
                txtClave.Text = "";
            }
            else
            {
                txtClave.Text = folioGenerado;
            }
        }

        protected void btnTerminartarea_Click(object sender, EventArgs e)
        {

        }

        private void llenarDetalles()
        {
            string idCotizacion = Request.QueryString["idCotizacion"];
            string partida = Request.QueryString["numeropartida"];
            lvTareasCotizacion.DataSource = cTar.ObtenerTareasPorPartida(int.Parse(idCotizacion), int.Parse(partida));
            lvTareasCotizacion.DataBind();
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string clave = txtBuscarClave.Text.Trim();
            string descripcion = txtBuscarDescripcion.Text.Trim();

            // Llama al método para cargar las tareas filtradas
            CargarTareasFiltradas(clave, descripcion);
            rtpTareas.Visible = false;
            rtpSubCategorias.Visible = false;
            rtpCategorias.Visible = false;
            rptSecciones.Visible = false;
            rtpTareas.Visible = true;
            txtBuscarClave.Text = "";
            txtBuscarDescripcion.Text = "";
        }

        private void CargarTareasFiltradas(string clave, string descripcion)
        {
            DataTable dtTareas = cTar.BuscarTareas(clave, descripcion);
            rtpTareas.DataSource = dtTareas;
            rtpTareas.DataBind();
        }


        protected void lvTareasCotizacion_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            cTPU tpu = new cTPU();
            try
            {
                string[] arr;
                arr = e.CommandArgument.ToString().Split('ˇ');
                if (e.CommandName.Equals("materiales"))
                {
                    // Obtén el idTareaCotizacion desde CommandArgument
                    string idTareaCotizacion = arr[0];

                    // Obtén los valores de los QueryString actuales de la página
                    string idCotizacion = Request.QueryString["idCotizacion"];
                    string numeroPartida = Request.QueryString["numeroPartida"];
                    string proyecto = Request.QueryString["Proyecto"];
                    string folio = Request.QueryString["folio"];
                    string nombrepartida = Request.QueryString["nombrePartida"];
                    string nombretarea = arr[1];
                    string CantidadTarea = arr[2];

                    Session["NombreTarea"] = nombretarea;

                    // Construye la URL
                    string url = $"TpuTarea.aspx?idTareaCotizacion={idTareaCotizacion}&idCotizacion={idCotizacion}&numeroPartida={numeroPartida}&Proyecto={proyecto}&Folio={folio}&NombrePartida={nombrepartida}&CTarea={CantidadTarea}";


                    Response.Redirect(url);
                }
                if (e.CommandName.Equals("eliminar"))
                {
                    // Obtén el idTareaCotizacion desde CommandArgument
                    string idTareaCotizacion = e.CommandArgument.ToString();

                    // Llama a la función EliminarTarea en la clase cTPU
                    bool resultado = tpu.EliminarTarea(idTareaCotizacion);

                    if (resultado)
                    {
                        // Recarga la página para reflejar los cambios
                        Response.Redirect(Request.RawUrl);
                    }
                    else
                    {
                        // Manejo de error en caso de que la eliminación falle
                        throw new Exception("No se pudo eliminar la tarea.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
            }
        }


        protected void btnAgregarTarea_Click(object sender, EventArgs e)
        {
            cTPU tpu = new cTPU();

            // Obtener los valores adicionales
            string clave = txtClave.Text;
            string descripcion = txtDescripcion.Text;
            string unidad = txtUnidad.Text;
            int idProyecto = Convert.ToInt32(Request.QueryString["Proyecto"]);
            string NombrePartida = Request.QueryString["nombrePartida"];
            int NumeroPartida = Convert.ToInt32(Request.QueryString["numeroPartida"]);
            int idCotizacion = Convert.ToInt32(Request.QueryString["idCotizacion"]);

            try
            {
                // Llamar a la función para guardar los datos de la nueva tarea
                tpu.InsertarTareaCompleta(clave, descripcion, unidad);
                tpu.AgregarTarea(idCotizacion, idProyecto, 1, clave, descripcion, NumeroPartida, NombrePartida, unidad);

                // **IMPORTANTE: Actualizar el folioActivo después de insertar la tarea**
                cTar.ActualizarFolioActivo();

                txtUnidad.Text = "";
                txtDescripcion.Text = "";
                txtClave.Text = "";

                llenarDetalles();
            }
            catch (Exception ex)
            {
                // Verifica si el error es debido a la existencia de clave o descripción
                if (ex.Message.Contains("La clave o la descripción ya existe"))
                {
                    // Mostrar una alerta al usuario con el mensaje de error
                    ClientScript.RegisterStartupScript(this.GetType(), "alert",
                        "alert('Error: La clave o la descripcion ya fueron registrados anteriormente. Favor de verificar la seccion Materiales existentes.');", true);
                }
                else
                {
                    // Mostrar el error genérico si ocurre otro tipo de excepción
                    ClientScript.RegisterStartupScript(this.GetType(), "alert",
                        $"alert('Error: {ex.Message}');", true);
                }
            }
        }

        protected void lvTareasCotizacion_DataBound(object sender, EventArgs e)
        {
            cTPU tpu = new cTPU();

            int idCotizacion = Convert.ToInt32(Request.QueryString["idCotizacion"]);
            int Partida = Convert.ToInt32(Request.QueryString["numeroPartida"]);
            decimal totalPrecioUnitario = tpu.ObtenerTotalPrecioUnitario(idCotizacion, Partida);

            // Busca el control lblTotalPrecioUnitario en el pie de página (Footer) del ListView
            Label lblTotal = (Label)lvTareasCotizacion.FindControl("lblTotalPrecioUnitario");
            if (lblTotal != null)
            {
                lblTotal.Text = totalPrecioUnitario.ToString("C"); // Formatea como moneda, por ejemplo
            }
        }

        protected void btnTerminar_Click(object sender, EventArgs e)
        {
            cTPU tpu = new cTPU();

            int idCotizacion = Convert.ToInt32(Request.QueryString["idCotizacion"]);
            int numeroPartida = Convert.ToInt32(Request.QueryString["numeroPartida"]);
            decimal precioUnitario = tpu.ObtenerTotalPrecioUnitario(idCotizacion, numeroPartida);
            tpu.ActualizarSubtotalYTotal(idCotizacion, precioUnitario, numeroPartida);


            try
            {
                string folio = Request.QueryString["folio"];

                // Construye la URL con los parámetros
                string url = $"solicitudesMod.aspx?id={idCotizacion}&folio={folio}";


                Response.Redirect(url);
            }
            catch (Exception ex)
            {
                // Manejo de errores si es necesario
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
        }

        protected void btnRegresar_Click(object sender, EventArgs e) {
            string idSolicitud = Request.QueryString["idCotizacion"];
            string folioSolicitud = Request.QueryString["Folio"];
            string url = $"solicitudesMod.aspx?id={idSolicitud}&folio={folioSolicitud}";
            Response.Redirect(url);
        }

        public static string TruncarDecimales(decimal valor, int decimales) {
            // Truncar sin redondear
            decimal factor = (decimal)Math.Pow(10, decimales);
            decimal truncado = Math.Truncate(valor * factor) / factor;

            // Formatear con ceros finales
            return truncado.ToString($"F{decimales}", CultureInfo.InvariantCulture);
        }
    }
}