using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class SeccionesModificar : System.Web.UI.Page
    {
        cTarea cTarea = new cTarea();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                cargarSeccionById(); 
            }
            
        }

        private void cargarSeccionById()
        {
            DataTable dataTable = cTarea.ObtenerSeccionPorId(int.Parse(Request.QueryString["idSeccion"]));
            txtClave.Text = dataTable.Rows[0]["clave"].ToString();
            txtDescripcion.Text = dataTable.Rows[0]["descripcion"].ToString();
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            cTarea.cClave = txtClave.Text;
            cTarea.cDescripcion = txtDescripcion.Text;
            cTarea.ActualizarSeccion(int.Parse(Request.QueryString["idSeccion"]));
            Response.Redirect("Secciones.aspx");
        }
    }
}