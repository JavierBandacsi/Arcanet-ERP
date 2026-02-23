using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace despacho
{
    public class cTarea
    {
        string CadenaDeConexion = string.Empty;



        public string cClave { get; set; }

        public string cDescripcion { get; set; }

        public cTarea()
        {
            CadenaDeConexion = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
        }

        ///FUNCIONES SECCIONES/
        public DataTable ObtenerSecciones()
        {
            var query = "SELECT idSeccion, clave, descripcion FROM tareaSecciones WHERE eliminado IS NULL";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public bool ExisteClaveSeccion(string clave)
        {
            var query = "SELECT COUNT(1) FROM tareaSecciones WHERE clave = @clave";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@clave", clave);

                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        public void InsertarSeccion()
        {
            var query = "INSERT INTO tareaSecciones (clave, descripcion) " +
                        "VALUES (@cClave, @cdescripcion)";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@cClave", cClave);
                    cmd.Parameters.AddWithValue("@cdescripcion", cDescripcion);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void InsertarNombreSeccion()
        {
            var query = "INSERT INTO tareaSecciones (descripcion) " +
                        "VALUES (@cdescripcion)";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {

                    cmd.Parameters.AddWithValue("@cdescripcion", cDescripcion);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void InsertarNombreCategoria()
        {
            var query = "INSERT INTO tareaCategorias (descripcion) " +
                        "VALUES (@cdescripcion)";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {

                    cmd.Parameters.AddWithValue("@cdescripcion", cDescripcion);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void InsertarNombreSubcategoria()
        {
            var query = "INSERT INTO tareaCategorias (descripcion) " +
                        "VALUES (@cdescripcion)";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {

                    cmd.Parameters.AddWithValue("@cdescripcion", cDescripcion);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarSeccion(int idSeccion)
        {
            try
            {
                var query = "UPDATE tareaSecciones SET clave = @cClave, descripcion = @cdescripcion WHERE idSeccion = @idSeccion";

                using (var sqlConnection = new SqlConnection(CadenaDeConexion))
                {
                    sqlConnection.Open();

                    using (var sqlCommand = new SqlCommand(query, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@idSeccion", idSeccion);
                        sqlCommand.Parameters.AddWithValue("@cClave", cClave);
                        sqlCommand.Parameters.AddWithValue("@cdescripcion", cDescripcion);

                        sqlCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }

        }


        public DataTable ObtenerSeccionPorId(int idSeccion)
        {
            string query = "SELECT * FROM tareaSecciones WHERE idSeccion = @idSeccion";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@idSeccion", idSeccion);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public void EliminarSeccion(int idSeccion)
        {
            var query = "UPDATE tareaSecciones SET eliminado = 1 WHERE idSeccion = @idSeccion";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@idSeccion", idSeccion);

                    sqlCommand.ExecuteNonQuery();
                }
            }
        }
        ///FUNCIONES CATEGORIAS
        public DataTable obtenerCategorias()
        {
            var query = @"SELECT
                            tareaCategorias.idCategoria,
                            tareaSecciones.descripcion AS seccionDescripcion,
                            tareaCategorias.clave,
                            tareaCategorias.descripcion
                          FROM
                            tareaCategorias
                            JOIN tareaSecciones ON tareaCategorias.idSeccion = tareaSecciones.idSeccion
                          WHERE
                            tareaCategorias.eliminado IS NULL;";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        ///FUNCIONES SUB-CATEGORIAS
        public DataTable obtenerSubCategorias()
        {
            var query = @"SELECT
                            tareaSubCategorias.idSubCategoria,
                            tareaSubCategorias.clave,
                            tareaSubCategorias.descripcion,
                            tareaCategorias.descripcion AS categoriaDescripcion
                          FROM
                            tareaSubCategorias
                            JOIN tareaCategorias ON tareaSubCategorias.idCategoria = tareaCategorias.idCategoria
                          WHERE
                            tareaSubCategorias.eliminado IS NULL;";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        ///FUNCIONES TIPOS
        public DataTable ObtenerTipos()
        {
            var query = @"SELECT
                            tareaTipos.idTipo,
                            tareaTipos.clave,
                            tareaTipos.descripcion,
                            tareaSubCategorias.descripcion AS subcategoriaDescripcion
                          FROM
                            tareaTipos
                            JOIN tareaSubCategorias ON tareaTipos.idTipo = tareaSubCategorias.idSubCategoria
                          WHERE
                            tareaTipos.eliminado IS NULL;";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        ///FUNCIONES TAREAS
        public DataTable ObtenerTareas()
        {
            var query = @"SELECT 
                            tareas.idtarea,
                            tareaSecciones.descripcion AS seccionDescripcion,
	                        tareaCategorias.descripcion AS categoriaDescripcion,
	                        tareaSubCategorias.descripcion AS subCategoriaDescripcion,
	                        tareaTipos.descripcion AS tipoDescripcion,
                            tareas.clave,
                            tareas.descripcion,
                            tareas.unidad,
                            tareas.precio_unitario
                        FROM 
                            tareas
                        LEFT JOIN
	                        tareaSecciones ON tareas.idseccion = tareaSecciones.idSeccion
                        LEFT JOIN
                            tareaCategorias ON tareas.idCategoria = tareaCategorias.idCategoria
                        LEFT JOIN
                            tareaSubCategorias ON tareas.idSubCat = tareaSubCategorias.idSubCategoria
                        LEFT JOIN
                            tareaTipos ON tareas.idTipo = tareaTipos.idTipo;";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable ObtenerListaProyectoYCotizacion(int idResponsable)
        {
            var query = @"SELECT 
                                tareasCotizacion.idCotizacion,
                                tareasCotizacion.idProyecto,
                                proyectos.nombre AS nombreProyecto,
                                clientes.nombre AS nombreCliente,
                                solicitudes.folio AS folioCotizacion,
                                COALESCE(cantidadRegistros, 0) AS cantidadRegistros,
                                COALESCE(tareasConProgreso, 0) AS tareasConProgreso,
                                COALESCE(CAST(porcentajeProgreso AS INT), 0) AS porcentajeProgreso
                            FROM 
                                (SELECT 
                                    idCotizacion,
                                    idProyecto,
                                    COUNT(*) AS cantidadRegistros,
                                    COUNT(CASE WHEN progreso IS NOT NULL AND progreso != 0 THEN 1 END) AS tareasConProgreso,
                                    CAST(ROUND((SUM(progreso) / (COUNT(*) * 100.0)) * 100, 0) AS INT) AS porcentajeProgreso
                                FROM 
                                    tareasCotizacion
                                GROUP BY 
                                    idCotizacion, idProyecto) AS tareasCotizacion
                            LEFT JOIN 
                                proyectos ON tareasCotizacion.idProyecto = proyectos.id
                            LEFT JOIN 
                                solicitudes ON tareasCotizacion.idCotizacion = solicitudes.id
                            LEFT JOIN 
                                clientes ON solicitudes.idCliente = clientes.id
                            WHERE solicitudes.idResponsable = @idResponsable
							ORDER BY idCotizacion;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@idResponsable", idResponsable);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable GetInfoQuoteById(int idCotizacion)
        {
            var query = @"SELECT 
                            solicitudes.id,
                            solicitudes.folio,
                            solicitudes.orden,
                            solicitudes.idCliente,
                            clientes.nombre AS nombreCliente,
                            solicitudes.idEstadoSolicitud,
                            solicitudes.idProyecto,
                            proyectos.nombre AS nombreProyecto,
                            solicitudes.idUsuario
                        FROM 
                            solicitudes
                        LEFT JOIN 
                            clientes ON solicitudes.idCliente = clientes.id
                        LEFT JOIN 
                            proyectos ON solicitudes.idProyecto = proyectos.id
                        WHERE solicitudes.id = @idCotizacion;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@idCotizacion", idCotizacion);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        ///FUNCIONES lISTA DE TAREAS
        public DataTable ObtenerTareasPorProyectoYCotizacion(int idCotizacion)
        {
            var query = @"SELECT
                                tareasCotizacion.idTareaCotizacion,
                                tareasCotizacion.idCotizacion, 
                                tareasCotizacion.idProyecto,
                                tareasCotizacion.idSeccion,
                                tareasCotizacion.idCategoria,
                                tareasCotizacion.subcategoria,
                                tareasCotizacion.idTipo,
                                tareasCotizacion.clave,
                                tareasCotizacion.descripcion,
                                tareasCotizacion.unidad,
                                tareasCotizacion.progreso,
                                tareasCotizacion.NumeroPartida,
                                tareasCotizacion.NombrePartida,
                                tareasCotizacion.FechaDeInicio,
                                tareasCotizacion.FechaDeTermino,
                                proyectos.nombre AS nombreProyecto,
                                solicitudes.folio AS folioCotizacion,
                                tareaSecciones.descripcion AS descripcionSeccion,
	                            tareaCategorias.descripcion AS descripcionCategoria,
	                            tareaSubCategorias.descripcion AS descripcionSubCategoria,
	                            tareaTipos.descripcion AS descripcionTipo
                            FROM 
                                tareasCotizacion
                            LEFT JOIN 
                                proyectos ON tareasCotizacion.idProyecto = proyectos.id
                            LEFT JOIN 
                                solicitudes ON tareasCotizacion.idCotizacion = solicitudes.id
                            LEFT JOIN 
                                tareas ON tareasCotizacion.clave = tareas.clave
                            LEFT JOIN 
                                tareaSecciones ON tareasCotizacion.idSeccion = tareaSecciones.idSeccion
                            LEFT JOIN 
                                tareaCategorias ON tareasCotizacion.idCategoria = tareaCategorias.idCategoria
                            LEFT JOIN 
                                tareaSubCategorias ON tareasCotizacion.subcategoria = tareaSubCategorias.idSubCategoria
                            LEFT JOIN 
                                tareaTipos ON tareasCotizacion.idTipo = tareaTipos.idTipo
                            WHERE tareasCotizacion.idCotizacion = @idCotizacion;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@idCotizacion", idCotizacion);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable updateProgresTaskById(int idTareaCotizacion, int progreso)
        {
            var query = @"
                            UPDATE tareasCotizacion
                            SET progreso = @progreso
                            WHERE idTareaCotizacion = @idTareaCotizacion;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@progreso", progreso);
                    sqlCommand.Parameters.AddWithValue("@idTareaCotizacion", idTareaCotizacion);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable GetMaterialsByQuote(int idCotizacion)
        {
            var query = @"SELECT
                                DetallesTarea.IdDetalleTarea,
                                DetallesTarea.IdCotizacion,
                                DetallesTarea.IdTarea,
                                DetallesTarea.IdMaterial,
                                DetallesTarea.IdProyecto,
                                DetallesTarea.DescripcionMaterial,
                                DetallesTarea.FamiliaMaterial,
                                DetallesTarea.PrecioUnitario,
                                DetallesTarea.UnidadMaterial,
                                DetallesTarea.Cantidad,
                                DetallesTarea.Estatus,
                                DetallesTarea.FechaPedido,
                                tareasCotizacion.descripcion AS TareaDescripcion,
                                COALESCE(DetallesTarea.Cantidad - PedidosTotales.SumaCantidadPedido, DetallesTarea.Cantidad) AS Saldo
                            FROM
                                DetallesTarea
                            LEFT JOIN
                                tareasCotizacion ON DetallesTarea.IdTarea = tareasCotizacion.idTareaCotizacion
                            LEFT JOIN
                                (SELECT IdDetalleTarea, SUM(CantidadPedido) AS SumaCantidadPedido
                                 FROM pedidos
                                 GROUP BY IdDetalleTarea) AS PedidosTotales
                                ON DetallesTarea.IdDetalleTarea = PedidosTotales.IdDetalleTarea
                            WHERE
                                DetallesTarea.idCotizacion = @idCotizacion;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@idCotizacion", idCotizacion);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable GetMaterialsByTask(int IdTarea)
        {
            var query = @"SELECT
                            DetallesTarea.IdDetalleTarea,
                            DetallesTarea.IdCotizacion,
                            DetallesTarea.IdTarea,
                            DetallesTarea.IdMaterial,
                            DetallesTarea.IdProyecto,
                            DetallesTarea.DescripcionMaterial,
                            DetallesTarea.FamiliaMaterial,
                            DetallesTarea.PrecioUnitario,
                            DetallesTarea.UnidadMaterial,
                            DetallesTarea.Cantidad,
                            DetallesTarea.Estatus,
                            DetallesTarea.FechaPedido,
                            tareasCotizacion.descripcion AS TareaDescripcion,
                            COALESCE(DetallesTarea.Cantidad - PedidosTotales.SumaCantidadPedido, DetallesTarea.Cantidad) AS Saldo
                        FROM
                            DetallesTarea
                        LEFT JOIN
                            tareasCotizacion ON DetallesTarea.IdTarea = tareasCotizacion.idTareaCotizacion
                        LEFT JOIN
                            (SELECT IdDetalleTarea, SUM(CantidadPedido) AS SumaCantidadPedido
                             FROM pedidos
                             GROUP BY IdDetalleTarea) AS PedidosTotales
                            ON DetallesTarea.IdDetalleTarea = PedidosTotales.IdDetalleTarea
                        WHERE DetallesTarea.IdTarea = @IdTarea;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@IdTarea", IdTarea);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public bool ActualizarEstatusMaterial(int idDetalleTarea)
        {
            try
            {
                var query = "UPDATE DetallesTarea SET Estatus = @Estatus, FechaPedido = GETDATE() WHERE IdDetalleTarea = @IdDetalleTarea";

                using (var sqlConnection = new SqlConnection(CadenaDeConexion))
                {
                    sqlConnection.Open();

                    using (var sqlCommand = new SqlCommand(query, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@Estatus", "Solicitado");
                        sqlCommand.Parameters.AddWithValue("@IdDetalleTarea", idDetalleTarea);

                        int rowsAffected = sqlCommand.ExecuteNonQuery();
                        return rowsAffected > 0; // Devuelve true si la actualización afectó filas
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return false;
            }
        }

        public bool UpdateTaskDatesById(int idTareaCotizacion, DateTime FechaDeInicio, DateTime FechaDeTermino)
        {
            try
            {
                var query = @"
                      UPDATE tareasCotizacion
                      SET
                          FechaDeInicio = @FechaDeInicio,
                          FechaDeTermino = @FechaDeTermino
                      WHERE
                          idTareaCotizacion = @idTareaCotizacion
                    ";

                using (var sqlConnection = new SqlConnection(CadenaDeConexion))
                {
                    sqlConnection.Open();

                    using (var sqlCommand = new SqlCommand(query, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@FechaDeInicio", FechaDeInicio);
                        sqlCommand.Parameters.AddWithValue("@FechaDeTermino", FechaDeTermino);
                        sqlCommand.Parameters.AddWithValue("@idTareaCotizacion", idTareaCotizacion);

                        int rowsAffected = sqlCommand.ExecuteNonQuery();
                        return rowsAffected > 0; // Devuelve true si la actualización afectó filas
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return false;
            }
        }



        public DataTable ObtenerCategoriasPorId(int idSeccion)
        {
            string query = "SELECT * FROM tareaCategorias WHERE idSeccion = @idSeccion";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@idSeccion", idSeccion);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable obtenerSubCategoriasPorId(int idCategoria)
        {
            var query = @"SELECT * FROM tareaSubCategorias WHERE idCategoria = @idCategoria AND (eliminado IS NULL OR eliminado = 0)";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@idCategoria", idCategoria);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable obtenerTiposPorId(int idsubcat)
        {
            var query = @"SELECT * FROM tareaTipos WHERE idSubCategoria = @idSubCategoria AND (eliminado IS NULL OR eliminado = 0)";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@idSubCategoria", idsubcat);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable ObtenerTareasporIDs(string idSeccion, string idCategoria, string idSubCategoria, string idTipo)
        {
            DataTable dtTareas = new DataTable();
            string query = "SELECT idtarea, idseccion, idcategoria, idsubcat, idtipo, clave, descripcion, unidad, precio_unitario FROM tareas WHERE 1=1";

            // Agregar condiciones según los parámetros proporcionados
            if (!string.IsNullOrEmpty(idSeccion) && idSeccion != "0")
            {
                query += " AND idseccion = @idSeccion";
            }

            if (!string.IsNullOrEmpty(idCategoria) && idCategoria != "0")
            {
                query += " AND idcategoria = @idCategoria";
            }

            if (!string.IsNullOrEmpty(idSubCategoria) && idSubCategoria != "0")
            {
                query += " AND idsubcat = @idSubCategoria";
            }

            if (!string.IsNullOrEmpty(idTipo) && idTipo != "0")
            {
                query += " AND idtipo = @idTipo";
            }

            // Crear la conexión a la base de datos
            using (SqlConnection conn = new SqlConnection(CadenaDeConexion))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Agregar los parámetros
                    if (!string.IsNullOrEmpty(idSeccion) && idSeccion != "0")
                    {
                        cmd.Parameters.AddWithValue("@idSeccion", idSeccion);
                    }

                    if (!string.IsNullOrEmpty(idCategoria) && idCategoria != "0")
                    {
                        cmd.Parameters.AddWithValue("@idCategoria", idCategoria);
                    }

                    if (!string.IsNullOrEmpty(idSubCategoria) && idSubCategoria != "0")
                    {
                        cmd.Parameters.AddWithValue("@idSubCategoria", idSubCategoria);
                    }

                    if (!string.IsNullOrEmpty(idTipo) && idTipo != "0")
                    {
                        cmd.Parameters.AddWithValue("@idTipo", idTipo);
                    }

                    // Abrir la conexión
                    conn.Open();

                    // Llenar el DataTable
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dtTareas);
                    }
                }
            }

            return dtTareas;
        }

        public DataTable obtenerTareasporSubcategorias(int idsubcat)
        {
            var query = @"SELECT * FROM tareas WHERE idSubCat = @idSubCat";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@idSubCat", idsubcat);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable obtenerTareaPorId(int idtarea)
        {
            var query = @"SELECT * FROM tareas WHERE idtarea = @idtarea";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@idtarea", idtarea);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable obtenertablatareas()
        {
            var query = @"SELECT 
                    tareas.idtarea,
                    tareaSecciones.descripcion AS seccionDescripcion,
                    tareaCategorias.descripcion AS categoriaDescripcion,
                    tareaSubCategorias.descripcion AS subCategoriaDescripcion,
                    tareaTipos.descripcion AS tipoDescripcion,
                    tareas.clave,
                    tareas.descripcion,
                    tareas.unidad,
                    tareas.precio_unitario
                FROM 
                    tareas
                LEFT JOIN
                    tareaSecciones ON tareas.idseccion = tareaSecciones.idSeccion
                LEFT JOIN
                    tareaCategorias ON tareas.idCategoria = tareaCategorias.idCategoria
                LEFT JOIN
                    tareaSubCategorias ON tareas.idSubCat = tareaSubCategorias.idSubCategoria
                LEFT JOIN
                    tareaTipos ON tareas.idTipo = tareaTipos.idTipo;";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt; // Cambia esta línea para devolver el DataTable
                    }
                }
            }
        }

        public DataTable ObtenerTareasPorPartida(int cotizacion, int partida)
        {
            var query = @"SELECT * FROM tareasCotizacion WHERE idCotizacion = @idCotizacion AND NumeroPartida = @partida";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@partida", partida);
                    cmd.Parameters.AddWithValue("@idCotizacion", cotizacion);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable ObtenerTareasPorId(int idTarea)
        {
            var query = @"SELECT * FROM tareasCotizacion WHERE idTareaCotizacion = @id";

            using (var conn = new SqlConnection(CadenaDeConexion))
            {
                conn.Open();

                using (var cmd = new SqlCommand(query, conn))
                {
                    // Declarar el parámetro y asignarle un valor
                    cmd.Parameters.AddWithValue("@id", idTarea);

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable BuscarTareas(string clave, string descripcion)
        {
            DataTable dt = new DataTable();

            string query = @"SELECT * FROM tareas WHERE (@clave IS NULL OR clave LIKE '%' + @clave + '%')
                     AND (@descripcion IS NULL OR descripcion LIKE '%' + @descripcion + '%')";

            using (SqlConnection conexion = new SqlConnection(CadenaDeConexion))
            {
                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@clave", string.IsNullOrEmpty(clave) ? (object)DBNull.Value : clave);
                    comando.Parameters.AddWithValue("@descripcion", string.IsNullOrEmpty(descripcion) ? (object)DBNull.Value : descripcion);

                    SqlDataAdapter da = new SqlDataAdapter(comando);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public DataTable ObtenerTpuTareaPorId(int idTarea)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(CadenaDeConexion))
            {
                string query = "SELECT [id], [idTarea], [familiacosto], [cantidad], [idMat], [DescripcionMat], [PrecioMat], [UnidadMat] FROM [ArcanetERP].[dbo].[tputarea] WHERE [idTarea] = @idTarea";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idTarea", idTarea);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public string GetNextClaveFromFolios()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(CadenaDeConexion))
                {
                    connection.Open();

                    // Iniciar una transacción para asegurar la consistencia
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Consultar el registro de folios activo para tareas
                            string querySelect = @"
                        SELECT idLogs, folioInicio, folioActivo, Serie
                        FROM folios 
                        WHERE Tareas = 1 AND activo = 1";

                            int idLogs = 0;
                            string folioInicio = "";
                            string folioActivo = "";
                            string serie = "";

                            using (SqlCommand command = new SqlCommand(querySelect, connection, transaction))
                            {
                                using (SqlDataReader reader = command.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        idLogs = Convert.ToInt32(reader["idLogs"]);
                                        folioInicio = reader["folioInicio"].ToString();
                                        folioActivo = reader["folioActivo"].ToString();
                                        serie = reader["Serie"].ToString();
                                    }
                                    else
                                    {
                                        transaction.Rollback();
                                        return "ERROR: No hay configuración de folios para tareas";
                                    }
                                }
                            }

                            // Validar que el folioActivo sea numérico
                            if (!int.TryParse(folioActivo, out int folioNumero))
                            {
                                transaction.Rollback();
                                return "ERROR: El folio activo no es un número válido";
                            }

                            // Construir la clave concatenando serie + folioActivo
                            string nuevaClave = $"{serie}{folioActivo}";

                            // Confirmar la transacción
                            transaction.Commit();

                            return nuevaClave;
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al obtener la siguiente clave de folios: " + ex.Message);
                return "ERROR: " + ex.Message;
            }
        }
        public void ActualizarFolioActivo()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(CadenaDeConexion))
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Primero obtener el folioActivo actual
                            string querySelect = @"
                        SELECT folioActivo 
                        FROM folios 
                        WHERE Tareas = 1 AND activo = 1";

                            int folioActual = 0;

                            using (SqlCommand command = new SqlCommand(querySelect, connection, transaction))
                            {
                                object result = command.ExecuteScalar();
                                if (result != null)
                                {
                                    folioActual = Convert.ToInt32(result);
                                }
                            }

                            // Incrementar el folioActivo
                            int nuevoFolio = folioActual + 1;

                            // Actualizar la tabla folios
                            string queryUpdate = @"
                        UPDATE folios 
                        SET folioActivo = @nuevoFolio
                        WHERE Tareas = 1 AND activo = 1";

                            using (SqlCommand command = new SqlCommand(queryUpdate, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@nuevoFolio", nuevoFolio);
                                command.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar el folio activo: " + ex.Message);
            }
        }


    }
}