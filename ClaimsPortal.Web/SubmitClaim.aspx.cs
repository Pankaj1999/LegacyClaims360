using System;
using ClaimsPortal.Web.App_Code;

namespace ClaimsPortal.Web
{
    public partial class SubmitClaim : System.Web.UI.Page
    {
        protected System.Web.UI.WebControls.TextBox txtPolicyNumber;
        protected System.Web.UI.WebControls.TextBox txtClaimAmount;
        protected System.Web.UI.WebControls.TextBox txtDescription;
        protected System.Web.UI.WebControls.Label lblResult;

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!decimal.TryParse(txtClaimAmount.Text, out amount))
            {
                lblResult.Text = "Claim amount is invalid.";
                return;
            }

            string claimId = "CLM-" + DateTime.Now.ToString("yyyyMMddHHmmss");
            Session[SessionKeys.ActiveClaimDraft] = claimId;
            Session[SessionKeys.CurrentPolicy] = txtPolicyNumber.Text.Trim();
            lblResult.Text = "Claim " + claimId + " queued for service validation and persistence.";
        }
    }
}
