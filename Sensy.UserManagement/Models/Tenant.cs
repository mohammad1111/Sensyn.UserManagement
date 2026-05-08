using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Sensy.UserManagement.Models;

public class Tenant
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    [BsonElement("name")]
    public string Name { get; set; } = default!;

    [BsonElement("tenantKey")] 
    public string TenantKey { get; set; } = default!;

    [BsonElement("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
