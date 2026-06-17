using System.Data.SqlClient;

namespace MentorMatch.Data
{
    public class DatabaseHelper
    {
        private string connectionString =

    @"Data Source=.\SQLEXPRESS;Initial Catalog=MentorMatchDB;Integrated Security=True;TrustServerCertificate=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}