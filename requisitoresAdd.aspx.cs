using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho {
    public partial class requisitoresAdd : System.Web.UI.Page {
        cRequisitor cRequisitor;
        cClientes cCliente;
        protected void Page_Load(object sender, EventArgs e) {
            cRequisitor = new cRequisitor();
            cCliente = new cClientes();
            if (!IsPostBack) {
                cCliente.idSucursal = int.Parse(Request.Cookies["ksroc"]["idSucursal"]);
                DataTable dtCliente = cCliente.buscarClientes();
                cCliente.id = int.Parse(Request.QueryString["clave"]);

                ddlCliente.DataSource = dtCliente;
                ddlCliente.DataValueField = "id";
                ddlCliente.DataTextField = "nombre";
                ddlCliente.DataBind();

                ddlCliente.SelectedValue = cCliente.id.ToString();
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e) {
            
            cRequisitor.Nombre = txtNombreRequisitor.Text;
            cRequisitor.Email = txtEmail.Text;
            cRequisitor.Activo = chbxDirecto.Checked;
            cRequisitor.ClaveCliente = ddlCliente.SelectedValue;

            cRequisitor.InsertRequisitor();

            Response.Redirect("requisitores.aspx?clave=" + cRequisitor.ClaveCliente);
        }

        protected void btnCancelar_Click(object sender, EventArgs e) {
            Response.Redirect("requisitores.aspx?clave=" + int.Parse(Request.QueryString["clave"]));
        }
    }
}