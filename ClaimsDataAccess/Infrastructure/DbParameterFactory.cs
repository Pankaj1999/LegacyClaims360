using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ClaimsDataAccess.Infrastructure
{
    public static class DbParameterFactory
    {
        public static OracleParameter OracleVarchar(string name, string value)
        {
            var parameter = new OracleParameter(name, OracleDbType.Varchar2);
            parameter.Direction = ParameterDirection.Input;
            parameter.Value = value;
            return parameter;
        }

        public static OracleParameter OracleDecimal(string name, decimal value)
        {
            var parameter = new OracleParameter(name, OracleDbType.Decimal);
            parameter.Direction = ParameterDirection.Input;
            parameter.Value = value;
            return parameter;
        }
    }
}
