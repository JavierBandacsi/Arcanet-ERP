using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class MaterialesAgregados : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // No se necesita cargar nada aquí ya que la vista usa JavaScript para cargar el carrito
            }
        }

        protected void btnRegresar_Click(object sender, EventArgs e)
        {
            // Redirige a la página de ListaDeMateriales
            Response.Redirect("ListaDeMateriales.aspx");
        }

        [WebMethod]
        public static string GuardarRequisicion(string carrito)
        {
            try
            {
                List<dynamic> carritoList = JsonConvert.DeserializeObject<List<dynamic>>(carrito);
                int idRequisicion = EnviarRequisicion(carritoList); // Ahora devuelve el ID de la requisición
                return idRequisicion.ToString(); // Devolver el ID como respuesta
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        private static int EnviarRequisicion(List<dynamic> carrito)
        {
            // Crear una nueva requisición
            cRequisicion nuevaRequisicion = new cRequisicion
            {
                UsuarioRe = "Administrador",
                IdUsuRe = 1,
                FechaRe = DateTime.Now,
                FreqRe = DateTime.Now,
                MotivoRe = "Compra de materiales",
                DepRe = "Compras",
                ProyectoRe = "Materiales de construccion almacen 1",
                Estacion = "Planta 1",
                Status = "Pendiente",
                IdProRe = 211,
                ProveedorRe = "General",
                DepartamentoRe = "Compras",
                IdMoneda = 1,
                Moneda = "1",
                CentroCostoReq = "Costo",
                EstacionReq = "Materiales",
                MTotalRe = (int?)Math.Round(carrito.Sum(item => (decimal)((item.CostoUMat ?? item.PrecioUnitario ?? 0) * (item.Cantidad ?? 1))), 0, MidpointRounding.AwayFromZero),
                SubtotalRe = (int?)Math.Round(carrito.Sum(item => (decimal)((item.CostoUMat ?? item.PrecioUnitario ?? 0) * (item.Cantidad ?? 1))), 0, MidpointRounding.AwayFromZero),
                IvaRe = (int?)Math.Round(carrito.Sum(item => (decimal)((item.CostoUMat ?? item.PrecioUnitario ?? 0) * 0.16m * (item.Cantidad ?? 1))), 0, MidpointRounding.AwayFromZero),
                Clave = "1",
                AreaRe = "Compras",
            };

            // Insertar la requisición y obtener el ID generado
            nuevaRequisicion.InsertarRequisicion();
            int idRequisicion = nuevaRequisicion.IdRe;

            // Insertar los detalles de remisión
            foreach (var material in carrito)
            {
                try
                {
                    cDetRemision nuevoMaterial = new cDetRemision
                    {
                        CodDr = material.IdMat ?? material.IdMaterial,
                        CantDr = (float?)(material.Cantidad ?? 1), // Asignando como float
                        UniDr = material.UnidadMat ?? "N/A",
                        CostoUDr = (float?)(material.CostoUMat ?? material.PrecioUnitario ?? 0),
                        CostoTDr = (float?)((material.CostoUMat ?? material.PrecioUnitario ?? 0) * (material.Cantidad ?? 1)),
                        NReqDr = idRequisicion,
                        MonedaDr = material.MonedaMat ?? "MXP",
                        DescDr = material.DescripcionMat ?? material.DescripcionMaterial ?? "N/A",
                        IvaDr = 0.16f,
                        IvaTotal = (float?)((material.CostoUMat ?? material.PrecioUnitario ?? 0) * 0.16f * (material.Cantidad ?? 1)),
                        Fecha = DateTime.Now,
                        Usuario = "Administrador",
                        Saldo = 1f, // Asignando como float
                        CodigoRe = "1"
                    };
                    nuevoMaterial.InsertarOActualizarDetRemision();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al insertar el material {material.IdMat ?? material.IdMaterial}: {ex.Message}");
                }
            }

            // Devolver el ID de la requisición
            return idRequisicion;
        }
    }
}