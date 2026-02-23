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
    public partial class UpArchivos : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Descargar();
        }

        protected void Descargar()
        {

            string filePath = Request.QueryString["filePath"];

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

            cerrar();
            // Cerrar la ventana después de descargar el archivo
            ScriptManager.RegisterStartupScript(this, this.GetType(), "closeWindow", "window.close();", true);
        }
        protected void cerrar()
        {
            ScriptManager.RegisterStartupScript(this, this.GetType(), "closeWindow", "window.close();", true);
        }
    }
}