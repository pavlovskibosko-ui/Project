using Microsoft.Data.SqlClient;
using TechManager.Domain;

namespace TechManager.Data;

public sealed class DiagnosticRepository
{
    private readonly string _connectionString;

    public DiagnosticRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IReadOnlyList<DiagnosticRecord> GetByDevice(int deviceId)
    {
        const string sql = """
            SELECT Id, DeviceId, DiagnosticDate, Result, Details
            FROM dbo.Diagnostics
            WHERE DeviceId = @DeviceId
            ORDER BY DiagnosticDate DESC, Id DESC;
            """;

        var records = new List<DiagnosticRecord>();
        using var connection = Db.Open(_connectionString);
        using var command = new SqlCommand(sql, connection);
        Sql.Int(command, "@DeviceId", deviceId);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            records.Add(new DiagnosticRecord
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                DeviceId = reader.GetInt32(reader.GetOrdinal("DeviceId")),
                DiagnosticDate = reader.GetDateTime(reader.GetOrdinal("DiagnosticDate")),
                Result = reader.GetString(reader.GetOrdinal("Result")),
                Details = reader.GetString(reader.GetOrdinal("Details"))
            });
        }

        return records;
    }

    public void Add(DiagnosticRecord diagnostic)
    {
        diagnostic.Normalize();
        var errors = DiagnosticValidator.Validate(diagnostic);
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors));

        const string sql = """
            INSERT INTO dbo.Diagnostics (DeviceId, DiagnosticDate, Result, Details)
            VALUES (@DeviceId, @DiagnosticDate, @Result, @Details);
            """;

        using var connection = Db.Open(_connectionString);
        using var command = new SqlCommand(sql, connection);
        Sql.Int(command, "@DeviceId", diagnostic.DeviceId);
        Sql.DateTime2(command, "@DiagnosticDate", diagnostic.DiagnosticDate);
        Sql.NVarChar(command, "@Result", 20, diagnostic.Result);
        Sql.NVarChar(command, "@Details", FieldLimits.DiagnosticDetails, diagnostic.Details);
        command.ExecuteNonQuery();
    }
}
