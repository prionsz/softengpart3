using System.Data.SqlClient;

namespace ScottishGlen
{
    public static class DatabaseHelper
    {
        public static string ConnectionString =
            "data source=tolmount.abertay.ac.uk;initial catalog=mssql2307380;user id=mssql2307380;password=NfaU2Lx5CS;encrypt=False;trustservercertificate=True;MultipleActiveResultSets=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
