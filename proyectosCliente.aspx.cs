using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class proyectosCliente : System.Web.UI.Page
    {
        cUtilidades cUtl = new cUtilidades();
        cProyectos cProy = new cProyectos();
        cCodigosPostales cCP = new cCodigosPostales();
        cClientes cClt = new cClientes();
        cEstados cEst = new cEstados();
        cCiudades cCd = new cCiudades();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                cUtl.idUsuarioActivo = int.Parse(Request.Cookies["ksroc"]["id"]);
                if (!IsPostBack)
                {
                    hfIdCliente.Value = Request.QueryString["id"];
                    cargarControles();
                    cargarDatos();
                }
            }
            catch (Exception)
            {

            }
        }

        private void cargarDatos()
        {
            cClt.id = int.Parse(Request.QueryString["id"]);
            cClt.obtenerClienteByID(cClt.id);
            lblCliente.Text = cClt.nombre;
            txtCP.Text = cClt.cp.ToString();
            txtEstado.Text = cClt.estado;
            txtCiudad.Text = cClt.ciudad;
            txtColonia.Text = cClt.colonia;
            txtCalle.Text = cClt.calle;
            txtNumero.Text = cClt.numero.ToString();
            txtInterior.Text = cClt.interior.ToString();
            llenarGrid(cClt.id);

        }
        protected void cargarControles()
        {
            
        }

        protected void llenarGrid(int id)
        {
            lvDetalles.DataSource = cProy.obtenerProyectosByIdCliente(id); 
            lvDetalles.DataBind();
        }

        protected void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("clientes.aspx");
        }

        protected void lvDetalles_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("update"))
                {
                }
                if (e.CommandName.Equals("delete"))
                {
                    string[] arr;
                    arr = e.CommandArgument.ToString().Split('ˇ');
                    hfIdProy.Value = arr[0];
                    this.mlblTitle.Text = "¡¡¡CONFIRMACIÓN!!!";
                    this.mlblMessage.Text = "¿Estás seguro que deseas eliminar el proyecto " + arr[1] + "?";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ShowPopup();", true);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void lvDetalles_ItemDeleting(object sender, ListViewDeleteEventArgs e)
        {

        }

        protected void mbtnClose_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ClosePopup();", true);
           
        }

        protected void mbtnAceptar_Click(object sender, EventArgs e)
        {
            cProy.id = int.Parse(hfIdProy.Value);
            cProy.eliminar(int.Parse(Request.Cookies["ksroc"]["id"]));
            llenarGrid(int.Parse(Request.QueryString["id"]));
            cleanInfo();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ClosePopup();", true);
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProyecto.Text)) {
                lblError.Text = "El campo Proyecto es obligatorio.";
                return;
            }
            lblError.Text = "";
            try
            {
                // Crear una instancia del proyecto con los datos del formulario
                cProy.nombre = txtProyecto.Text.Trim();
                cProy.calle = txtCalle.Text.Trim();
                cProy.numero = int.Parse(txtNumero.Text.Trim());
                cProy.interior = "";
                cProy.colonia = txtColonia.Text.Trim();
                cProy.cp = int.Parse(txtCP.Text.Trim());
                 // Considerando que tienes un HiddenField con el ID del estado
                 // Considerando que tienes un HiddenField con el ID de la ciudad
                cProy.idCliente = int.Parse(hfIdCliente.Value); // ID del cliente
                if (cProy.existeEnCliente()) {
                    lblError.Text = "El proyecto ya existe, por favor, introduzca otro nombre";
                    return;
                }
                    
                // Llamar al método de inserción
                cProy.insertar(int.Parse(Request.Cookies["ksroc"]["id"])); // Pasar el ID del usuario activo

                // Refrescar la lista de proyectos
                llenarGrid(cProy.idCliente);

                // Limpiar el formulario
                cleanInfo();
            }
            catch (Exception ex)
            {
                lblError.Text = "Ocurrió un error al guardar el proyecto: " + ex.Message;
            }

           // cProy.actualizar(int.Parse(Request.Cookies["ksroc"]["id"]));
              
        }

        private void cleanInfo()
        {
            try
            {
                hfIdProy.Value = "";
                hfIdEstado.Value = "";
                hfIdCiudad.Value = "";
                hfIdEstadoCP.Value = "";
                hfIdCiudadCP.Value = "";
                txtProyecto.Text = "";
            }
            catch (Exception)
            {

            }
        }

        protected void lvDetalles_ItemUpdating(object sender, ListViewUpdateEventArgs e)
        {

        }

    }
}
