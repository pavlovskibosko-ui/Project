using Moq;
using TechManager.Application;
using TechManager.Domain;
using Xunit;

namespace TechManager.UnitTests;
public class InventoryServiceTests
{
    private static DeviceInput Valid() => new("Laptop", "Laptop", "Windows", "i5", 8, 256, "Pending", "Test");
    [Fact]
    public async Task CreateValidDeviceSavesAndAudits()
    {
        var repo = new Mock<IInventoryRepository>();
        repo.Setup(x => x.AddDevice(It.IsAny<Device>())).Callback<Device>(x => x.Id = 5);
        repo.Setup(x => x.SaveAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var created = await new InventoryService(repo.Object).CreateAsync(Valid(), "admin@example.test", default);
        Assert.Equal(5, created.Id);
        repo.Verify(x => x.AddActivity(It.Is<ActivityRecord>(a => a.Kind == ActivityKind.DeviceCreated && a.Subject == "Laptop")), Times.Once);
        repo.Verify(x => x.SaveAsync(default), Times.Once);
    }
    [Fact]
    public async Task InvalidDeviceDoesNotPersist()
    {
        var repo = new Mock<IInventoryRepository>(); var service = new InventoryService(repo.Object);
        await Assert.ThrowsAsync<InputException>(() => service.CreateAsync(Valid() with { Name = "" }, "admin", default));
        repo.Verify(x => x.AddDevice(It.IsAny<Device>()), Times.Never);
        repo.Verify(x => x.SaveAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
    [Fact]
    public async Task UpdateMissingDeviceReturnsDomainError()
    {
        var repo = new Mock<IInventoryRepository>();
        repo.Setup(x => x.FindDeviceAsync(4, default)).ReturnsAsync((Device?)null);
        await Assert.ThrowsAsync<MissingException>(() => new InventoryService(repo.Object).UpdateAsync(4, Valid(), "admin", default));
    }
    [Fact]
    public async Task UpdateRecordChangesStatusAndLogs()
    {
        var d = new Device { Id = 1, Name = "Laptop", UpdateStatus = "Pending" }; var repo = new Mock<IInventoryRepository>();
        repo.Setup(x => x.FindDeviceAsync(1, default)).ReturnsAsync(d);
        repo.Setup(x => x.ListUpdatesAsync(1, default)).ReturnsAsync(new List<SoftwareUpdate>());
        repo.Setup(x => x.SaveAsync(default)).Returns(Task.CompletedTask);
        await new InventoryService(repo.Object).RecordUpdateAsync(1, new("24H2", DateTime.UtcNow.AddMinutes(-1), "Updated", "Installed"), "admin", default);
        Assert.Equal("Updated", d.UpdateStatus); repo.Verify(x => x.AddUpdate(It.IsAny<SoftwareUpdate>()), Times.Once);
        repo.Verify(x => x.AddActivity(It.Is<ActivityRecord>(a => a.Kind == ActivityKind.SoftwareUpdateRecorded)), Times.Once);
    }
    [Fact]
    public async Task OlderHistoryDoesNotOverrideCurrentUpdateStatus()
    {
        var d = new Device { Id = 1, Name = "Laptop", UpdateStatus = "Updated" }; var repo = new Mock<IInventoryRepository>();
        repo.Setup(x => x.FindDeviceAsync(1, default)).ReturnsAsync(d);
        repo.Setup(x => x.ListUpdatesAsync(1, default)).ReturnsAsync(new List<SoftwareUpdate> { new() { UpdateDate = DateTime.UtcNow.AddDays(-1), Status = "Updated" } });
        repo.Setup(x => x.SaveAsync(default)).Returns(Task.CompletedTask);
        await new InventoryService(repo.Object).RecordUpdateAsync(1, new("Older", DateTime.UtcNow.AddDays(-2), "Pending", ""), "admin", default);
        Assert.Equal("Updated", d.UpdateStatus);
    }
}
