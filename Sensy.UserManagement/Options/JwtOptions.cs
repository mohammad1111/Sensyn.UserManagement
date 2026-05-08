namespace Sensy.UserManagement.Options;

public class JwtOptions
{
    public string Issuer { get; set; } = "UserManagement.Api";
    public string Audience { get; set; } = "IoT.Services";
    public string SigningKey { get; set; } = default!;
    public int ExpiresMinutes { get; set; } = 1440;
}