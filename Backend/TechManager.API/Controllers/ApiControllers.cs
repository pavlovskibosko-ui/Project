using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TechManager.Application;
using TechManager.Domain;

namespace TechManager.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAccountService accounts) : ControllerBase
{
    [HttpPost("register"), AllowAnonymous]
    public async Task<ActionResult<AuthDto>> Register(RegisterInput input) => Ok(await accounts.RegisterAsync(input));
    [HttpPost("login"), AllowAnonymous]
    public async Task<ActionResult<AuthDto>> Login(LoginInput input) => Ok(await accounts.LoginAsync(input));
}

[ApiController, Authorize]
[Route("api/devices")]
public sealed class DevicesController(InventoryService inventory) : ControllerBase
{
    private string Actor => User.Identity?.Name ?? "Unknown";
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DeviceDto>>> List([FromQuery] string? search, [FromQuery] string? status, [FromQuery] string? os, [FromQuery] string? sort, [FromQuery] string? type, CancellationToken ct) =>
        Ok(await inventory.ListAsync(search, status, os, sort, type, ct));
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DeviceDto>> Get(int id, CancellationToken ct) => Ok(await inventory.GetAsync(id, ct));
    [HttpPost, Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DeviceDto>> Create(DeviceInput input, CancellationToken ct)
    {
        var created = await inventory.CreateAsync(input, Actor, ct); return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }
    [HttpPut("{id:int}"), Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DeviceDto>> Update(int id, DeviceInput input, CancellationToken ct) => Ok(await inventory.UpdateAsync(id, input, Actor, ct));
    [HttpDelete("{id:int}"), Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) { await inventory.DeleteAsync(id, Actor, ct); return NoContent(); }
    [HttpGet("{id:int}/updates")]
    public async Task<ActionResult<IReadOnlyList<UpdateDto>>> Updates(int id, CancellationToken ct) => Ok(await inventory.UpdatesAsync(id, ct));
    [HttpPost("{id:int}/updates"), Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<UpdateDto>> AddUpdate(int id, UpdateInput input, CancellationToken ct)
    {
        var x = await inventory.RecordUpdateAsync(id, input, Actor, ct); return CreatedAtAction(nameof(Updates), new { id }, x);
    }
    [HttpGet("{id:int}/diagnostics")]
    public async Task<ActionResult<IReadOnlyList<DiagnosticDto>>> Diagnostics(int id, CancellationToken ct) => Ok(await inventory.DiagnosticsAsync(id, ct));
    [HttpPost("{id:int}/diagnostics"), Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<DiagnosticDto>> AddDiagnostic(int id, DiagnosticInput input, CancellationToken ct)
    {
        var x = await inventory.RecordDiagnosticAsync(id, input, Actor, ct); return CreatedAtAction(nameof(Diagnostics), new { id }, x);
    }
}

[ApiController, Authorize]
[Route("api")]
public sealed class OverviewController(InventoryService inventory) : ControllerBase
{
    [HttpGet("dashboard")] public async Task<ActionResult<DashboardDto>> Dashboard(CancellationToken ct) => Ok(await inventory.DashboardAsync(ct));
    [HttpGet("updates")] public async Task<ActionResult<IReadOnlyList<UpdateDto>>> Updates([FromQuery] int? deviceId, CancellationToken ct) => Ok(await inventory.UpdatesAsync(deviceId, ct));
    [HttpGet("diagnostics")] public async Task<ActionResult<IReadOnlyList<DiagnosticDto>>> Diagnostics([FromQuery] int? deviceId, CancellationToken ct) => Ok(await inventory.DiagnosticsAsync(deviceId, ct));
    [HttpGet("activity")] public async Task<ActionResult<IReadOnlyList<ActivityDto>>> Activity([FromQuery] int limit = 100, CancellationToken ct = default) => Ok(await inventory.ActivityAsync(limit, ct));
}

[ApiController, Authorize(Roles = Roles.Admin)]
[Route("api/users")]
public sealed class UsersController(IAccountService accounts) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<UserDto>>> List() => Ok(await accounts.ListUsersAsync());
    [HttpPut("{id}/role")]
    public async Task<ActionResult<UserDto>> Role(string id, RoleInput input) =>
        Ok(await accounts.ChangeRoleAsync(id, input.Role, User.FindFirstValue("sub")!, User.Identity?.Name ?? "Unknown"));
}
