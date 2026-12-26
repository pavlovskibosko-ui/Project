using Microsoft.Data.SqlClient;
using TechManager.Domain;

namespace TechManager.Data;

public sealed class SoftwareUpdateRepository
{
    private readonly string _connectionString;

    public SoftwareUpdateRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IReadOnlyList<SoftwareUpdate> GetByDevice(int deviceId)
    {
        const string sql = """
            SELECT Id, DeviceId, Version, UpdateDate, Status, Description
            FROM dbo.SoftwareUpdates
            WHERE DeviceId = @DeviceId
            ORDER BY UpdateDate DESC, Id DESC;
            """;

        var updates = new List<SoftwareUpdate>();
        using var connection = Db.Open(_connectionString);
        using var command = new SqlCommand(sql, connection);
        Sql.Int(command, "@DeviceId", deviceId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            updates.Add(new SoftwareUpdate
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                DeviceId = reader.GetInt32(reader.GetOrdinal("DeviceId")),
                Version = reader.GetString(reader.GetOrdinal("Version")),
                UpdateDate = reader.GetDateTime(reader.GetOrdinal("UpdateDate")),
                Status = reader.GetString(reader.GetOrdinal("Status")),
                Description = reader.GetString(reader.GetOrdinal("Description"))
            });
        }

        return updates;
    }

    public void Add(SoftwareUpdate update, bool applyStatusToDevice)
    {
        update.Normalize();
        var errors = SoftwareUpdateValidator.Validate(update);
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors));

        const string insertSql = """
            INSERT INTO dbo.SoftwareUpdates (DeviceId, Version, UpdateDate, Status, Description)
            VALUES (@DeviceId, @Version, @UpdateDate, @Status, @Description);
            """;

        const string statusSql = """
            UPDATE dbo.Devices
            SET UpdateStatus = @Status
            WHERE Id = @DeviceId;
            """;

        using var connection = Db.Open(_connectionString);
        using var transaction = connection.BeginTransaction();

        using (var insert = new SqlCommand(insertSql, connection, transaction))
        {
            Bind(insert, update);
            insert.ExecuteNonQuery();
        }

        if (applyStatusToDevice)
        {
            using var status = new SqlCommand(statusSql, connection, transaction);
            Sql.NVarChar(status, "@Status", 20, update.Status);
            Sql.Int(status, "@DeviceId", update.DeviceId);
            if (status.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Device was not found.");
        }

        transaction.Commit();
    }

    private static void Bind(SqlCommand command, SoftwareUpdate update)
    {
        Sql.Int(command, "@DeviceId", update.DeviceId);
        Sql.NVarChar(command, "@Version", FieldLimits.Version, update.Version);
        Sql.Date(command, "@UpdateDate", update.UpdateDate);
        Sql.NVarChar(command, "@Status", 20, update.Status);
        Sql.NVarChar(command, "@Description", FieldLimits.UpdateDescription, update.Description);
    }
}
