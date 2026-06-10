using System.Runtime.Serialization;

namespace ClaimsServices.WCF.Models
{
    [DataContract]
    public class ClaimSubmissionResult
    {
        [DataMember]
        public bool Accepted { get; set; }

        [DataMember]
        public string ClaimNumber { get; set; }

        [DataMember]
        public string Message { get; set; }
    }
}
