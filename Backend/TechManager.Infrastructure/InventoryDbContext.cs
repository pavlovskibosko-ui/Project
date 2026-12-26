using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechManager.Domain;

namespace TechManager.Infrastructure;

public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<SoftwareUpdate> SoftwareUpdates => Set<SoftwareUpdate>();
    public DbSet<DiagnosticRecord> Diagnostics => Set<DiagnosticRecord>();
    public DbSet<ActivityRecord> Activities => Set<ActivityRecord>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Device>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(FieldLimits.Name).IsRequired();
            e.Property(x => x.DeviceType).HasMaxLength(FieldLimits.DeviceType).IsRequired();
            e.Property(x => x.OperatingSystem).HasMaxLength(FieldLimits.OperatingSystem).IsRequired();
            e.Property(x => x.Processor).HasMaxLength(FieldLimits.Processor).IsRequired();
            e.Property(x => x.RamGb).HasPrecision(6, 1);
            e.Property(x => x.UpdateStatus).HasMaxLength(20).IsRequired();
            e.Property(x => x.Notes).HasMaxLength(FieldLimits.Notes).IsRequired();
        });
        b.Entity<SoftwareUpdate>(e =>
        {
            e.Property(x => x.UpdateDate).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            e.Property(x => x.Version).HasMaxLength(FieldLimits.Version).IsRequired();
            e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            e.Property(x => x.Description).HasMaxLength(FieldLimits.UpdateDescription).IsRequired();
            e.HasOne<Device>().WithMany().HasForeignKey(x => x.DeviceId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<DiagnosticRecord>(e =>
        {
            e.Property(x => x.DiagnosticDate).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            e.Property(x => x.Result).HasMaxLength(20).IsRequired();
            e.Property(x => x.Details).HasMaxLength(FieldLimits.DiagnosticDetails).IsRequired();
            e.HasOne<Device>().WithMany().HasForeignKey(x => x.DeviceId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<ActivityRecord>(e =>
        {
            e.Property(x => x.OccurredAtUtc).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            e.Property(x => x.Actor).HasMaxLength(256).IsRequired();
            e.Property(x => x.Kind).HasConversion<string>().HasMaxLength(40);
            e.Property(x => x.Subject).HasMaxLength(256).IsRequired();
            e.Property(x => x.Detail).HasMaxLength(500).IsRequired();
            e.HasIndex(x => x.OccurredAtUtc);
        });
    }
}
