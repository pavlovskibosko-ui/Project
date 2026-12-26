namespace TechManager.Domain;

public static class DeviceCatalog
{
    public static IReadOnlyList<Device> Filter(IEnumerable<Device>? devices, string? search, string? status, string? operatingSystem)
    {
        IEnumerable<Device> query = devices ?? Array.Empty<Device>();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(device => (device.Name ?? "").Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(status) && !status.Trim().Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            var wanted = status.Trim();
            query = query.Where(device => (device.UpdateStatus ?? "").Equals(wanted, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(operatingSystem))
        {
            var term = operatingSystem.Trim();
            query = query.Where(device => (device.OperatingSystem ?? "").Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query.ToList();
    }

    public static DashboardCounts Count(IEnumerable<Device>? devices)
    {
        var total = 0;
        var updated = 0;
        var pending = 0;

        if (devices != null)
        {
            foreach (var device in devices)
            {
                total++;
                if (device.UpdateStatus == UpdateStatuses.Updated)
                    updated++;
                else if (device.UpdateStatus == UpdateStatuses.Pending)
                    pending++;
            }
        }

        return new DashboardCounts(total, updated, pending);
    }
}
