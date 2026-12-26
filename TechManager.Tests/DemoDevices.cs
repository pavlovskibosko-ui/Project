using TechManager.Domain;

namespace TechManager.Tests;

internal static class DemoDevices
{
    public static IReadOnlyList<Device> Create() =>
    [
        new Device
        {
            Name = "Samsung Galaxy A71",
            DeviceType = DeviceTypes.Phone,
            OperatingSystem = "Android 13",
            Processor = "Qualcomm Snapdragon 730",
            RamGb = 6,
            StorageGb = 128,
            UpdateStatus = UpdateStatuses.Updated
        },
        new Device
        {
            Name = "HP ProBook 450 G5",
            DeviceType = DeviceTypes.Laptop,
            OperatingSystem = "Windows",
            Processor = "Intel Core i5-8250U",
            RamGb = 8,
            StorageGb = 256,
            UpdateStatus = UpdateStatuses.Updated
        },
        new Device
        {
            Name = "Samsung Galaxy A16",
            DeviceType = DeviceTypes.Phone,
            OperatingSystem = "Android 17",
            Processor = "MediaTek Helio G99",
            RamGb = 4,
            StorageGb = 128,
            UpdateStatus = UpdateStatuses.Updated
        },
        new Device
        {
            Name = "Lenovo Laptop",
            DeviceType = DeviceTypes.Laptop,
            OperatingSystem = "Windows",
            Processor = "Intel Core i5-1135G7",
            RamGb = 16,
            StorageGb = 512,
            UpdateStatus = UpdateStatuses.Pending
        },
        new Device
        {
            Name = "Galaxy Tab S6 Lite",
            DeviceType = DeviceTypes.Tablet,
            OperatingSystem = "Android",
            Processor = "Qualcomm Snapdragon 720G",
            RamGb = 4,
            StorageGb = 64,
            UpdateStatus = UpdateStatuses.Updated
        }
    ];
}
