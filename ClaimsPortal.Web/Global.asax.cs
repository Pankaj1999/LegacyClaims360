using System;
using System.Diagnostics;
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

        protected void Application_Error(object sender, EventArgs e)
        {
            Exception exception = Server.GetLastError();
            if (exception != null)
            {
                Trace.TraceError("Unhandled error in LegacyClaims360 portal: {0}", exception);
            }
        }
    }
}
