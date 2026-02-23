using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace despacho
{
    public class cTPU
    {
        public int Id { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal TotalIndirectos { get; set; }
        public decimal TotalUtilidad { get; set; }
        public decimal CantidadTarea { get; set; }
        public int IdCotizacion { get; set; }
        public int NumeroPartida { get; set; }


        string CadenaDeConexion = string.Empty;
        string CandenaCompras = string.Empty;

        public cTPU()
        {
            CadenaDeConexion = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
            CandenaCompras = ConfigurationManager.ConnectionStrings["cnxCompras"].ConnectionString;
        }

        public decimal CalcularPrecioUnitario(decimal indirectoOficina, decimal indirectoCampo, decimal utilidad, decimal costoDirecto)
        {

            decimal total1 = indirectoOficina * costoDirecto;
            decimal total2 = indirectoCampo * costoDirecto;
            decimal costoTotal = total1 + total2 + costoDirecto;
            decimal costoUnitario = costoTotal * utilidad;
            decimal precioUnitario = costoUnitario + costoTotal;

            return precioUnitario;
        }

        public void InsertarMaterial(string descripcion, string unidad, float costoUnitario, string familia, string clave)
        {
            int idMoneda = 1;
            string moneda = "MXP";

            try
            {
                using (SqlConnection connection = new SqlConnection(CandenaCompras))
                {
                    connection.Open();

                    string checkQuery = @"
                SELECT COUNT(*)
                FROM ksroc.materiales
                WHERE clave = @Clave OR Descripcionmat = @Descripcion";

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Clave", clave);
                        checkCommand.Parameters.AddWithValue("@Descripcion", descripcion);
                        int count = (int)checkCommand.ExecuteScalar();

                        if (count > 0)
                        {
                            throw new Exception("El material con la misma clave o Descripcion ya existe.");
                        }
                    }

                    string insertQuery = @"
                INSERT INTO ksroc.materiales
                (Descripcionmat, unidadmat, costoumat, idMoneda, monedamat, familia, clave)
                VALUES (@Descripcionmat, @Unidadmat, @Costoumat, @IdMoneda, @Monedamat, @Familia, @Clave)";

                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@Descripcionmat", descripcion);
                        insertCommand.Parameters.AddWithValue("@Unidadmat", unidad);
                        insertCommand.Parameters.AddWithValue("@Costoumat", costoUnitario);
                        insertCommand.Parameters.AddWithValue("@IdMoneda", idMoneda);
                        insertCommand.Parameters.AddWithValue("@Monedamat", moneda);
                        insertCommand.Parameters.AddWithValue("@Familia", familia);
                        insertCommand.Parameters.AddWithValue("@Clave", clave);

                        insertCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al insertar el material: {ex.Message}");
            }
        }



        public int? GetIdByName(string descripcion)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(CandenaCompras))
                {
                    string query = @"
                SELECT idmat
                FROM ksroc.materiales
                WHERE Descripcionmat = @Descripcionmat";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Descripcionmat", descripcion);

                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int id))
                        {
                            return id; // Devolver el ID si se encuentra
                        }
                        else
                        {
                            return null; // No se encontró el material
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al buscar el material por descripción: " + ex.Message);
                return null;
            }
        }

        public void ObtenerPreciosYcantidad(int idTarea, int idCotizacion)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;


            string query = @" SELECT PrecioUnitario, TotalIndirectos, TotalUtilidad, cantidad FROM tareasCotizacion
                                WHERE idTareaCotizacion = @idTarea AND idCotizacion = @idCotizacion";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@idTarea", idTarea);
                        command.Parameters.AddWithValue("@idCotizacion", idCotizacion);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PrecioUnitario = reader.GetDecimal(reader.GetOrdinal("PrecioUnitario"));
                                TotalIndirectos = reader.GetDecimal(reader.GetOrdinal("TotalIndirectos"));
                                TotalUtilidad = reader.GetDecimal(reader.GetOrdinal("TotalUtilidad"));
                                CantidadTarea = reader.GetDecimal(reader.GetOrdinal("cantidad"));

                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocurrió un error: {ex.Message}");
            }
        }

        /// DETALLES DE PARTIDA ////////////////////
        /// 

        public decimal ObtenerTotalPrecioUnitario(int idCotizacion, int Partida)
        {
            decimal totalPrecioUnitario = 0;

            using (SqlConnection connection = new SqlConnection(CadenaDeConexion))
            {
                string query = @"
                SELECT 
                    SUM(TotalTarea) AS TotalPrecioUnitario
                FROM 
                    tareasCotizacion
                WHERE 
                    idCotizacion = @IdCotizacion AND NumeroPartida = @Partida";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                    command.Parameters.AddWithValue("@Partida", Partida);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        totalPrecioUnitario = Convert.ToDecimal(result);
                    }
                }
            }

            return totalPrecioUnitario;
        }

        public decimal ObtenerSubTotalTareas()
        {
            decimal totalPrecioUnitario = 0;

            using (SqlConnection connection = new SqlConnection(CadenaDeConexion))
            {
                string query = @"
                SELECT 
                    SUM(TotalTarea) AS SubTotalTarea
                FROM 
                    tareasCotizacion
                WHERE 
                    idCotizacion = @IdCotizacion AND NumeroPartida = @Partida";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IdCotizacion", IdCotizacion);
                    command.Parameters.AddWithValue("@Partida", NumeroPartida);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        totalPrecioUnitario = Convert.ToDecimal(result);
                    }
                }
            }

            return totalPrecioUnitario;
        }

        public bool EliminarTarea(string idTareaCotizacion)
        {
            try
            {
                // Lógica para eliminar la tarea de la base de datos
                // Supongamos que usas ADO.NET
                using (SqlConnection conn = new SqlConnection(CadenaDeConexion))
                {
                    conn.Open();
                    string query = "DELETE FROM tareasCotizacion WHERE idTareaCotizacion = @IdTareaCotizacion";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@IdTareaCotizacion", idTareaCotizacion);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch
            {
                // Manejo de errores (registrar o propagar la excepción)
                return false;
            }
        }

        public void EliminarDetalleTarea(int IdDetalleTarea)
        {
            try
            {
                // Crear la conexión a la base de datos
                using (SqlConnection conn = new SqlConnection(CadenaDeConexion))
                {
                    conn.Open(); // Abrir la conexión
                    string query = "DELETE FROM DetallesTarea WHERE IdDetalleTarea = @IdDetalleTarea";

                    // Crear el comando SQL
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Asignar el parámetro
                        cmd.Parameters.AddWithValue("@IdDetalleTarea", IdDetalleTarea);

                        // Ejecutar el comando
                        int filasAfectadas = cmd.ExecuteNonQuery();

                        // Opcional: Puedes validar si se eliminó alguna fila
                        if (filasAfectadas == 0)
                        {
                            throw new Exception("No se encontró ningún registro con el IdDetalleTarea proporcionado.");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Manejo específico para errores de SQL
                throw new Exception($"Error de base de datos: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                // Manejo general para otros errores
                throw new Exception($"Ocurrió un error al eliminar el detalle de la tarea: {ex.Message}", ex);
            }
        }

        public void InsertarTareaCompleta(string clave, string descripcion, string unidad)
        {
            // Verificar si ya existe la clave o descripción en la base de datos
            if (ExisteTarea(clave, descripcion))
            {
                throw new Exception("La clave o la descripción ya existe en la base de datos.");
            }

            var query = "INSERT INTO tareas (clave, descripcion, unidad) " +
                        "VALUES (@clave, @descripcion, @unidad)";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@clave", clave);
                    cmd.Parameters.AddWithValue("@descripcion", descripcion);
                    cmd.Parameters.AddWithValue("@unidad", unidad);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        private bool ExisteTarea(string clave, string descripcion)
        {
            string query = "SELECT COUNT(*) FROM tareas WHERE clave = @clave OR descripcion = @descripcion";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@clave", clave);
                    cmd.Parameters.AddWithValue("@descripcion", descripcion);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0; // Si el conteo es mayor a 0, ya existe la clave o la descripción
                }
            }
        }


        public void AgregarTarea(int Cotizacion, int Proyecto, int Seccion, string Clave, string Descripcion, int Partida, string NombrePartida, string Unidad)
        {
            try
            {
                // Verificar si ya existe la clave o la descripción en la base de datos
                if (ExisteTareaCot(Cotizacion, Clave, Descripcion))
                {
                    throw new Exception("La clave o la descripción ya existe en la base de datos.");
                }

                // Establecer la cadena de conexión
                string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

                // Definir la consulta SQL de inserción
                string query = @"INSERT INTO tareasCotizacion (idCotizacion, idProyecto, idSeccion, clave, descripcion, NumeroPartida, NombrePartida, unidad, cantidad)
                         VALUES (@Cotizacion, @Proyecto, @Seccion, @Clave, @Descripcion, @Partida, @NombrePartida, @Unidad, 1)";

                // Crear la conexión con la base de datos
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // Abrir la conexión
                    conn.Open();

                    // Crear el comando SQL con los parámetros
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Asignar los valores de los parámetros a la consulta SQL
                        cmd.Parameters.AddWithValue("@Cotizacion", Cotizacion);
                        cmd.Parameters.AddWithValue("@Proyecto", Proyecto);
                        cmd.Parameters.AddWithValue("@Seccion", Seccion);
                        cmd.Parameters.AddWithValue("@Clave", Clave);
                        cmd.Parameters.AddWithValue("@Descripcion", Descripcion);
                        cmd.Parameters.AddWithValue("@Partida", Partida);
                        cmd.Parameters.AddWithValue("@NombrePartida", NombrePartida);
                        cmd.Parameters.AddWithValue("@Unidad", Unidad);

                        // Ejecutar el comando de inserción
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones (aquí podrías registrar el error o lanzar una excepción)
                throw new Exception("Error al agregar la tarea: " + ex.Message);
            }
        }

        private bool ExisteTareaCot(int Cotizacion, string Clave, string Descripcion)
        {
            // Consulta SQL para verificar si la clave o la descripción ya existen
            string query = @"SELECT COUNT(*) FROM tareasCotizacion 
                     WHERE (clave = @Clave OR descripcion = @Descripcion) AND idCotizacion = @Cotizacion";

            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["cnx"].ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand(query, conn))
                {
                    // Asignar los valores de los parámetros a la consulta SQL
                    cmd.Parameters.AddWithValue("@Clave", Clave);
                    cmd.Parameters.AddWithValue("@Descripcion", Descripcion);
                    cmd.Parameters.AddWithValue("@Cotizacion", Cotizacion);

                    // Ejecutar la consulta y devolver el resultado
                    int count = (int)cmd.ExecuteScalar();
                    return count > 0; // Si el conteo es mayor a 0, ya existe la clave o la descripción
                }
            }
        }

        public void ActualizarSubtotalYTotal(int idCotizacion, decimal precioUnitario, int NumeroPartida)
        {

            // Calcular el Subtotal y Total
            decimal subtotal = precioUnitario;
            decimal total = precioUnitario * 1;

            // Realizar el UPDATE en la tabla 'solicitudes'
            using (SqlConnection connection = new SqlConnection(CadenaDeConexion))
            {
                string query = @"UPDATE detallesSolicitud
                                SET Subtotal = @Subtotal,Total = @Total
                                WHERE idSolicitud = @IdCotizacion AND NumeroPartida = @NumeroPartida";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Agregar los parámetros
                    command.Parameters.AddWithValue("@Subtotal", subtotal);
                    command.Parameters.AddWithValue("@Total", total);
                    command.Parameters.AddWithValue("@IdCotizacion", idCotizacion);
                    command.Parameters.AddWithValue("@NumeroPartida", NumeroPartida);

                    connection.Open();
                    command.ExecuteNonQuery(); // Ejecuta el comando UPDATE
                }
            }
        }

        public void ActualizarNombreYCantidad(int id, string Nombre, decimal cantidad)
        {

            // Realizar el UPDATE en la tabla 'solicitudes'
            using (SqlConnection connection = new SqlConnection(CadenaDeConexion))
            {
                string query = @"UPDATE tareasCotizacion
                                SET descripcion = @Nombre, cantidad = @Cantidad
                                WHERE idTareaCotizacion = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Agregar los parámetros
                    command.Parameters.AddWithValue("@Id", id);
                    command.Parameters.AddWithValue("@Nombre", Nombre);
                    command.Parameters.AddWithValue("@Cantidad", cantidad);

                    connection.Open();
                    command.ExecuteNonQuery(); // Ejecuta el comando UPDATE
                }
            }
        }

        public DataTable ObtenerDetallesPartida(int id)
        {
            var query = @"SELECT * FROM  tareasCotizacion WHERE idCotizacion = @idSolicitud";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@idSolicitud", id);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public decimal ObtenerCantidadTpu()
        {
            decimal cantidad = 0;

            using (SqlConnection connection = new SqlConnection(CadenaDeConexion))
            {
                string query = @"
                SELECT 
                    cantidad
                FROM 
                    tareasCotizacion
                WHERE 
                    idTareaCotizacion = @Id";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", Id);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        cantidad = Convert.ToDecimal(result);
                    }
                }
            }

            return cantidad;
        }

    }
}
