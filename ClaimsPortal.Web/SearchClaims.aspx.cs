using System;
using System.Collections.Generic;

namespace ClaimsPortal.Web
{
    public partial class SearchClaims : System.Web.UI.Page
    {
        protected System.Web.UI.WebControls.TextBox txtClaimNumber;
        protected System.Web.UI.WebControls.GridView gvResults;

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string claimNumber = txtClaimNumber.Text.Trim().ToUpperInvariant();
            var rows = new List<object>
            {
                new { ClaimNumber = claimNumber, Status = "ADJUSTER_REVIEW", LastUpdated = DateTime.Now.AddMinutes(-45).ToString("g") },
                new { ClaimNumber = claimNumber + "-SUP", Status = "PAYMENT_PENDING", LastUpdated = DateTime.Now.AddHours(-4).ToString("g") }
            };

            gvResults.DataSource = rows;
            gvResults.DataBind();
        }
    }
}
