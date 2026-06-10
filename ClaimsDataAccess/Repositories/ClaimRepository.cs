using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using ClaimsDataAccess.Infrastructure;
using ClaimsDataAccess.Models;

namespace ClaimsDataAccess.Repositories
{
    public class ClaimRepository
    {
        public string SubmitClaim(ClaimRecord record)
        {
            using (var connection = (OracleConnection)ConnectionFactory.CreateOracleConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PKG_CLAIMS.SUBMIT_CLAIM";
                command.Parameters.Add(DbParameterFactory.OracleVarchar("P_POLICY_NO", record.PolicyNumber));
                command.Parameters.Add(DbParameterFactory.OracleDecimal("P_AMOUNT", record.Amount));
                command.Parameters.Add(DbParameterFactory.OracleVarchar("P_CREATED_BY", Environment.UserName));
                command.Parameters.Add("P_CLAIM_NO", OracleDbType.Varchar2, 50).Direction = ParameterDirection.Output;

                connection.Open();
                command.ExecuteNonQuery();

                return Convert.ToString(command.Parameters["P_CLAIM_NO"].Value);
            }
        }

        public ClaimRecord GetClaimStatus(string claimNumber)
        {
            using (var connection = (OracleConnection)ConnectionFactory.CreateOracleConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "PKG_CLAIMS.GET_CLAIM_STATUS";
                command.Parameters.Add(DbParameterFactory.OracleVarchar("P_CLAIM_NO", claimNumber));
                command.Parameters.Add("P_STATUS", OracleDbType.Varchar2, 30).Direction = ParameterDirection.Output;

                connection.Open();
                command.ExecuteNonQuery();

                return new ClaimRecord
                {
                    ClaimNumber = claimNumber,
                    Status = Convert.ToString(command.Parameters["P_STATUS"].Value)
                };
            }
        }
    }
}
