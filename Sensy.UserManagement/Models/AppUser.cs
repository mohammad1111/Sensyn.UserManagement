using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Sensy.UserManagement.Models;

public class AppUser
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("username")]
    public string Username { get; set; } = default!;

    [BsonElement("passwordHash")]
    public string PasswordHash { get; set; } = default!;

    [BsonElement("role")]
    public string Role { get; set; } = "User";

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;
      
    [BsonElement("tenantId")]
    public string TenantId { get; set; } = default!;
}
