using System.Data;
using System.Data.SqlClient;
using ClaimsDataAccess.Infrastructure;
using ClaimsDataAccess.Models;

namespace ClaimsDataAccess.Repositories
{
    public class PolicyRepository
    {
        public PolicyValidationResult ValidatePolicy(string policyNumber)
        {
            using (var connection = (SqlConnection)ConnectionFactory.CreateSqlConnection())
            using (var command = new SqlCommand("dbo.usp_ValidatePolicy", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PolicyNumber", policyNumber);

                connection.Open();
                using (var reader = command.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (!reader.Read())
                    {
                        return new PolicyValidationResult { IsValid = false, Message = "Policy not found." };
                    }

                    return new PolicyValidationResult
                    {
                        IsValid = reader.GetBoolean(reader.GetOrdinal("IsValid")),
                        PolicyStatus = reader.GetString(reader.GetOrdinal("PolicyStatus")),
                        Message = reader.GetString(reader.GetOrdinal("ValidationMessage"))
                    };
                }
            }
        }
    }
}
