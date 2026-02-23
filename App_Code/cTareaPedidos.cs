using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace despacho
{
    public class cTareaPedidos
    {
        string CadenaDeConexion = string.Empty;

        public int cIdDetalleTarea { get; set; }
        public int cIdTarea { get; set; }
        public int cIdCotizacion { get; set; }
        public int cidTareaCotizacion { get; set; }
        public decimal cSaldo { get; set; }

        public cTareaPedidos()
        {
            CadenaDeConexion = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
        }

        public DataTable GetInfoTaskById(int IdDetalleTarea)
        {
            var query = @"SELECT
                            DetallesTarea.IdDetalleTarea,
                            DetallesTarea.idTarea,
                            DetallesTarea.DescripcionMaterial,
                            DetallesTarea.FamiliaMaterial,
                            DetallesTarea.UnidadMaterial,
                            DetallesTarea.Cantidad,
                            DetallesTarea.Estatus,
                            DetallesTarea.FechaPedido,
                            tareasCotizacion.descripcion AS descripcionTarea
                        FROM
                            DetallesTarea
                        LEFT JOIN 
                            tareasCotizacion ON DetallesTarea.idTarea = tareasCotizacion.idTareaCotizacion
                        WHERE
                            IdDetalleTarea = @IdDetalleTarea;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@IdDetalleTarea", IdDetalleTarea);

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

        public DataTable GetSaldoByMaterialId(int IdDetalleTarea)
        {
            var query = @"SELECT 
                            DetallesTarea.idDetalleTarea,
                            DetallesTarea.cantidad AS cantidadTotal,
                            COALESCE(DetallesTarea.cantidad - SUM(pedidos.cantidadPedido), DetallesTarea.cantidad) AS saldo
                        FROM 
                            DetallesTarea
                        LEFT JOIN 
                            pedidos ON DetallesTarea.idDetalleTarea = pedidos.idDetalleTarea
                        WHERE
                            DetallesTarea.idDetalleTarea = @IdDetalleTarea
                        GROUP BY 
                            DetallesTarea.idDetalleTarea, DetallesTarea.cantidad;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@IdDetalleTarea", IdDetalleTarea);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public DataTable GetOrdersByMaterialId(int IdDetalleTarea)
        {
            var query = @"SELECT
                            pedidos.idPedido,
                            pedidos.idDetalleTarea,
                            pedidos.idCotizacion,
                            pedidos.cantidadPedido,
                            pedidos.estatusPedido,
                            pedidos.fechaPedido,
                            pedidos.fechaRequerido
                        FROM
                            pedidos
                        WHERE IdDetalleTarea = @IdDetalleTarea
                        ORDER BY
                            pedidos.fechaPedido DESC;
                            ";

            using (var sqlConnection = new SqlConnection(CadenaDeConexion))
            {
                sqlConnection.Open();

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@IdDetalleTarea", IdDetalleTarea);

                    using (var sqlAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        var dataTable = new DataTable();
                        sqlAdapter.Fill(dataTable);
                        return dataTable;
                    }
                }
            }
        }

        public bool CreateNewOrder(int idDetalleTarea, int idCotizacion, decimal cantidadPedido, DateTime fechaRequerido, int idUsuarioSolicitado)
        {
            var query = @"INSERT INTO 
                    pedidos (idDetalleTarea, idCotizacion, cantidadPedido, estatusPedido, fechaPedido, fechaRequerido,idUsuarioSolicitado)
                  VALUES (@idDetalleTarea, @idCotizacion, @cantidadPedido, @estatusPedido, GETDATE(), @fechaRequerido,@idUsuarioSolicitado);
                ";
            try
            {
                using (var sqlConnection = new SqlConnection(CadenaDeConexion))
                {
                    sqlConnection.Open();
                    using (var sqlCommand = new SqlCommand(query, sqlConnection))
                    {
                        sqlCommand.Parameters.AddWithValue("@idDetalleTarea", idDetalleTarea);
                        sqlCommand.Parameters.AddWithValue("@idCotizacion", idCotizacion);
                        sqlCommand.Parameters.AddWithValue("@cantidadPedido", cantidadPedido);
                        sqlCommand.Parameters.AddWithValue("@fechaRequerido", fechaRequerido);
                        sqlCommand.Parameters.AddWithValue("@estatusPedido", "Solicitado");
                        sqlCommand.Parameters.AddWithValue("@idUsuarioSolicitado", idUsuarioSolicitado);
                        sqlCommand.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el pedido: {ex.Message}");
                return false;
            }
        }

    }
}

