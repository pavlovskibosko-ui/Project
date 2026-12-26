namespace TechManager.Domain;

public sealed class Device
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string DeviceType { get; set; } = DeviceTypes.Phone;
    public string OperatingSystem { get; set; } = "";
    public string Processor { get; set; } = "";
    public decimal RamGb { get; set; }
    public int StorageGb { get; set; }
    public string UpdateStatus { get; set; } = UpdateStatuses.Pending;
    public string Notes { get; set; } = "";

    public void Normalize()
    {
        Name = (Name ?? "").Trim();
        DeviceType = (DeviceType ?? "").Trim();
        OperatingSystem = (OperatingSystem ?? "").Trim();
        Processor = (Processor ?? "").Trim();
        UpdateStatus = (UpdateStatus ?? "").Trim();
        Notes = (Notes ?? "").Trim();
    }
}
