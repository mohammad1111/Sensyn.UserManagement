using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;
using Sensy.UserManagement.Models;
using Sensy.UserManagement.Options;
using Sensy.UserManagement.Repositories;
using Sensy.UserManagement.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.Configure<MongoOptions>(builder.Configuration.GetSection("Mongo"));
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));

builder.Services.AddSingleton<UserRepository>();
builder.Services.AddSingleton<AuthService>();
builder.Services.AddSingleton<TokenService>();

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
                 ?? throw new InvalidOperationException("Jwt options missing.");

var key = Encoding.UTF8.GetBytes(jwtOptions.SigningKey);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

await SeedAdminUser(app.Services);

app.MapControllers();

app.Run();

static async Task SeedAdminUser(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var repo = scope.ServiceProvider.GetRequiredService<UserRepository>();
    var auth = scope.ServiceProvider.GetRequiredService<AuthService>();
    var tenantColl = scope.ServiceProvider.GetRequiredService<IMongoDatabase>().GetCollection<Tenant>("tenants");
    var defaultTenant = await tenantColl.Find(t => t.TenantKey == "system").FirstOrDefaultAsync();
    
    if (defaultTenant == null)
    {
        defaultTenant = new Tenant { Name = "System Tenant", TenantKey = "system" };
        await tenantColl.InsertOneAsync(defaultTenant);
    }
    var admin = await repo.GetByUsernameAsync("admin");
    if (admin is not null) return;

    var defaultAdminPassword = "Admin@12345";

    await repo.CreateAsync(new AppUser
    {
        Username = "admin",
        PasswordHash = auth.HashPassword(defaultAdminPassword),
        Role = "Admin",
        CreatedAt = DateTime.UtcNow,
        TenantId = defaultTenant.Id,
        IsActive = true
    });

    Console.WriteLine("Default admin created.");
    Console.WriteLine($"Username: admin");
    Console.WriteLine($"Password: {defaultAdminPassword}");
}
