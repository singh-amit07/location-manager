using Microsoft.Data.SqlClient;

namespace LocationAPI.Database
{
    public class DbConnection
    {
        private readonly IConfiguration _config;

        public DbConnection(
            IConfiguration config)
        {
            _config = config;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(
                _config.GetConnectionString(
                    "DefaultConnection"
                )
            );
        }
    }
}
