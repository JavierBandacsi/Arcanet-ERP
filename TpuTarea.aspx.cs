using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Media.Media3D;
using static despacho.TpuTarea;

public class Material {
    public string idmat { get; set; }
    public string Descripcionmat { get; set; }
    public string unidadmat { get; set; }
    public decimal costoumat { get; set; }
}

namespace despacho {
    public partial class TpuTarea : System.Web.UI.Page {
        cTPU tpu;
        cTarea cTar;
        
        protected void Page_Load(object sender, EventArgs e) {
            if (!IsPostBack) {
                // Validar que los parámetros necesarios están presentes en la URL
                string idTareaCotizacion = Request.QueryString["idTareaCotizacion"];
                string idCotizacion = Request.QueryString["idCotizacion"];
                string numeroPartida = Request.QueryString["numeroPartida"];
                string proyecto = Request.QueryString["Proyecto"];
                string nombrepartida = Request.QueryString["NombrePartida"];
                string nombreTarea = Session["NombreTarea"] as string;

                if (string.IsNullOrEmpty(idTareaCotizacion) || string.IsNullOrEmpty(idCotizacion) ||
                    string.IsNullOrEmpty(numeroPartida) || string.IsNullOrEmpty(proyecto)) {
                    Response.Write("<script>alert('Faltan parámetros en la URL.');</script>");
                    return;
                }

                // Asignar valores a los HiddenField
                hfIdTarea.Value = idTareaCotizacion;
                hfIdCotizacion.Value = idCotizacion;
                hfNumPartida.Value = numeroPartida;
                hfIdProyecto.Value = proyecto;

                // Asignar NombreTarea si está disponible
                txtTarea.Text = !string.IsNullOrEmpty(nombreTarea) ? nombreTarea : "Tarea no definida";
                int TareaCotizacion = Convert.ToInt32(Request.QueryString["idTareaCotizacion"]);


                //Buscar cantidad en base de datos para asignarla al txtCantidad
                tpu = new cTPU();
                tpu.Id = TareaCotizacion;
                string cantidad;

                if (String.IsNullOrEmpty(tpu.ObtenerCantidadTpu().ToString())) {
                    cantidad = "1";
                }
                else {
                    cantidad = tpu.ObtenerCantidadTpu().ToString();
                }

                txtCantidadtarea.Text = cantidad;

                //Asignar valor de precio unitario de comida y hospedaje
                txtPrecioUComida.Text = "100";
                txtPrecioUHospedaje.Text = "333.33";

                //Ingresar porcentaje de indirecto
                cTar = new cTarea();
                DataTable dtTareaCotizacion = cTar.ObtenerTareasPorId(int.Parse(Request.QueryString["idTareaCotizacion"].ToString()));
                if(String.Equals(dtTareaCotizacion.Rows[0]["PorcentajeIndirectos"].ToString(), "0.00")) {
                    indirectosPorcentaje.Text = "0.00";
                }
                else {
                    indirectosPorcentaje.Text = dtTareaCotizacion.Rows[0]["PorcentajeIndirectos"].ToString();
                }
                

                try {
                    
                    CargarMaquinaria();
                }
                catch (Exception ex) {
                    // Log de errores para depuración
                    System.IO.File.AppendAllText(@"C:\inetpub\logs\error-log.txt", $"Error en Page_Load: {ex.Message}\n{ex.StackTrace}\n");
                    Response.Write("<script>alert('Error al cargar datos. Consulte al administrador.');</script>");
                }
            }
        }




        protected void btnDatosTarea_Click(object sender, EventArgs e) {
            tpu = new cTPU();
            int TareaCotizacion = Convert.ToInt32(Request.QueryString["idTareaCotizacion"]);
            string NombreN = txtTarea.Text;
            decimal Cantidad = Convert.ToDecimal(txtCantidadtarea.Text);

            tpu.ActualizarNombreYCantidad(TareaCotizacion, NombreN, Cantidad);

        }

        [WebMethod]
        public static string ActualizarTotalesTareaCotizacion(int idCotizacion, int idTarea, int idProyecto, decimal indirectosPorcentaje, int NumeroPartida) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    // 1. Obtener los totales de DetallesTarea
                    string queryDetalles = @"
                SELECT 
                    SUM(CASE WHEN FamiliaMaterial IN ('Material') THEN PrecioUnitario * Cantidad ELSE 0 END) AS TotalMateriales,
                    SUM(CASE WHEN FamiliaMaterial IN ('Viáticos') THEN PrecioUnitario * Cantidad ELSE 0 END) AS TotalViaticos,
                    SUM(CASE WHEN FamiliaMaterial IN ('Maquinaria', 'Renta de maquinaria') THEN PrecioUnitario * Cantidad ELSE 0 END) AS TotalMaquinaria
                FROM DetallesTarea
                WHERE IdCotizacion = @idCotizacion AND IdTarea = @idTarea AND IdProyecto = @idProyecto";

                    decimal totalMateriales = 0, totalViaticos = 0, totalMaquinaria = 0;

                    using (SqlCommand cmd = new SqlCommand(queryDetalles, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                totalMateriales = reader["TotalMateriales"] != DBNull.Value ? Convert.ToDecimal(reader["TotalMateriales"]) : 0;
                                totalViaticos = reader["TotalViaticos"] != DBNull.Value ? Convert.ToDecimal(reader["TotalViaticos"]) : 0;
                                totalMaquinaria = reader["TotalMaquinaria"] != DBNull.Value ? Convert.ToDecimal(reader["TotalMaquinaria"]) : 0;
                            }
                        }
                    }

                    // 2. Obtener los totales de TotalesConsolidados
                    string queryConsolidados = @"
                SELECT 
                    ISNULL(SUM(TotalManoDeObra), 0) AS TotalManoDeObra,
                    ISNULL(SUM(TotalGastosAdicionales), 0) AS TotalGastosAdicionales
                FROM TotalesConsolidados
                WHERE IdCotizacion = @idCotizacion AND IdTarea = @idTarea AND IdProyecto = @idProyecto";

                    decimal totalManoDeObra = 0, totalGastosAdicionales = 0;

