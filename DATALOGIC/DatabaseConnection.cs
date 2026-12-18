
using Microsoft.Data.SqlClient;

namespace DATALOGIC
{
    public class DatabaseConnection
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;
              Initial Catalog=NIELO_SCHOLARSHIP;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
