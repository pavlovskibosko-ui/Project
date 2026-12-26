namespace TechManager.Domain;

public sealed class DiagnosticRecord
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public DateTime DiagnosticDate { get; set; }
    public string Result { get; set; } = DiagnosticResults.Ok;
    public string Details { get; set; } = "";

    public void Normalize()
    {
        Result = (Result ?? "").Trim();
        Details = (Details ?? "").Trim();
    }
}
