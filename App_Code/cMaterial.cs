using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace despacho
{
    public class cMaterial
    {
        public int? IdMat { get; set; }
        public string DescripcionMat { get; set; }
        public string DepartamentoMat { get; set; }
        public int? IdUnidad { get; set; }
        public string UnidadMat { get; set; }
        public string ObservacionesMat { get; set; }
        public string RankingMat { get; set; }
        public decimal CostoUMat { get; set; }
        public string ProveedorMat { get; set; }
        public int? IdMoneda { get; set; }
        public string MonedaMat { get; set; }
        public string Codigo { get; set; }
        public string Almacen { get; set; }
        public string Area { get; set; }
        public string Rack { get; set; }
        public string Familia { get; set; }
        public string Inventario { get; set; }
        public string Retorno { get; set; }
        public int? IdProveedor { get; set; }
        public DateTime? FechaAutorizacion { get; set; }
        public DateTime? Vigencia { get; set; }
        public string Estatus { get; set; }
        public string Clave { get; set; }
        public string ClaveSat { get; set; }
        public int? IdDetSolicitud { get; set; }
        public int? IdArchivo { get; set; }
        public double? Ivamat { get; set; }
        public string FamiliaAnt { get; set; }
        public int? IdTipoMaterial { get; set; }

        // Método para obtener los materiales paginados
        public static List<cMaterial> ObtenerMaterialesPaginados(int pageNumber, int pageSize, out int totalPages, string searchTerm = "")
        {
            List<cMaterial> materiales = new List<cMaterial>();
            int totalRecords;

            using (SqlConnection connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["cnxCompras"].ConnectionString))
            {
                connection.Open();

                // Condición de filtro para búsqueda
                string searchFilter = "";
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    searchFilter = @" WHERE (
                Descripcionmat LIKE '%' + @SearchTerm + '%' OR 
                observacionesmat LIKE '%' + @SearchTerm + '%' OR 
                Proveedormat LIKE '%' + @SearchTerm + '%' OR
                monedamat LIKE '%' + @SearchTerm + '%' OR
                codigo LIKE '%' + @SearchTerm + '%'
            )";
                }

                // Consulta para contar el total de registros
                string countQuery = "SELECT COUNT(*) FROM ksroc.materiales" + searchFilter;
                using (SqlCommand countCommand = new SqlCommand(countQuery, connection))
                {
                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        countCommand.Parameters.AddWithValue("@SearchTerm", searchTerm);
                    }

                    totalRecords = (int)countCommand.ExecuteScalar();
                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                }

                // Consulta para obtener los materiales paginados con filtro de búsqueda
                string query = @"
            SELECT idmat, Descripcionmat, departamentomat, idUnidad, unidadmat, observacionesmat, rankingmat, costoumat,
                   Proveedormat, idMoneda, monedamat, codigo, almacen, area, rack, familia, inventario, retorno,
                   idproveedor, FechaAutorizacion, vigencia, estatus, clave, claveSat, iddetsolicitud, idArchivo, ivamat, familiaAnt, idTipoMaterial
            FROM ksroc.materiales" + searchFilter + @"
            ORDER BY idmat
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                    command.Parameters.AddWithValue("@PageSize", pageSize);

                    if (!string.IsNullOrEmpty(searchTerm))
                    {
                        command.Parameters.AddWithValue("@SearchTerm", searchTerm);
                    }

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cMaterial material = new cMaterial
                            {
                                IdMat = reader.IsDBNull(reader.GetOrdinal("idmat")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("idmat")),
                                DescripcionMat = reader.IsDBNull(reader.GetOrdinal("Descripcionmat")) ? null : reader.GetString(reader.GetOrdinal("Descripcionmat")),
                                DepartamentoMat = reader.IsDBNull(reader.GetOrdinal("departamentomat")) ? null : reader.GetString(reader.GetOrdinal("departamentomat")),
                                IdUnidad = reader.IsDBNull(reader.GetOrdinal("idUnidad")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("idUnidad")),
                                UnidadMat = reader.IsDBNull(reader.GetOrdinal("unidadmat")) ? null : reader.GetString(reader.GetOrdinal("unidadmat")),
                                ObservacionesMat = reader.IsDBNull(reader.GetOrdinal("observacionesmat")) ? null : reader.GetString(reader.GetOrdinal("observacionesmat")),
                                RankingMat = reader.IsDBNull(reader.GetOrdinal("rankingmat")) ? null : reader.GetString(reader.GetOrdinal("rankingmat")),
                                CostoUMat = reader.IsDBNull(reader.GetOrdinal("costoumat")) ? 0 : reader.GetDecimal(reader.GetOrdinal("costoumat")),
                                ProveedorMat = reader.IsDBNull(reader.GetOrdinal("Proveedormat")) ? null : reader.GetString(reader.GetOrdinal("Proveedormat")),
                                IdMoneda = reader.IsDBNull(reader.GetOrdinal("idMoneda")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("idMoneda")),
                                MonedaMat = reader.IsDBNull(reader.GetOrdinal("monedamat")) ? null : reader.GetString(reader.GetOrdinal("monedamat")),
                                Codigo = reader.IsDBNull(reader.GetOrdinal("codigo")) ? null : reader.GetString(reader.GetOrdinal("codigo")),
                                Almacen = reader.IsDBNull(reader.GetOrdinal("almacen")) ? null : reader.GetString(reader.GetOrdinal("almacen")),
                                Area = reader.IsDBNull(reader.GetOrdinal("area")) ? null : reader.GetString(reader.GetOrdinal("area")),
                                Rack = reader.IsDBNull(reader.GetOrdinal("rack")) ? null : reader.GetString(reader.GetOrdinal("rack")),
                                Familia = reader.IsDBNull(reader.GetOrdinal("familia")) ? null : reader.GetString(reader.GetOrdinal("familia")),
                                Inventario = reader.IsDBNull(reader.GetOrdinal("inventario")) ? null : reader.GetString(reader.GetOrdinal("inventario")),
                                Retorno = reader.IsDBNull(reader.GetOrdinal("retorno")) ? null : reader.GetString(reader.GetOrdinal("retorno")),
                                IdProveedor = reader.IsDBNull(reader.GetOrdinal("idproveedor")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("idproveedor")),
                                FechaAutorizacion = reader.IsDBNull(reader.GetOrdinal("FechaAutorizacion")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("FechaAutorizacion")),
                                Vigencia = reader.IsDBNull(reader.GetOrdinal("vigencia")) ? (DateTime?)null : reader.GetDateTime(reader.GetOrdinal("vigencia")),
                                Estatus = reader.IsDBNull(reader.GetOrdinal("estatus")) ? null : reader.GetString(reader.GetOrdinal("estatus")),
                                Clave = reader.IsDBNull(reader.GetOrdinal("clave")) ? null : reader.GetString(reader.GetOrdinal("clave")),
                                ClaveSat = reader.IsDBNull(reader.GetOrdinal("claveSat")) ? null : reader.GetString(reader.GetOrdinal("claveSat")),
                                IdDetSolicitud = reader.IsDBNull(reader.GetOrdinal("iddetsolicitud")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("iddetsolicitud")),
                                IdArchivo = reader.IsDBNull(reader.GetOrdinal("idArchivo")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("idArchivo")),
                                Ivamat = reader.IsDBNull(reader.GetOrdinal("ivamat")) ? (double?)null : reader.GetDouble(reader.GetOrdinal("ivamat")),
                                FamiliaAnt = reader.IsDBNull(reader.GetOrdinal("familiaAnt")) ? null : reader.GetString(reader.GetOrdinal("familiaAnt")),
                                IdTipoMaterial = reader.IsDBNull(reader.GetOrdinal("idTipoMaterial")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("idTipoMaterial"))
                            };
                            materiales.Add(material);
                        }
                    }
                }
            }

            return materiales;
        }
    }
}