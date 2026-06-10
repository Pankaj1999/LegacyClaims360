using System;
using ClaimsPortal.Web.App_Code;

namespace ClaimsPortal.Web
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected System.Web.UI.WebControls.Label lblWelcome;
        protected System.Web.UI.WebControls.Label lblNode;

        protected void Page_Load(object sender, EventArgs e)
        {
            string currentUser = Session[SessionKeys.CurrentUser] as string;
            if (string.IsNullOrEmpty(currentUser))
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            lblWelcome.Text = "Welcome " + currentUser + " - " + DateTime.Now.ToString("g");
            lblNode.Text = "Active web node: " + Environment.MachineName + " (sticky session required)";
        }
    }
}
