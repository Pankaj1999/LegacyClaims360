using System;
using System.Web;
using ClaimsPortal.Web.App_Code;

namespace ClaimsPortal.Web
{
    public class Global : HttpApplication
    {
        protected void Session_Start(object sender, EventArgs e)
        {
            Session.Timeout = 120;
            Session[SessionKeys.LastActivityUtc] = DateTime.UtcNow;
        }

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            Response.Headers["X-Legacy-Node"] = Environment.MachineName;
        }
    }
}
