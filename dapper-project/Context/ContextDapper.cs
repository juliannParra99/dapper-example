using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace dapper_project.Context
{
    public class ContextDapper
    {
        readonly string _connection;
        public ContextDapper(IConfiguration configuration) 
        {
            _connection = configuration.GetConnectionString("ConnectionDb");

        }

        public IDbConnection CreateConnection()
        {
            return new SqlConnection(_connection);
        }
    }
}
