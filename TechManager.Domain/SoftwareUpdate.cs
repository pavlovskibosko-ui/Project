namespace TechManager.Domain;

public sealed class SoftwareUpdate
{
    public int Id { get; set; }
    public int DeviceId { get; set; }
    public string Version { get; set; } = "";
    public DateTime UpdateDate { get; set; }
    public string Status { get; set; } = UpdateStatuses.Updated;
    public string Description { get; set; } = "";

    public void Normalize()
    {
        Version = (Version ?? "").Trim();
        Status = (Status ?? "").Trim();
        Description = (Description ?? "").Trim();
    }
}
