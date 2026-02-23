using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class requisitores : System.Web.UI.Page
    {
        cUtilidades cUtl = new cUtilidades();
        cRequisitor cClt = new cRequisitor();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                cUtl.idUsuarioActivo = int.Parse(Request.Cookies["ksroc"]["id"]);
                if (!IsPostBack)
                {
                    cClt.ClaveCliente = Request.QueryString["clave"].ToString();
                    llenarGrid();
                }
            }
            catch (Exception)
            {

            }
        }

        protected void llenarGrid()
        {
            listView.DataSource = cClt.ObtenerRequisitores("", cClt.ClaveCliente, "");
            listView.DataBind();
        }

        protected void listView_ItemCommand(object sender, ListViewCommandEventArgs e)
        {
            try
            {
                if (e.CommandName.Equals("delete"))
                {
                    string[] arr;
                    arr = e.CommandArgument.ToString().Split('ˇ');
                    hfIdC.Value = arr[0];
                    this.mlblTitle.Text = "¡¡¡CONFIRMACIÓN!!!";
                    this.mlblMessage.Text = "¿Estás seguro que deseas eliminar el requisitor " + arr[1] + "?";
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "alert", "ShowPopup();", true);
                }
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

            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void mbtnAceptar_Click(object sender, EventArgs e)
        {
            cClt.Id = int.Parse(hfIdC.Value);
            cClt.EliminarRequisitor();
            llenarGrid();
            Response.Redirect("requisitores.aspx");
        }

        protected void mbtnClose_Click(object sender, EventArgs e)
        {
            Response.Redirect("requisitores.aspx");
        }

        protected void btnAgregar_Click(object sender, EventArgs e) {
            Response.Redirect("requisitoresAdd.aspx?clave="+int.Parse(Request.QueryString["clave"]));
        }
    }
}