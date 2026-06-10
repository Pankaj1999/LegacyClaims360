using System;
using ClaimsPortal.Web.App_Code;

namespace ClaimsPortal.Web
{
    public partial class Login : System.Web.UI.Page
    {
        protected System.Web.UI.WebControls.Label lblMessage;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string user = LegacyAuthHelper.ResolveUser(Context);
                lblMessage.Text = "Authenticated as " + user;
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Session[SessionKeys.CurrentUser] = LegacyAuthHelper.ResolveUser(Context);
            Response.Redirect("Dashboard.aspx", false);
        }
    }
}
