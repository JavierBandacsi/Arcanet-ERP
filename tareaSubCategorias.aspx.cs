using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class tareaSubCategorias : System.Web.UI.Page
    {
        cTarea cTarea = new cTarea();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    llenarGrid();
                }
            }
            catch (Exception)
            {
                // Considera agregar manejo de errores aquí
            }
        }

        protected void llenarGrid()
        {
            ListViewTareasSubCategoria.DataSource = cTarea.obtenerSubCategorias();
            ListViewTareasSubCategoria.DataBind();
        }
    }
}