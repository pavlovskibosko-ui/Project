namespace TechManager.Domain;

public enum ActivityKind { DeviceCreated, DeviceUpdated, DeviceDeleted, SoftwareUpdateRecorded, DiagnosticRecorded, UserRoleChanged }

public sealed class ActivityRecord
{
    public int Id { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public string Actor { get; set; } = "";
    public ActivityKind Kind { get; set; }
    public string Subject { get; set; } = "";
    public string Detail { get; set; } = "";
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
    public static readonly string[] All = [Admin, User];
}
