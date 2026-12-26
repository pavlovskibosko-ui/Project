using Microsoft.VisualStudio.TestTools.UnitTesting;
using TechManager.Domain;

namespace TechManager.Tests;

[TestClass]
public class DeviceValidatorTests
{
    [TestMethod]
    public void EmptyNameIsRejected()
    {
        var device = ValidDevice();
        device.Name = "   ";

        var errors = DeviceValidator.Validate(device);

        Assert.IsTrue(errors.Contains("Name is required."));
    }

    [TestMethod]
    public void EmptyOperatingSystemIsRejected()
    {
        var device = ValidDevice();
        device.OperatingSystem = "";

        var errors = DeviceValidator.Validate(device);

        Assert.IsTrue(errors.Contains("Operating system is required."));
    }

    [TestMethod]
    public void NegativeRamIsRejected()
    {
        var device = ValidDevice();
        device.RamGb = -1;

        var errors = DeviceValidator.Validate(device);

        Assert.IsTrue(errors.Contains("RAM cannot be negative."));
    }

    [TestMethod]
    public void NegativeStorageIsRejected()
    {
        var device = ValidDevice();
        device.StorageGb = -1;

        var errors = DeviceValidator.Validate(device);

        Assert.IsTrue(errors.Contains("Storage cannot be negative."));
    }

    [TestMethod]
    public void UnknownUpdateStatusIsRejected()
    {
        var device = ValidDevice();
        device.UpdateStatus = "Broken";

        var errors = DeviceValidator.Validate(device);

        Assert.IsTrue(errors.Contains("Update status must be Updated or Pending."));
    }

    [TestMethod]
    public void ValidDeviceHasNoErrors()
    {
        var errors = DeviceValidator.Validate(ValidDevice());

        Assert.AreEqual(0, errors.Count);
    }

    [TestMethod]
    public void UpdateWithoutVersionIsRejected()
    {
        var update = new SoftwareUpdate
        {
            DeviceId = 1,
            Version = " ",
            Status = UpdateStatuses.Updated
        };

        var errors = SoftwareUpdateValidator.Validate(update);

        Assert.IsTrue(errors.Contains("Version is required."));
    }

    [TestMethod]
    public void DiagnosticWithUnknownResultIsRejected()
    {
        var diagnostic = new DiagnosticRecord
        {
            DeviceId = 1,
            Result = "Broken",
            Details = ""
        };

        var errors = DiagnosticValidator.Validate(diagnostic);

        Assert.IsTrue(errors.Contains("Result must be OK, Warning, or Failed."));
    }

    private static Device ValidDevice() => new()
    {
        Name = "Samsung Galaxy A71",
        DeviceType = DeviceTypes.Phone,
        OperatingSystem = "Android 13",
        Processor = "Qualcomm Snapdragon 730",
        RamGb = 6,
        StorageGb = 128,
        UpdateStatus = UpdateStatuses.Updated
    };
}
