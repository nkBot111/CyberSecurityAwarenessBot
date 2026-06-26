using System.Data.SqlClient;

namespace CyberSecurityAwarenessBotGUI.Services
{
    public class DatabaseService
    {
        private string connectionString =
        @"Server=(localdb)\MSSQLLocalDB;
        Database=CyberBotDB;
        Trusted_Connection=True;";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}