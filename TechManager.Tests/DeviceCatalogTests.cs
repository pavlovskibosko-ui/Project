using Microsoft.VisualStudio.TestTools.UnitTesting;
using TechManager.Domain;

namespace TechManager.Tests;

[TestClass]
public class DeviceCatalogTests
{
    [TestMethod]
    public void SearchMatchesDeviceNameIgnoringCase()
    {
        var matches = DeviceCatalog.Filter(DemoDevices.Create(), "  GALAXY a71 ", "All", "");

        Assert.AreEqual(1, matches.Count);
        Assert.AreEqual("Samsung Galaxy A71", matches[0].Name);
    }

    [TestMethod]
    public void SearchFindsEveryGalaxyDevice()
    {
        var matches = DeviceCatalog.Filter(DemoDevices.Create(), "galaxy", null, null);

        Assert.AreEqual(3, matches.Count);
    }

    [TestMethod]
    public void StatusFilterReturnsPendingDevices()
    {
        var matches = DeviceCatalog.Filter(DemoDevices.Create(), "", UpdateStatuses.Pending, "");

        Assert.AreEqual(1, matches.Count);
        Assert.AreEqual("Lenovo Laptop", matches[0].Name);
    }

    [TestMethod]
    public void StatusFilterIsCaseInsensitive()
    {
        var matches = DeviceCatalog.Filter(DemoDevices.Create(), "", "pending", "");

        Assert.AreEqual("Lenovo Laptop", matches[0].Name);
    }

    [TestMethod]
    public void OsFilterReturnsWindowsDevices()
    {
        var matches = DeviceCatalog.Filter(DemoDevices.Create(), "", "All", "windows");

        Assert.AreEqual(2, matches.Count);
        Assert.IsTrue(matches.All(device => device.OperatingSystem.Contains("Windows", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public void OsFilterCanMatchNothing()
    {
        var matches = DeviceCatalog.Filter(DemoDevices.Create(), "", "All", "no-such-os");

        Assert.AreEqual(0, matches.Count);
    }

    [TestMethod]
    public void CombinedFiltersCanExcludeEveryDevice()
    {
        var matches = DeviceCatalog.Filter(DemoDevices.Create(), "Samsung", UpdateStatuses.Pending, "");

        Assert.AreEqual(0, matches.Count);
    }

    [TestMethod]
    public void DashboardCountsMatchTheDemoSet()
    {
        var counts = DeviceCatalog.Count(DemoDevices.Create());

        Assert.AreEqual(5, counts.Total);
        Assert.AreEqual(4, counts.Updated);
        Assert.AreEqual(1, counts.Pending);
    }
}
