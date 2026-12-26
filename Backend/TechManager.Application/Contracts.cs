using TechManager.Domain;

namespace TechManager.Application;

public sealed record DeviceInput(string Name, string DeviceType, string OperatingSystem, string? Processor, decimal RamGb, int StorageGb, string UpdateStatus, string? Notes);
public sealed record DeviceDto(int Id, string Name, string DeviceType, string OperatingSystem, string Processor, decimal RamGb, int StorageGb, string UpdateStatus, string Notes)
{
    public static DeviceDto From(Device d) => new(d.Id, d.Name, d.DeviceType, d.OperatingSystem, d.Processor, d.RamGb, d.StorageGb, d.UpdateStatus, d.Notes);
}
public sealed record UpdateInput(string Version, DateTime UpdateDate, string Status, string? Description);
public sealed record DiagnosticInput(DateTime DiagnosticDate, string Result, string? Details);
public sealed record UpdateDto(int Id, int DeviceId, string DeviceName, string Version, DateTime UpdateDate, string Status, string Description);
public sealed record DiagnosticDto(int Id, int DeviceId, string DeviceName, DateTime DiagnosticDate, string Result, string Details);
public sealed record ActivityDto(int Id, DateTime OccurredAtUtc, string Actor, string Kind, string Subject, string Detail);
public sealed record DashboardDto(int Total, int Updated, int Pending, int DiagnosticsWarning, int DiagnosticsFailed, IReadOnlyList<ActivityDto> RecentActivity);
public sealed record UserDto(string Id, string Email, string Role);
public sealed record AuthDto(string AccessToken, DateTime ExpiresAtUtc, UserDto User);
public sealed record RegisterInput(string Email, string Password);
public sealed record LoginInput(string Email, string Password);
public sealed record RoleInput(string Role);

public interface IInventoryRepository
{
    Task<List<Device>> ListDevicesAsync(CancellationToken ct);
    Task<Device?> FindDeviceAsync(int id, CancellationToken ct);
    void AddDevice(Device device);
    void RemoveDevice(Device device);
    Task<List<SoftwareUpdate>> ListUpdatesAsync(int? deviceId, CancellationToken ct);
    Task<List<DiagnosticRecord>> ListDiagnosticsAsync(int? deviceId, CancellationToken ct);
    void AddUpdate(SoftwareUpdate update);
    void AddDiagnostic(DiagnosticRecord diagnostic);
    void AddActivity(ActivityRecord activity);
    Task<List<ActivityRecord>> ListActivityAsync(int limit, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}

public interface IAccountService
{
    Task<AuthDto> RegisterAsync(RegisterInput input);
    Task<AuthDto> LoginAsync(LoginInput input);
    Task<IReadOnlyList<UserDto>> ListUsersAsync();
    Task<UserDto> ChangeRoleAsync(string userId, string role, string actorId, string actorEmail);
}

public sealed class InputException : Exception
{
    public IReadOnlyList<string> Errors { get; }
    public InputException(params string[] errors) : base(string.Join(" ", errors)) => Errors = errors;
}
public sealed class MissingException(string message) : Exception(message) { }
public sealed class AccessException(string message) : Exception(message) { }
public sealed class ConflictException(string message) : Exception(message) { }
