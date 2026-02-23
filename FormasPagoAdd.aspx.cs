using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class FormasPagoAdd : System.Web.UI.Page
    {
        cFormasPagoSAT cFPS = new cFormasPagoSAT();
        cUtilidades cUtl = new cUtilidades();
        protected void Page_Load(object sender, EventArgs e)
        {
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
            cFPS.codigo = int.Parse(txtCodigo.Text);
            cFPS.descripcion = txtDescripcion.Text;

            if (cFPS.existe(cFPS.codigo))
            {
                lblError.Text = "Ya existe la forma de pago, favor de revisar si es otro tipo de forma de pago";
            }
            else
            {
                cFPS.insertar();
                Response.Redirect("formaspago.aspx");
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("formaspago.aspx");
        }
    }
}
