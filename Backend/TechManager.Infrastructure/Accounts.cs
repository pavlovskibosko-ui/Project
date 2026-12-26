using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TechManager.Application;
using TechManager.Domain;

namespace TechManager.Infrastructure;

public sealed record JwtSettings(string Key, string Issuer, string Audience, int ExpiryMinutes);

public sealed class AccountService(UserManager<IdentityUser> users, JwtSettings jwt, InventoryDbContext db) : IAccountService
{
    private static string NormalizeEmail(string email)
    {
        var value = (email ?? "").Trim();
        if (value.Length > 254 || !System.Net.Mail.MailAddress.TryCreate(value, out var address) || !string.Equals(value, address.Address, StringComparison.OrdinalIgnoreCase))
            throw new InputException("Enter a valid email address.");
        return value;
    }
    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded) throw new InputException(result.Errors.Select(e => e.Description).ToArray());
    }
    private async Task<UserDto> Describe(IdentityUser u)
    {
        var roles = await users.GetRolesAsync(u);
        return new(u.Id, u.Email ?? "", roles.Contains(Roles.Admin) ? Roles.Admin : Roles.User);
    }
    private async Task<AuthDto> Issue(IdentityUser user)
    {
        var dto = await Describe(user);
        var expires = DateTime.UtcNow.AddMinutes(jwt.ExpiryMinutes);
        var claims = new[] {
            new Claim(JwtRegisteredClaimNames.Sub,user.Id),
            new Claim(JwtRegisteredClaimNames.Email,dto.Email),
            new Claim("role",dto.Role),
            new Claim("stamp",await users.GetSecurityStampAsync(user)),
            new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, DateTime.UtcNow, expires,
            new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)), SecurityAlgorithms.HmacSha256));
        return new(new JwtSecurityTokenHandler().WriteToken(token), expires, dto);
    }
    public async Task<AuthDto> RegisterAsync(RegisterInput input)
    {
        var email = NormalizeEmail(input.Email);
        if (await users.FindByEmailAsync(email) != null) throw new ConflictException("An account already exists for this email.");
        if (string.IsNullOrEmpty(input.Password) || input.Password.Length > 128) throw new InputException("Password must contain 8–128 characters.");
        var user = new IdentityUser { UserName = email, Email = email, LockoutEnabled = true };
        Check(await users.CreateAsync(user, input.Password));
        var result = await users.AddToRoleAsync(user, Roles.User);
        if (!result.Succeeded) { await users.DeleteAsync(user); Check(result); }
        return await Issue(user);
    }
    public async Task<AuthDto> LoginAsync(LoginInput input)
    {
        var email = NormalizeEmail(input.Email);
        var user = await users.FindByEmailAsync(email);
        if (user == null || await users.IsLockedOutAsync(user)) throw new AccessException("Invalid email or password, or account temporarily locked.");
        if (string.IsNullOrEmpty(input.Password) || input.Password.Length > 128 || !await users.CheckPasswordAsync(user, input.Password))
        {
            await users.AccessFailedAsync(user);
            throw new AccessException("Invalid email or password, or account temporarily locked.");
        }
        await users.ResetAccessFailedCountAsync(user);
        return await Issue(user);
    }
    public async Task<IReadOnlyList<UserDto>> ListUsersAsync()
    {
        var list = new List<UserDto>();
        foreach (var u in await users.Users.OrderBy(x => x.Email).ToListAsync()) list.Add(await Describe(u));
        return list;
    }
    public async Task<UserDto> ChangeRoleAsync(string id, string role, string actorId, string actorEmail)
    {
        if (!Roles.All.Contains(role)) throw new InputException("Role must be Admin or User.");
        if (id == actorId) throw new InputException("You cannot change your own role.");
        var u = await users.FindByIdAsync(id) ?? throw new MissingException("User not found.");
        var before = await Describe(u);
        if (before.Role == role) return before;
        // Add new role before removing the old role; rollback on an Identity error.
        await using var tx = await db.Database.BeginTransactionAsync();
        Check(await users.AddToRoleAsync(u, role));
        Check(await users.RemoveFromRoleAsync(u, before.Role));
        Check(await users.UpdateSecurityStampAsync(u));
        db.Activities.Add(new ActivityRecord
        {
            Actor = actorEmail,
            Kind = ActivityKind.UserRoleChanged,
            Subject = u.Email ?? id,
            Detail = $"{before.Role} → {role}",
            OccurredAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return await Describe(u);
    }
}