                    using (SqlCommand cmd = new SqlCommand(queryConsolidados, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                totalManoDeObra = reader["TotalManoDeObra"] != DBNull.Value ? Convert.ToDecimal(reader["TotalManoDeObra"]) : 0;
                                totalGastosAdicionales = reader["TotalGastosAdicionales"] != DBNull.Value ? Convert.ToDecimal(reader["TotalGastosAdicionales"]) : 0;
                            }
                        }
                    }

                    // 3. Calcular los totales
                    decimal sumaTotalBase = totalMateriales + totalViaticos + totalMaquinaria + totalManoDeObra + totalGastosAdicionales;
                    //sumaTotalBase = Math.Round(sumaTotalBase, 2, MidpointRounding.AwayFromZero);
                    decimal totalIndirectos = sumaTotalBase * (indirectosPorcentaje / 100);
                    //totalIndirectos = Math.Round(totalIndirectos, 2, MidpointRounding.AwayFromZero);
                    decimal totalGeneral = sumaTotalBase + totalIndirectos;

                    // 4. Actualizar en tareasCotizacion
                    string queryInsertUpdate = @"
                IF EXISTS (SELECT 1 FROM tareasCotizacion WHERE idCotizacion = @idCotizacion AND idTareaCotizacion = @idTarea AND idProyecto = @idProyecto)
                BEGIN
                    UPDATE tareasCotizacion
                    SET 
                        PrecioUnitario = @totalGeneral,
                        TotalIndirectos = @totalIndirectos,
                        TotalUtilidad = @totalIndirectos,
                        TotalTarea = @totalGeneral * cantidad,
                        PorcentajeIndirectos = @PorcentajeIndirectos
                    WHERE idCotizacion = @idCotizacion AND idTareaCotizacion = @idTarea AND idProyecto = @idProyecto
                END
                ELSE
                BEGIN
                    INSERT INTO tareasCotizacion (idCotizacion, idTareaCotizacion, idProyecto, PrecioUnitario, TotalIndirectos, TotalUtilidad, TotalTarea, PorcentajeIndirectos)
                    VALUES (@idCotizacion, @idTarea, @idProyecto, @totalGeneral, @totalIndirectos, @totalIndirectos, @totalGeneral, @PorcentajeIndirectos)
                END";

                    using (SqlCommand cmd = new SqlCommand(queryInsertUpdate, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);
                        cmd.Parameters.AddWithValue("@totalGeneral", totalGeneral);
                        cmd.Parameters.AddWithValue("@totalIndirectos", totalIndirectos);
                        cmd.Parameters.AddWithValue("@PorcentajeIndirectos", indirectosPorcentaje);

                        cmd.ExecuteNonQuery();
                    }

                    cTPU tpu = new cTPU();
                    tpu.IdCotizacion = idCotizacion;
                    tpu.NumeroPartida = NumeroPartida;
                    decimal SubTotal = tpu.ObtenerSubTotalTareas();
                    cDetallesSolicitud partida = new cDetallesSolicitud() {
                        NumeroPartida = NumeroPartida,
                        subtotal = SubTotal.ToString()
                    };
                    partida.ActualizarTotal();

                    // Retornar los valores calculados
                    return JsonConvert.SerializeObject(new {
                        success = true,
                        totalGeneral,
                        totalIndirectos,
                        totalUtilidad = totalIndirectos,
                        sumaTotalBase,
                        totalMateriales,
                        totalViaticos,
                        totalMaquinaria,
                        totalManoDeObra,
                        totalGastosAdicionales
                    });
                }
            }
            catch (Exception ex) {
                return JsonConvert.SerializeObject(new { success = false, message = ex.Message });
            }
        }



        [WebMethod]
        public static string ObtenerTotalesTareaCotizacion(int idCotizacion, int idTarea, int idProyecto) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    // 1. Obtener los totales por FamiliaMaterial desde DetallesTarea
                    string queryDetalles = @"
                SELECT 
                    CASE 
                        WHEN FamiliaMaterial IN ('Renta de maquinaria', 'Maquinaria') THEN 'Maquinaria'
                        ELSE FamiliaMaterial
                    END AS FamiliaMaterial,
                    SUM(PrecioUnitario * Cantidad) AS Total
                FROM DetallesTarea
                WHERE IdCotizacion = @idCotizacion AND IdTarea = @idTarea AND IdProyecto = @idProyecto
                GROUP BY 
                    CASE 
                        WHEN FamiliaMaterial IN ('Renta de maquinaria', 'Maquinaria') THEN 'Maquinaria'
                        ELSE FamiliaMaterial
                    END";

                    Dictionary<string, decimal> totalesPorFamilia = new Dictionary<string, decimal> {
                { "Mano de Obra", 0 },
                { "Viáticos", 0 },
                { "Maquinaria", 0 },
                { "Material", 0 }
            };

                    using (SqlCommand cmd = new SqlCommand(queryDetalles, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            while (reader.Read()) {
                                string familia = reader["FamiliaMaterial"].ToString();
                                decimal total = reader["Total"] != DBNull.Value ? Convert.ToDecimal(reader["Total"]) : 0;

                                if (totalesPorFamilia.ContainsKey(familia)) {
                                    totalesPorFamilia[familia] += total;
                                }
                            }
                        }
                    }

                    // 2. Obtener los gastos adicionales desde TotalesConsolidados
                    string queryConsolidados = @"
                SELECT 
                    ISNULL(SUM(TotalManoDeObra), 0) AS TotalManoDeObra,
                    ISNULL(SUM(TotalGastosAdicionales), 0) AS TotalGastosAdicionales
                FROM TotalesConsolidados
                WHERE IdCotizacion = @idCotizacion AND IdTarea = @idTarea AND IdProyecto = @idProyecto";

                    decimal totalGastosAdicionales = 0;
                    decimal totalManoDeObra = 0;

                    using (SqlCommand cmd = new SqlCommand(queryConsolidados, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                totalManoDeObra = reader["TotalManoDeObra"] != DBNull.Value ? Convert.ToDecimal(reader["TotalManoDeObra"]) : 0;
                                totalGastosAdicionales = reader["TotalGastosAdicionales"] != DBNull.Value ? Convert.ToDecimal(reader["TotalGastosAdicionales"]) : 0;
                            }
                        }
                    }

                    // Sumar gastos adicionales a Mano de Obra
                    totalesPorFamilia["Mano de Obra"] += totalGastosAdicionales;

                    // 3. Obtener el total y porcentaje desde tareasCotizacion
                    string queryTareas = @"
                SELECT 
                    PrecioUnitario AS TotalMateriales,
                    TotalIndirectos,
                    TotalUtilidad,
                    TotalTarea,
                    PorcentajeIndirectos -- Cambiar al nombre correcto de la columna
                FROM tareasCotizacion
                WHERE idCotizacion = @idCotizacion AND idTareaCotizacion = @idTarea AND idProyecto = @idProyecto";

                    decimal totalIndirectos = 0;
                    decimal totalUtilidad = 0;
                    decimal totalGeneral = 0;
                    decimal porcentajeIndirectos = 0;

                    using (SqlCommand cmd = new SqlCommand(queryTareas, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                totalIndirectos = reader["TotalIndirectos"] != DBNull.Value ? Convert.ToDecimal(reader["TotalIndirectos"]) : 0;
                                totalUtilidad = reader["TotalUtilidad"] != DBNull.Value ? Convert.ToDecimal(reader["TotalUtilidad"]) : 0;
                                totalGeneral = reader["TotalTarea"] != DBNull.Value ? Convert.ToDecimal(reader["TotalTarea"]) : 0;
                                porcentajeIndirectos = reader["PorcentajeIndirectos"] != DBNull.Value ? Convert.ToDecimal(reader["PorcentajeIndirectos"]) : 0;
                            }
                        }
                    }

                    // 4. Preparar los datos para retornar
                    return JsonConvert.SerializeObject(new {
                        success = true,
                        materiales = totalesPorFamilia["Material"],
                        manoDeObra = totalesPorFamilia["Mano de Obra"],
                        maquinaria = totalesPorFamilia["Maquinaria"],
                        viaticos = totalesPorFamilia["Viáticos"],
                        totalIndirectos = totalIndirectos,
                        totalUtilidad = totalUtilidad,
                        totalGeneral = totalGeneral,
                        indirectosPorcentaje = porcentajeIndirectos
                    });
                }
            }
            catch (Exception ex) {
                return JsonConvert.SerializeObject(new { success = false, message = ex.Message });
            }
        }



        [WebMethod]
        public static object ActualizarCantidadMaterialMaquinaria(int idDetalleTarea, decimal cantidad) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string query = @"UPDATE DetallesTarea
                 SET Cantidad = @cantidad
                 WHERE IdDetalleTarea = @idDetalleTarea";


                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@idDetalleTarea", idDetalleTarea);
                        cmd.Parameters.AddWithValue("@cantidad", cantidad);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0) {
                            return new { success = true };
                        }
                        else {
                            return new { success = false, message = "No se encontró el registro." };
                        }
                    }
                }
            }
            catch (Exception ex) {
                return new { success = false, message = "Error: " + ex.Message };
            }
        }

        [WebMethod]
        public static object ActualizarPrecioUnitarioMaterialMaquinaria(int idDetalleTarea, decimal precio) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string query = @"UPDATE DetallesTarea
                 SET PrecioUnitario = @precioU
                 WHERE IdDetalleTarea = @idDetalleTarea";


                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@idDetalleTarea", idDetalleTarea);
                        cmd.Parameters.AddWithValue("@precioU", precio);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0) {
                            return new { success = true };
                        }
                        else {
                            return new { success = false, message = "No se encontró el registro." };
                        }
                    }
                }
            }
            catch (Exception ex) {
                return new { success = false, message = "Error: " + ex.Message };
            }
        }

        [WebMethod]
        public static string GuardarMaquinariaNueva(string familia, string unidad, decimal precioUnitario, decimal cantidad, string descripcion, int idTareaCotizacion, int idCotizacion, int numeroPartida, int proyecto) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                string claveGenerada;
                cMaterial materialCompras;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    // Generar una clave única
                    string claveQuery = @"SELECT ISNULL(MAX(IdMaterial), 0) + 1 AS Clave FROM DetallesTarea";
                    using (SqlCommand claveCmd = new SqlCommand(claveQuery, conn)) {
                        claveGenerada = claveCmd.ExecuteScalar().ToString();
                    }

                    //Generar objeto tipo material
                    materialCompras = new cMaterial() {
                        Clave = claveGenerada,
                        Familia = familia,
                        UnidadMat = unidad,
                        DescripcionMat = descripcion,
                        CostoUMat = precioUnitario,
                        IdMoneda = 1,
                        MonedaMat = "MXP",
                        Estatus = "Vigente"
                    };

                    // Insertar la maquinaria en la base de datos
                    string query = @"
            INSERT INTO DetallesTarea 
            (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, NumeroPartida, 
             DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus) 
            VALUES 
            (@IdCotizacion, @IdTareaCotizacion, @Clave, @Unidad, @Proyecto, @NumeroPartida, 
             @Descripcion, 'Maquinaria', @PrecioUnitario, @Cantidad, 'Pendiente')";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@Clave", claveGenerada);
                        cmd.Parameters.AddWithValue("@Unidad", unidad);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", precioUnitario);
                        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                        cmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                        cmd.Parameters.AddWithValue("@Proyecto", proyecto);

                        cmd.ExecuteNonQuery();
                    }
                }

                if (GuardarMaterialCompras(materialCompras)) {
                    return "Material guardado exitosamente con clave: " + claveGenerada;
                }
                else {
                    return "Error al guardar material en compras";
                }
            }
            catch (Exception ex) {
                return "Error: " + ex.Message;
            }
        }


        [WebMethod]
        public static List<dynamic> ObtenerManoDeObraAgregada(int idTareaCotizacion, int idCotizacion) {
            List<dynamic> manoDeObra = new List<dynamic>();

            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString)) {
                conn.Open();

                string query = @"
            SELECT IdDetalleTarea, DescripcionMaterial AS Descripcion, UnidadMaterial AS Unidad, PrecioUnitario AS CostoUnitario
            FROM DetallesTarea
            WHERE IdTarea = @IdTareaCotizacion
              AND IdCotizacion = @IdCotizacion
              AND FamiliaMaterial = 'Mano de Obra'";

                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                    cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);

                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        while (reader.Read()) {
                            manoDeObra.Add(new {
                                IdDetalleTarea = reader["IdDetalleTarea"],
                                Descripcion = reader["Descripcion"].ToString(),
                                Unidad = reader["Unidad"].ToString(),
                                CostoUnitario = Convert.ToDecimal(reader["CostoUnitario"])
                            });
                        }
                    }
                }
            }

            return manoDeObra;
        }




        [System.Web.Services.WebMethod]
        public static string GuardarMaterialNuevo(string familia, string unidad, decimal precioUnitario, decimal cantidad, string descripcion, int idTareaCotizacion, int idCotizacion, int numeroPartida, int proyecto) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                string claveGenerada;
                cMaterial materialCompras;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    // Generar una clave única
                    string claveQuery = @"SELECT ISNULL(MAX(IdMaterial), 0) + 1 AS Clave FROM DetallesTarea";
                    using (SqlCommand claveCmd = new SqlCommand(claveQuery, conn)) {
                        claveGenerada = claveCmd.ExecuteScalar().ToString();
                    }

                    //Generar objeto tipo material
                    materialCompras = new cMaterial(){
                        Clave = claveGenerada,
                        Familia = familia,
                        UnidadMat = unidad,
                        DescripcionMat = descripcion,
                        CostoUMat = precioUnitario,
                        IdMoneda = 1,
                        MonedaMat = "MXP",
                        Estatus = "Vigente"                        
                    };

                    // Insertar el material en la base de datos
                    string query = @"
                INSERT INTO DetallesTarea 
                (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, NumeroPartida, 
                 DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus) 
                VALUES 
                (@IdCotizacion, @IdTareaCotizacion, @Clave, @Unidad, @Proyecto, @NumeroPartida, 
                 @Descripcion, @Familia, @PrecioUnitario, @Cantidad, 'Pendiente')";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@Clave", claveGenerada);
                        cmd.Parameters.AddWithValue("@Familia", familia);
                        cmd.Parameters.AddWithValue("@Unidad", unidad);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", precioUnitario);
                        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                        cmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                        cmd.Parameters.AddWithValue("@Proyecto", proyecto);

                        cmd.ExecuteNonQuery();
                    }
                }

                if (GuardarMaterialCompras(materialCompras)) {
                    return "Material guardado exitosamente con clave: " + claveGenerada;
                }
                else {
                    return "Error al guardar material en compras";
                }

                
            }
            catch (Exception ex) {
                return "Error: " + ex.Message;
            }
        }

        private static bool GuardarMaterialCompras(cMaterial materialCompras) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnxCompras"].ConnectionString;

            string query = @"INSERT INTO ksroc.materiales (Descripcionmat, unidadmat, costoumat, idMoneda, monedamat, familia, estatus, clave) 
                            VALUES (@descripcionmat, @unidadmat, @costoumat, @idMoneda, @monedamat, @familia, @estatus, @clave)";

            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@descripcionmat", materialCompras.DescripcionMat);
                        cmd.Parameters.AddWithValue("@unidadmat", materialCompras.UnidadMat);
                        cmd.Parameters.AddWithValue("@costoumat", materialCompras.CostoUMat);
                        cmd.Parameters.AddWithValue("@idMoneda", materialCompras.IdMoneda);
                        cmd.Parameters.AddWithValue("@monedamat", materialCompras.MonedaMat);
                        cmd.Parameters.AddWithValue("@familia", materialCompras.Familia);
                        cmd.Parameters.AddWithValue("@estatus", materialCompras.Estatus);
                        cmd.Parameters.AddWithValue("@clave", materialCompras.Clave);

                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch(Exception ex) {
                return false;
            }
            
        }

        [WebMethod]
        public static object ObtenerMaterialesDetallesTarea(int idCotizacion, int idTarea) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    string query = @"SELECT 
                            IdDetalleTarea,
                            DescripcionMaterial, 
                            UnidadMaterial, 
                            Cantidad, 
                            PrecioUnitario, 
                            (Cantidad * PrecioUnitario) AS PrecioTotal
                         FROM DetallesTarea
                         WHERE FamiliaMaterial = 'Material'
                         AND IdTarea = @IdTarea
                         AND IdCotizacion = @IdCotizacion";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        // Agregar parámetros a la consulta para evitar inyección SQL
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTarea", idTarea);

                        conn.Open();
                        List<object> listaMateriales = new List<object>();
                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            while (reader.Read()) {
                                listaMateriales.Add(new {
                                    IdDetalleTarea = reader["IdDetalleTarea"]?.ToString(),
                                    DescripcionMaterial = reader["DescripcionMaterial"]?.ToString() ?? "Sin descripción",
                                    UnidadMaterial = reader["UnidadMaterial"]?.ToString() ?? "Sin unidad",
                                    Cantidad = reader["Cantidad"] != DBNull.Value ? Convert.ToDecimal(reader["Cantidad"]) : 0,
                                    PrecioUnitario = reader["PrecioUnitario"] != DBNull.Value ? Convert.ToDecimal(reader["PrecioUnitario"]) : 0,
                                    PrecioTotal = reader["PrecioTotal"] != DBNull.Value ? Convert.ToDecimal(reader["PrecioTotal"]) : 0
                                });
                            }
                        }

                        return new {
                            success = true,
                            data = listaMateriales
                        };
                    }
                }
            }
            catch(Exception ex) {
                return new {
                    success = false,
                    message = "Error al obtener los materiales: " + ex.Message
                };
            }
            
        }
        
        [WebMethod]
        public static object ObtenerMaquinariaDetallesTarea(int idCotizacion, int idTarea) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    string query = @"SELECT 
                            IdDetalleTarea,
                            DescripcionMaterial, 
                            UnidadMaterial, 
                            Cantidad, 
                            PrecioUnitario, 
                            (Cantidad * PrecioUnitario) AS PrecioTotal
                        FROM DetallesTarea
                        WHERE FamiliaMaterial IN ('Maquinaria', 'Renta de maquinaria')
                        AND IdTarea = @IdTarea 
                        AND IdCotizacion = @IdCotizacion";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        // Agregar parámetros a la consulta para evitar inyección SQL
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTarea", idTarea);

                        conn.Open();
                        List<object> listaMateriales = new List<object>();
                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            while (reader.Read()) {
                                listaMateriales.Add(new {
                                    IdDetalleTarea = reader["IdDetalleTarea"]?.ToString(),
                                    DescripcionMaterial = reader["DescripcionMaterial"]?.ToString() ?? "Sin descripción",
                                    UnidadMaterial = reader["UnidadMaterial"]?.ToString() ?? "Sin unidad",
                                    Cantidad = reader["Cantidad"] != DBNull.Value ? Convert.ToDecimal(reader["Cantidad"]) : 0,
                                    PrecioUnitario = reader["PrecioUnitario"] != DBNull.Value ? Convert.ToDecimal(reader["PrecioUnitario"]) : 0,
                                    PrecioTotal = reader["PrecioTotal"] != DBNull.Value ? Convert.ToDecimal(reader["PrecioTotal"]) : 0
                                });
                            }
                        }

                        return new {
                            success = true,
                            data = listaMateriales
                        };
                    }
                }
            }
            catch(Exception ex) {
                return new {
                    success = false,
                    message = "Error al obtener la maquinaria: " + ex.Message
                };
            }
            
        }


        [WebMethod]
        public static string ObtenerManoDeObra() {
            // Obtén la cadena de conexión desde el archivo Web.config
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            // Lista para almacenar los resultados
            List<ManoDeObra> manoDeObraList = new List<ManoDeObra>();

            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    // Abrir conexión
                    conn.Open();

                    // Consulta para obtener los datos
                    string query = "SELECT Id, Puesto, Unidad, Costo FROM dbo.ManoDeObra";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read()) {
                            // Agregar cada registro a la lista
                            manoDeObraList.Add(new ManoDeObra {
                                Id = reader.GetInt32(0),
                                Puesto = reader.GetString(1),
                                Unidad = reader.GetString(2),
                                Costo = reader.GetDecimal(3)
                            });
                        }
                    }
                }
            }
            catch (Exception ex) {
                // Manejo de errores
                return new JavaScriptSerializer().Serialize(new { success = false, message = ex.Message });
            }

            // Serializar la lista como JSON
            return new JavaScriptSerializer().Serialize(new { success = true, data = manoDeObraList });
        }

        // Clase para representar los datos
        public class ManoDeObra {
            public int Id { get; set; }
            public string Puesto { get; set; }
            public string Unidad { get; set; }
            public decimal Costo { get; set; }
        }

        [WebMethod]
        public static string AgregarManoDeObra(
     int idCotizacion, int idTarea, int idMaterial, string unidadMaterial, int idProyecto,
     int numeroPartida, string descripcionMaterial, string familiaMaterial,
     decimal precioUnitario, decimal cantidad, decimal porcentajeHerramienta, decimal porcentajeSeguridad, decimal porcentajeSupervision) {
            if (cantidad <= 0) {
                return "La cantidad debe ser mayor a 0.";
            }

            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string queryInsert = @"
                INSERT INTO DetallesTarea
                (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, 
                 NumeroPartida, DescripcionMaterial, FamiliaMaterial, 
                 PrecioUnitario, Cantidad, Estatus, fechaPedido)
                VALUES
                (@IdCotizacion, @IdTarea, @IdMaterial, @UnidadMaterial, @IdProyecto, 
                 @NumeroPartida, @DescripcionMaterial, @FamiliaMaterial, 
                 @PrecioUnitario, @Cantidad, 'Pendiente', GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(queryInsert, conn)) {
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTarea", idTarea);
                        cmd.Parameters.AddWithValue("@IdMaterial", idMaterial);
                        cmd.Parameters.AddWithValue("@UnidadMaterial", unidadMaterial);
                        cmd.Parameters.AddWithValue("@IdProyecto", idProyecto);
                        cmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                        cmd.Parameters.AddWithValue("@DescripcionMaterial", descripcionMaterial);
                        cmd.Parameters.AddWithValue("@FamiliaMaterial", familiaMaterial);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", precioUnitario);
                        cmd.Parameters.AddWithValue("@Cantidad", 1);
                        
                        int rowsAffected = 0;
                        for (int i = 0; i < cantidad; i++) {
                            rowsAffected += cmd.ExecuteNonQuery();
                        }

                        if (rowsAffected > 0) {
                            // Recalcular totales después de insertar
                            ActualizarTotalesConsolidados(conn, idCotizacion, idTarea, idProyecto, porcentajeHerramienta, porcentajeSeguridad, porcentajeSupervision);
                            return "Mano de obra agregada exitosamente.";
                        }
                        else {
                            return "No se pudo agregar la mano de obra.";
                        }
                    }
                }
            }
            catch (Exception ex) {
                return "Error: " + ex.Message;
            }
        }

        private static void ActualizarTotalesConsolidados(SqlConnection conn, int idCotizacion, int idTarea, int idProyecto,
            decimal porcentajeHerramienta, decimal porcentajeSeguridad, decimal porcentajeSupervision) {

            string queryTotales = @"
    SELECT ISNULL(SUM(PrecioUnitario * Cantidad), 0) AS TotalManoDeObra
    FROM DetallesTarea
    WHERE IdCotizacion = @IdCotizacion AND IdTarea = @IdTarea AND FamiliaMaterial = 'Mano de Obra'";

            decimal totalManoDeObra = 0;

            using (SqlCommand cmd = new SqlCommand(queryTotales, conn)) {
                cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                cmd.Parameters.AddWithValue("@IdTarea", idTarea);

                totalManoDeObra = (decimal)cmd.ExecuteScalar();
            }

            decimal gastosAdicionales = totalManoDeObra * (porcentajeHerramienta + porcentajeSeguridad + porcentajeSupervision) / 100;

            string queryUpdate = @"
    MERGE INTO TotalesConsolidados AS target
    USING (SELECT @IdCotizacion AS IdCotizacion, @IdTarea AS IdTarea, @IdProyecto AS IdProyecto) AS source
    ON target.IdCotizacion = source.IdCotizacion AND target.IdTarea = source.IdTarea AND target.IdProyecto = source.IdProyecto
    WHEN MATCHED THEN
        UPDATE SET 
            TotalManoDeObra = @TotalManoDeObra, 
            TotalGastosAdicionales = @GastosAdicionales, 
            PorcentajeHerramienta = @PorcentajeHerramienta, 
            PorcentajeSeguridad = @PorcentajeSeguridad, 
            PorcentajeSupervision = @PorcentajeSupervision
    WHEN NOT MATCHED THEN
        INSERT (IdCotizacion, IdTarea, IdProyecto, TotalManoDeObra, TotalGastosAdicionales, 
                PorcentajeHerramienta, PorcentajeSeguridad, PorcentajeSupervision)
        VALUES (@IdCotizacion, @IdTarea, @IdProyecto, @TotalManoDeObra, @GastosAdicionales, 
                @PorcentajeHerramienta, @PorcentajeSeguridad, @PorcentajeSupervision);";

            using (SqlCommand cmd = new SqlCommand(queryUpdate, conn)) {
                cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                cmd.Parameters.AddWithValue("@IdTarea", idTarea);
                cmd.Parameters.AddWithValue("@IdProyecto", idProyecto);
                cmd.Parameters.AddWithValue("@TotalManoDeObra", totalManoDeObra);
                cmd.Parameters.AddWithValue("@GastosAdicionales", gastosAdicionales);
                cmd.Parameters.AddWithValue("@PorcentajeHerramienta", porcentajeHerramienta);
                cmd.Parameters.AddWithValue("@PorcentajeSeguridad", porcentajeSeguridad);
                cmd.Parameters.AddWithValue("@PorcentajeSupervision", porcentajeSupervision);

                cmd.ExecuteNonQuery();
            }
        }



        [WebMethod]
        public static object ObtenerManoDeObraDetallesTarea(int idCotizacion, int idTarea) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
            List<object> manoDeObra = new List<object>();

            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string query = @"
                SELECT 
                    IdDetalleTarea,
                    DescripcionMaterial,
                    UnidadMaterial,
                    Cantidad,
                    PrecioUnitario
                FROM DetallesTarea
                WHERE IdCotizacion = @IdCotizacion AND IdTarea = @IdTarea AND FamiliaMaterial = 'Mano de Obra'";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTarea", idTarea);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            while (reader.Read()) {
                                manoDeObra.Add(new {
                                    IdDetalleTarea = reader["IdDetalleTarea"],
                                    DescripcionMaterial = reader["DescripcionMaterial"],
                                    UnidadMaterial = reader["UnidadMaterial"],
                                    Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                                    PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"])
                                });
                            }
                        }
                    }
                }

                return new {
                    success = true,
                    data = manoDeObra
                };
            }
            catch (Exception ex) {
                // Manejo de errores
                return new {
                    success = false,
                    message = "Error al obtener la mano de obra: " + ex.Message
                };
            }
        }
        private static decimal GetPorcentaje(SqlConnection conn, int idCotizacion, int idTarea, int idProyecto, string columna) {
            string query = $"SELECT {columna} FROM TotalesConsolidados WHERE IdCotizacion = @IdCotizacion AND IdTarea = @IdTarea AND IdProyecto = @IdProyecto";

            using (SqlCommand cmd = new SqlCommand(query, conn)) {
                cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                cmd.Parameters.AddWithValue("@IdTarea", idTarea);
                cmd.Parameters.AddWithValue("@IdProyecto", idProyecto);

                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToDecimal(result) : 0;
            }
        }

        [WebMethod]
        public static object ActualizarPorcentaje(int idCotizacion, int idTarea, int idProyecto, string columna, decimal nuevoValor) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();
                    string query = $"UPDATE TotalesConsolidados SET {columna} = @nuevoValor WHERE IdCotizacion = @idCotizacion AND IdTarea = @idTarea AND IdProyecto = @idProyecto";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@nuevoValor", nuevoValor);
                        cmd.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0) {
                            // Recalcular TotalesConsolidados
                            ActualizarTotalesConsolidados(conn, idCotizacion, idTarea, idProyecto,
                                GetPorcentaje(conn, idCotizacion, idTarea, idProyecto, "PorcentajeHerramienta"),
                                GetPorcentaje(conn, idCotizacion, idTarea, idProyecto, "PorcentajeSeguridad"),
                                GetPorcentaje(conn, idCotizacion, idTarea, idProyecto, "PorcentajeSupervision"));

                            return new { success = true, message = "Porcentaje actualizado correctamente." };
                        }
                        else {
                            return new { success = false, message = "No se encontró ningún registro para actualizar." };
                        }
                    }
                }
            }
            catch (Exception ex) {
                return new { success = false, message = ex.Message };
            }
        }



        [WebMethod]
        public static object ObtenerTotalesConsolidados(int idCotizacion, int idTarea) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string query = @"
            SELECT 
                TotalManoDeObra, 
                TotalGastosAdicionales, 
                PorcentajeHerramienta, 
                PorcentajeSeguridad, 
                PorcentajeSupervision
            FROM TotalesConsolidados
            WHERE IdCotizacion = @IdCotizacion AND IdTarea = @IdTarea";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTarea", idTarea);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                decimal totalManoDeObra = reader.GetDecimal(0);
                                decimal totalGastosAdicionales = reader.GetDecimal(1);
                                decimal totalGeneral = totalManoDeObra + totalGastosAdicionales;

                                return new {
                                    success = true,
                                    data = new {
                                        TotalManoDeObra = totalManoDeObra,
                                        TotalGastosAdicionales = totalGastosAdicionales,
                                        TotalGeneral = totalGeneral, // Calculado dinámicamente
                                        PorcentajeHerramienta = reader.GetDecimal(2),
                                        PorcentajeSeguridad = reader.GetDecimal(3),
                                        PorcentajeSupervision = reader.GetDecimal(4)
                                    }
                                };
                            }
                            else {
                                return new {
                                    success = false,
                                    message = "No se encontraron datos para los parámetros proporcionados."
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex) {
                return new {
                    success = false,
                    message = "Error al obtener los totales consolidados: " + ex.Message
                };
            }
        }



        [WebMethod]
        public static string ActualizarManoDeObra(int idDetalleTarea, decimal porcentajeHerramienta, decimal porcentajeSeguridad, decimal porcentajeSupervision, decimal precioUnitario, decimal cantidad) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            try {
                using (SqlConnection connection = new SqlConnection(connectionString)) {
                    connection.Open();

                    // Obtener IdCotizacion, IdTarea e IdProyecto antes de eliminar
                    string querySelect = "SELECT IdCotizacion, IdTarea, IdProyecto FROM DetallesTarea WHERE IdDetalleTarea = @IdDetalleTarea";
                    int idCotizacion = 0, idTarea = 0, idProyecto = 0;

                    using (SqlCommand cmd = new SqlCommand(querySelect, connection)) {
                        cmd.Parameters.AddWithValue("@IdDetalleTarea", idDetalleTarea);
                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                idCotizacion = reader.GetInt32(0);
                                idTarea = reader.GetInt32(1);
                                idProyecto = reader.GetInt32(2);
                            }
                        }
                    }

                    // Eliminar el registro
                    string queryDelete = "UPDATE DetallesTarea SET PrecioUnitario = @precioUnitario, Cantidad = @cantidad WHERE IdDetalleTarea = @IdDetalleTarea";
                    using (SqlCommand command = new SqlCommand(queryDelete, connection)) {
                        command.Parameters.AddWithValue("@precioUnitario", precioUnitario);
                        command.Parameters.AddWithValue("@IdDetalleTarea", idDetalleTarea);
                        command.Parameters.AddWithValue("@Cantidad", cantidad);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0) {
                            // Recalcular totales
                            ActualizarTotalesConsolidados(connection, idCotizacion, idTarea, idProyecto, porcentajeHerramienta, porcentajeSeguridad, porcentajeSupervision);
                            return "El registro se actualizó correctamente.";
                        }
                        else {
                            return "No se encontró el registro especificado.";
                        }
                    }
                }
            }
            catch (Exception ex) {
                return $"Error al eliminar la mano de obra: {ex.Message}";
            }
        }

        [WebMethod]
        public static string EliminarManoDeObra(int idDetalleTarea, decimal porcentajeHerramienta, decimal porcentajeSeguridad, decimal porcentajeSupervision) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            try {
                using (SqlConnection connection = new SqlConnection(connectionString)) {
                    connection.Open();

                    // Obtener IdCotizacion, IdTarea e IdProyecto antes de eliminar
                    string querySelect = "SELECT IdCotizacion, IdTarea, IdProyecto FROM DetallesTarea WHERE IdDetalleTarea = @IdDetalleTarea";
                    int idCotizacion = 0, idTarea = 0, idProyecto = 0;

                    using (SqlCommand cmd = new SqlCommand(querySelect, connection)) {
                        cmd.Parameters.AddWithValue("@IdDetalleTarea", idDetalleTarea);
                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                idCotizacion = reader.GetInt32(0);
                                idTarea = reader.GetInt32(1);
                                idProyecto = reader.GetInt32(2);
                            }
                        }
                    }

                    // Eliminar el registro
                    string queryDelete = "DELETE FROM DetallesTarea WHERE IdDetalleTarea = @IdDetalleTarea";
                    using (SqlCommand command = new SqlCommand(queryDelete, connection)) {
                        command.Parameters.AddWithValue("@IdDetalleTarea", idDetalleTarea);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0) {
                            // Recalcular totales
                            ActualizarTotalesConsolidados(connection, idCotizacion, idTarea, idProyecto, porcentajeHerramienta, porcentajeSeguridad, porcentajeSupervision);
                            return "El registro se eliminó correctamente.";
                        }
                        else {
                            return "No se encontró el registro especificado.";
                        }
                    }
                }
            }
            catch (Exception ex) {
                return $"Error al eliminar la mano de obra: {ex.Message}";
            }
        }

        public class TotalesConsolidados {
            public decimal TotalManoDeObra { get; set; }
            public decimal TotalGastosAdicionales { get; set; }
            public decimal TotalGeneral { get; set; }
        }

        [WebMethod]
        public static object ObtenerTotalGeneral(string idCotizacion, string idTarea, string idProyecto) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"
                SELECT TotalGeneral
                FROM TotalesConsolidados
                WHERE IdCotizacion = @IdCotizacion AND IdTarea = @IdTarea AND IdProyecto = @IdProyecto
            ", conn);

                    cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                    cmd.Parameters.AddWithValue("@IdTarea", idTarea);
                    cmd.Parameters.AddWithValue("@IdProyecto", idProyecto);

                    object totalGeneral = cmd.ExecuteScalar();

                    if (totalGeneral != null) {
                        return new { success = true, TotalGeneral = Convert.ToDecimal(totalGeneral) };
                    }
                    else {
                        return new { success = false, message = "No se encontró el Total General para esta cotización." };
                    }
                }
            }
            catch (Exception ex) {
                return new { success = false, message = ex.Message };
            }
        }


        [WebMethod]
        public static string BuscarViaticos(int idTareaCotizacion, int idCotizacion, int numeroPartida, int idProyecto) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string query = @"
            SELECT 
                IdDetalleTarea,
                DescripcionMaterial AS Descripcion,
                Cantidad,
                PrecioUnitario
            FROM DetallesTarea
            WHERE 
                IdTarea = @IdTareaCotizacion 
                AND IdCotizacion = @IdCotizacion
                AND NumeroPartida = @NumeroPartida
                AND IdProyecto = @IdProyecto
                AND DescripcionMaterial IN ('Comidas', 'Hospedaje')";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                    cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                    cmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                    cmd.Parameters.AddWithValue("@IdProyecto", idProyecto);

                    SqlDataReader reader = cmd.ExecuteReader();
                    var viaticos = new List<object>();

                    while (reader.Read()) {
                        viaticos.Add(new {
                            IdDetalleTarea = reader["IdDetalleTarea"],
                            Descripcion = reader["Descripcion"],
                            Cantidad = reader["Cantidad"],
                            PrecioUnitario = reader["PrecioUnitario"]
                        });
                    }

                    return JsonConvert.SerializeObject(new { success = true, data = viaticos });
                }
            }
            catch (Exception ex) {
                return JsonConvert.SerializeObject(new { success = false, message = ex.Message });
            }
        }

        [WebMethod]
        public static string ActualizarCantidad(int idDetalleTarea, decimal cantidad, decimal total) {
            if (idDetalleTarea <= 0) {
                return JsonConvert.SerializeObject(new { success = false, message = "Parámetro 'idDetalleTarea' inválido." });
            }

            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string query = @"
                UPDATE DetallesTarea
                SET Cantidad = @Cantidad, 
                    PrecioUnitario = @Total
                WHERE IdDetalleTarea = @IdDetalleTarea";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                    cmd.Parameters.AddWithValue("@Total", total);
                    cmd.Parameters.AddWithValue("@IdDetalleTarea", idDetalleTarea);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0) {
                        return JsonConvert.SerializeObject(new { success = true, message = "Cantidad actualizada correctamente." });
                    }
                    else {
                        return JsonConvert.SerializeObject(new { success = false, message = "No se encontró el registro a actualizar." });
                    }
                }
            }
            catch (Exception ex) {
                return JsonConvert.SerializeObject(new { success = false, message = ex.Message });
            }
        }

        [WebMethod]
        public static string GuardarOActualizarViaticos(int idTareaCotizacion, int idCotizacion, int numeroPartida, int idProyecto, string descripcion, string unidad, decimal cantidad, decimal precioUnitario, decimal total) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    // Verificar si ya existe el registro
                    string checkQuery = @"
                SELECT COUNT(*) 
                FROM DetallesTarea
                WHERE 
                    IdTarea = @IdTareaCotizacion 
                    AND IdCotizacion = @IdCotizacion
                    AND NumeroPartida = @NumeroPartida
                    AND IdProyecto = @IdProyecto
                    AND DescripcionMaterial = @Descripcion";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                    checkCmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                    checkCmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                    checkCmd.Parameters.AddWithValue("@IdProyecto", idProyecto);
                    checkCmd.Parameters.AddWithValue("@Descripcion", descripcion);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0) {
                        // Actualizar registro existente
                        string updateQuery = @"
                    UPDATE DetallesTarea
                    SET 
                        Cantidad = @Cantidad,
                        PrecioUnitario = @PrecioUnitario,
                        FamiliaMaterial = 'Viáticos',
                        UnidadMaterial = @Unidad,
                        Estatus = 'Pendiente'
                    WHERE 
                        IdTarea = @IdTareaCotizacion 
                        AND IdCotizacion = @IdCotizacion
                        AND NumeroPartida = @NumeroPartida
                        AND IdProyecto = @IdProyecto
                        AND DescripcionMaterial = @Descripcion";

                        SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                        updateCmd.Parameters.AddWithValue("@Cantidad", cantidad);
                        updateCmd.Parameters.AddWithValue("@PrecioUnitario", precioUnitario);
                        updateCmd.Parameters.AddWithValue("@Unidad", unidad);
                        updateCmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                        updateCmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        updateCmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                        updateCmd.Parameters.AddWithValue("@IdProyecto", idProyecto);
                        updateCmd.Parameters.AddWithValue("@Descripcion", descripcion);

                        updateCmd.ExecuteNonQuery();
                    }
                    else {
                        // Insertar nuevo registro
                        string insertQuery = @"
                    INSERT INTO DetallesTarea (
                        IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, 
                        NumeroPartida, DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus
                    ) VALUES (
                        @IdCotizacion, @IdTareaCotizacion, 0, @Unidad, @IdProyecto, 
                        @NumeroPartida, @Descripcion, 'Viáticos', @PrecioUnitario, @Cantidad, 'Pendiente'
                    )";

                        SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                        insertCmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        insertCmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                        insertCmd.Parameters.AddWithValue("@Unidad", unidad);
                        insertCmd.Parameters.AddWithValue("@IdProyecto", idProyecto);
                        insertCmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                        insertCmd.Parameters.AddWithValue("@Descripcion", descripcion);
                        insertCmd.Parameters.AddWithValue("@PrecioUnitario", precioUnitario);
                        insertCmd.Parameters.AddWithValue("@Cantidad", cantidad);

                        insertCmd.ExecuteNonQuery();
                    }

                    return JsonConvert.SerializeObject(new { success = true, message = "Registro guardado o actualizado correctamente." });
                }
            }
            catch (Exception ex) {
                return JsonConvert.SerializeObject(new { success = false, message = ex.Message });
            }
        }

        [WebMethod]
        public static void ActualizarTotalesConsolidados(
            int idCotizacion,
            int idTarea,
            int idProyecto,
            decimal totalManoDeObra,
            decimal totalGastosAdicionales,
            decimal porcentajeHerramienta = 5,
            decimal porcentajeSeguridad = 3,
            decimal porcentajeSupervision = 10) {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString)) {
                connection.Open();

                // Verificar si el registro ya existe
                string verificarQuery = @"
            SELECT COUNT(1) 
            FROM TotalesConsolidados 
            WHERE IdCotizacion = @IdCotizacion AND IdTarea = @IdTarea AND IdProyecto = @IdProyecto";

                using (SqlCommand verificarCommand = new SqlCommand(verificarQuery, connection)) {
                    verificarCommand.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                    verificarCommand.Parameters.AddWithValue("@IdTarea", idTarea);
                    verificarCommand.Parameters.AddWithValue("@IdProyecto", idProyecto);

                    int existe = (int)verificarCommand.ExecuteScalar();

                    if (existe > 0) {
                        // Actualizar registro existente
                        string actualizarQuery = @"
                    UPDATE TotalesConsolidados
                    SET 
                        TotalManoDeObra = @TotalManoDeObra, 
                        TotalGastosAdicionales = @TotalGastosAdicionales,
                        PorcentajeHerramienta = @PorcentajeHerramienta,
                        PorcentajeSeguridad = @PorcentajeSeguridad,
                        PorcentajeSupervision = @PorcentajeSupervision
                    WHERE 
                        IdCotizacion = @IdCotizacion AND 
                        IdTarea = @IdTarea AND 
                        IdProyecto = @IdProyecto";

                        using (SqlCommand actualizarCommand = new SqlCommand(actualizarQuery, connection)) {
                            actualizarCommand.Parameters.AddWithValue("@TotalManoDeObra", totalManoDeObra);
                            actualizarCommand.Parameters.AddWithValue("@TotalGastosAdicionales", totalGastosAdicionales);
                            actualizarCommand.Parameters.AddWithValue("@PorcentajeHerramienta", porcentajeHerramienta);
                            actualizarCommand.Parameters.AddWithValue("@PorcentajeSeguridad", porcentajeSeguridad);
                            actualizarCommand.Parameters.AddWithValue("@PorcentajeSupervision", porcentajeSupervision);
                            actualizarCommand.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                            actualizarCommand.Parameters.AddWithValue("@IdTarea", idTarea);
                            actualizarCommand.Parameters.AddWithValue("@IdProyecto", idProyecto);

                            actualizarCommand.ExecuteNonQuery();
                        }
                    }
                    else {
                        // Insertar un nuevo registro
                        string insertarQuery = @"
                    INSERT INTO TotalesConsolidados 
                        (IdCotizacion, IdTarea, IdProyecto, TotalManoDeObra, TotalGastosAdicionales, 
                         PorcentajeHerramienta, PorcentajeSeguridad, PorcentajeSupervision)
                    VALUES 
                        (@IdCotizacion, @IdTarea, @IdProyecto, @TotalManoDeObra, @TotalGastosAdicionales, 
                         @PorcentajeHerramienta, @PorcentajeSeguridad, @PorcentajeSupervision)";

                        using (SqlCommand insertarCommand = new SqlCommand(insertarQuery, connection)) {
                            insertarCommand.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                            insertarCommand.Parameters.AddWithValue("@IdTarea", idTarea);
                            insertarCommand.Parameters.AddWithValue("@IdProyecto", idProyecto);
                            insertarCommand.Parameters.AddWithValue("@TotalManoDeObra", totalManoDeObra);
                            insertarCommand.Parameters.AddWithValue("@TotalGastosAdicionales", totalGastosAdicionales);
                            insertarCommand.Parameters.AddWithValue("@PorcentajeHerramienta", porcentajeHerramienta);
                            insertarCommand.Parameters.AddWithValue("@PorcentajeSeguridad", porcentajeSeguridad);
                            insertarCommand.Parameters.AddWithValue("@PorcentajeSupervision", porcentajeSupervision);

                            insertarCommand.ExecuteNonQuery();
                        }
                    }
                }
            }
        }


        private void GuardarDatos3(string descripcionMaterial, string Unidad, string familiaCosto, string clave, decimal cantidad, float precio) {
            cTPU tpu = new cTPU();
            try {

                int Cotizacion = Convert.ToInt32(Request.QueryString["idCotizacion"]);
                int idTarea = Convert.ToInt32(Request.QueryString["idTareaCotizacion"]);
                int idMaterial = Convert.ToInt32(tpu.GetIdByName(descripcionMaterial));
                int proyecto = Convert.ToInt32(Request.QueryString["Proyecto"]);
                int Partida = Convert.ToInt32(Request.QueryString["numeroPartida"]);

                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string query = @"INSERT INTO DetallesTarea (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, NumeroPartida, DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus) 
                             VALUES (@Cotizacion, @idTarea, @idMat, @Unidad, @proyecto, @NumeroPartida, @DescripcionMat, @familiacosto, @precio, @cantidad, @Estatus)";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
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
                        
                    }
                }
            }
            catch (Exception ex) {
                Response.Write("<script>alert('Error: " + ex.Message + "');</script>");
            }

        }

        private void GuardarDatosCompras() {

        }


        protected void btnTerminar_Click(object sender, EventArgs e) {
            // Validación: Verificar si el campo txtCantidadtarea está vacío
            if (string.IsNullOrWhiteSpace(txtCantidadtarea.Text)) {
                // Opcional: Mostrar un mensaje de error
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Por favor, ingrese un valor en el campo Cantidad.');", true);
                return; // Detener la ejecución del método
            }

            // Validación: Comprobar si es un número válido (entero o decimal)
            if (!decimal.TryParse(txtCantidadtarea.Text, out decimal cantidad) || cantidad <= 0) {
                // Opcional: Mostrar un mensaje de error
                ScriptManager.RegisterStartupScript(this, GetType(), "alert", "alert('Ingrese un valor numérico válido en el campo Cantidad.');", true);
                return; // Detener la ejecución del método
            }

            // Si pasa las validaciones, proceder con el guardado

            try {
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
            catch (Exception ex) {
                // Manejo de errores si es necesario
                Console.WriteLine("Ocurrió un error: " + ex.Message);
            }
        }


        protected void rptMateriales_ItemCommand(object sender, RepeaterCommandEventArgs e) {
            // Lógica del evento
        }

        [WebMethod]
        public static string ObtenerMateriales(string termino, int pagina, int registrosPorPagina) {
            List<Material> materiales = new List<Material>();
            int totalRegistros = 0;
            int totalPaginas = 0;

            string connectionString = ConfigurationManager.ConnectionStrings["cnxCompras"].ConnectionString;

            // Consulta para obtener los registros paginados
            string query = @"
    SELECT idmat, Descripcionmat, unidadmat, costoumat
    FROM (
        SELECT ROW_NUMBER() OVER (ORDER BY idmat) AS RowNum, idmat, Descripcionmat, unidadmat, costoumat
        FROM ksroc.materiales
        WHERE (Familia IN ('General', 'Material')) 
        AND (@Termino IS NULL OR Descripcionmat LIKE '%' + @Termino + '%')
    ) AS RowConstrainedResult
    WHERE RowNum >= @StartRow AND RowNum < @EndRow
    ORDER BY RowNum";

            // Consulta para contar el total de registros
            string countQuery = @"
    SELECT COUNT(*) AS TotalRegistros
    FROM ksroc.materiales
    WHERE (Familia IN ('General', 'Material')) 
    AND (@Termino IS NULL OR Descripcionmat LIKE '%' + @Termino + '%')";

            int startRow = ((pagina - 1) * registrosPorPagina) + 1;
            int endRow = pagina * registrosPorPagina;

            using (SqlConnection conn = new SqlConnection(connectionString)) {
                conn.Open();

                // Obtener el total de registros
                using (SqlCommand countCmd = new SqlCommand(countQuery, conn)) {
                    if (string.IsNullOrEmpty(termino)) {
                        countCmd.Parameters.AddWithValue("@Termino", DBNull.Value);
                    }
                    else {
                        countCmd.Parameters.AddWithValue("@Termino", termino);
                    }

                    totalRegistros = Convert.ToInt32(countCmd.ExecuteScalar());
                }

                // Calcular total de páginas
                totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

                // Obtener los registros paginados
                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.AddWithValue("@StartRow", startRow);
                    cmd.Parameters.AddWithValue("@EndRow", endRow);

                    if (string.IsNullOrEmpty(termino)) {
                        cmd.Parameters.AddWithValue("@Termino", DBNull.Value);
                    }
                    else {
                        cmd.Parameters.AddWithValue("@Termino", termino);
                    }

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read()) {
                        materiales.Add(new Material {
                            idmat = reader["idmat"].ToString(),
                            Descripcionmat = reader["Descripcionmat"].ToString().Trim(),
                            unidadmat = reader["unidadmat"].ToString().Trim(),
                            costoumat = Convert.ToDecimal(reader["costoumat"])
                        });
                    }
                }
            }

            // Preparar el resultado con materiales y total de páginas
            var resultado = new {
                materiales,
                totalPaginas
            };

            var serializer = new System.Web.Script.Serialization.JavaScriptSerializer {
                MaxJsonLength = int.MaxValue
            };

            return serializer.Serialize(resultado);
        }

        [WebMethod]
        public static string ObtenerMaquinaria(string termino, int pagina, int registrosPorPagina) {
            List<Material> materiales = new List<Material>();
            int totalRegistros = 0;
            int totalPaginas = 0;

            string connectionString = ConfigurationManager.ConnectionStrings["cnxCompras"].ConnectionString;

            // Consulta para obtener los registros paginados
            string query = @"
    SELECT idmat, Descripcionmat, unidadmat, costoumat
    FROM (
        SELECT ROW_NUMBER() OVER (ORDER BY idmat) AS RowNum, idmat, Descripcionmat, unidadmat, costoumat
        FROM ksroc.materiales
        WHERE (Familia IN ('General', 'Maquinaria', 'Renta de Maquinaria')) 
        AND (@Termino IS NULL OR Descripcionmat LIKE '%' + @Termino + '%')
    ) AS RowConstrainedResult
    WHERE RowNum >= @StartRow AND RowNum < @EndRow
    ORDER BY RowNum";

            // Consulta para contar el total de registros
            string countQuery = @"
    SELECT COUNT(*) AS TotalRegistros
    FROM ksroc.materiales
    WHERE (Familia IN ('General', 'Maquinaria', 'Renta de Maquinaria')) 
    AND (@Termino IS NULL OR Descripcionmat LIKE '%' + @Termino + '%')";

            int startRow = ((pagina - 1) * registrosPorPagina) + 1;
            int endRow = pagina * registrosPorPagina;

            using (SqlConnection conn = new SqlConnection(connectionString)) {
                conn.Open();

                // Obtener el total de registros
                using (SqlCommand countCmd = new SqlCommand(countQuery, conn)) {
                    if (string.IsNullOrEmpty(termino)) {
                        countCmd.Parameters.AddWithValue("@Termino", DBNull.Value);
                    }
                    else {
                        countCmd.Parameters.AddWithValue("@Termino", termino);
                    }

                    totalRegistros = Convert.ToInt32(countCmd.ExecuteScalar());
                }

                // Calcular total de páginas
                totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

                // Obtener los registros paginados
                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.AddWithValue("@StartRow", startRow);
                    cmd.Parameters.AddWithValue("@EndRow", endRow);

                    if (string.IsNullOrEmpty(termino)) {
                        cmd.Parameters.AddWithValue("@Termino", DBNull.Value);
                    }
                    else {
                        cmd.Parameters.AddWithValue("@Termino", termino);
                    }

                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read()) {
                        materiales.Add(new Material {
                            idmat = reader["idmat"].ToString(),
                            Descripcionmat = reader["Descripcionmat"].ToString().Trim(),
                            unidadmat = reader["unidadmat"].ToString().Trim(),
                            costoumat = Convert.ToDecimal(reader["costoumat"])
                        });
                    }
                }
            }

            // Preparar el resultado con maquinaria y total de páginas
            var resultado = new {
                materiales,
                totalPaginas
            };

            var serializer = new System.Web.Script.Serialization.JavaScriptSerializer {
                MaxJsonLength = int.MaxValue
            };

            return serializer.Serialize(resultado);
        }


        protected void btnSeleccionarMaterial_Click(object sender, EventArgs e) {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "showModal", "abrirModal();", true);
        }

        [WebMethod]
        public static string GuardarMaquinariaExistente(int idMaterial, string descripcion, string unidad, decimal precioUnitario, decimal cantidad, int idTareaCotizacion, int idCotizacion, int numeroPartida, int proyecto) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string descripcionDecodificada = HttpUtility.UrlDecode(descripcion); // Decodificar descripción

                    string query = @"
                INSERT INTO DetallesTarea 
                (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, NumeroPartida, 
                 DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus) 
                VALUES 
                (@IdCotizacion, @IdTareaCotizacion, @IdMaterial, @Unidad, @Proyecto, @NumeroPartida, 
                 @Descripcion, 'Renta de maquinaria', @PrecioUnitario, @Cantidad, 'Pendiente')";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@IdMaterial", idMaterial);
                        cmd.Parameters.AddWithValue("@Unidad", unidad);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcionDecodificada); // Guardar descripción decodificada
                        cmd.Parameters.AddWithValue("@PrecioUnitario", precioUnitario);
                        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                        cmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                        cmd.Parameters.AddWithValue("@Proyecto", proyecto);

                        cmd.ExecuteNonQuery();
                    }
                }

                return "Maquinaria existente guardada correctamente.";
            }
            catch (Exception ex) {
                return "Error: " + ex.Message;
            }
        }

        [WebMethod]
        public static string GuardarMaterialSeleccionado(int idMaterial, string descripcion, string unidad, decimal precioUnitario, decimal cantidad, int idTareaCotizacion, int idCotizacion, int numeroPartida, int proyecto) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    string descripcionDecodificada = HttpUtility.UrlDecode(descripcion);

                    string query = @"
                INSERT INTO DetallesTarea 
                (IdCotizacion, IdTarea, IdMaterial, UnidadMaterial, IdProyecto, NumeroPartida, 
                 DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, Estatus) 
                VALUES 
                (@IdCotizacion, @IdTareaCotizacion, @IdMaterial, @Unidad, @Proyecto, @NumeroPartida, 
                 @Descripcion, 'Material', @PrecioUnitario, @Cantidad, 'Pendiente')";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@IdMaterial", idMaterial);
                        cmd.Parameters.AddWithValue("@Unidad", unidad);
                        cmd.Parameters.AddWithValue("@Descripcion", descripcionDecodificada);
                        cmd.Parameters.AddWithValue("@PrecioUnitario", precioUnitario);
                        cmd.Parameters.AddWithValue("@Cantidad", cantidad);
                        cmd.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                        cmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                        cmd.Parameters.AddWithValue("@NumeroPartida", numeroPartida);
                        cmd.Parameters.AddWithValue("@Proyecto", proyecto);

                        cmd.ExecuteNonQuery();
                    }
                }
                
                // Retorna un JSON válido
                return "{\"success\": true, \"message\": \"Material agregado correctamente.\"}";
            }
            catch (Exception ex) {
                // Retorna un JSON válido con el error
                return "{\"success\": false, \"message\": \"" + ex.Message + "\"}";
            }
        }


        private void CargarMaquinaria() {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString)) {
                string query = @"SELECT 
                            IdDetalleTarea,
                            DescripcionMaterial, 
                            UnidadMaterial, 
                            Cantidad, 
                            PrecioUnitario, 
                            (Cantidad * PrecioUnitario) AS PrecioTotal
                        FROM DetallesTarea
                        WHERE FamiliaMaterial IN ('Maquinaria', 'Renta de maquinaria')
                        AND IdTarea = @IdTarea 
                        AND IdCotizacion = @IdCotizacion";

                using (SqlCommand cmd = new SqlCommand(query, conn)) {
                    cmd.Parameters.AddWithValue("@IdTarea", Request.QueryString["idTareaCotizacion"]);
                    cmd.Parameters.AddWithValue("@IdCotizacion", Request.QueryString["idCotizacion"]);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    var listaMaquinarias = new List<dynamic>();

                    while (reader.Read()) {
                        listaMaquinarias.Add(new {
                            IdDetalleTarea = reader["IdDetalleTarea"],
                            DescripcionMaterial = reader["DescripcionMaterial"].ToString(),
                            UnidadMaterial = reader["UnidadMaterial"].ToString(),
                            Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                            PrecioUnitario = Convert.ToDecimal(reader["PrecioUnitario"]),
                            PrecioTotal = Convert.ToDecimal(reader["PrecioTotal"])
                        });
                    }

                    rptMaquinaria.DataSource = listaMaquinarias;
                    rptMaquinaria.DataBind();
                }
            }
        }


        [System.Web.Services.WebMethod]
        public static string EliminarMaterialAjax(int idDetalleTarea) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    string query = "DELETE FROM DetallesTarea WHERE IdDetalleTarea = @IdDetalleTarea";
                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@IdDetalleTarea", idDetalleTarea);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                return "Material eliminado correctamente.";
            }
            catch (Exception ex) {
                // Log de errores para depuración
                return $"Error: {ex.Message}";
            }
        }

        [System.Web.Services.WebMethod]
        public static string EliminarMaquinariaAjax(int idDetalleTarea) {
            try {
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    string query = "DELETE FROM DetallesTarea WHERE IdDetalleTarea = @IdDetalleTarea AND FamiliaMaterial IN ('Renta de maquinaria', 'Maquinaria')";

                    using (SqlCommand cmd = new SqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@IdDetalleTarea", idDetalleTarea);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                return "Maquinaria eliminada correctamente.";
            }
            catch (Exception ex) {
                return $"Error: {ex.Message}";
            }
        }



        [System.Web.Services.WebMethod]
        public static List<dynamic> ObtenerUnidades() {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
            List<dynamic> unidades = new List<dynamic>();

            using (SqlConnection connection = new SqlConnection(connectionString)) {
                string query = "SELECT id, unidad FROM unidadesDeMedida";
                SqlCommand command = new SqlCommand(query, connection);

                try {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read()) {
                        unidades.Add(new {
                            id = reader["id"],
                            unidad = reader["unidad"].ToString()
                        });
                    }
                }
                catch (Exception ex) {
                    // Manejo de errores según sea necesario
                    throw new Exception("Error al obtener las unidades: " + ex.Message);
                }
            }

            return unidades;
        }

        protected void btnRegresar_Click(object sender, EventArgs e) {
            string idCot = Request.QueryString["idCotizacion"];
            string nombrePartida = Request.QueryString["NombrePartida"];
            string numeroPartida = Request.QueryString["numeroPartida"];
            string Proyecto = Request.QueryString["Proyecto"];
            string Folio = Request.QueryString["Folio"];
            int idTarea = int.Parse(Request.QueryString["idTareaCotizacion"]);
            int idProyecto = int.Parse(Request.QueryString["Proyecto"]);
            decimal indirectosPorcentajeD = decimal.Parse(indirectosPorcentaje.Text);

            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            try {
                using (SqlConnection conn = new SqlConnection(connectionString)) {
                    conn.Open();

                    // 1. Obtener los totales de DetallesTarea
                    string queryDetalles = @"
                SELECT 
                    SUM(CASE WHEN FamiliaMaterial IN ('Material') THEN PrecioUnitario * Cantidad ELSE 0 END) AS TotalMateriales,
                    SUM(CASE WHEN FamiliaMaterial IN ('Viáticos') THEN PrecioUnitario * Cantidad ELSE 0 END) AS TotalViaticos,
                    SUM(CASE WHEN FamiliaMaterial IN ('Maquinaria', 'Renta de maquinaria') THEN PrecioUnitario * Cantidad ELSE 0 END) AS TotalMaquinaria
                FROM DetallesTarea
                WHERE IdCotizacion = @idCotizacion AND IdTarea = @idTarea AND IdProyecto = @idProyecto";

                    decimal totalMateriales = 0, totalViaticos = 0, totalMaquinaria = 0;

                    using (SqlCommand cmd = new SqlCommand(queryDetalles, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", int.Parse(idCot));
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                totalMateriales = reader["TotalMateriales"] != DBNull.Value ? Convert.ToDecimal(reader["TotalMateriales"]) : 0;
                                totalViaticos = reader["TotalViaticos"] != DBNull.Value ? Convert.ToDecimal(reader["TotalViaticos"]) : 0;
                                totalMaquinaria = reader["TotalMaquinaria"] != DBNull.Value ? Convert.ToDecimal(reader["TotalMaquinaria"]) : 0;
                            }
                        }
                    }

                    // 2. Obtener los totales de TotalesConsolidados
                    string queryConsolidados = @"
                SELECT 
                    ISNULL(SUM(TotalManoDeObra), 0) AS TotalManoDeObra,
                    ISNULL(SUM(TotalGastosAdicionales), 0) AS TotalGastosAdicionales
                FROM TotalesConsolidados
                WHERE IdCotizacion = @idCotizacion AND IdTarea = @idTarea AND IdProyecto = @idProyecto";

                    decimal totalManoDeObra = 0, totalGastosAdicionales = 0;

                    using (SqlCommand cmd = new SqlCommand(queryConsolidados, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", int.Parse(idCot));
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);

                        using (SqlDataReader reader = cmd.ExecuteReader()) {
                            if (reader.Read()) {
                                totalManoDeObra = reader["TotalManoDeObra"] != DBNull.Value ? Convert.ToDecimal(reader["TotalManoDeObra"]) : 0;
                                totalGastosAdicionales = reader["TotalGastosAdicionales"] != DBNull.Value ? Convert.ToDecimal(reader["TotalGastosAdicionales"]) : 0;
                            }
                        }
                    }

                    // 3. Calcular los totales
                    decimal sumaTotalBase = totalMateriales + totalViaticos + totalMaquinaria + totalManoDeObra + totalGastosAdicionales;
                    //sumaTotalBase = Math.Round(sumaTotalBase, 2, MidpointRounding.AwayFromZero);
                    decimal totalIndirectos = sumaTotalBase * (indirectosPorcentajeD / 100);
                    //totalIndirectos = Math.Round(totalIndirectos, 2, MidpointRounding.AwayFromZero);
                    decimal totalGeneral = sumaTotalBase + totalIndirectos;

                    // 4. Actualizar en tareasCotizacion
                    string queryInsertUpdate = @"
                IF EXISTS (SELECT 1 FROM tareasCotizacion WHERE idCotizacion = @idCotizacion AND idTareaCotizacion = @idTarea AND idProyecto = @idProyecto)
                BEGIN
                    UPDATE tareasCotizacion
                    SET 
                        PrecioUnitario = @totalGeneral,
                        TotalIndirectos = @totalIndirectos,
                        TotalUtilidad = @totalIndirectos,
                        TotalTarea = @totalGeneral * cantidad,
                        PorcentajeIndirectos = @PorcentajeIndirectos
                    WHERE idCotizacion = @idCotizacion AND idTareaCotizacion = @idTarea AND idProyecto = @idProyecto
                END
                ELSE
                BEGIN
                    INSERT INTO tareasCotizacion (idCotizacion, idTareaCotizacion, idProyecto, PrecioUnitario, TotalIndirectos, TotalUtilidad, TotalTarea, PorcentajeIndirectos)
                    VALUES (@idCotizacion, @idTarea, @idProyecto, @totalGeneral, @totalIndirectos, @totalIndirectos, @totalGeneral, @PorcentajeIndirectos)
                END";

                    using (SqlCommand cmd = new SqlCommand(queryInsertUpdate, conn)) {
                        cmd.Parameters.AddWithValue("@idCotizacion", int.Parse(idCot));
                        cmd.Parameters.AddWithValue("@idTarea", idTarea);
                        cmd.Parameters.AddWithValue("@idProyecto", idProyecto);
                        cmd.Parameters.AddWithValue("@totalGeneral", totalGeneral);
                        cmd.Parameters.AddWithValue("@totalIndirectos", totalIndirectos);
                        cmd.Parameters.AddWithValue("@PorcentajeIndirectos", indirectosPorcentajeD);

                        cmd.ExecuteNonQuery();
                    }

                    cTPU tpu = new cTPU();
                    tpu.IdCotizacion = int.Parse(idCot);
                    tpu.NumeroPartida = int.Parse(numeroPartida);
                    decimal SubTotal = tpu.ObtenerSubTotalTareas();
                    cDetallesSolicitud partida = new cDetallesSolicitud() {
                        NumeroPartida = int.Parse(numeroPartida),
                        subtotal = SubTotal.ToString()
                    };
                    partida.ActualizarTotal();

                }
            }
            catch (Exception ex) {
                throw ex;
            }

            Response.Redirect("DetallesPartida.aspx?idCotizacion="+idCot+
                "&nombrePartida="+nombrePartida+
                "&numeroPartida="+numeroPartida+
                "&Proyecto="+Proyecto+
                "&Folio="+Folio);
        }
    }
}
