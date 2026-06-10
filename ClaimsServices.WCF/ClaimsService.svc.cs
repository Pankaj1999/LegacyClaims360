using System;
using ClaimsServices.WCF.Models;

namespace ClaimsServices.WCF
{
    public class ClaimsService : IClaimsService
    {
        public string GetClaimStatus(string claimNumber)
        {
            if (string.IsNullOrWhiteSpace(claimNumber))
            {
                return "INVALID";
            }

            if (claimNumber.EndsWith("9"))
            {
                return "PAYMENT_PENDING";
            }

            return "ADJUSTER_REVIEW";
        }

        public ClaimSubmissionResult SubmitClaim(ClaimSubmissionRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.PolicyNumber))
            {
                return new ClaimSubmissionResult { Accepted = false, Message = "Policy number is required." };
            }

            return new ClaimSubmissionResult
            {
                Accepted = true,
                ClaimNumber = "CLM-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                Message = "Claim accepted and queued to legacy adjudication engine."
            };
        }

        public bool ValidatePolicy(string policyNumber, string lineOfBusiness)
        {
            return !string.IsNullOrWhiteSpace(policyNumber) &&
                   !string.IsNullOrWhiteSpace(lineOfBusiness) &&
                   policyNumber.StartsWith("PL", StringComparison.OrdinalIgnoreCase);
        }
    }
}
