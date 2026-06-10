using System.Runtime.Serialization;

namespace ClaimsServices.WCF.Models
{
    [DataContract]
    public class ClaimSubmissionRequest
    {
        [DataMember]
        public string PolicyNumber { get; set; }

        [DataMember]
        public decimal Amount { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public string SubmittedBy { get; set; }
    }
}
