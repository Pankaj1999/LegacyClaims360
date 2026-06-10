namespace ClaimsDataAccess.Models
{
    public class PolicyValidationResult
    {
        public bool IsValid { get; set; }
        public string PolicyStatus { get; set; }
        public string Message { get; set; }
    }
}
