using System.Text.Json;

namespace TechManager.UI;

internal static class AppConfiguration
{
    public static string GetConnectionString()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
            throw new FileNotFoundException("appsettings.json was not found next to the application.", path);

        using var document = JsonDocument.Parse(File.ReadAllText(path));
        if (!document.RootElement.TryGetProperty("ConnectionStrings", out var connections)
            || !connections.TryGetProperty("TechManager", out var value)
            || string.IsNullOrWhiteSpace(value.GetString()))
        {
            throw new InvalidOperationException("Connection string 'TechManager' is missing from appsettings.json.");
        }

        return value.GetString()!;
    }
}
