namespace Sensy.UserManagement.Options;


public class MongoOptions
{
    public string ConnectionString { get; set; } = default!;
    public string Database { get; set; } = default!;
    public string UsersCollection { get; set; } = "users";
}