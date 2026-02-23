using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class archivoUp : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string hfIdSolicitud = Request.QueryString["idSolicitud"];
            string usuario = Request.QueryString["usuario"];
            string tipo = Request.QueryString["tipoArchivo"];
            string folio = Request.QueryString["folio"];

            CargarArchivos();
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (fileUploadControl.HasFile)
            {
                try
                {
                    // Carpeta de destino para guardar los archivos
                    string folderPath = "C:\\inetpub\\wwwroot\\Arcanet\\ERP\\Archivos";

                    // Crear la carpeta si no existe
                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    // Construir la ruta completa del archivo
                    string filePath = Path.Combine(folderPath, fileUploadControl.FileName);

                    // Guardar el archivo en el servidor
                    fileUploadControl.SaveAs(filePath);

                    // Obtener los detalles del archivo
                    int idSolicitud = Convert.ToInt32(Request.QueryString["idSolicitud"]); // Obtén el valor de hfIdSolicitud
                    string tipoArchivo = ddlTipoArchivo.SelectedValue;
                    string descripcion = fileUploadControl.FileName; // Nombre del archivo
                    string ubicacion = filePath; // Ubicación del archivo en el servidor
                    int usuario = Convert.ToInt32(Request.QueryString["usuario"]); // Obtener el usuario desde la cookie

                    // Llamada al método para guardar los detalles en la base de datos
                    SaveFileInfoToDatabase(idSolicitud, tipoArchivo, descripcion, ubicacion, usuario);

                    lblMessage.Text = "Archivo subido y registrado exitosamente.";
                    lblMessage.ForeColor = System.Drawing.Color.Green;

                    CargarArchivos();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error al subir archivo: {ex.Message}";
                }
            }
            else
            {
                lblMessage.Text = "Por favor selecciona un archivo antes de subirlo.";
            }

        }

        private void SaveFileInfoToDatabase(int idSolicitud,string tipoArchivo, string descripcion, string ubicacion, int usuario)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString; // Reemplaza con tu cadena de conexión a la base de datos

            string query = @"INSERT INTO Archivos (idSolicitud, TipoArchivo, Descripcion, UbicacionAr, Fecha, Usuarioar)
                             VALUES (@idSolicitud, @TipoArchivo, @Descripcion, @UbicacionAr, GETDATE(), @Usuarioar)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idSolicitud", idSolicitud);
                cmd.Parameters.AddWithValue("@TipoArchivo", tipoArchivo);
                cmd.Parameters.AddWithValue("@Descripcion", descripcion);
                cmd.Parameters.AddWithValue("@UbicacionAr", ubicacion);
                cmd.Parameters.AddWithValue("@Usuarioar", usuario);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery(); // Ejecutar la inserción
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error al guardar el registro en la base de datos: {ex.Message}";
                }
            }
        }

        protected void btnTerminar_Click(object sender, EventArgs e)
        {
            // Generar un script que cierre la ventana actual
            string script = "window.close();";

            // Registrar el script para que se ejecute en el cliente
            ClientScript.RegisterStartupScript(this.GetType(), "CloseWindow", script, true);
        }


        private void CargarArchivos()
        {
            int idSolicitud = Convert.ToInt32(Request.QueryString["idSolicitud"]); // ID de la solicitud actual
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            string query = @"SELECT * 
                     FROM Archivos 
                     WHERE idSolicitud = @idSolicitud";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@idSolicitud", idSolicitud);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        lvArchivos.DataSource = reader; // Asignar datos al ListView
                        lvArchivos.DataBind();          // Enlazar datos
                    }
                    else
                    {
                        lvArchivos.DataSource = null;
                        lvArchivos.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error al cargar los archivos: {ex.Message}";
                }
            }
        }


        protected void lvArchivos_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            // Verificar si el comando es 'descargar'
            if (e.CommandName == "descargar")
            {
                // Obtener el argumento del comando que contiene la ruta del archivo y su descripción
                string[] commandArgs = e.CommandArgument.ToString().Split(';');
                string filePath = commandArgs[0];
                string fileDescription = commandArgs[1];

                // Verificar si el archivo existe
                if (File.Exists(filePath))
                {
                    // Configurar las cabeceras para la descarga del archivo
                    Response.Clear();
                    Response.ContentType = "application/octet-stream"; // O ajusta el tipo según el archivo
                    Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
                    Response.TransmitFile(filePath);
                    Response.End();
                }
                else
                {
                    lblMessage.Text = "El archivo no existe en la ruta especificada: " + filePath;
                }
            }
            else if (e.CommandName == "eliminar")
            {
                // Eliminar archivo
                string[] commandArgs = e.CommandArgument.ToString().Split(';');
                string filePath = commandArgs[0];
                int idArchivo = Convert.ToInt32(commandArgs[1]);

                try
                {
                    // Eliminar el archivo del sistema
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    // Eliminar el registro de la base de datos
                    EliminarArchivoDeBaseDatos(idArchivo);

                    lblMessage.Text = "Archivo eliminado correctamente.";
                    lblMessage.ForeColor = System.Drawing.Color.Green;

                    // Recargar la lista de archivos
                    CargarArchivos();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error al eliminar el archivo: {ex.Message}";
                }
            }
        }

        private void EliminarArchivoDeBaseDatos(int idArchivo)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            string query = @"DELETE FROM Archivos WHERE IdArchivo = @IdArchivo";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@IdArchivo", idArchivo);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = $"Error al eliminar el registro de la base de datos: {ex.Message}";
                }
            }
        }
    }
}