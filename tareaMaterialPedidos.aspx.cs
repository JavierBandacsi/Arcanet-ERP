using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Media.Media3D;

namespace despacho
{
    public partial class tareaMaterialPedidos : System.Web.UI.Page
    {
        cTareaPedidos cTareaPedidos = new cTareaPedidos();
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetNoStore();
            try
            {
                if (!IsPostBack)
                {
                    cargarRedireccion();
                    setInfo();
                    getInfoQuoteById();
                    getInfoTaskById();
                    setResidueMaterial();
                    getOrders();
                    VisibePanelOrder();


                }
            }
            catch (Exception)
            {
                // Considera agregar manejo de errores aquí
            }
        }

        private void cargarRedireccion()
        {
            string idCotizacion = Request.QueryString["idCotizacion"];
            string idTareaCotizacion = Request.QueryString["idTareaCotizacion"];

            if (string.IsNullOrEmpty(idTareaCotizacion))
            {
                linkRedireccion.NavigateUrl = $"tareaPedirMaterialCotizacion.aspx?idCotizacion={idCotizacion}";
                linkRedireccion.Text = "/Regresar a Materiales de Cotizacion";
            }
            else
            {
                linkRedireccion.NavigateUrl = $"tareaPedirMaterial.aspx?idCotizacion={idCotizacion}&idTareaCotizacion={idTareaCotizacion}";
                linkRedireccion.Text = "/Regresar a Materiales de Tarea";
            }
        }

        protected void setInfo()
        {
            cTareaPedidos.cIdCotizacion = int.Parse(Request.QueryString["idCotizacion"]);
            cTareaPedidos.cIdDetalleTarea = int.Parse(Request.QueryString["IdDetalleTarea"]);
        }

        protected void getInfoQuoteById()
        {
            DataTable cotizacionInfo = cTareaPedidos.GetInfoQuoteById(cTareaPedidos.cIdCotizacion);

            if (cotizacionInfo.Rows.Count > 0)
            {
                DataRow row = cotizacionInfo.Rows[0];
                lblFolio.Text = row["folio"].ToString();
                lblNombreCliente.Text = row["nombreCliente"].ToString();
                lblIdNombreProyecto.Text = row["nombreProyecto"].ToString();
            }
        }

        protected void getInfoTaskById()
        {
            DataTable cotizacionInfo = cTareaPedidos.GetInfoTaskById(cTareaPedidos.cIdDetalleTarea);

            if (cotizacionInfo.Rows.Count > 0)
            {
                DataRow row = cotizacionInfo.Rows[0];
                lblTareaDescripcion.Text = row["descripcionTarea"].ToString();
                lblDescripcionMaterial.InnerText = row["DescripcionMaterial"].ToString();
                lblFamiliaMaterial.Text = row["FamiliaMaterial"].ToString();
                lblUnidadMaterial.Text = row["UnidadMaterial"].ToString();
                lblCantidadMaterial.Text = row["Cantidad"].ToString();

                cTareaPedidos.cIdTarea = int.Parse(row["idTarea"].ToString());

            }
        }

        protected void setResidueMaterial()
        {
            DataTable residueMaterial = cTareaPedidos.GetSaldoByMaterialId(cTareaPedidos.cIdDetalleTarea);

            if (residueMaterial.Rows.Count > 0)
            {
                DataRow row = residueMaterial.Rows[0];
                lblCantidadMaterialSaldo.Text = row["saldo"].ToString();
                cTareaPedidos.cSaldo = decimal.Parse(row["saldo"].ToString());
                txtSaldo.Text = cTareaPedidos.cSaldo.ToString();
            }
        }

        protected void setResidueMaterialValue()
        {
            DataTable residueMaterial = cTareaPedidos.GetSaldoByMaterialId(cTareaPedidos.cIdDetalleTarea);

            if (residueMaterial.Rows.Count > 0)
            {
                DataRow row = residueMaterial.Rows[0];
                cTareaPedidos.cSaldo = decimal.Parse(row["saldo"].ToString());
            }
        }

        protected void VisibePanelOrder()
        {
            if (cTareaPedidos.cSaldo == 0)
            {
                UpdatePanelSolicitar.Visible = false;
                return;
            }
            UpdatePanelSolicitar.Visible = true;
            return;
        }

        protected void getOrders()
        {
            // Obtener los pedidos relacionados con el material
            DataTable orders = cTareaPedidos.GetOrdersByMaterialId(cTareaPedidos.cIdDetalleTarea);

            // Verificar si hay datos
            if (orders.Rows.Count > 0)
            {
                // Asignar los datos al ListView
                ListViewPedidos.DataSource = orders;
                ListViewPedidos.DataBind();
            }
            else
            {
                // Asignar nulo para mostrar la plantilla vacía (EmptyDataTemplate)
                ListViewPedidos.DataSource = null;
                ListViewPedidos.DataBind();
            }
        }
        protected void btnSolicitar_Click(object sender, EventArgs e)
        {
            setInfo();
            setResidueMaterialValue();
            decimal cantidadPedido = decimal.Parse(txtSaldo.Text);
            DateTime fechaRequerida = DateTime.Parse(txtFechaRequerida.Text);
            int idUsuarioSolicitado = int.Parse(Request.Cookies["ksroc"]["id"]);

            // Validación: Verifica que cantidadPedido no exceda el saldo
            if (cantidadPedido > cTareaPedidos.cSaldo)
            {
                // Mostrar mensaje de error con las variables
                string mensajeError = $"La cantidad solicitada ({cantidadPedido}) no puede ser mayor al saldo disponible ({cTareaPedidos.cSaldo}).";
                ScriptManager.RegisterStartupScript(this, GetType(), "showAlert",
                    $"showTemporaryAlert('{mensajeError}', 'alert-warning');", true);
                return; // Detiene la ejecución
            }


            bool success = cTareaPedidos.CreateNewOrder(cTareaPedidos.cIdDetalleTarea, cTareaPedidos.cIdCotizacion, cantidadPedido, fechaRequerida, idUsuarioSolicitado);

            if (success)
            {
                // Mostrar alerta de éxito
                ScriptManager.RegisterStartupScript(this, GetType(), "showAlert",
                    "showTemporaryAlert('Pedido creado correctamente.', 'alert-success');", true);

                // Refresca los datos
                getOrders();
                setResidueMaterial();
                txtFechaRequerida.Text = string.Empty;
            }
            else
            {
                // Mostrar alerta de error
                ScriptManager.RegisterStartupScript(this, GetType(), "showAlert",
                    "showTemporaryAlert('Error al crear el pedido.', 'alert-danger');", true);
            }
        }
    }
}