using Microsoft.EntityFrameworkCore;
using TechManager.Application;
using TechManager.Domain;

namespace TechManager.Infrastructure;

public sealed class InventoryRepository(InventoryDbContext db) : IInventoryRepository
{
    public Task<List<Device>> ListDevicesAsync(CancellationToken ct) => db.Devices.AsNoTracking().ToListAsync(ct);
    public Task<Device?> FindDeviceAsync(int id, CancellationToken ct) => db.Devices.SingleOrDefaultAsync(x => x.Id == id, ct);
    public void AddDevice(Device x) => db.Devices.Add(x);
    public void RemoveDevice(Device x) => db.Devices.Remove(x);
    public Task<List<SoftwareUpdate>> ListUpdatesAsync(int? id, CancellationToken ct) =>
        db.SoftwareUpdates.AsNoTracking().Where(x => !id.HasValue || x.DeviceId == id.Value).ToListAsync(ct);
    public Task<List<DiagnosticRecord>> ListDiagnosticsAsync(int? id, CancellationToken ct) =>
        db.Diagnostics.AsNoTracking().Where(x => !id.HasValue || x.DeviceId == id.Value).ToListAsync(ct);
    public void AddUpdate(SoftwareUpdate x) => db.SoftwareUpdates.Add(x);
    public void AddDiagnostic(DiagnosticRecord x) => db.Diagnostics.Add(x);
    public void AddActivity(ActivityRecord x) => db.Activities.Add(x);
    public Task<List<ActivityRecord>> ListActivityAsync(int limit, CancellationToken ct) =>
        db.Activities.AsNoTracking().OrderByDescending(x => x.OccurredAtUtc).ThenByDescending(x => x.Id).Take(limit).ToListAsync(ct);
    public async Task SaveAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
