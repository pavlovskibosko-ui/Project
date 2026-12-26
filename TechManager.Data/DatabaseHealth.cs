namespace TechManager.Data;

public static class DatabaseHealth
{
    public static void Check(string connectionString)
    {
        try
        {
            using var connection = Db.Open(connectionString);
            using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(*) FROM dbo.Devices;";
            command.ExecuteScalar();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Cannot open the TechManager database. In SQL Server Management Studio, connect to localhost\\SQLEXPRESS with Windows authentication and run database/TechManager.sql. If the server name is different, change ConnectionStrings:TechManager in TechManager.UI/appsettings.json.",
                ex);
        }
    }
}
