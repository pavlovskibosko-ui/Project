namespace TechManager.Domain;

public static class DiagnosticValidator
{
    public static IReadOnlyList<string> Validate(DiagnosticRecord diagnostic)
    {
        var errors = new List<string>();

        if (diagnostic.DeviceId <= 0)
            errors.Add("A device is required.");

        if (!DiagnosticResults.IsAllowed(diagnostic.Result?.Trim()))
            errors.Add("Result must be OK, Warning, or Failed.");

        if ((diagnostic.Details ?? "").Trim().Length > FieldLimits.DiagnosticDetails)
            errors.Add($"Details cannot be longer than {FieldLimits.DiagnosticDetails} characters.");

        return errors;
    }
}
