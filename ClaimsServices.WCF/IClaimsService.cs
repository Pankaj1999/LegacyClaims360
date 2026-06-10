using System.ServiceModel;
using ClaimsServices.WCF.Models;

namespace ClaimsServices.WCF
{
    [ServiceContract]
    public interface IClaimsService
    {
        [OperationContract]
        string GetClaimStatus(string claimNumber);

        [OperationContract]
        ClaimSubmissionResult SubmitClaim(ClaimSubmissionRequest request);

        [OperationContract]
        bool ValidatePolicy(string policyNumber, string lineOfBusiness);
    }
}
