using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TechManager.Application;
using TechManager.Infrastructure;
using Xunit;

namespace TechManager.IntegrationTests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    // Keep a named, shared in-memory database alive while individual requests use their own connection.
    private readonly SqliteConnection connection = new($"Data Source=TechManagerTest-{Guid.NewGuid():N};Mode=Memory;Cache=Shared;Pooling=False");
    public string AdminEmail { get; } = "admin@example.test";
    public string Password { get; } = "Test!" + Convert.ToHexString(RandomNumberGenerator.GetBytes(12)) + "a1";
    private readonly string key = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
    private readonly Dictionary<string, string?> previous = new();
    public ApiFactory()
    {
        connection.Open();
        // The key is generated for this test process, not committed as a secret.
        SetEnv("Jwt__Key", key); SetEnv("Seed__DemoData", "false"); SetEnv("Seed__AdminEmail", AdminEmail); SetEnv("Seed__AdminPassword", Password);
    }
    private void SetEnv(string name, string value) { previous[name] = Environment.GetEnvironmentVariable(name); Environment.SetEnvironmentVariable(name, value); }
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<InventoryDbContext>(); services.RemoveAll<DbContextOptions<InventoryDbContext>>(); services.RemoveAll<DbContextOptions>();
            foreach (var descriptor in services.Where(d => d.ServiceType.Name.StartsWith("IDbContextOptionsConfiguration") && d.ServiceType.GenericTypeArguments.Contains(typeof(InventoryDbContext))).ToList()) services.Remove(descriptor);
            services.AddDbContext<InventoryDbContext>(o => o.UseSqlite(connection.ConnectionString));
        });
    }
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) { connection.Dispose(); foreach (var pair in previous) Environment.SetEnvironmentVariable(pair.Key, pair.Value); }
    }
}

public class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<HttpClient> Admin()
    {
        var c = factory.CreateClient(); var response = await c.PostAsJsonAsync("/api/auth/login", new LoginInput(factory.AdminEmail, factory.Password));
        response.EnsureSuccessStatusCode(); var auth = (await response.Content.ReadFromJsonAsync<AuthDto>())!;
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken); return c;
    }
    private static DeviceInput Device(string name) => new(name, "Laptop", "Windows", "i5", 8, 256, "Pending", "");
    [Fact]
    public async Task ProtectedEndpointRejectsUnauthenticatedRequest()
    {
        using var c = factory.CreateClient(); Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync("/api/devices")).StatusCode);
    }
    [Fact]
    public async Task RegisteredUserCanReadButCannotCreateAndRoleChangeInvalidatesToken()
    {
        using var c = factory.CreateClient(); var email = Guid.NewGuid() + "@example.test";
        var registration = await c.PostAsJsonAsync("/api/auth/register", new RegisterInput(email, factory.Password)); registration.EnsureSuccessStatusCode();
        var auth = (await registration.Content.ReadFromJsonAsync<AuthDto>())!; Assert.Equal("User", auth.User.Role);
        c.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/devices")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await c.PostAsJsonAsync("/api/devices", Device("Forbidden"))).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await c.GetAsync("/api/users")).StatusCode);
        using var admin = await Admin();
        Assert.Equal(HttpStatusCode.OK, (await admin.PutAsJsonAsync("/api/users/" + auth.User.Id + "/role", new RoleInput("Admin"))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync("/api/devices")).StatusCode);
        c.DefaultRequestHeaders.Authorization = null;
        var login = await c.PostAsJsonAsync("/api/auth/login", new LoginInput(email, factory.Password)); login.EnsureSuccessStatusCode();
        Assert.Equal("Admin", (await login.Content.ReadFromJsonAsync<AuthDto>())!.User.Role);
    }
    [Fact]
    public async Task AdminCrudFiltersHistoriesDashboardAndAudit()
    {
        using var c = await Admin();
        var name = "Demo " + Guid.NewGuid();
        var post = await c.PostAsJsonAsync("/api/devices", Device(name)); Assert.Equal(HttpStatusCode.Created, post.StatusCode);
        var d = (await post.Content.ReadFromJsonAsync<DeviceDto>())!;
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/api/devices/" + d.Id)).StatusCode);
        var list = await c.GetFromJsonAsync<List<DeviceDto>>("/api/devices?search=" + Uri.EscapeDataString(name));
        Assert.Equal(d.Id, Assert.Single(list!).Id);
        var update = await c.PutAsJsonAsync("/api/devices/" + d.Id, Device(name) with { RamGb = 16 }); update.EnsureSuccessStatusCode();
        Assert.Equal(16, (await update.Content.ReadFromJsonAsync<DeviceDto>())!.RamGb);
        Assert.Equal(HttpStatusCode.Created, (await c.PostAsJsonAsync($"/api/devices/{d.Id}/updates", new UpdateInput("24H2", DateTime.UtcNow.AddMinutes(-1), "Updated", ""))).StatusCode);
        Assert.Equal("Updated", (await c.GetFromJsonAsync<DeviceDto>("/api/devices/" + d.Id))!.UpdateStatus);
        Assert.Equal(HttpStatusCode.Created, (await c.PostAsJsonAsync($"/api/devices/{d.Id}/diagnostics", new DiagnosticInput(DateTime.UtcNow.AddMinutes(-1), "OK", "Disk checked"))).StatusCode);
        Assert.Single((await c.GetFromJsonAsync<List<DiagnosticDto>>($"/api/devices/{d.Id}/diagnostics"))!);
        Assert.NotNull(await c.GetFromJsonAsync<DashboardDto>("/api/dashboard"));
        Assert.Equal(HttpStatusCode.NoContent, (await c.DeleteAsync("/api/devices/" + d.Id)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await c.GetAsync("/api/devices/" + d.Id)).StatusCode);
        var activities = await c.GetFromJsonAsync<List<ActivityDto>>("/api/activity");
        Assert.Contains(activities!, x => x.Subject == name && x.Kind == "DeviceDeleted");
    }
    [Fact]
    public async Task ConcurrentReadsUseIndependentConnections()
    {
        using var c = await Admin();
        var responses = await Task.WhenAll(
            c.GetAsync("/api/dashboard"), c.GetAsync("/api/devices"), c.GetAsync("/api/diagnostics"), c.GetAsync("/api/updates"));
        Assert.All(responses, x => Assert.Equal(HttpStatusCode.OK, x.StatusCode));
    }
    [Fact]
    public async Task InvalidPayloadReturnsBadRequest()
    {
        using var c = await Admin(); var response = await c.PostAsJsonAsync("/api/devices", Device("") with { RamGb = -1 });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode); Assert.Contains("errors", await response.Content.ReadAsStringAsync());
    }
}

public class SqlServerModelTests
{
    [Fact]
    public void SqlServerSchemaIncludesIdentityInventoryAndCascadeForeignKeys()
    {
        var options = new DbContextOptionsBuilder<InventoryDbContext>().UseSqlServer("Server=localhost;Database=TechManagerWeb;Integrated Security=True;TrustServerCertificate=True").Options;
        using var db = new InventoryDbContext(options);
        // This verifies SQL Server model translation without connecting to a server.
        var sql = db.Database.GenerateCreateScript();
        Assert.Contains("CREATE TABLE [Devices]", sql);
        Assert.Contains("CREATE TABLE [AspNetUsers]", sql);
        Assert.Contains("CREATE TABLE [Activities]", sql);
        Assert.Contains("ON DELETE CASCADE", sql);
    }
}
