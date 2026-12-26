namespace TechManager.Domain;

public static class UpdateStatuses
{
    public const string Updated = "Updated";
    public const string Pending = "Pending";

    public static readonly string[] All = [Updated, Pending];

    public static bool IsAllowed(string? value) =>
        All.Contains(value, StringComparer.Ordinal);
}
