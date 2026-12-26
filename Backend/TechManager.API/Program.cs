using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TechManager.Application;
using TechManager.Domain;
using TechManager.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var key = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(key) || Encoding.UTF8.GetByteCount(key) < 32)
    throw new InvalidOperationException("Configure Jwt:Key with a random secret of at least 32 bytes; see README.");
var jwt = new JwtSettings(key, builder.Configuration["Jwt:Issuer"] ?? "TechManager", builder.Configuration["Jwt:Audience"] ?? "TechManager.Web",
    Math.Clamp(builder.Configuration.GetValue("Jwt:ExpiryMinutes", 60), 5, 240));
builder.Services.AddSingleton(jwt);
builder.Services.AddDbContext<InventoryDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Inventory")));
builder.Services.AddIdentityCore<IdentityUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8; options.Password.RequireDigit = true; options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true; options.Password.RequireNonAlphanumeric = true;
    options.Lockout.MaxFailedAccessAttempts = 5; options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<InventoryDbContext>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.MapInboundClaims = false;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
        ValidateIssuer = true,
        ValidIssuer = jwt.Issuer,
        ValidateAudience = true,
        ValidAudience = jwt.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromSeconds(30),
        NameClaimType = "email",
        RoleClaimType = "role"
    };
    o.Events = new JwtBearerEvents
    {
        OnTokenValidated = async ctx =>
        {
            var manager = ctx.HttpContext.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
            var id = ctx.Principal?.FindFirstValue("sub");
            var user = id == null ? null : await manager.FindByIdAsync(id);
            if (user is null || await manager.GetSecurityStampAsync(user) != ctx.Principal?.FindFirstValue("stamp")
                || !await manager.IsInRoleAsync(user, ctx.Principal?.FindFirstValue("role") ?? ""))
                ctx.Fail("Session is no longer valid. Sign in again.");
        }
    };
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<IInventoryRepository, InventoryRepository>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(builder.Configuration["Cors:FrontendOrigin"] ?? "http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "TechManager API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT", Description = "Paste accessToken returned by login." });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() } });
});
var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseCors();
app.UseAuthentication(); app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Redirect(app.Environment.IsDevelopment() ? "/swagger" : "/api/health"));
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));
using (var scope = app.Services.CreateScope())
{
    var sp = scope.ServiceProvider;
    await DatabaseInitializer.InitializeAsync(sp.GetRequiredService<InventoryDbContext>(), sp.GetRequiredService<RoleManager<IdentityRole>>(), sp.GetRequiredService<UserManager<IdentityUser>>(), app.Configuration);
}
app.Run();

public partial class Program { }

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger, IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception exception, CancellationToken ct)
    {
        var status = exception switch { InputException => 400, MissingException => 404, AccessException => 401, ConflictException => 409, DbUpdateConcurrencyException => 409, _ => 500 };
        if (status == 500) logger.LogError(exception, "Unexpected API error");
        ctx.Response.StatusCode = status;
        var details = new ProblemDetails
        {
            Status = status,
            Title = status switch { 400 => "Validation failed", 401 => "Authentication failed", 404 => "Not found", 409 => "Conflict", _ => "Server error" },
            Detail = status == 500 ? "An unexpected error occurred." : exception is DbUpdateConcurrencyException ? "The record changed. Refresh and try again." : exception.Message,
            Instance = ctx.Request.Path
        };
        if (exception is InputException input) details.Extensions["errors"] = input.Errors;
        return await problems.TryWriteAsync(new ProblemDetailsContext { HttpContext = ctx, ProblemDetails = details });
    }
}
