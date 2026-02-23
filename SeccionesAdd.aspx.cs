using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class SeccionesAdd : System.Web.UI.Page
    {
        cTarea cTarea = new cTarea();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            cTarea.cClave = txtClave.Text;
            cTarea.cDescripcion = txtDescripcion.Text;

            if (cTarea.ExisteClaveSeccion(cTarea.cClave)) 
            {
                lblError.Text = "Ya existe una seccion con esa clave";
              
            }
            else
            {
                cTarea.InsertarSeccion();
                
                Response.Redirect("Secciones.aspx");
            }
        }
    }
}