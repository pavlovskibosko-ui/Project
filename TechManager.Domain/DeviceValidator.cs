namespace TechManager.Domain;

public static class DeviceValidator
{
    public static IReadOnlyList<string> Validate(Device device)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(device.Name))
            errors.Add("Name is required.");
        else if (device.Name.Trim().Length > FieldLimits.Name)
            errors.Add($"Name cannot be longer than {FieldLimits.Name} characters.");

        if (!DeviceTypes.IsAllowed(device.DeviceType?.Trim()))
            errors.Add("Device type must be Phone, Laptop, Tablet, or Other.");

        if (string.IsNullOrWhiteSpace(device.OperatingSystem))
            errors.Add("Operating system is required.");
        else if (device.OperatingSystem.Trim().Length > FieldLimits.OperatingSystem)
            errors.Add($"Operating system cannot be longer than {FieldLimits.OperatingSystem} characters.");

        if ((device.Processor ?? "").Trim().Length > FieldLimits.Processor)
            errors.Add($"Processor cannot be longer than {FieldLimits.Processor} characters.");

        if (device.RamGb < 0)
            errors.Add("RAM cannot be negative.");

        if (device.StorageGb < 0)
            errors.Add("Storage cannot be negative.");

        if (!UpdateStatuses.IsAllowed(device.UpdateStatus?.Trim()))
            errors.Add("Update status must be Updated or Pending.");

        if ((device.Notes ?? "").Trim().Length > FieldLimits.Notes)
            errors.Add($"Notes cannot be longer than {FieldLimits.Notes} characters.");

        return errors;
    }
}
