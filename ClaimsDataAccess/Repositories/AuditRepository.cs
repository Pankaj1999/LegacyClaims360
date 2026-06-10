using System;
using System.Data;
using System.Data.SqlClient;
using ClaimsDataAccess.Infrastructure;

namespace ClaimsDataAccess.Repositories
{
    public class AuditRepository
    {
        public void WriteAuditEvent(string eventName, string eventPayload)
        {
            using (var connection = (SqlConnection)ConnectionFactory.CreateSqlConnection())
            using (var command = new SqlCommand("dbo.usp_WriteClaimsAudit", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@EventName", eventName);
                command.Parameters.AddWithValue("@EventPayload", eventPayload);
                command.Parameters.AddWithValue("@CreatedUtc", DateTime.UtcNow);
                command.Parameters.AddWithValue("@OriginServer", Environment.MachineName);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
