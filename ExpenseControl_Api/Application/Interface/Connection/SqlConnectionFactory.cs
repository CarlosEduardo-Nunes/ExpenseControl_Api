using System.Data;
using System.Data.SqlClient;

namespace ExpenseControl_Api.Application.Interface.Connection
{
    public sealed class SqlConnectionFactory : IConnectionFactory
    {
        private readonly string _cs;
        public SqlConnectionFactory(string connectionString) => _cs = connectionString;

        public IDbConnection Create() => new SqlConnection(_cs);
    }
}
