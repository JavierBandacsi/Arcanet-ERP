using Org.BouncyCastle.Ocsp;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class solicitudesAdd : System.Web.UI.Page
    {
        cSolicitudes cSol = new cSolicitudes();
        cSucursales cSuc = new cSucursales();
        cClientes cClt = new cClientes();
        cUtilidades cUtl = new cUtilidades();
        cProyectos cPro = new cProyectos();
        cProductos cProd = new cProductos();
        cTipoProducto cTP = new cTipoProducto();
        cProductosFactor cPF = new cProductosFactor();
        cUsuarios cUsr = new cUsuarios();
        cDetallesSolicitud cDS = new cDetallesSolicitud();
        cFormasPago cFP = new cFormasPago();
        cElementos cEl = new cElementos();
        Folio cFol = new Folio();
        cCodigosPostales cCP = new cCodigosPostales();
        cEstados cEst = new cEstados();
        cCiudades cCd = new cCiudades();
        cTarea cTar = new cTarea();
        cRequisitor creq = new cRequisitor();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                cUtl.idUsuarioActivo = int.Parse(Request.Cookies["ksroc"]["id"]);
                txtClaveCliente_AutoCompleteExtender.ContextKey = Request.Cookies["ksroc"]["idSucursal"];
                txtNombreCliente_AutoCompleteExtender.ContextKey = Request.Cookies["ksroc"]["idSucursal"];
                if (!hfIdProyecto.Value.Equals(""))
                ddlProyectos.SelectedValue = hfIdProyecto.Value;
                if (!IsPostBack)
                {
                    cargarControles();
                    CargarUnidades();
                    //crearCookies();
                    //Requisitor
                    //llenarRequisitores("");

                }
            }
            catch (Exception)
            {

            }
        }

        protected void cargarControles()
        {
            llenarDdlVendedores();
            llenarFormasDePago();
            llenarTP();
            llenarEstados();
        }

        protected void llenarDdlVendedores()
        {
            ddlVendedores.Items.Clear();
            DataTable dt = new DataTable();
            dt.Columns.Add("id");
            dt.Columns.Add("nombre");

            dt.Rows.Add("0", "Selecciona un Vendedor");

            //DataTable dt1 = cUsr.obtenerUsuariosActivosByPefilAndSucursal(2, int.Parse(Request.Cookies["ksroc"]["idSucursal"]));
            DataTable dt1 = cUsr.obtenerUsuariosBySucursal(int.Parse(Request.Cookies["ksroc"]["idSucursal"]));
            foreach (DataRow dr in dt1.Rows)
            {
                dt.Rows.Add(dr["id"].ToString(), dr["nombre"].ToString());
            }

            ddlVendedores.DataSource = dt;
            ddlVendedores.DataValueField = "id";
            ddlVendedores.DataTextField = "nombre";
            ddlVendedores.DataBind();
        }

        private void llenarRequisitores(string idCliente) {

            DataTable dt = creq.ObtenerRequisitores("", idCliente, "");

            ddlRequisitor.DataSource = dt;
            ddlRequisitor.DataValueField = "id";
            ddlRequisitor.DataTextField = "nombre";
            ddlRequisitor.DataBind();

        }
        protected void llenarTP()
        {
            
        }
        protected void llenarEstados()
        {
            ddlEstados.Items.Clear();
            DataTable dt = new DataTable();
            dt.Columns.Add("id");
            dt.Columns.Add("estado");

            dt.Rows.Add("0", "Selecciona un Estado");

            DataTable dt1 = cEst.obtenerEstados();
            foreach (DataRow dr in dt1.Rows)
            {
                dt.Rows.Add(dr["id"].ToString(), dr["estado"].ToString());
            }

            ddlEstados.DataSource = dt;
            ddlEstados.DataValueField = "id";
            ddlEstados.DataTextField = "estado";
            ddlEstados.DataBind();
        }
        protected void llenarCiudades(int idEst)
        {
            ddlCiudades.Items.Clear();
            DataTable dt = new DataTable();
            dt.Columns.Add("id");
            dt.Columns.Add("ciudad");

            //dt.Rows.Add("0", "Selecciona un Estado");

            DataTable dt1 = cCd.obtenerCiudadesByIdEstado(idEst);
            foreach (DataRow dr in dt1.Rows)
            {
                dt.Rows.Add(dr["id"].ToString(), dr["ciudad"].ToString());
            }

            ddlCiudades.DataSource = dt;
            ddlCiudades.DataValueField = "id";
            ddlCiudades.DataTextField = "ciudad";
            ddlCiudades.DataBind();
        }

        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static List<string> getDataNombreCliente(string prefixText, int count, string contextKey)
        {
            try
            {
                List<string> equis = new List<string>();
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["cnx"].ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT clave, nombre FROM clientes WHERE (idSucursal=" + contextKey + ") AND  ((LOWER(nombre) LIKE '%" + prefixText +
                        "%') OR (UPPER(nombre) LIKE '%" + prefixText + "%'))", conn))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                            if (!dt.Rows.Count.Equals(0))
                            {
                                List<String> list = new List<String>();
                                foreach (DataRow dr in dt.Rows)
                                {
                                    list.Add(dr["nombre"].ToString());
                                }
                                return list;
                            }
                            else
                            {
                                equis.Add("No existe el cliente que coincida con lo introducido, favor de registrarlo");
                                return equis;
                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static List<string> getDataClaveCliente(string prefixText, int count, string contextKey)
        {
            try
            {
                List<string> equis = new List<string>();
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["cnx"].ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT clave FROM clientes WHERE (idSucursal=" + contextKey + ") AND  ((LOWER(clave) LIKE '%" + prefixText +
                        "%') OR (UPPER(clave) LIKE '%" + prefixText + "%'))", conn))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                            if (!dt.Rows.Count.Equals(0))
                            {
                                List<String> list = new List<String>();
                                foreach (DataRow dr in dt.Rows)
                                {
                                    list.Add(dr["clave"].ToString());
                                }
                                return list;
                            }
                            else
                            {
                                equis.Add("No existen claves que coincidan con lo introducido");
                                return equis;
                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        [System.Web.Services.WebMethodAttribute(), System.Web.Script.Services.ScriptMethodAttribute()]
        public static List<string> getCodigoProductos(string prefixText, int count, string contextKey)
        {
            try
            {
                List<string> equis = new List<string>();
                if (contextKey.Equals(""))
                {
                    equis.Add("Favor de seleccionar un Tipo de Producto");
                    return equis;
                }
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["cnx"].ConnectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT codigo FROM productos WHERE (eliminado IS NULL) AND (idTipoProducto=" + contextKey + ") AND ((LOWER(codigo) LIKE '%" + prefixText + "%') OR " +
                         "(UPPER(codigo) LIKE '%" + prefixText + "%'))", conn))
                    {
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            sda.Fill(dt);
                            if (!dt.Rows.Count.Equals(0))
                            {
                                List<String> list = new List<String>();
                                foreach (DataRow dr in dt.Rows)
                                {
                                    list.Add(dr["codigo"].ToString());
                                }
                                return list;
                            }
                            else
                            {
                                equis.Add("No existen códigos que coincidan con lo introducido");
                                return equis;
                            }
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        protected void txtNombreCliente_TextChanged(object sender, EventArgs e)
        {
            bool modal = false;
            cClt.idSucursal = int.Parse(Request.Cookies["ksroc"]["idSucursal"]);
            cClt.nombre = txtNombreCliente.Text;
            txtClaveCliente.Text = cClt.obtenerClaveByNombre(cClt.nombre);

            if (txtClaveCliente.Text.Equals(""))
                return;
            DataTable dt = cFP.obtenerDatosByClaveCliente(txtClaveCliente.Text);
            ddlFP.SelectedValue = dt.Rows[0]["idFormaPago"].ToString();
            hfIdFP.Value = ddlFP.SelectedValue;
            try
            {
                ddlVendedores.SelectedValue = dt.Rows[0]["idVendedor"].ToString();
                hfIdVendedor.Value = ddlVendedores.SelectedValue;
            }
            catch (Exception)
            {
                modal = true;
                ddlVendedores.SelectedIndex = 0;
                this.mlblTitle.Text = "¡¡¡ATENCIÓN!!!";
                this.mlblMessage.Text = "El vendedor que tiene asignado el cliente ya no está activo en el sistema, favor de asignar un nuevo vendedor";
            }
            llenarProyectos(txtClaveCliente.Text);
            llenarRequisitores(dt.Rows[0]["id"].ToString());
            if (modal)
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ShowPopup();", true);
        }

        private void crearCookies()
        {
            //Escribimos la variables de sesion
            Response.Cookies["Solicitud"]["idCliente"] = "";
            Response.Cookies["Solicitud"]["idVendedor"] = "";
            Response.Cookies["Solicitud"]["idProyecto"] = "";
            Response.Cookies["Solicitud"].Expires = DateTime.Now.AddMinutes(120);
        }
        private void llenarProyectos(string claveClt)
        {
            ddlProyectos.Items.Clear();
            DataTable dt = new DataTable();
            dt.Columns.Add("id");
            dt.Columns.Add("nombre");

            dt.Rows.Add("0", "Selecciona un Proyecto");
            DataTable dt1 = cPro.obtenerProyectos(cClt.obtenerIdByClave(claveClt));

            foreach (DataRow dr in dt1.Rows)
            {
                dt.Rows.Add(dr["id"].ToString(), dr["nombre"].ToString());
            }

            ddlProyectos.DataSource = dt;
            ddlProyectos.DataValueField = "id";
            ddlProyectos.DataTextField = "nombre";
            ddlProyectos.DataBind();

            if (ddlProyectos.Items.Count.Equals(1))
            {
                cleanInfoProyectos();
            }
        }
        private void llenarFormasDePago()
        {
            ddlFP.Items.Clear();
            DataTable dt = cFP.obtenerFormasPago();

            ddlFP.DataSource = dt;
            ddlFP.DataValueField = "id";
            ddlFP.DataTextField = "nombre";
            ddlFP.DataBind();
        }
        protected void llenarElementos(int idTP)
        {
           
        }
        protected void llenarFactores(int idTP)
        {
            
        }
        private void cleanInfoProyectos()
        {
            txtCP.Text = "";
            ddlEstados.SelectedIndex = 0;
            ddlCiudades.Items.Clear();
            cbxColonias.Items.Clear();
            txtCalle.Text = "";
            txtColonia.Text = "";
            txtNumero.Text = "";
            txtInterior.Text = "";
            ddlProyectos.Focus();
        }

        protected void ddlProyectos_SelectedIndexChanged(object sender, EventArgs e)
        {
            //string SelectedVal = ddlProyectos.SelectedValue;
            if (ddlProyectos.SelectedIndex.Equals(0) || ddlProyectos.SelectedValue.Equals("0"))
            {
                //Response.Cookies["Solicitud"]["idProyecto"] = "0";
                hfIdProyecto.Value = "0";
                cleanInfoProyectos();
                txtCP.Focus();
            }
            else
            {
                DataTable dt = cPro.obtenerProyectosByID(int.Parse(ddlProyectos.SelectedValue));
                txtCP.Text = dt.Rows[0]["cp"].ToString();
                if (txtCP.Text.Equals("") || txtCP.Text.Equals("0"))
                {
                    hfIdEstado.Value = dt.Rows[0]["idEstado"].ToString();
                    ddlEstados.SelectedValue = hfIdEstado.Value;
                    llenarCiudades(int.Parse(ddlEstados.SelectedValue));
                    hfIdCiudad.Value = dt.Rows[0]["idCiudad"].ToString();
                    ddlCiudades.SelectedValue = hfIdCiudad.Value;
                    hfSearchBy.Value = "cd";
                    cbxColonias.Items.Clear();
                    ListItem li = new ListItem();
                    li.Value = dt.Rows[0]["colonia"].ToString();
                    li.Text = dt.Rows[0]["colonia"].ToString();
                    cbxColonias.Items.Add(li);
                    txtColonia.Text = dt.Rows[0]["colonia"].ToString();
                }
                else
                {
                    fillColonias(int.Parse(txtCP.Text), true, 0);
                }
                try
                {
                    cbxColonias.SelectedValue = dt.Rows[0]["colonia"].ToString();
                    txtColonia.Text = dt.Rows[0]["colonia"].ToString();
                }
                catch (Exception ex)
                {
                    ListItem li = new ListItem();
                    li.Text = dt.Rows[0]["colonia"].ToString();
                    li.Value = dt.Rows[0]["colonia"].ToString();
                    cbxColonias.Items.Add(li);
                    cbxColonias.SelectedValue = dt.Rows[0]["colonia"].ToString();
                    txtColonia.Text = dt.Rows[0]["colonia"].ToString();
                }
                txtCalle.Text = dt.Rows[0]["calle"].ToString();
                txtNumero.Text = dt.Rows[0]["numero"].ToString();
                txtInterior.Text = dt.Rows[0]["interior"].ToString();
                //Response.Cookies["Solicitud"]["idProyecto"] = ddlProyectos.SelectedValue;
                hfIdProyecto.Value = ddlProyectos.SelectedValue;
            }
        }

        protected void txtClaveCliente_TextChanged(object sender, EventArgs e)
        {
            bool modal = false;
            cClt.clave = txtClaveCliente.Text;
            txtNombreCliente.Text = cClt.obtenerNombreByClave(txtClaveCliente.Text);

            if (txtNombreCliente.Text.Equals(""))
                return;
            DataTable dt = cFP.obtenerDatosByClaveCliente(txtClaveCliente.Text);
            ddlFP.SelectedValue = dt.Rows[0]["idFormaPago"].ToString();
            hfIdFP.Value = ddlFP.SelectedValue;
            try
            {
                ddlVendedores.SelectedValue = dt.Rows[0]["idVendedor"].ToString();
                hfIdVendedor.Value = ddlVendedores.SelectedValue;
            }
            catch (Exception)
            {
                modal = true;
                ddlVendedores.SelectedIndex = 0;
                this.mlblTitle.Text = "¡¡¡ATENCIÓN!!!";
                this.mlblMessage.Text = "El vendedor que tiene asignado el cliente ya no está activo en el sistema, favor de asignar un nuevo vendedor";
            }
            llenarProyectos(cClt.clave);
            llenarRequisitores(dt.Rows[0]["id"].ToString());
            if (modal)
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ShowPopup();", true);
        }

        protected void txtCP_TextChanged(object sender, EventArgs e)
        {
            if (hfSearchBy.Value.Equals("cd"))
                return;
            hfSearchBy.Value = "cp";
            if (txtCP.Text.Length == 5)
            {
                fillColonias(int.Parse(txtCP.Text), true, 0);
            }
        }

        private void fillColonias(int value, bool hasCP, int idE)
        {
            cbxColonias.Items.Clear();
            DataTable dt = new DataTable();
            if (hasCP)
                dt = cCP.getColoniasByCP(value);
            else
                dt = cCP.getColoniasByIdC(value, idE);

            cbxColonias.DataSource = dt;
            cbxColonias.DataValueField = "asenta";
            cbxColonias.DataTextField = "asenta";
            cbxColonias.DataBind();


            if (hasCP)
            {
                hfIdEstado.Value = dt.Rows[0]["idEstado"].ToString();
                ddlEstados.SelectedValue = hfIdEstado.Value;
                llenarCiudades(int.Parse(ddlEstados.SelectedValue));
                hfIdCiudad.Value = dt.Rows[0]["idCiudad"].ToString();
                ddlCiudades.SelectedValue = hfIdCiudad.Value;
            }
            cbxColonias.Focus();
        }

        protected void txtCodigoProducto_TextChanged(object sender, EventArgs e)
        {
            
        }

        protected void lvDetalles_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            try
            {

                string[] arr;
                arr = e.CommandArgument.ToString().Split('ˇ');
                hfIdDS.Value = arr[0];
                int idPartida = int.Parse(arr[0]);

                if (e.CommandName.Equals("modificar"))
                {
                    // Obtiene detalles de la solicitud
                    DataTable dt = cDS.obtenerDetallesSolicitudNueva(int.Parse(hfIdSolicitud.Value));
                    DataTable dta = cSol.obtenerSolicitudN(int.Parse(hfIdSolicitud.Value));
                    DataRow[] selectedRow = dt.Select($"id = {idPartida}");
                    

                    if (selectedRow.Length > 0)
                    {
                        string nombrePartida = HttpUtility.UrlEncode(selectedRow[0]["NombrePartida"].ToString());
                        string numeroPartida = HttpUtility.UrlEncode(selectedRow[0]["NumeroPartida"].ToString());
                        string idCotizacion = hfIdSolicitud.Value;
                        string Proyecto = hfIdProyecto.Value;
                        string Folio = hfIdFolio.Value;
                        


                        // Construye la URL con los parámetros
                        string url = $"DetallesPartida.aspx?idCotizacion={idCotizacion}&nombrePartida={nombrePartida}&numeroPartida={numeroPartida}&Proyecto={Proyecto}&Folio={Folio}";
                        Response.Redirect(url);
                    }
                }
                if (e.CommandName.Equals("eliminar"))
                {
                    cDS.eliminar(int.Parse(hfIdDS.Value), int.Parse(Request.Cookies["ksroc"]["id"]));
                    llenarDetalleSolicitud(int.Parse(hfIdSolicitud.Value));
                }
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
            }
        }




        protected void btnInsertarProducto_Click(object sender, EventArgs e)
        {
            int numero = Convert.ToInt32(txtPartida.Text);
            cProd.idSucursal = int.Parse(Request.Cookies["ksroc"]["idSucursal"]);
            cDS.idSolicitud = int.Parse(hfIdSolicitud.Value);
            cDS.NombrePartida = txtDescProducto.Text;
            cDS.cantidad = "1";
            cDS.NumeroPartida = numero;
            cDS.subtotal = "";
            cDS.unidad = ddlUnidad.SelectedValue;
            cDS.total = "";

            // Llama a insertarNueva y captura el resultado
            bool insertado = cDS.insertarNueva(cUtl.idUsuarioActivo);

            if (!insertado)
            {
                // Mostrar alerta si no se realizó la inserción
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('El nombre de la partida ya existe en la cotización actual. Por favor ingrese un nombre diferente.');", true);
            }
            else
            {
                // Continuar si se realizó la inserción
                llenarDetalleSolicitud(cDS.idSolicitud);
                cleanDataDetalle();
            }
        }


        private void cleanDataDetalle()
        {

            txtDescProducto.Text = "";
            txtPartida.Text = "";
            ddlUnidad.Text = "";
            
        }

        private void llenarDetalleSolicitud(int idS)
        {
            lvDetalles.DataSource = cDS.obtenerDetallesSolicitudNueva(idS);
            lvDetalles.DataBind();
        }

        protected void ddlVendedores_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfIdVendedor.Value = ddlVendedores.SelectedValue;
        }

        protected void btnAgregarDetalle_Click(object sender, EventArgs e)
        {
            cSuc.idSucursal = int.Parse(Request.Cookies["ksroc"]["idSucursal"]);
            cSol.idSucursal = cSuc.idSucursal;
            if (String.IsNullOrEmpty(txtFecha.Text)) {
                lblError.Text = "Favor de ingresar una fecha correcta";
                return;
            }
            DateTime fecha;
            if (DateTime.TryParseExact(txtFecha.Text, "dd/MM/yyyy",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out fecha)) {
                //string fechaConvertida = fecha.ToString("yyyy-MM-dd");
                cSol.fecha = fecha;
                cSol.anio = fecha.Year;
            }
            else {
                lblError.Text = "Formato de fecha incorrecto.";
            }
            
            
            cSol.hora = getHora();
            hfIdCliente.Value = cClt.obtenerIdByClave(txtClaveCliente.Text).ToString();
            if (hfIdCliente.Value.Equals("0"))
            {
                lblError.Text = "Favor de volver a ingresar el código o nombre del cliente";
                return;
            }
            cSol.idCliente = int.Parse(hfIdCliente.Value);
            if (cSol.idVendedor.Equals(null))
            {
                hfIdVendedor.Value = "0";
            }
            cSol.idRequisitor = int.Parse(ddlRequisitor.SelectedValue);
            cSol.idVendedor = int.Parse(hfIdVendedor.Value);
            if (ddlEstadoSolicitud.SelectedValue.Equals(null))
                ddlEstadoSolicitud.SelectedValue = "2";
            cSol.idEstadoSolicitud = 2;
            cSol.idFormaPago = int.Parse(ddlFP.SelectedValue);
            if (hfIdProyecto.Value.Equals(null) || hfIdProyecto.Value.Equals("") || hfIdProyecto.Value.Equals("0"))
            {
                cPro.nombre = txtCalle.Text + " " + txtNumero.Text;

                if (!txtCP.Text.Equals(""))
                    cPro.cp = int.Parse(txtCP.Text);
                if (hfIdEstado.Value.Equals(""))
                {
                    lblError.Text = "Favor de seleccionar el Estado del país al que pertenece el proyecto";
                    return;
                }
                cPro.idEstado = int.Parse(hfIdEstado.Value);
                if (hfIdCiudad.Value.Equals(""))
                {
                    lblError.Text = "Favor de seleccionar la ciudad al que pertenece el proyecto";
                    return;
                }
                cPro.idCiudad = int.Parse(hfIdCiudad.Value);
                if (cbxColonias.Text.Equals(""))
                {
                    lblError.Text = "Favor de seleccionar una colonia o ingresar el nombre de la colonia para agregarla al sistema";
                    return;
                }
                cCP.asenta = cbxColonias.SelectedItem.Text;
                if (!cCP.existe() && !cCP.cp.Equals(0))
                {
                    cCP.cp = cClt.cp;
                    cCP.idEstado = int.Parse(hfIdEstadoCP.Value);
                    cCP.idCiudad = int.Parse(hfIdCiudadCP.Value);
                    cCP.insertar();
                }
                cPro.colonia = cbxColonias.SelectedItem.Text;
                if (txtCalle.Text.Equals(""))
                {
                    lblError.Text = "Favor de introducir la calle del proyecto";
                    return;
                }
                cPro.calle = txtCalle.Text;
                if (txtNumero.Text.Equals(""))
                {
                    lblError.Text = "Favor de introducir el número exterior del proyecto";
                    return;
                }
                cPro.numero = int.Parse(txtNumero.Text);
                cPro.interior = txtInterior.Text;

                cPro.idCliente = cSol.idCliente;
                cPro.insertar(cUtl.idUsuarioActivo);
                cSol.idProyecto = cPro.obtenerProyectoByCPCalleNumeroLIKE(cPro.cp, cPro.calle, cPro.numero, cSol.idCliente);
                if (cSol.idProyecto.Equals(0))
                    cSol.idProyecto = cPro.obtenerProyectoByCPCalleNumeroEQUAL(cPro.cp, cPro.calle, cPro.numero, cSol.idCliente);

                
                hfIdFolio.Value = lblFolio.Text;
                hfIdSolicitud.Value = cSol.obtenerIDSolicitudByFolio(lblFolio.Text).ToString();
                llenarDetalleSolicitud(int.Parse(hfIdSolicitud.Value));
            }
            else
            {
                cSol.idProyecto = int.Parse(hfIdProyecto.Value);
            }
            cSol.idSucursal = int.Parse(Request.Cookies["ksroc"]["idSucursal"].ToString());
            if (ddlReqFac.SelectedValue == "")
            {
                lblError.Text = "Favor de Seleccionar si Requiere Factura";
                return;
            }
            try
            {
                string[] arrFolio = cFol.obtenerFolio("solicitudes", int.Parse(Request.Cookies["ksroc"]["idSucursal"]));
                cSol.folio = arrFolio[0] + arrFolio[1] + arrFolio[2];
                cSol.reqFac = ddlReqFac.SelectedValue;
                cSol.insertar(cUtl.idUsuarioActivo);
                cFol.actualizarFolio("solicitudes", int.Parse(Request.Cookies["ksroc"]["idSucursal"]));
                lblFolio.Text = cSol.folio.ToString();
                lblFoli.Visible = true;
                lblFolio.Visible = true;

                //Regirigir a solicitudMod para las partidas
                hfIdFolio.Value = lblFolio.Text;
                hfIdSolicitud.Value = cSol.obtenerIDSolicitudByFolio(lblFolio.Text).ToString();
                
                Response.Redirect("solicitudesMod.aspx?id="+hfIdSolicitud.Value+ "&folio="+hfIdFolio.Value);
                //pnlDetalleProductos.Visible = true;
                //pnlArchivos.Visible = true;
                //hfIdFolio.Value = lblFolio.Text;
                //hfIdSolicitud.Value = cSol.obtenerIDSolicitudByFolio(lblFolio.Text).ToString();
                //llenarDetalleSolicitud(int.Parse(hfIdSolicitud.Value));

            }
            catch (Exception ex)
            {
                lblError.Text = "Ha ocurrido un error: " + ex.Message;
            }
        }

        private string getHora()
        {
            return cbxHora.Text + ":" + cbxMinutos.Text;
        }

        protected void ddlFP_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfIdFP.Value = ddlFP.SelectedValue;
        }

        protected void btnModProducto_Click(object sender, EventArgs e)
        {
            cDS.actualizar(int.Parse(hfIdDS.Value), cUtl.idUsuarioActivo);

            llenarDetalleSolicitud(int.Parse(hfIdSolicitud.Value));

            cleanDataDetalle();
        }

        protected void lvDetalles_ItemDeleting(object sender, ListViewDeleteEventArgs e)
        {

        }
        protected void ddlFactor_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        protected void ddlTipoProducto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void txtCantOrdenada_TextChanged(object sender, EventArgs e)
        {
            calcTotal();
        }
        private void calcTotal()
        {
            
        }

        protected void txtPrecioFactor_TextChanged(object sender, EventArgs e)
        {
            
        }

        protected void ddlElemento_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void ddlEstados_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfIdEstado.Value = ddlEstados.SelectedValue;
            llenarCiudades(int.Parse(hfIdEstado.Value));
        }

        protected void ddlCiudades_SelectedIndexChanged(object sender, EventArgs e)
        {
            hfIdCiudad.Value = ddlCiudades.SelectedValue;
            hfSearchBy.Value = "cd";
            fillColonias(int.Parse(hfIdCiudad.Value), false, int.Parse(hfIdEstado.Value));
        }

        protected void cbxColonias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hfSearchBy.Value.Equals("cd"))
            {
                cCP.idEstado = int.Parse(hfIdEstado.Value);
                cCP.idCiudad = int.Parse(hfIdCiudad.Value);
                cCP.asenta = cbxColonias.SelectedItem.Text;
                txtCP.Text = cCP.obtenerCPByAsentaAndIdC();
                txtCalle.Focus();
            }
        }

        protected void mbtnAceptar_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ClosePopup();", true);
        }

        protected void mbtnClose_Click(object sender, EventArgs e)
        {
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ClosePopup();", true);
        }

        protected void txtIVA_TextChanged(object sender, EventArgs e)
        {
            calcTotal();
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            int idSolicitud = Convert.ToInt32(hfIdSolicitud.Value);
            string tipoArchivo = "Cotizacion"; // Tipo de archivo
            int usuario = Convert.ToInt32(Request.Cookies["ksroc"]["id"]);
            string folio = hfIdFolio.Value;

            string url = $"Archivoup.aspx?idSolicitud={idSolicitud}&tipoArchivo={tipoArchivo}&usuario={usuario}&folio={folio}";
            string script = $"window.open('{url}', '_blank');";

            // Registrar el script usando ScriptManager
            ScriptManager.RegisterStartupScript(this, this.GetType(), "OpenWindow", script, true);
        }

        private void CargarArchivos()
        {
            int idSolicitud = Convert.ToInt32(Request.QueryString["id"]); // ID de la solicitud actual
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            string query = @"SELECT * 
                     FROM Archivos 
                     WHERE idSolicitud = @idSolicitud AND TipoArchivo = 'Cotizacion'";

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
            if (e.CommandName == "descargar")
            {
                string[] commandArgs = e.CommandArgument.ToString().Split(';');
                string filePath = commandArgs[0]; // Ruta del archivo
                string fileDescription = commandArgs[1]; // Descripción del archivo

                // Abre una nueva ventana con los parámetros necesarios para descargar
                string url = $"UpArchivos.aspx?filePath=" + HttpUtility.UrlEncode(filePath) + "&fileDescription=" + HttpUtility.UrlEncode(fileDescription);
                string script = "window.open('" + url + "', '_blank');";
                ScriptManager.RegisterStartupScript(this, this.GetType(), "openWindow", script, true);
            }
        }

        private void CargarUnidades()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["cnx"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT id, unidad FROM unidadesDeMedida";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    ddlUnidad.DataSource = reader;
                    ddlUnidad.DataTextField = "unidad"; // Lo que se muestra
                    ddlUnidad.DataValueField = "unidad";    // Valor oculto
                    ddlUnidad.DataBind();
                }
                catch (Exception ex)
                {
                    // Maneja errores según sea necesario
                    lblUnidad.Text = "Error al cargar unidades: " + ex.Message;
                }
                finally
                {
                    connection.Close();
                }
            }

            // Agregar un elemento inicial
            ddlUnidad.Items.Insert(0, new ListItem("Seleccione una unidad", ""));
        }

    }
}