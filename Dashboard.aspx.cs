using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace despacho
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnBack_Click(object sender, EventArgs e)
        {
    

            string url = "Dashboard.aspx";
            string s = "window.open('" + url + "');";
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "script", s, true);




        }
    }
}