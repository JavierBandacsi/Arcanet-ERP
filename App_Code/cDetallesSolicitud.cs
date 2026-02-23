using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace despacho
{
    public class cDetallesSolicitud
    {
        //variables
        private string cadena;

        //propiedades
        public int id { get; set; }
        public string Folio { get; set; }
        public int idSolicitud { get; set; }
        public int idElemento { get; set; }
        public bool programada { get; set; }
        public string idProducto { get; set; }
        public string cantidad { get; set; }
        public string tamano { get; set; }
        public string cantidadEntregada { get; set; }
        public string revenimiento { get; set; }
        public string precioU { get; set; }
        public int idFactor { get; set; }
        public string precioF { get; set; }
        public string subtotal { get; set; }
        public string iva { get; set; }
        public string unidad { get; set; }
        public string total { get; set; }
        public string precioFIVA { get; set; }
        public int NumeroPartida { get; set; }
        public string NombrePartida { get; set; }

        //Constructor
        public cDetallesSolicitud()
        {
            cadena = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
        }

        //metodo para insertar
        public void insertar(int idUsuarioActivo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO detallesSolicitud(idSolicitud, idElemento, idProducto, cantidad, tamano, cantidadEntregada, revenimiento, precioU, " +
                        "idFactor, precioF, subtotal, iva, total, idUsuario, fechaAlta) VALUES(@idSolicitud, @idElemento, @idProducto, @cantidad, @tamano, @cantidadEntregada, @revenimiento, @precioU, " +
                        "@idFactor, @precioF, @subtotal, @iva, @total, @idUsuario, GETDATE())", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idSolicitud", idSolicitud));
                        cmd.Parameters.Add(new SqlParameter("@idElemento", idElemento));
                        cmd.Parameters.Add(new SqlParameter("@idProducto", idProducto));
                        cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                        cmd.Parameters.Add(new SqlParameter("@tamano", tamano));
                        cmd.Parameters.Add(new SqlParameter("@cantidadEntregada", cantidadEntregada));
                        cmd.Parameters.Add(new SqlParameter("@revenimiento", revenimiento));
                        cmd.Parameters.Add(new SqlParameter("@precioU", precioU));
                        cmd.Parameters.Add(new SqlParameter("@idFactor", idFactor));
                        cmd.Parameters.Add(new SqlParameter("@precioF", precioF));
                        cmd.Parameters.Add(new SqlParameter("@subtotal", subtotal));
                        cmd.Parameters.Add(new SqlParameter("@iva", iva));
                        cmd.Parameters.Add(new SqlParameter("@total", total));
                        cmd.Parameters.Add(new SqlParameter("@idUsuario", idUsuarioActivo));


                        int filas = cmd.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        //metodo para actualizar 
        public void actualizar(int idP, int idUsuarioActivo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET idElemento = @idElemento, idProducto = @idProducto, cantidad = @cantidad, " +
                        "revenimiento = @revenimiento, precioU = @precioU, idFactor = @idFactor, precioF = @precioF, subtotal = @subtotal, iva = @iva, total = @total, " +
                        "idUsuarioMod = @idUsuarioMod, fechaMod = GETDATE() WHERE id = @id", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idElemento", idElemento));
                        cmd.Parameters.Add(new SqlParameter("@idProducto", idProducto));
                        cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                        cmd.Parameters.Add(new SqlParameter("@revenimiento", revenimiento));
                        cmd.Parameters.Add(new SqlParameter("@precioU", precioU));
                        cmd.Parameters.Add(new SqlParameter("@idFactor", idFactor));
                        cmd.Parameters.Add(new SqlParameter("@precioF", precioF));
                        cmd.Parameters.Add(new SqlParameter("@subtotal", subtotal));
                        cmd.Parameters.Add(new SqlParameter("@iva", iva));
                        cmd.Parameters.Add(new SqlParameter("@total", total));
                        cmd.Parameters.Add(new SqlParameter("@idUsuarioMod", idUsuarioActivo));
                        cmd.Parameters.Add(new SqlParameter("@id", idP));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        //metodo para eliminar
        public void eliminar(int idP, int idUsuarioElimino)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET eliminado = 1, idUsuarioElimino = @idUsuarioElimino, fechaElimino= GETDATE() WHERE id = @id", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idUsuarioElimino", idUsuarioElimino));
                        cmd.Parameters.Add(new SqlParameter("@id", idP));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        //metodo para cambiar a Programada el detalle de la solicitud
        public void setProgramada(int idDS, bool val, int idUsuarioActivo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET programada=@programada, fechaMod=GETDATE(), idUsuarioMod=@idUsuarioMod WHERE id=@id", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idUsuarioMod", idUsuarioActivo));
                        cmd.Parameters.Add(new SqlParameter("@programada", val));
                        cmd.Parameters.Add(new SqlParameter("@id", idDS));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        //metodo para cambiar la Cantidad Entregada del producto solicitado
        public void setCantidadEntregada(int idDS, float cEntregada, int idUsuarioActivo)
        {
            try
            {
                float cE = getCantidadEntregada(idDS) + cEntregada;
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET cantidadEntregada = @cantidadEntregada, fechaMod=GETDATE(), idUsuarioMod=@idUsuarioMod WHERE id=@id", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@cantidadEntregada", cE));
                        cmd.Parameters.Add(new SqlParameter("@idUsuarioMod", idUsuarioActivo));
                        cmd.Parameters.Add(new SqlParameter("@id", idDS));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        public float getCantidadEntregada(int idDS)
        {

            try
            {
                string comando = "SELECT cantidadEntregada FROM detallesSolicitud WHERE id = @id AND eliminado IS NULL";
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(comando, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@id", idDS));
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    return float.Parse(reader["cantidadEntregada"].ToString());
                                }
                            }
                            return 0;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }

        //metodo para obtener el detalle específico de la solicitud por su ID
        public void obtenerDetalleSolicitudByID()
        {
            try
            {
                string comando = "SELECT * FROM detallesSolicitud WHERE id = @id AND eliminado IS NULL";
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(comando, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@id", id));
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    idSolicitud = int.Parse(reader["idSolicitud"].ToString());
                                    idElemento = int.Parse(reader["idElemento"].ToString());
                                    programada = bool.Parse(reader["programada"].ToString());
                                    idProducto = reader["idProducto"].ToString();
                                    cantidad = reader["cantidad"].ToString();
                                    tamano = reader["tamano"].ToString();
                                    cantidadEntregada = reader["cantidadEntregada"].ToString();
                                    revenimiento = reader["revenimiento"].ToString();
                                    precioU = reader["precioU"].ToString();
                                    idFactor = int.Parse(reader["idFactor"].ToString());
                                    precioF = reader["precioF"].ToString();
                                    subtotal = reader["subtotal"].ToString();
                                    iva = reader["iva"].ToString();
                                    total = reader["total"].ToString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw (ex);
            }
        }
        public DataTable obtenerDetallesSolicitud(int idS)
        {
            try
            {
                DataTable dt = new DataTable();
                string comando = "SELECT ds.id, ds.idSolicitud, ds.programada, ds.idElemento, e.elemento, ds.idProducto, p.codigo, p.descripcion, p.carga, udm.unidad, udm.id AS idUDM, ds.cantidad, ds.tamano, " +
                    "ds.cantidadEntregada, ds.revenimiento, p.idTipoProducto, tp.tipo, ds.precioU, ds.idFactor, pf.factor, pf.porcentaje, ds.precioF, ds.subtotal, ds.iva, ds.total " +
                    "FROM detallesSolicitud AS ds INNER JOIN productos AS p ON ds.idProducto = p.id INNER JOIN unidadesDeMedida AS udm ON p.idUDM = udm.id INNER JOIN " +
                    "tiposProductos AS tp ON p.idTipoProducto = tp.id INNER JOIN productosFactor AS pf ON ds.idFactor = pf.id LEFT JOIN elementos AS e ON ds.idElemento = e.id " +
                    "WHERE(ds.idSolicitud = @idSolicitud) AND(ds.eliminado IS NULL)";
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(comando, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idSolicitud", idS));
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw (ex);
            }
        }

        public DataTable DetallesCotizacion(int idS)
        {
            try
            {
                DataTable dt = new DataTable();
                string comando = "SELECT idProducto, revenimiento FROM detallesSolicitud WHERE idSolicitud = @idSolicitud";
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(comando, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idSolicitud", idS));
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw (ex);
            }
        }

        //Existe el producto en el detalle de la solicitud
        public bool existe()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT id FROM detallesSolicitud WHERE (idSolicitud = @idSolicitud) AND(idProducto = @idProducto) AND (eliminado IS NULL)", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idSolicitud", idSolicitud));
                        cmd.Parameters.Add(new SqlParameter("@idProducto", idProducto));
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        //Existe el producto en el detalle de la solicitud
        public bool existenDetalles()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM detallesSolicitud WHERE (idSolicitud = @idSolicitud) AND (eliminado IS NULL)", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idSolicitud", idSolicitud));
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                return true;
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        //metodo para actualizar 
        public void actualizarCantSolicitada(int idDS, int idUsuarioActivo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET idElemento = @idElemento, cantidad = @cantidad, " +
                        "revenimiento = @revenimiento, precioF = @precioF, precioFIVA = @precioFIVA, subtotal = @subtotal, total = @total, " +
                        "idUsuarioMod = @idUsuarioMod, fechaMod = GETDATE() WHERE id = @id", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idElemento", idElemento));
                        cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                        cmd.Parameters.Add(new SqlParameter("@revenimiento", revenimiento));
                        cmd.Parameters.Add(new SqlParameter("@precioF", precioF));
                        cmd.Parameters.Add(new SqlParameter("@precioFIVA", precioFIVA));
                        cmd.Parameters.Add(new SqlParameter("@subtotal", subtotal));
                        cmd.Parameters.Add(new SqlParameter("@total", total));
                        cmd.Parameters.Add(new SqlParameter("@idUsuarioMod", idUsuarioActivo));
                        cmd.Parameters.Add(new SqlParameter("@id", idDS));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        //metodo para actualizar 
        public void actualizarProdAndCantSolicitada(int idDS, int idUsuarioActivo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET idProducto = @idProducto, idElemento = @idElemento, cantidad = @cantidad, " +
                        "revenimiento = @revenimiento, precioF = @precioF, subtotal = @subtotal, total = @total, " +
                        "idUsuarioMod = @idUsuarioMod, fechaMod = GETDATE() WHERE id = @id", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idProducto", idProducto));
                        cmd.Parameters.Add(new SqlParameter("@idElemento", idElemento));
                        cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                        cmd.Parameters.Add(new SqlParameter("@revenimiento", revenimiento));
                        cmd.Parameters.Add(new SqlParameter("@precioF", precioF));
                        cmd.Parameters.Add(new SqlParameter("@subtotal", subtotal));
                        cmd.Parameters.Add(new SqlParameter("@total", total));
                        cmd.Parameters.Add(new SqlParameter("@idUsuarioMod", idUsuarioActivo));
                        cmd.Parameters.Add(new SqlParameter("@id", idDS));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        //Buscar cantidad entregada con el idOrden
        public float getCantidadEntregadaByIdOrden(int idOrden)
        {

            try
            {
                string comando = "SELECT ISNULL(cantidadEntregada, 0) As cantidadEntregada FROM detallesSolicitud WHERE id = (SELECT TOP(1)idDetalleSolicitud FROM ordenDosificacion where idOrden = @idOrden) AND eliminado IS NULL";
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(comando, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idOrden", idOrden));
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    return float.Parse(reader["cantidadEntregada"].ToString());
                                }
                            }
                            return 0;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return 0;
            }
        }


        //Acutalizar precio detalle solicitud para cambio de precioFIVA
        public void actualizarPrecioDS(int idDS, decimal precioFIVA, decimal precioF, decimal total, decimal subtotal)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET  " +
                        "precioF = @precioF, precioFIVA = @precioFIVA, subtotal = @subtotal, total = @total, " +
                        " fechaMod = GETDATE() WHERE id = @id", conn))
                    {

                        cmd.Parameters.Add(new SqlParameter("@precioF", precioF));
                        cmd.Parameters.Add(new SqlParameter("@precioFIVA", precioFIVA));
                        cmd.Parameters.Add(new SqlParameter("@subtotal", subtotal));
                        cmd.Parameters.Add(new SqlParameter("@total", total));
                        cmd.Parameters.Add(new SqlParameter("@id", idDS));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        /////////////////////////////////// Funciones nuevas para cambio de tabla //////////////////////////

        //Obtener el siguiente numero de partida de la cotizacion
        public int NextNumeroPartida()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();

                    using (SqlCommand query = new SqlCommand("SELECT MAX(NumeroPartida) AS Ultimo FROM detallesSolicitud " +
                        "WHERE idSolicitud = @idSolicitud AND eliminado IS NULL", conn))
                    {
                        query.Parameters.Add(new SqlParameter("@idSolicitud", idSolicitud));

                        object result = query.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int numeroPartida))
                        {
                            return numeroPartida + 1;
                        }
                        return 1; // Si no hay registros, empezamos con 1
                    }
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error: {ex.Message}");
                return -1; // Usar un valor de error que sea claro
            }
        }



        public bool insertarNueva(int idUsuarioActivo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();

                    // Verificar si ya existe el registro
                    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM detallesSolicitud WHERE idSolicitud = @idSolicitud AND NombrePartida = @NombrePartida AND eliminado IS NULL", conn))
                    {
                        checkCmd.Parameters.Add(new SqlParameter("@idSolicitud", idSolicitud));
                        checkCmd.Parameters.Add(new SqlParameter("@NombrePartida", NombrePartida));

                        int count = (int)checkCmd.ExecuteScalar();

                        if (count > 0)
                        {
                            // Si ya existe, no realizar la inserción
                            return false; // Indica que no se insertó porque ya existe
                        }
                    }

                    // Insertar el registro si no existe
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO detallesSolicitud (idSolicitud, NumeroPartida, NombrePartida, cantidad, subtotal, unidad, total, idUsuario, fechaAlta) " +
                        "VALUES (@idSolicitud, @NumeroPartida, @NombrePartida, @cantidad, @subtotal, @unidad, @total, @idUsuario, GETDATE())", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idSolicitud", idSolicitud));
                        cmd.Parameters.Add(new SqlParameter("@NumeroPartida", NumeroPartida));
                        cmd.Parameters.Add(new SqlParameter("@NombrePartida", NombrePartida));
                        cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                        cmd.Parameters.Add(new SqlParameter("@subtotal", subtotal));
                        cmd.Parameters.Add(new SqlParameter("@unidad", unidad));
                        cmd.Parameters.Add(new SqlParameter("@total", total));
                        cmd.Parameters.Add(new SqlParameter("@idUsuario", idUsuarioActivo));

                        cmd.ExecuteNonQuery();
                        return true; // Indica que se realizó la inserción
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al insertar el registro", ex);
            }
        }



        public void actualizarNueva(int idP, int idUsuarioActivo)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET programada = @programada, NumeroPartida = @NumeroPartida, NombrePartida = @NombrePartida, cantidad = @cantidad, " +
                        "subtotal = @subtotal, iva = @iva, total = @total, idUsuarioMod = @idUsuarioMod, fechaMod = GETDATE() WHERE id = @id", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@programada", programada));
                        cmd.Parameters.Add(new SqlParameter("@NumeroPartida", NumeroPartida));
                        cmd.Parameters.Add(new SqlParameter("@NombrePartida", NombrePartida));
                        cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                        cmd.Parameters.Add(new SqlParameter("@subtotal", subtotal));
                        cmd.Parameters.Add(new SqlParameter("@iva", iva));
                        cmd.Parameters.Add(new SqlParameter("@total", total));
                        cmd.Parameters.Add(new SqlParameter("@idUsuarioMod", idUsuarioActivo));
                        cmd.Parameters.Add(new SqlParameter("@id", idP));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public void eliminarNueva(int idP, int idUsuarioElimino)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET eliminado = 1, idUsuarioElimino = @idUsuarioElimino, fechaElimino = GETDATE() WHERE id = @id", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@idUsuarioElimino", idUsuarioElimino));
                        cmd.Parameters.Add(new SqlParameter("@id", idP));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public void ActualizarTotal()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(cadena))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE detallesSolicitud SET subtotal = @subtotal, total = @subtotal * cantidad WHERE NumeroPartida = @numeroPartida AND eliminado IS NULL", conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@subtotal", subtotal));
                        cmd.Parameters.Add(new SqlParameter("@numeroPartida", NumeroPartida));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public DataTable obtenerDetallesSolicitudNueva(int idS)
        {
            var query = @"SELECT * FROM detallesSolicitud WHERE idSolicitud = @idSolicitud AND (eliminado IS NULL) ";

            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@idSolicitud", idS);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable obtenerSolicitudN(int id)
        {
            var query = @"SELECT * FROM solicitudes WHERE id = @id";

            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable ObtenerTotales(int id)
        {
            var query = @"";

            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public string GETFolioByID(int id)
        {

            using (SqlConnection connection = new SqlConnection(cadena))
            {
                string query = @" SELECT folio FROM  solicitudes WHERE  id = @id";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    Folio = result.ToString();
                }

            }

            return Folio;
        }

    }
}