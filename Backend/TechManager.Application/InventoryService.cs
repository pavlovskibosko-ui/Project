using TechManager.Domain;

namespace TechManager.Application;

public sealed class InventoryService(IInventoryRepository repo)
{
    public async Task<IReadOnlyList<DeviceDto>> ListAsync(string? search, string? status, string? os, string? sort, string? type, CancellationToken ct)
    {
        var devices = DeviceCatalog.Filter(await repo.ListDevicesAsync(ct), search, status, os);
        IEnumerable<Device> filtered = devices;
        if (!string.IsNullOrWhiteSpace(type) && type != "All") filtered = filtered.Where(d => d.DeviceType.Equals(type, StringComparison.OrdinalIgnoreCase));
        filtered = sort switch
        {
            "name-desc" => filtered.OrderByDescending(d => d.Name, StringComparer.OrdinalIgnoreCase),
            "status" => filtered.OrderBy(d => d.UpdateStatus).ThenBy(d => d.Name),
            "type" => filtered.OrderBy(d => d.DeviceType).ThenBy(d => d.Name),
            "ram-desc" => filtered.OrderByDescending(d => d.RamGb).ThenBy(d => d.Name),
            _ => filtered.OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
        };
        return filtered.Select(DeviceDto.From).ToList();
    }

    private async Task<Device> RequiredDevice(int id, CancellationToken ct) =>
        await repo.FindDeviceAsync(id, ct) ?? throw new MissingException("Device not found.");

    public async Task<DeviceDto> GetAsync(int id, CancellationToken ct) => DeviceDto.From(await RequiredDevice(id, ct));

    private static void Apply(Device d, DeviceInput input)
    {
        d.Name = input.Name; d.DeviceType = input.DeviceType; d.OperatingSystem = input.OperatingSystem;
        d.Processor = input.Processor ?? ""; d.RamGb = input.RamGb; d.StorageGb = input.StorageGb;
        d.UpdateStatus = input.UpdateStatus; d.Notes = input.Notes ?? "";
        d.Normalize();
        var errors = DeviceValidator.Validate(d).ToList();
        // Match precision of the original SQL schema, decimal(6,1).
        if (d.RamGb > 99999.9m || decimal.Round(d.RamGb, 1) != d.RamGb) errors.Add("RAM must be at most 99999.9 GB, with up to one decimal place.");
        if (errors.Count > 0) throw new InputException(errors.ToArray());
    }

    private void Log(string actor, ActivityKind kind, string subject, string detail) =>
        repo.AddActivity(new ActivityRecord { Actor = actor, Kind = kind, Subject = subject, Detail = detail, OccurredAtUtc = DateTime.UtcNow });

    public async Task<DeviceDto> CreateAsync(DeviceInput input, string actor, CancellationToken ct)
    {
        var d = new Device(); Apply(d, input); repo.AddDevice(d);
        Log(actor, ActivityKind.DeviceCreated, d.Name, "Device added to inventory.");
        await repo.SaveAsync(ct); return DeviceDto.From(d);
    }

    public async Task<DeviceDto> UpdateAsync(int id, DeviceInput input, string actor, CancellationToken ct)
    {
        var d = await RequiredDevice(id, ct); Apply(d, input);
        Log(actor, ActivityKind.DeviceUpdated, d.Name, "Device information modified.");
        await repo.SaveAsync(ct); return DeviceDto.From(d);
    }

    public async Task DeleteAsync(int id, string actor, CancellationToken ct)
    {
        var d = await RequiredDevice(id, ct); repo.RemoveDevice(d);
        Log(actor, ActivityKind.DeviceDeleted, d.Name, "Device and its linked records removed.");
        await repo.SaveAsync(ct);
    }

