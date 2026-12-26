using Microsoft.Data.SqlClient;
using TechManager.Domain;

namespace TechManager.Data;

public sealed class DeviceRepository
{
    private readonly string _connectionString;

    public DeviceRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IReadOnlyList<Device> GetAll()
    {
        const string sql = """
            SELECT Id, Name, DeviceType, OperatingSystem, Processor, RamGb, StorageGb, UpdateStatus, Notes
            FROM dbo.Devices
            ORDER BY Id;
            """;

        var devices = new List<Device>();
        using var connection = Db.Open(_connectionString);
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
            devices.Add(Read(reader));
        return devices;
    }

    public Device? GetById(int id)
    {
        const string sql = """
            SELECT Id, Name, DeviceType, OperatingSystem, Processor, RamGb, StorageGb, UpdateStatus, Notes
            FROM dbo.Devices
            WHERE Id = @Id;
            """;

        using var connection = Db.Open(_connectionString);
        using var command = new SqlCommand(sql, connection);
        Sql.Int(command, "@Id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    public int Add(Device device)
    {
        RequireValid(device);

        const string sql = """
            INSERT INTO dbo.Devices (Name, DeviceType, OperatingSystem, Processor, RamGb, StorageGb, UpdateStatus, Notes)
            OUTPUT INSERTED.Id
            VALUES (@Name, @DeviceType, @OperatingSystem, @Processor, @RamGb, @StorageGb, @UpdateStatus, @Notes);
            """;

        using var connection = Db.Open(_connectionString);
        using var command = new SqlCommand(sql, connection);
        Bind(command, device, includeId: false);
        return (int)command.ExecuteScalar()!;
    }

    public void Update(Device device)
    {
        RequireValid(device);

        const string sql = """
            UPDATE dbo.Devices
            SET Name = @Name,
                DeviceType = @DeviceType,
                OperatingSystem = @OperatingSystem,
                Processor = @Processor,
                RamGb = @RamGb,
                StorageGb = @StorageGb,
                UpdateStatus = @UpdateStatus,
                Notes = @Notes
            WHERE Id = @Id;
            """;

        using var connection = Db.Open(_connectionString);
        using var command = new SqlCommand(sql, connection);
        Bind(command, device, includeId: true);
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Device was not found.");
    }

    public void Delete(int id)
    {
        const string sql = "DELETE FROM dbo.Devices WHERE Id = @Id;";

        using var connection = Db.Open(_connectionString);
        using var command = new SqlCommand(sql, connection);
        Sql.Int(command, "@Id", id);
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Device was not found.");
    }

    private static void RequireValid(Device device)
    {
        device.Normalize();
        var errors = DeviceValidator.Validate(device);
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors));
    }

    private static void Bind(SqlCommand command, Device device, bool includeId)
    {
        if (includeId)
            Sql.Int(command, "@Id", device.Id);
        Sql.NVarChar(command, "@Name", FieldLimits.Name, device.Name);
        Sql.NVarChar(command, "@DeviceType", FieldLimits.DeviceType, device.DeviceType);
        Sql.NVarChar(command, "@OperatingSystem", FieldLimits.OperatingSystem, device.OperatingSystem);
        Sql.NVarChar(command, "@Processor", FieldLimits.Processor, device.Processor);
        Sql.Decimal61(command, "@RamGb", device.RamGb);
        Sql.Int(command, "@StorageGb", device.StorageGb);
        Sql.NVarChar(command, "@UpdateStatus", 20, device.UpdateStatus);
        Sql.NVarChar(command, "@Notes", FieldLimits.Notes, device.Notes);
    }

    private static Device Read(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("Id")),
        Name = reader.GetString(reader.GetOrdinal("Name")),
        DeviceType = reader.GetString(reader.GetOrdinal("DeviceType")),
        OperatingSystem = reader.GetString(reader.GetOrdinal("OperatingSystem")),
        Processor = reader.GetString(reader.GetOrdinal("Processor")),
        RamGb = reader.GetDecimal(reader.GetOrdinal("RamGb")),
        StorageGb = reader.GetInt32(reader.GetOrdinal("StorageGb")),
        UpdateStatus = reader.GetString(reader.GetOrdinal("UpdateStatus")),
        Notes = reader.GetString(reader.GetOrdinal("Notes"))
    };
}
