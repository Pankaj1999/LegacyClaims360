using System;

namespace ClaimsDataAccess.Models
{
    public class ClaimRecord
    {
        public string ClaimNumber { get; set; }
        public string PolicyNumber { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedUtc { get; set; }
    }
}