    private static DateTime Utc(DateTime date) => date.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(date, DateTimeKind.Utc) : date.ToUniversalTime();
    private static void ValidateDate(DateTime date)
    {
        if (date == default || date.Year < 1900 || Utc(date) > DateTime.UtcNow.AddMinutes(5))
            throw new InputException("Enter a valid date that is not in the future.");
    }
    public async Task<IReadOnlyList<UpdateDto>> UpdatesAsync(int? deviceId, CancellationToken ct)
    {
        var names = (await repo.ListDevicesAsync(ct)).ToDictionary(x => x.Id, x => x.Name);
        if (deviceId.HasValue && !names.ContainsKey(deviceId.Value)) throw new MissingException("Device not found.");
        return (await repo.ListUpdatesAsync(deviceId, ct)).OrderByDescending(x => x.UpdateDate).ThenByDescending(x => x.Id)
            .Where(x => names.ContainsKey(x.DeviceId)).Select(x => ToDto(x, names[x.DeviceId])).ToList();
    }
    private static UpdateDto ToDto(SoftwareUpdate x, string name) => new(x.Id, x.DeviceId, name, x.Version, x.UpdateDate, x.Status, x.Description);
    public async Task<UpdateDto> RecordUpdateAsync(int id, UpdateInput input, string actor, CancellationToken ct)
    {
        var d = await RequiredDevice(id, ct);
        ValidateDate(input.UpdateDate);
        var x = new SoftwareUpdate { DeviceId = id, Version = input.Version, UpdateDate = Utc(input.UpdateDate), Status = input.Status, Description = input.Description ?? "" };
        x.Normalize();
        var errors = SoftwareUpdateValidator.Validate(x); if (errors.Count > 0) throw new InputException(errors.ToArray());
        // An older historical record should not overwrite a newer update's status.
        var latest = (await repo.ListUpdatesAsync(id, ct)).OrderByDescending(u => u.UpdateDate).FirstOrDefault();
        if (latest is null || x.UpdateDate >= latest.UpdateDate) d.UpdateStatus = x.Status;
        repo.AddUpdate(x); Log(actor, ActivityKind.SoftwareUpdateRecorded, d.Name, $"{x.Version}: {x.Status}");
        await repo.SaveAsync(ct); return ToDto(x, d.Name);
    }
    public async Task<IReadOnlyList<DiagnosticDto>> DiagnosticsAsync(int? deviceId, CancellationToken ct)
    {
        var names = (await repo.ListDevicesAsync(ct)).ToDictionary(x => x.Id, x => x.Name);
        if (deviceId.HasValue && !names.ContainsKey(deviceId.Value)) throw new MissingException("Device not found.");
        return (await repo.ListDiagnosticsAsync(deviceId, ct)).OrderByDescending(x => x.DiagnosticDate).ThenByDescending(x => x.Id)
            .Where(x => names.ContainsKey(x.DeviceId)).Select(x => ToDto(x, names[x.DeviceId])).ToList();
    }
    private static DiagnosticDto ToDto(DiagnosticRecord x, string name) => new(x.Id, x.DeviceId, name, x.DiagnosticDate, x.Result, x.Details);
    public async Task<DiagnosticDto> RecordDiagnosticAsync(int id, DiagnosticInput input, string actor, CancellationToken ct)
    {
        var d = await RequiredDevice(id, ct); ValidateDate(input.DiagnosticDate);
        var x = new DiagnosticRecord { DeviceId = id, DiagnosticDate = Utc(input.DiagnosticDate), Result = input.Result, Details = input.Details ?? "" };
        x.Normalize(); var errors = DiagnosticValidator.Validate(x); if (errors.Count > 0) throw new InputException(errors.ToArray());
        repo.AddDiagnostic(x); Log(actor, ActivityKind.DiagnosticRecorded, d.Name, x.Result);
        await repo.SaveAsync(ct); return ToDto(x, d.Name);
    }
    public async Task<IReadOnlyList<ActivityDto>> ActivityAsync(int limit, CancellationToken ct) =>
        (await repo.ListActivityAsync(Math.Clamp(limit, 1, 200), ct)).Select(x => new ActivityDto(x.Id, x.OccurredAtUtc, x.Actor, x.Kind.ToString(), x.Subject, x.Detail)).ToList();
    public async Task<DashboardDto> DashboardAsync(CancellationToken ct)
    {
        var counts = DeviceCatalog.Count(await repo.ListDevicesAsync(ct));
        var latest = (await repo.ListDiagnosticsAsync(null, ct)).GroupBy(x => x.DeviceId).Select(g => g.OrderByDescending(x => x.DiagnosticDate).ThenByDescending(x => x.Id).First()).ToList();
        return new(counts.Total, counts.Updated, counts.Pending, latest.Count(x => x.Result == DiagnosticResults.Warning), latest.Count(x => x.Result == DiagnosticResults.Failed), await ActivityAsync(6, ct));
    }
}
