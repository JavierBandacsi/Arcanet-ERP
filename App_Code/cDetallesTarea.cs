using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace despacho
{
    public class cDetallesTarea
    {
        private static string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

        public int IdDetalleTarea { get; set; }
        public int IdCotizacion { get; set; }
        public int IdTarea { get; set; }
        public int IdMaterial { get; set; }
        public int IdProyecto { get; set; }
        public string DescripcionMaterial { get; set; }
        public string FamiliaMaterial { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public string Estatus { get; set; }
        public DateTime FechaPedido { get; set; }
        public int NumeroPartida { get; set; }

        // Método para obtener cotizaciones con sus detalles paginados y estatus Solicitado
        public static Dictionary<int, List<cDetallesTarea>> ObtenerMaterialesPorCotizacionPaginado(int pageNumber, int pageSize, out int totalPages)
        {
            Dictionary<int, List<cDetallesTarea>> materialesPorCotizacion = new Dictionary<int, List<cDetallesTarea>>();
            int totalProjects;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Consulta para contar el total de cotizaciones con estatus Solicitado
                string countProjectsQuery = "SELECT COUNT(DISTINCT IdCotizacion) FROM DetallesTarea WHERE Estatus = 'Solicitado'";
                using (SqlCommand countCommand = new SqlCommand(countProjectsQuery, connection))
                {
                    totalProjects = (int)countCommand.ExecuteScalar();
                    totalPages = (int)Math.Ceiling((double)totalProjects / pageSize);
                }

                // Consulta para obtener las cotizaciones de la página actual con estatus Solicitado
                string projectsQuery = @"
                SELECT DISTINCT IdCotizacion
                FROM DetallesTarea
                WHERE Estatus = 'Solicitado'
                ORDER BY IdCotizacion
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                List<int> cotizacionIds = new List<int>();
                using (SqlCommand projectCommand = new SqlCommand(projectsQuery, connection))
                {
                    projectCommand.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                    projectCommand.Parameters.AddWithValue("@PageSize", pageSize);

                    using (SqlDataReader reader = projectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cotizacionIds.Add(reader.GetInt32(0));
                        }
                    }
                }

                if (cotizacionIds.Count > 0)
                {
                    // Consulta para obtener los detalles de cada cotización, solo estatus Pedido y ordenado por fechaPedido
                    string detailsQuery = @"
                    SELECT IdDetalleTarea, IdCotizacion, IdTarea, IdMaterial, IdProyecto, 
                           DescripcionMaterial, FamiliaMaterial, PrecioUnitario, Cantidad, 
                           Estatus, FechaPedido, NumeroPartida
                    FROM DetallesTarea
                    WHERE IdCotizacion IN (" + string.Join(",", cotizacionIds) + @") AND Estatus = 'Solicitado'
                    ORDER BY IdCotizacion, FechaPedido";

                    using (SqlCommand detailsCommand = new SqlCommand(detailsQuery, connection))
                    {
                        using (SqlDataReader reader = detailsCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                cDetallesTarea material = new cDetallesTarea
                                {
                                    IdDetalleTarea = reader.IsDBNull(0) ? 0 : reader.GetInt32(0),
                                    IdCotizacion = reader.IsDBNull(1) ? 0 : reader.GetInt32(1),
                                    IdTarea = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                                    IdMaterial = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                                    IdProyecto = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                                    DescripcionMaterial = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                    FamiliaMaterial = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                    PrecioUnitario = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                                    Cantidad = reader.IsDBNull(8) ? 0 : reader.GetInt32(8),
                                    Estatus = reader.IsDBNull(9) ? "" : reader.GetString(9),
                                    FechaPedido = reader.IsDBNull(10) ? DateTime.MinValue : reader.GetDateTime(10),
                                    NumeroPartida = reader.IsDBNull(11) ? 0 : reader.GetInt32(11)
                                };

                                if (!materialesPorCotizacion.ContainsKey(material.IdCotizacion))
                                {
                                    materialesPorCotizacion[material.IdCotizacion] = new List<cDetallesTarea>();
                                }
                                materialesPorCotizacion[material.IdCotizacion].Add(material);
                            }
                        }
                    }
                }
            }

            return materialesPorCotizacion;
        }
    }
}