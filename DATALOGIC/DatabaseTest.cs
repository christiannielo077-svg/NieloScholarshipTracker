using System.Data;
using Microsoft.Data.SqlClient;

namespace DATALOGIC
{
    public class DatabaseTest
    {
        private DatabaseConnection database =
            new DatabaseConnection();

        public bool TestConnection()
        {
            using (SqlConnection connection =
                database.GetConnection())
            {
                connection.Open();

                return connection.State == ConnectionState.Open;
            }
        }
    }
}