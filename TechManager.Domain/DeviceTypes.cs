namespace TechManager.Domain;

public static class DeviceTypes
{
    public const string Phone = "Phone";
    public const string Laptop = "Laptop";
    public const string Tablet = "Tablet";
    public const string Other = "Other";

    public static readonly string[] All = [Phone, Laptop, Tablet, Other];

    public static bool IsAllowed(string? value) =>
        All.Contains(value, StringComparer.Ordinal);
}
