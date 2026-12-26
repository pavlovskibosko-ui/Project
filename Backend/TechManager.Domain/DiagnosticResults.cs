namespace TechManager.Domain;

public static class DiagnosticResults
{
    public const string Ok = "OK";
    public const string Warning = "Warning";
    public const string Failed = "Failed";

    public static readonly string[] All = [Ok, Warning, Failed];

    public static bool IsAllowed(string? value) =>
        All.Contains(value, StringComparer.Ordinal);
}
