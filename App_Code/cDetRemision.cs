using System;
using System.Configuration;
using System.Data.SqlClient;

namespace despacho
{
    public class cDetRemision
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["cnxCompras"].ConnectionString;

        public int IdDr { get; set; }
        public string CtaContDr { get; set; }
        public int? CodDr { get; set; }
        public float? CantDr { get; set; }
        public string UniDr { get; set; }
        public DateTime? FrecepDr { get; set; }
        public float? CostoUDr { get; set; }
        public float? CostoTDr { get; set; }
        public int NReqDr { get; set; }
        public string MonedaDr { get; set; }
        public string DescDr { get; set; }
        public float? TCambioDr { get; set; }
        public DateTime? A1 { get; set; }
        public DateTime? Fa1 { get; set; }
        public DateTime? A2 { get; set; }
        public DateTime? Fa2 { get; set; }
        public DateTime? A3 { get; set; }
        public DateTime? Fa3 { get; set; }
        public string CodigoRe { get; set; }
        public float? Saldo { get; set; }
        public string Usuario { get; set; }
        public DateTime? Fecha { get; set; }
        public float? IvaDr { get; set; }
        public float? IvaTotal { get; set; }

        // Método para insertar un nuevo detalle de remisión en la base de datos
        public void InsertarOActualizarDetRemision()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Verificar si el registro ya existe
                string verificarQuery = "SELECT Cantdr, costotdr, ivatotal FROM ksroc.detremision WHERE nreqdr = @NReqDr AND Coddr = @CodDr";
                SqlCommand verificarCommand = new SqlCommand(verificarQuery, connection);
                verificarCommand.Parameters.AddWithValue("@NReqDr", NReqDr);
                verificarCommand.Parameters.AddWithValue("@CodDr", CodDr ?? (object)DBNull.Value);

                using (SqlDataReader reader = verificarCommand.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        // Actualizar si ya existe
                        reader.Close();
                        string updateQuery = "UPDATE ksroc.detremision SET Cantdr = Cantdr + @CantDr, Costotdr = Costotdr + @CostoTDr, ivatotal = ivatotal + @IvaTotal WHERE nreqdr = @NReqDr AND Coddr = @CodDr";
                        SqlCommand updateCommand = new SqlCommand(updateQuery, connection);
                        updateCommand.Parameters.AddWithValue("@CantDr", CantDr ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@CostoTDr", CostoTDr ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@IvaTotal", IvaTotal ?? (object)DBNull.Value);
                        updateCommand.Parameters.AddWithValue("@NReqDr", NReqDr);
                        updateCommand.Parameters.AddWithValue("@CodDr", CodDr ?? (object)DBNull.Value);
                        updateCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        // Insertar nuevo si no existe
                        reader.Close();
                        string insertQuery = @"INSERT INTO ksroc.detremision (Ctacontdr, Coddr, Cantdr, Unidr, Frecepdr, costoudr, costotdr, nreqdr, 
                                        Monedadr, descdr, tcambiodr, a1, fa1, a2, fa2, a3, fa3, codigore, saldo, usuario, fecha, ivadr, ivatotal) 
                                       VALUES (@CtaContDr, @CodDr, @CantDr, @UniDr, @FrecepDr, @CostoUDr, @CostoTDr, @NReqDr, 
                                               @MonedaDr, @DescDr, @TCambioDr, @A1, @Fa1, @A2, @Fa2, @A3, @Fa3, @CodigoRe, @Saldo, 
                                               @Usuario, @Fecha, @IvaDr, @IvaTotal)";

                        SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                        insertCommand.Parameters.AddWithValue("@CtaContDr", CtaContDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@CodDr", CodDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@CantDr", CantDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@UniDr", UniDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@FrecepDr", FrecepDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@CostoUDr", CostoUDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@CostoTDr", CostoTDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@NReqDr", NReqDr);
                        insertCommand.Parameters.AddWithValue("@MonedaDr", MonedaDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@DescDr", DescDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@TCambioDr", TCambioDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@A1", A1 ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Fa1", Fa1 ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@A2", A2 ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Fa2", Fa2 ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@A3", A3 ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Fa3", Fa3 ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@CodigoRe", CodigoRe ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Saldo", Saldo ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Usuario", Usuario ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@Fecha", Fecha ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@IvaDr", IvaDr ?? (object)DBNull.Value);
                        insertCommand.Parameters.AddWithValue("@IvaTotal", IvaTotal ?? (object)DBNull.Value);
                        insertCommand.ExecuteNonQuery();
                    }
                }
            }
        }

    }
}