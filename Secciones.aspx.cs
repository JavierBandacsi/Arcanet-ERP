using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class Secciones : System.Web.UI.Page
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
            listView.DataSource = cTarea.ObtenerSecciones();
            listView.DataBind();
        }

        protected void listView_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            try
            {
         
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void listView_ItemDeleting(object sender, ListViewDeleteEventArgs e)
        {
            try
            {
                // Obtener el LinkButton que disparó el evento
                LinkButton lbtnEliminar = (LinkButton)listView.Items[e.ItemIndex].FindControl("lbtnEliminar");
                string[] argumentos = lbtnEliminar.CommandArgument.ToString().Split('ˇ');

                int idSeccion = Convert.ToInt32(argumentos[0]);
                string descripcion = argumentos[1];

                // Llamar al método de eliminación lógica
                cTarea.EliminarSeccion(idSeccion);

                //// Mostrar mensaje de éxito
                //ScriptManager.RegisterStartupScript(this, GetType(), "eliminarExito",
                //    "alert('La sección " + descripcion + " ha sido desactivada exitosamente.');", true);

                // Recargar la lista
                llenarGrid();
            }
            catch (Exception ex)
            {
                // Mostrar mensaje de error
                ScriptManager.RegisterStartupScript(this, GetType(), "eliminarError",
                    "alert('Error al desactivar la sección: " + ex.Message + "');", true);
            }
        }
    }
}