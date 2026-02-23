using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace despacho
{
    public class cRequisitor
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string ClaveCliente { get; set; }
        public string NombreCliente { get; set; }
        public bool Activo { get; set; }

        string CadenaDeConexion = string.Empty;

        public cRequisitor()
        {
            CadenaDeConexion = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
        }

        public cRequisitor(int id)
        {
            this.Id = id;

            CadenaDeConexion = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;
        }

        #region ObtenerDatos
        public void ObtenerDatosById()
        {
            string query = @" SELECT * FROM dbo.Requisitores
                                WHERE Id = @id AND Eliminado IS NULL";

            try
            {
                using (var conn = new SqlConnection(CadenaDeConexion))
                {
                    conn.Open();

                    using (var command = new SqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@id", Id);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Nombre = reader.GetString(reader.GetOrdinal("Nombre"));
                                Email = reader.GetString(reader.GetOrdinal("Email"));
                                ClaveCliente = reader.GetString(reader.GetOrdinal("ClaveCliente"));
                                Activo = reader.GetBoolean(reader.GetOrdinal("Activo"));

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

        public DataTable ObtenerRequisitores(string id = "", string ClaveCliente = "", string nombre = "")
        {
            string query = @"   SELECT R.*, C.nombre AS NombreCliente
                                FROM dbo.Requisitores R
	                                LEFT JOIN dbo.clientes C ON C.id = R.ClaveCliente
                                WHERE (R.id = @id OR @id = '') AND (R.ClaveCliente = @ClaveCliente OR @ClaveCliente = '')
                                    AND (R.nombre LIKE @nombre OR @nombre = '') AND R.Eliminado IS NULL AND R.Activo = 1";

            try
            {
                using (var conn = new SqlConnection(CadenaDeConexion))
                {
                    conn.Open();

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        // Declarar el parámetro y asignarle un valor
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.Parameters.AddWithValue("@ClaveCliente", ClaveCliente);
                        cmd.Parameters.AddWithValue("@nombre", nombre);

                        using (var da = new SqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            da.Fill(dt);
                            return dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
                //Console.WriteLine($"Ocurrió un error: {ex.Message}");
            }
        }
        #endregion

        #region Alta, baja y modificacion
        public void UpdateRequisitor()
        {
            try
            {
                string query = @"UPDATE requisitores 
                                SET Nombre = @nombre, Email = @email, Activo = @activo, ClaveCliente = @claveCliente 
                                WHERE id = @id";
                using (SqlConnection conn = new SqlConnection(CadenaDeConexion))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@email", Email));
                        cmd.Parameters.Add(new SqlParameter("@activo", Activo));
                        cmd.Parameters.Add(new SqlParameter("@claveCliente", ClaveCliente));
                        cmd.Parameters.Add(new SqlParameter("@id", Id));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public void InsertRequisitor()
        {
            try
            {
                string query = @"INSERT INTO requisitores (nombre, email, activo, clavecliente) 
                                VALUES (@nombre, @email, @activo, @claveCliente)";
                using (SqlConnection conn = new SqlConnection(CadenaDeConexion))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@nombre", Nombre));
                        cmd.Parameters.Add(new SqlParameter("@email", Email));
                        cmd.Parameters.Add(new SqlParameter("@activo", Activo));
                        cmd.Parameters.Add(new SqlParameter("@claveCliente", ClaveCliente));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        public void EliminarRequisitor()
        {
            try
            {
                string query = @"UPDATE Requisitores SET Eliminado = 1 WHERE Id = @Id";
                using (SqlConnection conn = new SqlConnection(CadenaDeConexion))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add(new SqlParameter("@Id", Id));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        #endregion
    }
}