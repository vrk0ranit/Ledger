using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace LedgerService.DataAccess
{
    public class DbConnection
    {
        private readonly string _connectionString;

        public DbConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("LedgerConnection")
                ?? throw new InvalidOperationException("LedgerConnection not found");
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}