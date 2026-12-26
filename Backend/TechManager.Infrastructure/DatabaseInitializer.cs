using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TechManager.Domain;

namespace TechManager.Infrastructure;

public static class DatabaseInitializer
{
    private static void Require(IdentityResult result)
    {
        if (!result.Succeeded) throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
    }

    public static async Task InitializeAsync(InventoryDbContext db, RoleManager<IdentityRole> roles, UserManager<IdentityUser> users, IConfiguration config)
    {
        // This first-version student project uses a dedicated database, not the desktop DB.
        await db.Database.EnsureCreatedAsync();
        foreach (var role in Roles.All)
            if (!await roles.RoleExistsAsync(role)) Require(await roles.CreateAsync(new IdentityRole(role)));
        if (config.GetValue<bool>("Seed:DemoData") && !await db.Devices.AnyAsync() && !await db.Activities.AnyAsync())
        {
            var devices = new Device[] {
                new(){Name="Samsung Galaxy A71",DeviceType=DeviceTypes.Phone,OperatingSystem="Android 13",Processor="Snapdragon 730",RamGb=6,StorageGb=128,UpdateStatus=UpdateStatuses.Updated},
                new(){Name="HP ProBook 450 G5",DeviceType=DeviceTypes.Laptop,OperatingSystem="Windows",Processor="Intel Core i5-8250U",RamGb=8,StorageGb=256,UpdateStatus=UpdateStatuses.Updated},
                new(){Name="Samsung Galaxy A16",DeviceType=DeviceTypes.Phone,OperatingSystem="Android",Processor="MediaTek Helio G99",RamGb=4,StorageGb=128,UpdateStatus=UpdateStatuses.Updated},
                new(){Name="Lenovo Laptop",DeviceType=DeviceTypes.Laptop,OperatingSystem="Windows",Processor="Intel Core i5-1135G7",RamGb=16,StorageGb=512,UpdateStatus=UpdateStatuses.Pending},
                new(){Name="Galaxy Tab S6 Lite",DeviceType=DeviceTypes.Tablet,OperatingSystem="Android",Processor="Snapdragon 720G",RamGb=4,StorageGb=64,UpdateStatus=UpdateStatuses.Updated}
            };
            await using var tx = await db.Database.BeginTransactionAsync();
            db.Devices.AddRange(devices); await db.SaveChangesAsync();
            var date = DateTime.UtcNow.Date.AddDays(-1);
            foreach (var d in devices)
            {
                db.SoftwareUpdates.Add(new SoftwareUpdate { DeviceId = d.Id, Version = d.OperatingSystem, UpdateDate = date, Status = d.UpdateStatus, Description = "Example update record." });
                db.Diagnostics.Add(new DiagnosticRecord { DeviceId = d.Id, DiagnosticDate = date, Result = d.UpdateStatus == UpdateStatuses.Pending ? DiagnosticResults.Warning : DiagnosticResults.Ok, Details = "Example manual inspection." });
                db.Activities.Add(new ActivityRecord { Actor = "Demo seed", Subject = d.Name, Kind = ActivityKind.DeviceCreated, Detail = "Example inventory device.", OccurredAtUtc = date });
            }
            await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password)) return;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) throw new InvalidOperationException("Set both Seed:AdminEmail and Seed:AdminPassword.");
        var existing = await users.FindByEmailAsync(email);
        // Only create a bootstrap account, never promote a publicly registered user.
        if (existing is null)
        {
            var admin = new IdentityUser { UserName = email, Email = email, LockoutEnabled = true };
            Require(await users.CreateAsync(admin, password));
            Require(await users.AddToRoleAsync(admin, Roles.Admin));
        }
        else if (!await users.IsInRoleAsync(existing, Roles.Admin))
            throw new InvalidOperationException("Bootstrap email already belongs to a non-admin. Choose a different email or use an existing administrator.");
    }
}
