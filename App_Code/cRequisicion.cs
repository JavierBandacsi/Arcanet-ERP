using System;
using System.Configuration;
using System.Data.SqlClient;

namespace despacho
{
    public class cRequisicion
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["cnxCompras"].ConnectionString;

        public int IdRe { get; set; }
        public int? IdUsuRe { get; set; }
        public string UsuarioRe { get; set; }
        public int? MTotalRe { get; set; }
        public DateTime? FechaRe { get; set; }
        public DateTime? FreqRe { get; set; }
        public int? SubtotalRe { get; set; }
        public int? IvaRe { get; set; }
        public string MotivoRe { get; set; }
        public string DepRe { get; set; }
        public string ProyectoRe { get; set; }
        public int? IdEquipo { get; set; }
        public string EquipoRe { get; set; }
        public int? IdEstacion { get; set; }
        public string Estacion { get; set; }
        public string Status { get; set; }
        public int? IdProRe { get; set; }
        public string ProveedorRe { get; set; }
        public DateTime? FaProRe { get; set; }
        public string DepartamentoRe { get; set; }
        public DateTime? Fe1 { get; set; }
        public DateTime? Fr1 { get; set; }
        public string R1 { get; set; }
        public DateTime? Fe2 { get; set; }
        public DateTime? Fr2 { get; set; }
        public string R2 { get; set; }
        public DateTime? Fe3 { get; set; }
        public DateTime? Fr3 { get; set; }
        public string R3 { get; set; }
        public DateTime? Fe4 { get; set; }
        public DateTime? Fr4 { get; set; }
        public int? NoApr { get; set; }
        public string Clave { get; set; }
        public string OCompra { get; set; }
        public string Factura { get; set; }
        public string Factura2 { get; set; }
        public int? IdMoneda { get; set; }
        public string Moneda { get; set; }
        public DateTime? FechaOc1 { get; set; }
        public string GerenteAreaReq { get; set; }
        public string ObservacionesReq { get; set; }
        public string AreaRe { get; set; }
        public DateTime? FechaEntReq { get; set; }
        public int? IdSol { get; set; }
        public int? Proveedor1 { get; set; }
        public float? Precio1 { get; set; }
        public string ObsProv1 { get; set; }
        public int? Proveedor2 { get; set; }
        public float? Precio2 { get; set; }
        public string ObsProv2 { get; set; }
        public int? Proveedor3 { get; set; }
        public float? Precio3 { get; set; }
        public string ObsProv3 { get; set; }
        public string EnviaCorreo { get; set; }
        public int? Presupuesto { get; set; }
        public float? DescuentoRequi { get; set; }
        public DateTime? FechaDescuentoRequi { get; set; }
        public string ReqFactura { get; set; }
        public string CentroCostoReq { get; set; }
        public string EstacionReq { get; set; }
        public string PresupuestoReq { get; set; }
        public string ProyectoCompras { get; set; }
        public int? IdCuenta { get; set; }
        public int? IdPresupuesto { get; set; }

        // Método para insertar una nueva requisición en la base de datos y devolver el ID generado
        public int InsertarRequisicion()
        {
            int nuevoIdRequisicion = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO ksroc.requisicion (motivore, proveere, departamentore, idequipo, Equipore, areare, Proyectore, 
                        Freqre, idMoneda, status, Fechare, usuariore, gerenteareareq, estacion, idprore, idusure, moneda, clave, 
                        presupuesto, reqFactura, fechaentreq, centrocostoreq, estacionreq, presupuestoreq, proyectoCompras, 
                        idCuenta, idPresupuesto) 
                        VALUES (@MotivoRe, @ProveedorRe, @DepartamentoRe, @IdEquipo, @EquipoRe, @AreaRe, @ProyectoRe, 
                        GETDATE(), @IdMoneda, @Status, @FechaRe, @UsuarioRe, @GerenteAreaReq, @Estacion, @IdProRe, 
                        @IdUsuRe, @Moneda, @Clave, @Presupuesto, @ReqFactura, @FechaEntReq, @CentroCostoReq, 
                        @EstacionReq, @PresupuestoReq, @ProyectoCompras, @IdCuenta, @IdPresupuesto);
                        SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection);

                // Agregar parámetros de manera condicional para valores nulos
                command.Parameters.AddWithValue("@MotivoRe", MotivoRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ProveedorRe", ProveedorRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@DepartamentoRe", DepartamentoRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IdEquipo", IdEquipo ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EquipoRe", EquipoRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@AreaRe", AreaRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ProyectoRe", ProyectoRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IdMoneda", IdMoneda ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Status", Status ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@FechaRe", FechaRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@UsuarioRe", UsuarioRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@GerenteAreaReq", GerenteAreaReq ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Estacion", Estacion ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IdProRe", IdProRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IdUsuRe", IdUsuRe ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Moneda", Moneda ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Clave", Clave ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Presupuesto", Presupuesto ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ReqFactura", ReqFactura ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@FechaEntReq", FechaEntReq ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CentroCostoReq", CentroCostoReq ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EstacionReq", EstacionReq ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@PresupuestoReq", PresupuestoReq ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ProyectoCompras", ProyectoCompras ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IdCuenta", IdCuenta ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IdPresupuesto", IdPresupuesto ?? (object)DBNull.Value);

                connection.Open();
                nuevoIdRequisicion = Convert.ToInt32(command.ExecuteScalar()); // Obtener el ID generado
                this.IdRe = nuevoIdRequisicion; // Asignar el ID a la propiedad del objeto
            }

            return nuevoIdRequisicion;
        }
    }
}