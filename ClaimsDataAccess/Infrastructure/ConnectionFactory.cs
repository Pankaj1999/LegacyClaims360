using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Oracle.ManagedDataAccess.Client;

namespace ClaimsDataAccess.Infrastructure
{
    public static class ConnectionFactory
    {
        public static IDbConnection CreateOracleConnection()
        {
            string connection = ConfigurationManager.ConnectionStrings["ClaimsOracle"].ConnectionString;
            return new OracleConnection(connection);
        }

        public static IDbConnection CreateSqlConnection()
        {
            string connection = ConfigurationManager.ConnectionStrings["ClaimsSqlServer"].ConnectionString;
            return new SqlConnection(connection);
        }
    }
}
