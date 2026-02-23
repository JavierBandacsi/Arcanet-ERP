using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Net.NetworkInformation;

namespace despacho
{
    public partial class bmateriales : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMateriales();
                
            }
        }

        // Cargar los materiales de la base de datos
        private void LoadMateriales(string descripcion = null, string clave = null, string familia = null)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["cnxCompras"].ConnectionString;

            string query = @"SELECT TOP(200) idmat, Descripcionmat, departamentomat, idUnidad, unidadmat, observacionesmat, rankingmat, costoumat, 
                    Proveedormat, idMoneda, monedamat, codigo, almacen, area, rack, familia, inventario, retorno, idproveedor, 
                    FechaAutorizacion, vigencia, estatus, clave, claveSat, iddetsolicitud, idArchivo, SSMA_TimeStamp, ivamat, 
                    familiaAnt, idTipoMaterial
             FROM ksroc.materiales
             WHERE 1=1"; // Siempre verdadero para concatenar filtros.

            if (!string.IsNullOrEmpty(descripcion))
            {
                query += " AND Descripcionmat LIKE @Descripcion";
            }

            if (!string.IsNullOrEmpty(clave))
            {
                query += " AND clave LIKE @Clave";
            }

            if (!string.IsNullOrEmpty(familia))
            {
                query += " AND familia LIKE @Familia";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(descripcion))
                {
                    cmd.Parameters.AddWithValue("@Descripcion", $"%{descripcion}%");
                }

                if (!string.IsNullOrEmpty(clave))
                {
                    cmd.Parameters.AddWithValue("@Clave", $"%{clave}%");
                }

                if (!string.IsNullOrEmpty(familia))
                {
                    cmd.Parameters.AddWithValue("@Familia", $"%{familia}%");
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gvMateriales.DataSource = dt;
                gvMateriales.DataBind();
            }
        }



        protected void gvMateriales_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                // Obtener el índice de la fila seleccionada
                int index = Convert.ToInt32(e.CommandArgument);
                GridViewRow row = gvMateriales.Rows[index];

                // Obtener los datos de la fila seleccionada
                string idmat = row.Cells[1].Text;
                string codigo = row.Cells[2].Text;
                string descripcion = row.Cells[3].Text;
                string UnidadMaterial = row.Cells[4].Text;
                string precio = row.Cells[5].Text;

                // Limpiar los datos y escapar los caracteres especiales para evitar errores en JavaScript
                string idmatEscapado = HttpUtility.JavaScriptStringEncode(idmat);
                string codigoEscapado = HttpUtility.JavaScriptStringEncode(codigo);
                string descripcionEscapada = HttpUtility.JavaScriptStringEncode(descripcion);
                string UnidadEscapada = HttpUtility.JavaScriptStringEncode(UnidadMaterial);
                string precioEscapado = HttpUtility.JavaScriptStringEncode(precio);

                // Reemplazar las entidades HTML de comillas dobles (&quot;) por comillas reales
                idmatEscapado = idmatEscapado.Replace("&quot;", "\"");
                codigoEscapado = codigoEscapado.Replace("&quot;", "\"");
                descripcionEscapada = descripcionEscapada.Replace("&quot;", "\"");
                UnidadEscapada = UnidadEscapada.Replace("&quot;", "\"");
                precioEscapado = precioEscapado.Replace("&quot;", "\"");

                // Crear el script con los valores escapados, usando comillas dobles
                string script = $"window.opener.setMaterialData(\"{idmatEscapado}\", \"{codigoEscapado}\", \"{descripcionEscapada}\", \"{UnidadEscapada}\", \"{precioEscapado}\");" +
                    "window.close();";

                // Registrar el script que se ejecutará en la página principal (TpuTarea.aspx)
                ClientScript.RegisterStartupScript(this.GetType(), "setData", script, true);
            }
        }


        // Lógica para realizar la búsqueda cuando el usuario hace clic en buscar
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            string descripcion = txtDescripcion.Text.Trim();
            string clave = txtClave.Text.Trim();
            string familia = ddlFamilia.SelectedValue;

            LoadMateriales(descripcion, clave, familia);
        }


        // Manejar la paginación del GridView
        protected void gvMateriales_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMateriales.PageIndex = e.NewPageIndex;

            string descripcion = txtDescripcion.Text.Trim();
            string clave = txtClave.Text.Trim();
            string familia = ddlFamilia.SelectedValue;

            LoadMateriales(descripcion, clave, familia);
        }

    }
}
