using iTextSharp.tool.xml.css;
using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho {
    public partial class ordenes : System.Web.UI.Page {
        cUtilidades cUtl = new cUtilidades();
        cSolicitudes cSol = new cSolicitudes();
        cOrdenes cOrd = new cOrdenes();
        cDetallesSolicitud cDS = new cDetallesSolicitud();

        protected void Page_Load(object sender, EventArgs e) {
            try {
                if (Request.Cookies["ksroc"] != null) {
                    string idCookieValue = Request.Cookies["ksroc"]["id"];

                    if (int.TryParse(idCookieValue, out int idUsuarioActivo)) {
                        cUtl.idUsuarioActivo = idUsuarioActivo;

                        if (!IsPostBack) {
                            txtFechaI.Text = DateTime.Now.ToString("yyyy-MM-dd");
                            txtFechaF.Text = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
                            llenarGrids();
                        }
                    }
                    else {
                        ShowAlert($"Error: El valor de 'id' en la cookie no es un número válido. Valor actual: {idCookieValue}");
                    }
                }
                else {
                    ShowAlert("Error: La cookie 'ksroc' no está presente o no contiene el valor 'id'.");
                }
            }
            catch (Exception ex) {
                ShowAlert("Error en Page_Load: " + ex.Message);
            }
        }

        private void llenarGrids() {
            try {
                llenarGridTrue();
                llenarGridFalse();
            }
            catch (Exception ex) {
                ShowAlert("Error al llenar Grids: " + ex.Message);
            }
        }

        private void llenarGridTrue() {
            try {
                DataTable dtTrue = cSol.ObtenerOrdenesPorEstado(true);

                if (dtTrue == null || dtTrue.Rows.Count == 0) {
                    gridViewTrue.DataSource = null;
                    gridViewTrue.DataBind();
                }
                else {
                    gridViewTrue.DataSource = dtTrue;
                    gridViewTrue.DataBind();
                }
            }
            catch (Exception ex) {
                ShowAlert("Error al llenar GridView de órdenes aprobadas: " + ex.Message);
            }
        }

        private void llenarGridFalse() {
            try {
                DataTable dtFalse = cSol.ObtenerOrdenesPorEstado(false);

                if (dtFalse == null || dtFalse.Rows.Count == 0) {
                    gridViewFalse.DataSource = null;
                    gridViewFalse.DataBind();
                }
                else {
                    gridViewFalse.DataSource = dtFalse;
                    gridViewFalse.DataBind();
                }
            }
            catch (Exception ex) {
                ShowAlert("Error al llenar GridView de órdenes pendientes: " + ex.Message);
            }
        }

        protected void gridViewTrue_PageIndexChanging(object sender, GridViewPageEventArgs e) {
            gridViewTrue.PageIndex = e.NewPageIndex;
            llenarGridTrue();
        }

        protected void gridViewFalse_PageIndexChanging(object sender, GridViewPageEventArgs e) {
            gridViewFalse.PageIndex = e.NewPageIndex;
            llenarGridFalse();
        }

        protected void gridViewFalse_RowCommand(object sender, GridViewCommandEventArgs e) {
            if (e.CommandName == "Aprobar") {
                string folio = e.CommandArgument.ToString();
                int idAprobador = int.Parse(Request.Cookies["ksroc"]["id"]);

                try {
                    bool aprobado = cSol.AprobarOrden(folio, idAprobador);

                    if (aprobado) {
                        ShowAlert($"Orden {folio} aprobada con éxito.");
                    }
                    else {
                        ShowAlert("Error: La orden no fue aprobada.");
                    }

                    llenarGrids();
                }
                catch (Exception ex) {
                    ShowAlert("Error al aprobar la orden: " + ex.Message);
                }
            }
            else if (e.CommandName == "Orden")
            {
                // Extraer el idSolicitud de los argumentos del comando
                string idSolicitud = e.CommandArgument.ToString();

                // Variables adicionales (ajústalas según tus necesidades)
                string tipoArchivo = "Orden de Compra"; // Valor predefinido o dinámico
                string usuario = Request.Cookies["ksroc"]["id"]; // Usuario desde cookies


                string url = $"Archivoup.aspx?idSolicitud={idSolicitud}&tipoArchivo={tipoArchivo}&usuario={usuario}";
                string script = $"window.open('{url}', '_blank');";

                // Registrar el script usando ScriptManager
                ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenWindow", script, true);
            }
        }

        protected void gridViewTrue_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("ValSol"))
            {
                cDS.idSolicitud = int.Parse(e.CommandArgument.ToString());
                if (cDS.existenDetalles())
                    Response.Redirect("validarSolicitud.aspx?id=" + e.CommandArgument.ToString());
                else
                {
                    this.mlblTitle.Text = "¡¡¡ATENCIÓN!!!";
                    this.mlblMessage.Text = "La solicitud no cuenta con productos, no es posible aprobarla hasta que se den de alta productos";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ShowPopup();", true);
                }
            }
        }

        protected void chbxProgramadas_CheckedChanged(object sender, EventArgs e) {
            llenarGrids();
        }

        protected void btnFiltrar_Click(object sender, EventArgs e) {
            llenarGrids();
        }

        protected void mbtnAceptar_Click(object sender, EventArgs e) {
            llenarGrids();
        }

        protected void mbtnClose_Click(object sender, EventArgs e) {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ClosePopup();", true);
        }

        private void ShowAlert(string message) {
            string safeMessage = message.Replace("'", "\\'").Replace("\n", "").Replace("\r", "");
            string script = $"<script>alert('{safeMessage}');</script>";
            ClientScript.RegisterStartupScript(this.GetType(), "alert", script);
        }
    }
}
