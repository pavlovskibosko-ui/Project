using Microsoft.Data.SqlClient;

namespace TechManager.Data;

internal static class Db
{
    public static SqlConnection Open(string connectionString)
    {
        var connection = new SqlConnection(connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
