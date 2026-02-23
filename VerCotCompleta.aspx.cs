using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class VerCotCompleta : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Obtener los valores de la URL
                string idTareaCotizacion = Request.QueryString["idTareaCotizacion"];
                string idCotizacion = Request.QueryString["idCotizacion"];
                string numeroPartida = Request.QueryString["numeroPartida"];
                string proyecto = Request.QueryString["Proyecto"];
                string nombrepartida = Request.QueryString["nombrePartida"];
                // Recupera 'NombreTarea' desde la sesión
                string nombreTarea = Session["NombreTarea"] as string;

                // Asignar los valores a los HiddenField
                hfIdTarea.Value = idTareaCotizacion ?? string.Empty;
                hfIdCotizacion.Value = idCotizacion ?? string.Empty;
                hfNumPartida.Value = numeroPartida ?? string.Empty;
                hfIdProyecto.Value = proyecto ?? string.Empty;
                CargarMateriales();
                CargarPrecios(Convert.ToInt32(idTareaCotizacion), Convert.ToInt32(idCotizacion));
                ddlFamiliaCostos.Text = "";
                ddlFamiliaCostos2.Text = "";
                ddlFamiliaCostos3.Text = "";
                lblTarea.Text = nombreTarea;
                lblCantidadtarea.Text = Request.QueryString["CTarea"];
            }
            else
            {
                // Tomar el valor de cantidad desde txtCantidad y asignarlo a hfICantidad antes de guardar
                hfICantidad.Value = txtCantidad.Text;

            }
        }

        protected void CargarPrecios(int idTarea, int idCotizacion)
        {
            cTPU tpu = new cTPU();
            tpu.ObtenerPreciosYcantidad(idTarea, idCotizacion);

            lblIndirectos.Text = tpu.TotalIndirectos.ToString("C2");
            lblUtilidad.Text = tpu.TotalUtilidad.ToString("C2");
            lblprecioUnitario.Text = tpu.PrecioUnitario.ToString("C2");
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarDatos();
        }

        protected void btnDatosTarea_Click(object sender, EventArgs e)
        {
            cTPU tpu = new cTPU();
            int TareaCotizacion = Convert.ToInt32(Request.QueryString["idTareaCotizacion"]);
            string NombreN = lblTarea.Text;
            decimal Cantidad = Convert.ToDecimal(lblCantidadtarea.Text);

            tpu.ActualizarNombreYCantidad(TareaCotizacion, NombreN, Cantidad);

        }


        private void GuardarDatos()
        {
            try
            {
                int Cotizacion = Convert.ToInt32(Request.QueryString["idCotizacion"]);
                int idTarea = Convert.ToInt32(Request.QueryString["idTareaCotizacion"]);
                int idMaterial = string.IsNullOrEmpty(hfIdMaterial.Value) ? 0 : Convert.ToInt32(hfIdMaterial.Value);
                string Unidad = hfDUnidad.Value;
                int proyecto = Convert.ToInt32(Request.QueryString["Proyecto"]);
                int Partida = Convert.ToInt32(Request.QueryString["numeroPartida"]);
                string descripcionMaterial = hfDMaterial.Value;
                string familiaCosto = ddlFamiliaCostos.Text;
                float cantidad = string.IsNullOrEmpty(hfICantidad.Value) ? 1 : Convert.ToSingle(hfICantidad.Value);
                float precio = string.IsNullOrEmpty(hfIPrecio.Value) ? 0 : Convert.ToSingle(hfIPrecio.Value);


                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO DetallesTarea (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, NumeroPartida, DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus) 
                             VALUES (@Cotizacion, @idTarea, @idMat, @Unidad, @proyecto, @NumeroPartida, @DescripcionMat, @familiacosto, @precio, @cantidad, @Estatus)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@Cotizacion", Cotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idMat", idMaterial);
                        cmd.Parameters.AddWithValue("@Unidad", Unidad);
                        cmd.Parameters.AddWithValue("@proyecto", proyecto);
                        cmd.Parameters.AddWithValue("@NumeroPartida", Partida);
                        cmd.Parameters.AddWithValue("@DescripcionMat", descripcionMaterial);
                        cmd.Parameters.AddWithValue("@familiacosto", familiaCosto);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@Estatus", "Pendiente");

                        cmd.ExecuteNonQuery();
                        CargarMateriales();

                    }
                }
            }
            catch (Exception ex)
            {
                // Mostrar error (puedes también loguear el error o mostrar un mensaje al usuario)
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }

            txtCantidad.Text = "";
            txtCodigo.Text = "";
        }


        private void CargarMateriales()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT 
                                    IdDetalleTarea,
                                    FamiliaMaterial, 
                                    DescripcionMaterial, 
                                    UnidadMaterial, 
                                    Cantidad, 
                                    PrecioUnitario, 
                                    (Cantidad * PrecioUnitario) AS PrecioTotal,
                                    SUM(Cantidad * PrecioUnitario) OVER (PARTITION BY FamiliaMaterial) AS TotalPorFamilia,
                                    SUM(Cantidad * PrecioUnitario) OVER () AS PrecioTPU
                                FROM 
                                    DetallesTarea
                                WHERE 
                                    IdTarea = @idTarea 
                                    AND IdCotizacion = @idCotizacion
                                ORDER BY 
                                    CASE 
                                        WHEN FamiliaMaterial = 'materiales' THEN 1
                                        WHEN FamiliaMaterial = 'comidas y hospedaje' THEN 2
                                        WHEN FamiliaMaterial = 'renta de maquinaria' THEN 3
                                        WHEN FamiliaMaterial = 'Mano de obra' THEN 4
                                        ELSE 5
                                    END";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idTarea", Request.QueryString["idTareaCotizacion"]);
                    cmd.Parameters.AddWithValue("@idCotizacion", Request.QueryString["idCotizacion"]);

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var listaFamilias = new List<dynamic>();
                        float precioUnitarioGeneral = 0; // Variable para almacenar el total general de todos los materiales

                        while (reader.Read())
                        {
                            var familiaMaterial = reader["FamiliaMaterial"].ToString();
                            var material = new
                            {
                                IdDetalleTarea = reader["IdDetalleTarea"],
                                DescripcionMaterial = reader["DescripcionMaterial"].ToString(),
                                UnidadMaterial = reader["UnidadMaterial"].ToString(),
                                Cantidad = Convert.ToSingle(reader["Cantidad"]),
                                PrecioUnitario = Convert.ToSingle(reader["PrecioUnitario"]),
                                PrecioTotal = Convert.ToSingle(reader["PrecioTotal"])
                            };

                            // Revisar si esta familia ya existe en la lista
                            var familia = listaFamilias.FirstOrDefault(f => f.FamiliaMaterial == familiaMaterial);
                            if (familia == null)
                            {
                                // Si no existe, agregarla con la suma total por familia y el total general
                                listaFamilias.Add(new
                                {
                                    FamiliaMaterial = familiaMaterial,
                                    TotalPorFamilia = Convert.ToSingle(reader["TotalPorFamilia"]),
                                    PrecioUnitario = Convert.ToSingle(reader["PrecioUnitario"]), // Total general para el Label
                                    Materiales = new List<dynamic> { material }
                                });
                                precioUnitarioGeneral = Convert.ToSingle(reader["PrecioTPU"]); // Almacenar el total general
                            }
                            else
                            {
                                familia.Materiales.Add(material);
                            }
                        }

                        rptFamiliaCostos.DataSource = listaFamilias;
                        rptFamiliaCostos.DataBind();

                        // Asignar el total general al Label fuera del Repeater
                        lblPrecioTotal.Text = precioUnitarioGeneral.ToString("C2");
                    }
                }
            }
        }




        protected void btnGuardar2_Click(object sender, EventArgs e)
        {
            GuardarDatos2();
        }

        protected void btnGuardar3_Click(object sender, EventArgs e)
        {
            try
            {
                cTPU tpu = new cTPU();
                string descripcion = txtDescripcion.Text;
                string unidad = txtUnidad2.Text;
                string familia = ddlFamiliaCostos3.Text;
                string clave = txtClave.Text;

                // Llamar a la función para insertar el material
                tpu.InsertarMaterial(descripcion, unidad, (float)Convert.ToSingle(txtPrecUnitario.Text), familia, clave);

                // Lógica adicional después de la inserción
                GuardarDatos3(descripcion, unidad, familia, clave, Convert.ToSingle(txtCantidad3.Text), Convert.ToSingle(txtPrecUnitario.Text));
                CargarMateriales();

                // Mostrar alerta de éxito
                ClientScript.RegisterStartupScript(this.GetType(), "InsertSuccess", "alert('Material insertado correctamente.');", true);
            }
            catch (Exception ex)
            {
                // Verificar si el error es porque el material ya existe
                if (ex.Message.Contains("El material con la misma clave ya existe"))
                {
                    ClientScript.RegisterStartupScript(this.GetType(), "MaterialExists", "alert('El material con la clave ingresada ya existe.');", true);
                }
                else
                {
                    // Mostrar un mensaje de error general
                    ClientScript.RegisterStartupScript(this.GetType(), "InsertError", $"alert('Error al guardar el material: {ex.Message}');", true);
                }
            }
            txtDescripcion.Text = "";
            txtUnidad2.Text = "";
            ddlFamiliaCostos3.Text = "";
            txtClave.Text = "";
            txtPrecUnitario.Text = "";
            txtCantidad3.Text = "";
        }



        private void GuardarDatos3(string descripcionMaterial, string Unidad, string familiaCosto, string clave, float cantidad, float precio)
        {
            cTPU tpu = new cTPU();
            try
            {

                int Cotizacion = Convert.ToInt32(Request.QueryString["idCotizacion"]);
                int idTarea = Convert.ToInt32(Request.QueryString["idTareaCotizacion"]);
                int idMaterial = Convert.ToInt32(tpu.GetIdByName(descripcionMaterial));
                int proyecto = Convert.ToInt32(Request.QueryString["Proyecto"]);
                int Partida = Convert.ToInt32(Request.QueryString["numeroPartida"]);

                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO DetallesTarea (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, NumeroPartida, DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus) 
                             VALUES (@Cotizacion, @idTarea, @idMat, @Unidad, @proyecto, @NumeroPartida, @DescripcionMat, @familiacosto, @precio, @cantidad, @Estatus)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Cotizacion", Cotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idMat", idMaterial);
                        cmd.Parameters.AddWithValue("@Unidad", Unidad);
                        cmd.Parameters.AddWithValue("@proyecto", proyecto);
                        cmd.Parameters.AddWithValue("@NumeroPartida", Partida);
                        cmd.Parameters.AddWithValue("@DescripcionMat", descripcionMaterial);
                        cmd.Parameters.AddWithValue("@familiacosto", familiaCosto);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@Estatus", "Pendiente");

                        cmd.ExecuteNonQuery();
                        CargarMateriales();  // Cargar los materiales para que se muestren en la tabla
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }

        }

        private void GuardarDatosCompras()
        {

        }

        private void GuardarDatos2()
        {
            try
            {
                int Cotizacion = Convert.ToInt32(Request.QueryString["idCotizacion"]);
                int idTarea = Convert.ToInt32(Request.QueryString["idTareaCotizacion"]);
                int idMaterial = string.IsNullOrEmpty(hfIdMaterial.Value) ? 0 : Convert.ToInt32(hfIdMaterial.Value);
                string Unidad = txtUnidad.Text;
                int proyecto = Convert.ToInt32(Request.QueryString["Proyecto"]);
                int Partida = Convert.ToInt32(Request.QueryString["numeroPartida"]);
                string descripcionMaterial = txtCodigo2.Text; // Usar el valor de la caja de texto para la descripción
                string familiaCosto = ddlFamiliaCostos2.Text; // Usar el valor de la caja de texto para familia de costos
                float cantidad = string.IsNullOrEmpty(txtCantidad2.Text) ? 1 : Convert.ToSingle(txtCantidad2.Text);
                float precio = string.IsNullOrEmpty(txtPrecio.Text) ? 0 : Convert.ToSingle(txtPrecio.Text);

                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"INSERT INTO DetallesTarea (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, NumeroPartida, DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus) 
                             VALUES (@Cotizacion, @idTarea, @idMat, @Unidad, @proyecto, @NumeroPartida, @DescripcionMat, @familiacosto, @precio, @cantidad, @Estatus)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Cotizacion", Cotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idMat", idMaterial);
                        cmd.Parameters.AddWithValue("@Unidad", Unidad);
                        cmd.Parameters.AddWithValue("@proyecto", proyecto);
                        cmd.Parameters.AddWithValue("@NumeroPartida", Partida);
                        cmd.Parameters.AddWithValue("@DescripcionMat", descripcionMaterial);
                        cmd.Parameters.AddWithValue("@familiacosto", familiaCosto);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@Estatus", "Pendiente");

                        cmd.ExecuteNonQuery();
                        CargarMateriales();  // Cargar los materiales para que se muestren en la tabla
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }
        }


        protected void btnTerminar_Click(object sender, EventArgs e)
        {
            // Validación: Verificar si el campo txtCantidadtarea está vacío
            if (string.IsNullOrWhiteSpace(lblCantidadtarea.Text))
            {
                // Opcional: Mostrar un mensaje de error
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Por favor, ingrese un valor en el campo Cantidad.');", true);
                return; // Detener la ejecución del método
            }

            // Validación: Comprobar si es un número válido (entero o decimal)
            if (!decimal.TryParse(lblCantidadtarea.Text, out decimal cantidad) || cantidad <= 0)
            {
                // Opcional: Mostrar un mensaje de error
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Ingrese un valor numérico válido en el campo Cantidad.');", true);
                return; // Detener la ejecución del método
            }

            // Si pasa las validaciones, proceder con el guardado
            guardarprecio();

            try
            {
                string idTarea = Request.QueryString["idTareaCotizacion"];
                string idCotizacion = Request.QueryString["idCotizacion"];
                string numeroPartida = Request.QueryString["numeroPartida"];
                string proyecto = Request.QueryString["Proyecto"];
                string folio = Request.QueryString["folio"];
                string nombrepartida = Request.QueryString["nombrePartida"];

                // Construye la URL con los parámetros
                string url = $"DetallesPartida.aspx?&idCotizacion={idCotizacion}&numeroPartida={numeroPartida}&Proyecto={proyecto}&Folio={folio}&NombrePartida={nombrepartida}&idTareaCotizacion={idTarea}";

                Response.Redirect(url);
            }
            catch (Exception ex)
            {
                // Manejo de errores si es necesario
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
        }


        protected void guardarprecio()
        {
            try
            {
                // Obtener el valor de lblPrecioTotal y convertirlo a decimal
                decimal precioTotal = 0;
                decimal TotalIndirectos = 0;
                decimal TotalUtilidad = 0;
                decimal Cantidad = Convert.ToDecimal(lblCantidadtarea.Text);
                if (!string.IsNullOrEmpty(lblPrecioTotal.Text))
                {
                    precioTotal = decimal.Parse(lblprecioUnitario.Text, System.Globalization.NumberStyles.Currency);
                    TotalIndirectos = decimal.Parse(lblIndirectos.Text, System.Globalization.NumberStyles.Currency);
                    TotalUtilidad = decimal.Parse(lblUtilidad.Text, System.Globalization.NumberStyles.Currency);
                }

                int idTarea = Convert.ToInt32(Request.QueryString["idTareaCotizacion"]);
                int idCotizacion = Convert.ToInt32(Request.QueryString["idCotizacion"]);
                int proyecto = Convert.ToInt32(Request.QueryString["Proyecto"]);
                int numeroPartida = Convert.ToInt32(Request.QueryString["numeroPartida"]);
                decimal TotalTarea = Cantidad * precioTotal;

                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Consulta SQL para actualizar el precio unitario
                    string query = @"UPDATE tareasCotizacion 
                             SET PrecioUnitario = @precioTotal, TotalIndirectos = @TotalIndirectos, TotalUtilidad = @TotalUtilidad, TotalTarea = @cantidad
                             WHERE idTareaCotizacion = @idTarea 
                             AND idCotizacion = @idCotizacion 
                             AND idProyecto = @proyecto 
                             AND NumeroPartida = @numeroPartida";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@precioTotal", precioTotal);
                        cmd.Parameters.AddWithValue("@TotalIndirectos", TotalIndirectos);
                        cmd.Parameters.AddWithValue("@TotalUtilidad", TotalUtilidad);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@proyecto", proyecto);
                        cmd.Parameters.AddWithValue("@numeroPartida", numeroPartida);
                        cmd.Parameters.AddWithValue("@cantidad", TotalTarea);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores, puedes mostrar un mensaje al usuario o registrar el error
                Response.Write("<script>alert('Error al guardar el precio: " + ex.Message + "');</script>");
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            pnlAgregar.Visible = true;
            pnlObra.Visible = false;
            pnlAdMatNuevo.Visible = false;
        }

        protected void btnNuevoMat_Click(object sender, EventArgs e)
        {
            pnlAdMatNuevo.Visible = true;
            pnlObra.Visible = false;
            pnlAgregar.Visible = false;
        }

        protected void btnObras_CLick(object sender, EventArgs e)
        {
            pnlObra.Visible = true;
            pnlAgregar.Visible = false;
            pnlAdMatNuevo.Visible = false;
        }

        protected void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Limpiar el texto del Label
                string textoCostoDirecto = lblPrecioTotal.Text.Replace("$", "").Replace(",", "").Trim();

                // Intentar convertir a decimal
                if (!decimal.TryParse(textoCostoDirecto, out decimal costoDirecto))
                {
                    throw new FormatException("El formato del Costo Directo no es válido.");
                }

                // Obtener los valores directamente de los TextBox
                int indirectoOficina = int.Parse(txtIndOficina.Text); // Valor entero ingresado por el usuario
                int indirectoCampo = int.Parse(txtIndCampo.Text);    // Valor entero ingresado por el usuario
                int utilidad = int.Parse(txtUtilidad.Text);          // Valor entero ingresado por el usuario

                // Convertir valores de oficina, campo y utilidad a porcentaje
                decimal porcentajeOficina = indirectoOficina / 100m;
                decimal porcentajeCampo = indirectoCampo / 100m;
                decimal porcentajeUtilidad = utilidad / 100m;

                // Crear una instancia de la clase cTPU
                cTPU tpu = new cTPU();

                // Calcular el precio unitario
                decimal precioUnitario = tpu.CalcularPrecioUnitario(porcentajeOficina, porcentajeCampo, porcentajeUtilidad, costoDirecto);

                // Calcular el costo unitario
                decimal total1 = porcentajeOficina * costoDirecto;
                decimal total2 = porcentajeCampo * costoDirecto;
                decimal totales = total1 + total2;
                decimal costoTotal = total1 + total2 + costoDirecto;
                decimal costoUnitario = costoTotal * porcentajeUtilidad;

                // Mostrar los resultados en las etiquetas correspondientes
                lblIndirectos.Text = totales.ToString("C2"); // Mostrar el costo unitario
                lblIndOfi.Text = total1.ToString("C2");
                lblIndCamp.Text = total2.ToString("C2");
                lblUtilidad.Text = costoUnitario.ToString("C2");
                lblprecioUnitario.Text = precioUnitario.ToString("C2"); // Mostrar el precio unitario
            }
            catch (Exception ex)
            {
                lblprecioUnitario.Text = "Error en el cálculo: " + ex.Message;
            }

        }

        protected void rptMateriales_ItemCommand(object sender, RepeaterCommandEventArgs e)
        {
            cTPU tpu = new cTPU();
            try
            {
                if (e.CommandName.Equals("eliminar"))
                {
                    // Obtén el idDetalleTarea desde CommandArgument
                    string idDetalleTarea = e.CommandArgument.ToString();

                    // Llama a la función EliminarTarea en la clase cTPU
                    tpu.EliminarDetalleTarea(Convert.ToInt32(idDetalleTarea));
                }

                string currentUrl = HttpContext.Current.Request.Url.AbsoluteUri;

                Response.Redirect(currentUrl);
            }
            catch (Exception ex)
            {
                // Manejo de excepciones (puedes registrar el error en un log o mostrar un mensaje)
                Console.WriteLine($"Error: {ex.Message}");
            }
        }


    }
}