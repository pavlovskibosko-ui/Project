using TechManager.Domain;
using Xunit;

namespace TechManager.UnitTests;

public class DomainTests
{
    private static Device Valid() => new() { Name = "Galaxy A71", DeviceType = "Phone", OperatingSystem = "Android 13", Processor = "Snapdragon", RamGb = 6, StorageGb = 128, UpdateStatus = "Updated" };
    [Fact] public void OriginalValidatorAcceptsValidDevice() => Assert.Empty(DeviceValidator.Validate(Valid()));
    [Fact]
    public void BlankNameNegativeRamAndInvalidStatusAreRejected()
    {
        var d = Valid(); d.Name = " "; d.RamGb = -1; d.UpdateStatus = "Unknown";
        Assert.Equal(3, DeviceValidator.Validate(d).Count);
    }
    [Fact]
    public void OriginalSearchFiltersCaseInsensitively()
    {
        var a = Valid(); var b = Valid(); b.Name = "Lenovo"; b.UpdateStatus = "Pending"; b.OperatingSystem = "Windows";
        Assert.Same(a, Assert.Single(DeviceCatalog.Filter([a, b], "galaxy", "updated", "android")));
        Assert.Equal(new DashboardCounts(2, 1, 1), DeviceCatalog.Count([a, b]));
    }
    [Fact] public void UpdateRequiresVersionAndAllowedStatus() => Assert.Equal(2, SoftwareUpdateValidator.Validate(new SoftwareUpdate { DeviceId = 1, Status = "Invalid" }).Count);
    [Fact] public void DiagnosticRejectsInvalidResult() => Assert.Single(DiagnosticValidator.Validate(new DiagnosticRecord { DeviceId = 1, Result = "Invalid" }));
}
