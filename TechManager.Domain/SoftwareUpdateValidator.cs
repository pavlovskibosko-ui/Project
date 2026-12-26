namespace TechManager.Domain;

public static class SoftwareUpdateValidator
{
    public static IReadOnlyList<string> Validate(SoftwareUpdate update)
    {
        var errors = new List<string>();

        if (update.DeviceId <= 0)
            errors.Add("A device is required.");

        if (string.IsNullOrWhiteSpace(update.Version))
            errors.Add("Version is required.");
        else if (update.Version.Trim().Length > FieldLimits.Version)
            errors.Add($"Version cannot be longer than {FieldLimits.Version} characters.");

        if (!UpdateStatuses.IsAllowed(update.Status?.Trim()))
            errors.Add("Update status must be Updated or Pending.");

        if ((update.Description ?? "").Trim().Length > FieldLimits.UpdateDescription)
            errors.Add($"Description cannot be longer than {FieldLimits.UpdateDescription} characters.");

        return errors;
    }
}
