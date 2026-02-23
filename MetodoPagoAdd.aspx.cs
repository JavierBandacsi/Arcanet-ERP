using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class MetodoPagoAdd : System.Web.UI.Page
    {
        MetodoPagos metodo;
        cUtilidades cUtl = new cUtilidades();

        protected void Page_Load(object sender, EventArgs e)
        {
            metodo = new MetodoPagos();
            try
            {
                cUtl.idUsuarioActivo = int.Parse(Request.Cookies["ksroc"]["id"]);
                if (!IsPostBack)
                {

                }
            }
            catch (Exception)
            {

            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            metodo.forma_pago = txtClave.Text;
            metodo.descripcion = txtDescripcion.Text;

            if (metodo.existeMetodo())
            {
                lblError.Text = "El Método de Pago ya existe.";
            }
            else
            {
                metodo.idUsuario = int.Parse(Request.Cookies["ksroc"]["id"]);
                metodo.insertar();

                Response.Redirect("MetodoPago.aspx");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("MetodoPago.aspx");
        }
    }
}