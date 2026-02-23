using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho {
    public partial class requisitoresMod : System.Web.UI.Page {
        cRequisitor cRequisitor;
        cClientes cCliente;
        protected void Page_Load(object sender, EventArgs e) {
            cRequisitor = new cRequisitor();
            cCliente = new cClientes();
            if (!IsPostBack) {
                int id = int.Parse(Request.QueryString["id"]);
                cRequisitor.Id = id;
                cRequisitor.ObtenerDatosById();

                txtNombreRequisitor.Text = cRequisitor.Nombre;
                txtEmail.Text = cRequisitor.Email;
                chbxDirecto.Checked = cRequisitor.Activo;

                cCliente.clave = cRequisitor.ClaveCliente;
                cCliente.idSucursal = int.Parse(Request.Cookies["ksroc"]["idSucursal"]);
                DataTable dtCliente = cCliente.buscarClientes();

                ddlCliente.DataSource = dtCliente;
                ddlCliente.DataValueField = "id";
                ddlCliente.DataTextField = "nombre";
                ddlCliente.DataBind();

                cCliente.id = int.Parse(cRequisitor.ClaveCliente);

                ddlCliente.SelectedValue = cCliente.id.ToString();
            }
        }

        protected void btnCancelar_Click(object sender, EventArgs e) {
            Response.Redirect("requisitores.aspx");
        }

        protected void btnGuardar_Click(object sender, EventArgs e) {
            cRequisitor.Id = int.Parse(Request.QueryString["id"]);
            cRequisitor.Nombre = txtNombreRequisitor.Text;
            cRequisitor.Email = txtEmail.Text;
            cRequisitor.Activo = chbxDirecto.Checked;
            cRequisitor.ClaveCliente = ddlCliente.SelectedValue;

            cRequisitor.UpdateRequisitor();

            Response.Redirect("requisitores.aspx?clave="+cRequisitor.ClaveCliente);
        }
    }
}